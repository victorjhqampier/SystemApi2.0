using System.Security.Cryptography;
using System.Text;

namespace Application.Helpers;

public static class CommonHelper
{
    public static string CrearPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, 12);
    }

    public static bool VerificarPassword(string InPassword, string HashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(InPassword, HashedPassword);
    }

    public static string SignString(string message, string secretKey)
    {        
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var messageBytes = Encoding.UTF8.GetBytes(message);

        using (var hmacsha256 = new HMACSHA256(keyBytes))
        {
            var hashBytes = hmacsha256.ComputeHash(messageBytes);
            return Convert.ToBase64String(hashBytes);  // También puedes usar BitConverter.ToString(hashBytes) para hex
        }
    }
}
