using System.Security.Cryptography;
using System.Text;

namespace PagnanFitTraining.Core.Utils;

public static class PinHasher
{
    public static string Hash(string pin)
    {
        var bytes = Encoding.UTF8.GetBytes(pin);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }
}
