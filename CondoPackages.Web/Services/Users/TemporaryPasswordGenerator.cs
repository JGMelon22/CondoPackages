using System.Security.Cryptography;

namespace CondoPackages.Web.Services.Users;

public class TemporaryPasswordGenerator : ITemporaryPasswordGenerator
{
    public const int Length = 16;

    private const string Upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Lower = "abcdefghijkmnopqrstuvwxyz";
    private const string Digits = "23456789";
    private const string Symbols = "!@#$%*?-_+=";
    private const string All = Upper + Lower + Digits + Symbols;

    public string Generate()
    {
        Span<char> chars = stackalloc char[Length];

        chars[0] = Pick(Upper);
        chars[1] = Pick(Lower);
        chars[2] = Pick(Digits);
        chars[3] = Pick(Symbols);

        for (var i = 4; i < Length; i++)
            chars[i] = Pick(All);

        RandomNumberGenerator.Shuffle(chars);

        return new string(chars);
    }

    private static char Pick(string alphabet)
    {
        return alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
    }
}