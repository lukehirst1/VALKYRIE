using Konscious.Security.Cryptography;
using System;
using System.Security.Cryptography;
using System.Text;
using VALKYRIE.Core.Models.Services;

namespace VALKYRIE.Core.Models.Algorithms
{
    public class ARGON2Encryption : ICryptographyService
    {
        // Constants in regards to the ARGON2 algorithm.
        private const int SaltSize = 16; // The salt size set to 16 is equivalent to 128 bits.
        private const int HashSize = 32; // The hash size is equivalent to 256 bits.
        private const int ThreadCount = 4; // The amount of Central Processor Unit threads the password hasher will use.
        private const int HashIterationCount = 3; // The number of times the hashing will iterate itself (in this case, 3).
        private const int MemorySize = 64 * 1024; // Memory Size is equal to 64 megabytes, as opposed to one gigabyte.

        /// <summary>
        /// This function hashes passwords using the parameter accepted by the variable acceptedPassword.
        /// </summary>
        /// <param name="acceptedPassword"></param>
        /// <returns></returns>
        public string HashConstructor(string acceptedPassword)
        {
            // First, generate a random salt each time for a password to use.
            byte[] passwordSalt = new byte[SaltSize]; // Make a new byte array passing SaltSize as the accepted parameter.
            RandomNumberGenerator.Fill(passwordSalt); // Tell the random number generator to get the number of bytes as dictated by passwordSalt.

            // Construct a byte array hash using the HashConstructor method, taking acceptedPassword and passwordSalt as accepted parameters.
            byte[] hashPass = HashConstructor(acceptedPassword, passwordSalt);

            byte[] combinedByteVals = new byte[passwordSalt.Length + hashPass.Length]; // Easier to combine variables together as opposed to leaving them separate.
            Array.Copy(passwordSalt, 0, combinedByteVals, 0, SaltSize); // Copies the two byte arrays together
            Array.Copy(hashPass, 0, combinedByteVals, SaltSize, HashSize); // Copies the two hash arrays together

            // Turns the bytes into a readable string
            return Convert.ToBase64String(combinedByteVals);
        }

        // Using the reference from the String version, create a new HashConstructor using byte arrays.
        private byte[] HashConstructor(string acceptedPassword, byte[] passwordSalt)
        {
            // Use the ARGON2 algorithm to get the bytes of the value "acceptedPassword"
            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(acceptedPassword))
            {
                Salt = passwordSalt,
                DegreeOfParallelism = ThreadCount,
                Iterations = HashIterationCount,
                MemorySize = MemorySize
            };

            return argon2.GetBytes(HashSize); // Return ARGON2.GetBytes using HashSize.
        }

        /// <summary>
        /// After turning the bytes into a string, it then turns it into a value that can be read from the computer.
        /// </summary>
        /// <param name="acceptedPassword"></param>
        /// <param name="hashedPassword"></param>
        /// <returns></returns>
        public bool PasswordVerification(string acceptedPassword, string hashedPassword)
        {
            byte[] combinedByteVals = Convert.FromBase64String(hashedPassword); // Get the values from the combinedBytesVals variable.

            if (combinedByteVals.Length == SaltSize + HashSize)
            {
                byte[] extractedSalt = new byte[SaltSize];
                byte[] extractedHash = new byte[HashSize];

                Array.Copy(combinedByteVals, 0, extractedSalt, 0, SaltSize);
                Array.Copy(combinedByteVals, SaltSize, extractedHash, 0, HashSize);

                byte[] newHash = HashConstructor(acceptedPassword, extractedSalt);

                return CryptographicOperations.FixedTimeEquals(extractedHash, newHash);
            }

            return false;
        }
    }
}
