using System.Security.Cryptography;

namespace Chatter.Tests.TwoFactor;

public static class TotpGenerator
{
    private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
    private const int StepSeconds = 30;
    private const int Digits = 6;

    public static string CodeFor(string sharedKey, DateTimeOffset moment)
    {
        var key = DecodeBase32(sharedKey.Replace(" ", string.Empty));
        var counter = moment.ToUnixTimeSeconds() / StepSeconds;
        var message = BitConverter.GetBytes(counter);
        Array.Reverse(message);

        var hash = HMACSHA1.HashData(key, message);
        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24)
            | (hash[offset + 1] << 16)
            | (hash[offset + 2] << 8)
            | hash[offset + 3];

        return (binary % (int)Math.Pow(10, Digits)).ToString().PadLeft(Digits, '0');
    }

    private static byte[] DecodeBase32(string text)
    {
        var bytes = new List<byte>();
        var buffer = 0;
        var bitCount = 0;

        foreach (var character in text.ToUpperInvariant())
        {
            buffer = (buffer << 5) | Base32Alphabet.IndexOf(character);
            bitCount += 5;

            if (bitCount >= 8)
            {
                bytes.Add((byte)(buffer >> (bitCount - 8)));
                bitCount -= 8;
            }
        }

        return bytes.ToArray();
    }
}
