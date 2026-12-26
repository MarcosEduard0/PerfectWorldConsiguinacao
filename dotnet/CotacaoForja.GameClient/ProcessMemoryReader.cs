using System.Collections.Concurrent;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace CotacaoForja.GameClient;

public sealed record ClientIdentity(
    int ProcessId,
    ulong CreationFileTime,
    string ImagePath,
    string Sha256,
    ulong BaseAddress,
    uint ImageSize,
    ulong GameAddress,
    ulong RunAddress,
    ulong HostAddress,
    uint PlayerId,
    string CharacterName,
    ulong UiStateAddress,
    ulong UiAddress);

public sealed class ProcessMemoryReader : IDisposable
{
    private static readonly ConcurrentDictionary<(int Pid, ulong Created), string> Sha256Cache = new();

    private IntPtr _handle;

    public int ProcessId { get; }
    public ulong CreationFileTime { get; }
    public string ImagePath { get; }
    public string Sha256 { get; }
    public ulong BaseAddress { get; }
    public uint ImageSize { get; }

    public ProcessMemoryReader(int processId)
    {
        ProcessId = processId;
        _handle = NativeMethods.OpenProcess(NativeMethods.ProcessReadAccess, false, processId);
        if (_handle == IntPtr.Zero)
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Falha ao abrir processo {processId} para leitura.");

        try
        {
            var pathBuf = new char[32768];
            var pathLen = (uint)pathBuf.Length;
            if (!NativeMethods.QueryFullProcessImageNameW(_handle, 0, pathBuf, ref pathLen))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Falha ao obter caminho do executável.");

            ImagePath = new string(pathBuf, 0, (int)pathLen);

            if (!NativeMethods.GetProcessTimes(_handle, out var created, out _, out _, out _))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Falha ao obter horário de criação do processo.");

            CreationFileTime = created.ToUInt64();
            Sha256 = GetOrComputeSha256(processId, CreationFileTime, ImagePath);

            if (!string.Equals(Sha256, BetaBuildProfile.ExpectedSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Build diferente do perfil beta validado; leitura interrompida.");

            var snapshot = NativeMethods.CreateToolhelp32Snapshot(
                NativeMethods.Th32csSnapModule | NativeMethods.Th32csSnapModule32,
                (uint)processId);
            if (snapshot == NativeMethods.InvalidHandleValue)
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Falha ao criar snapshot de módulos.");

            try
            {
                var entry = new NativeMethods.MODULEENTRY32W { dwSize = (uint)Marshal.SizeOf<NativeMethods.MODULEENTRY32W>() };
                if (!NativeMethods.Module32FirstW(snapshot, ref entry))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "Falha ao ler módulo principal.");

                BaseAddress = (ulong)entry.modBaseAddr.ToInt64();
                ImageSize = entry.modBaseSize;
            }
            finally
            {
                NativeMethods.CloseHandle(snapshot);
            }

            var peOffset = ReadU32(BaseAddress + 0x3C);
            var peSig = ReadBytes(BaseAddress + peOffset, 4);
            var machine = ReadBytes(BaseAddress + peOffset + 4, 2);
            if (peSig[0] != 'P' || peSig[1] != 'E' || peSig[2] != 0 || peSig[3] != 0 ||
                machine[0] != 0x64 || machine[1] != 0x86)
            {
                throw new InvalidOperationException("Executável não identificado como PE AMD64.");
            }
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private static string GetOrComputeSha256(int pid, ulong created, string path)
    {
        return Sha256Cache.GetOrAdd((pid, created), _ =>
        {
            using var stream = File.OpenRead(path);
            var hash = SHA256.HashData(stream);
            return Convert.ToHexString(hash).ToLowerInvariant();
        });
    }

    public byte[] ReadBytes(ulong address, int size)
    {
        if (address < 0x10000 || address >= 0x7FFFFFFFFFFF || size <= 0 || size > 65536)
            throw new ArgumentOutOfRangeException(nameof(address), $"Leitura fora dos limites: 0x{address:X}/{size}");

        var buffer = new byte[size];
        var ok = NativeMethods.ReadProcessMemory(_handle, (IntPtr)(long)address, buffer, (nuint)size, out var read);
        if (!ok || read != (nuint)size)
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"ReadProcessMemory 0x{address:X}: {read}/{size}");

        return buffer;
    }

    public ulong ReadU64(ulong address) => BitConverter.ToUInt64(ReadBytes(address, 8), 0);
    public uint ReadU32(ulong address) => BitConverter.ToUInt32(ReadBytes(address, 4), 0);
    public int ReadI32(ulong address) => BitConverter.ToInt32(ReadBytes(address, 4), 0);
    public byte ReadU8(ulong address) => ReadBytes(address, 1)[0];

    public string ReadString(ulong address, bool wide = false, int maxChars = 256)
    {
        var unit = wide ? 2 : 1;
        var limitBytes = maxChars * unit;
        var bytes = new List<byte>(Math.Min(128, limitBytes));
        var offset = 0;

        while (offset < limitBytes)
        {
            var pageRemaining = 4096 - (int)((address + (ulong)offset) & 4095);
            var chunk = Math.Min(32, Math.Min(limitBytes - offset, pageRemaining));
            chunk -= chunk % unit;
            if (chunk == 0)
                throw new InvalidDataException("Texto desalinhado no limite de página.");

            var data = ReadBytes(address + (ulong)offset, chunk);
            for (var i = 0; i < chunk; i += unit)
            {
                if (unit == 1)
                {
                    if (data[i] == 0)
                        return Encoding.ASCII.GetString(bytes.ToArray());
                    bytes.Add(data[i]);
                }
                else
                {
                    if (data[i] == 0 && data[i + 1] == 0)
                        return Encoding.Unicode.GetString(bytes.ToArray());
                    bytes.Add(data[i]);
                    bytes.Add(data[i + 1]);
                }
            }
            offset += chunk;
        }

        throw new InvalidDataException("Texto sem terminador dentro do limite.");
    }

    // Nome opcional no perfil beta já usado por este projeto e pelo Conduite.
    // Falha de leitura não impede listar o processo; o seletor cai para o PID.
    public string? TryReadCharacterName()
    {
        try
        {
            ulong Host() => ReadU64(ReadU64(ReadU64(BaseAddress + BetaBuildProfile.GamePtrRva) + BetaBuildProfile.GameToRunOffset) + BetaBuildProfile.RunToHostOffset);

            var host = Host();
            if (ReadU64(host) != BaseAddress + BetaBuildProfile.HostVTableRva)
                return null;

            var playerId = ReadU32(host + BetaBuildProfile.HostPlayerIdOffset);
            if (playerId == 0)
                return null;

            var pointer = ReadU64(host + BetaBuildProfile.HostNamePtrOffset);
            if (pointer == 0)
                return null;

            var bytes = new List<byte>(128);
            for (var i = 0; i < 64; i++)
            {
                var unit = ReadBytes(pointer + (ulong)i * 2, 2);
                bytes.Add(unit[0]);
                bytes.Add(unit[1]);
                if (unit[0] == 0 && unit[1] == 0)
                    break;
            }

            if (Host() != host ||
                ReadU32(host + BetaBuildProfile.HostPlayerIdOffset) != playerId ||
                ReadU64(host + BetaBuildProfile.HostNamePtrOffset) != pointer)
            {
                return null;
            }

            return CharacterNames.Decode(bytes.ToArray());
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or ArgumentOutOfRangeException or InvalidDataException)
        {
            return null;
        }
    }

    public ClientIdentity ReadIdentity()
    {
        var game = ReadU64(BaseAddress + BetaBuildProfile.GamePtrRva);
        var run = ReadU64(game + BetaBuildProfile.GameToRunOffset);
        var host = ReadU64(run + BetaBuildProfile.RunToHostOffset);
        var playerId = ReadU32(host + BetaBuildProfile.HostPlayerIdOffset);

        if (ReadU64(host) != BaseAddress + BetaBuildProfile.HostVTableRva || playerId == 0)
            throw new InvalidOperationException("Tipo ou identidade do personagem não confirmados.");

        var characterName = TryReadCharacterName() ?? string.Empty;
        var uiState = ReadU64(run + BetaBuildProfile.RunToUiStateOffset);
        var ui = ReadU64(uiState + BetaBuildProfile.UiStateToUiOffset);

        if (game != ReadU64(BaseAddress + BetaBuildProfile.GamePtrRva) ||
            run != ReadU64(game + BetaBuildProfile.GameToRunOffset) ||
            host != ReadU64(run + BetaBuildProfile.RunToHostOffset) ||
            playerId != ReadU32(host + BetaBuildProfile.HostPlayerIdOffset))
        {
            throw new InvalidOperationException("Identidade mudou durante a leitura.");
        }

        return new ClientIdentity(
            ProcessId,
            CreationFileTime,
            ImagePath,
            Sha256,
            BaseAddress,
            ImageSize,
            game,
            run,
            host,
            playerId,
            characterName,
            uiState,
            ui);
    }

    public (int Width, int Height, bool Minimized) GetWindowClientInfo(IntPtr hwnd)
    {
        NativeMethods.GetWindowThreadProcessId(hwnd, out var ownerPid);
        if (ownerPid != (uint)ProcessId)
            throw new InvalidOperationException("HWND não pertence ao PID selecionado.");

        var minimized = NativeMethods.IsIconic(hwnd);
        if (!NativeMethods.GetClientRect(hwnd, out var client))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Falha ao ler área cliente da janela.");

        return (client.Right, client.Bottom, minimized);
    }

    public void Dispose()
    {
        if (_handle != IntPtr.Zero)
        {
            NativeMethods.CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
    }
}
