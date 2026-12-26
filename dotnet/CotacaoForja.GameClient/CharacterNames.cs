using System.Text;

namespace CotacaoForja.GameClient;

// Adaptado de RemontarPT.Core/CharacterNames.cs e do Conduite, sem dependência entre projetos.
internal static class CharacterNames
{
    private static readonly Encoding Utf16 = new UnicodeEncoding(false, false, true);

    public static string? Decode(byte[] bytes)
    {
        if (bytes.Length is < 2 or > 128 || bytes.Length % 2 != 0)
            return null;

        var end = -1;
        for (var i = 0; i < bytes.Length; i += 2)
        {
            if (bytes[i] == 0 && bytes[i + 1] == 0)
            {
                end = i;
                break;
            }
        }

        if (end <= 0)
            return null;

        try
        {
            var name = Utf16.GetString(bytes, 0, end);
            return string.IsNullOrWhiteSpace(name) || name.Any(char.IsControl) ? null : name;
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
    }
}
