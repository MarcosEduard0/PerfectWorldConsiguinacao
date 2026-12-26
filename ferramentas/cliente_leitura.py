"""Acesso delimitado, somente leitura, aos clientes identificados. Sem ações no jogo."""
import ctypes as c
from ctypes import wintypes as w
import hashlib
from pathlib import Path
import struct

EXPECTED_SHA256 = '64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558'
NORMAL_SHA256 = '1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795'
SUPPORTED_SHA256 = {EXPECTED_SHA256, NORMAL_SHA256}
k = c.WinDLL('kernel32', use_last_error=True)
u = c.WinDLL('user32', use_last_error=True)
k.OpenProcess.argtypes = [w.DWORD, w.BOOL, w.DWORD]; k.OpenProcess.restype = w.HANDLE
k.CloseHandle.argtypes = [w.HANDLE]; k.CloseHandle.restype = w.BOOL
k.ReadProcessMemory.argtypes = [w.HANDLE, c.c_void_p, c.c_void_p, c.c_size_t, c.POINTER(c.c_size_t)]
k.ReadProcessMemory.restype = w.BOOL
k.QueryFullProcessImageNameW.argtypes = [w.HANDLE, w.DWORD, w.LPWSTR, c.POINTER(w.DWORD)]
k.QueryFullProcessImageNameW.restype = w.BOOL
k.GetProcessTimes.argtypes = [w.HANDLE] + [c.POINTER(w.FILETIME)] * 4
k.GetProcessTimes.restype = w.BOOL
k.CreateToolhelp32Snapshot.argtypes = [w.DWORD, w.DWORD]; k.CreateToolhelp32Snapshot.restype = w.HANDLE

class MODULEENTRY32W(c.Structure):
    _fields_ = [('dwSize',w.DWORD),('th32ModuleID',w.DWORD),('th32ProcessID',w.DWORD),
                ('GlblcntUsage',w.DWORD),('ProccntUsage',w.DWORD),('modBaseAddr',c.c_void_p),
                ('modBaseSize',w.DWORD),('hModule',w.HMODULE),('szModule',w.WCHAR*256),
                ('szExePath',w.WCHAR*260)]

k.Module32FirstW.argtypes = [w.HANDLE,c.POINTER(MODULEENTRY32W)]; k.Module32FirstW.restype = w.BOOL
u.GetWindowRect.argtypes = [w.HWND,c.POINTER(w.RECT)]; u.GetWindowRect.restype = w.BOOL
u.GetClientRect.argtypes = [w.HWND,c.POINTER(w.RECT)]; u.GetClientRect.restype = w.BOOL
u.IsIconic.argtypes = [w.HWND]; u.IsIconic.restype = w.BOOL
u.GetWindowThreadProcessId.argtypes = [w.HWND,c.POINTER(w.DWORD)]; u.GetWindowThreadProcessId.restype = w.DWORD

class Reader:
    def __init__(self, pid):
        self.pid = pid
        self.handle = k.OpenProcess(0x1010, False, pid)
        if not self.handle:
            raise c.WinError(c.get_last_error())
        try:
            path = c.create_unicode_buffer(32768); length = w.DWORD(len(path))
            if not k.QueryFullProcessImageNameW(self.handle,0,path,c.byref(length)):
                raise c.WinError(c.get_last_error())
            self.path = Path(path.value)
            self.sha256 = hashlib.sha256(self.path.read_bytes()).hexdigest()
            if self.sha256 not in SUPPORTED_SHA256:
                raise ValueError('Build diferente dos perfis validados; interrompido sem tentar offsets.')
            times = [w.FILETIME() for _ in range(4)]
            if not k.GetProcessTimes(self.handle,*[c.byref(t) for t in times]):
                raise c.WinError(c.get_last_error())
            self.created = (times[0].dwHighDateTime << 32) | times[0].dwLowDateTime
            snapshot = k.CreateToolhelp32Snapshot(0x8 | 0x10,pid)
            if snapshot == c.c_void_p(-1).value:
                raise c.WinError(c.get_last_error())
            try:
                module = MODULEENTRY32W(); module.dwSize = c.sizeof(module)
                if not k.Module32FirstW(snapshot,c.byref(module)):
                    raise c.WinError(c.get_last_error())
                self.base = module.modBaseAddr; self.image_size = module.modBaseSize
            finally:
                k.CloseHandle(snapshot)
            pe = self.u32(self.base+0x3c)
            if self.read(self.base+pe,4) != b'PE\0\0' or self.read(self.base+pe+4,2) != b'\x64\x86':
                raise ValueError('Imagem não identificada como PE AMD64.')
        except Exception:
            self.close()
            raise

    def close(self):
        if self.handle:
            k.CloseHandle(self.handle); self.handle = None
    def __enter__(self): return self
    def __exit__(self,*args): self.close()
    def read(self,address,size):
        if not 0x10000 <= address < 0x7fffffffffff or not 0 < size <= 65536:
            raise ValueError(f'Leitura fora dos limites: {address:x}/{size}')
        buf = c.create_string_buffer(size); done = c.c_size_t()
        ok = k.ReadProcessMemory(self.handle,address,buf,size,c.byref(done))
        error = c.get_last_error()
        if not ok or done.value != size:
            raise OSError(f'ReadProcessMemory {address:x}: {done.value}/{size}, WinError {error}')
        return buf.raw
    def u64(self,a): return struct.unpack('<Q',self.read(a,8))[0]
    def u32(self,a): return struct.unpack('<I',self.read(a,4))[0]
    def i32(self,a): return struct.unpack('<i',self.read(a,4))[0]
    def u8(self,a): return self.read(a,1)[0]
    def text(self,address,wide=False,limit=256):
        unit = 2 if wide else 1; result = bytearray()
        offset=0
        while offset<limit*unit:
            count=min(32,limit*unit-offset,4096-((address+offset)&4095))
            count-=count%unit
            if count==0: raise ValueError('Texto desalinhado no limite de página.')
            data=self.read(address+offset,count)
            for i in range(0,count,unit):
                b=data[i:i+unit]
                if b==bytes(unit): return result.decode('utf-16le' if wide else 'ascii')
                result.extend(b)
            offset+=count
        raise ValueError('Texto sem terminador dentro do limite.')
    def identity(self):
        game = self.u64(self.base+0x1becd78); run = self.u64(game+0x38)
        host = self.u64(run+0x78); player_id = self.u32(host+0x948)
        if self.u64(host) != self.base+0x156e440 or not player_id:
            raise ValueError('Tipo/identidade do personagem não confirmados.')
        name = self.text(self.u64(host+0xd48),wide=True,limit=64)
        state = self.u64(run+0x30); ui = self.u64(state+0x10)
        if (game != self.u64(self.base+0x1becd78) or run != self.u64(game+0x38)
                or host != self.u64(run+0x78) or player_id != self.u32(host+0x948)):
            raise ValueError('Identidade mudou durante captura.')
        return dict(pid=self.pid,creation_filetime=self.created,image_path=str(self.path),sha256=self.sha256,
                    architecture='AMD64',base=hex(self.base),image_size=self.image_size,
                    game=hex(game),run=hex(run),host=hex(host),player_id=player_id,
                    character_name=name,ui_state=hex(state),ui=hex(ui))

def window_info(hwnd,pid):
    owner = w.DWORD(); u.GetWindowThreadProcessId(hwnd,c.byref(owner))
    if owner.value != pid: raise ValueError('HWND não pertence ao PID escolhido.')
    rect=w.RECT(); client=w.RECT()
    if not u.GetWindowRect(hwnd,c.byref(rect)) or not u.GetClientRect(hwnd,c.byref(client)):
        raise c.WinError(c.get_last_error())
    return dict(hwnd=hwnd,minimized=bool(u.IsIconic(hwnd)),rect=[rect.left,rect.top,rect.right,rect.bottom],
                client_size=[client.right,client.bottom])
