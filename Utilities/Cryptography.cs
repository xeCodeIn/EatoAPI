using System.Security.Cryptography;
using System.Text;

namespace Eato.Api.Utilities;

public interface ICryptography
{
    string HashValue(string password);
}

public class Cryptography : ICryptography
{
    public string HashValue(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
