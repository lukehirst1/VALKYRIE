using System;
using System.Collections.Generic;
using System.Text;
using VALKYRIE.Core.Models.Services;
using VALKYRIE.Core.Models.Algorithms;
using System.Diagnostics;

namespace VALKYRIE.Tests
{
    public class ICryptographyServiceTest
    {
        /// <summary>
        /// To test whether the script works or not.
        /// </summary>
        /// 
        public ICryptographyService cryptography = new ARGON2Encryption();

        public void TestConsole()
        {
            // Hash a test password.
            string testPassword = "Pa$$w0rdT3st"; // Dummy password for testing.
            string hashedPassword = cryptography.HashConstructor(testPassword);
            Console.WriteLine($"Hashed password is: {hashedPassword}"); // Output the result to the console.

            // Verify the password.
            bool isPasswordValid = cryptography.PasswordVerification(testPassword, hashedPassword); // Verify the test password against the hashed password.
            Debug.Assert(isPasswordValid); // Output the result to the console.
        }
    }
}
