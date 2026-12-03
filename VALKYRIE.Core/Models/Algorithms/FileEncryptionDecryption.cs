using System;
using System.Collections.Generic;
using System.Text;

public class FileEncryptionDecryption
{
    public string EncryptionSalt { get; set; } // The salt used for encrypting and decrypting the file.
    public string Ciphertext { get; set; } // The cipher needed for the ARGON2 algorithm.
    public string fileVersion { get; set; } // The version of the file being encrypted / decrypted.
}
