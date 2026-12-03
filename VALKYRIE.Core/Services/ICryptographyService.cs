using System;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

public interface ICryptographyService
{
    string HashConstructor(string acceptedPassword);
    bool PasswordVerification(string acceptedPassword, string hashedPassword);
}
