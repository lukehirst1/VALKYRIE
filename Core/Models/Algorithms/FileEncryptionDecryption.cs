using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using VALKYRIE.Core.Models.Services;

namespace VALKYRIE.Core.Models.Algorithms
{
    public class FileEncryptionDecryption
{
    public ICryptographyService encryptCrypt;

    public string EncryptionSalt { get; set; } // The salt used for encrypting and decrypting the file.
    public string Ciphertext { get; set; } // The cipher needed for the ARGON2 algorithm.
    public string fileVersion { get; set; } // The version of the file being encrypted / decrypted.

    public void EncryptFile()
    {
        // Encrypts the file using the ARGON2 algorithm and saves it to a specified location.
        fileVersion = "1.0";

        File.WriteAllText("../VALKYRIE.Core/Models/AccountClasses/AccountDatabase.json", JsonSerializer.Serialize(this));
    }
}
}
