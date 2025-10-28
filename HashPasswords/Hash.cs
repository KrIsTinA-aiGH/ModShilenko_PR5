using System;
using System.Security.Cryptography;
using System.Text;

namespace HashPasswords
{
    public static class HashPassword
    {
        public static string HashPasswordMethod(string password)
        {
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }
    }
}
