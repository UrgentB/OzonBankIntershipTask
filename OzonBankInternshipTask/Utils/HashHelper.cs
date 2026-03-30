using System.Security.Cryptography;
using System.Text;


namespace OzonBankInternshipTask.Utils;

public static class HashHelper
{
    public static byte[] ToSha256(string input) => SHA256.HashData(Encoding.UTF8.GetBytes(input));
    
}
