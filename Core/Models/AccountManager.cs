using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using VALKYRIE.Core.Models.AccountClasses;
using VALKYRIE.Core.Models.Services;

namespace VALKYRIE.Core.Models
{
    public class AccountManager
    {

        private readonly ICryptographyService encryptionService;
        private readonly AccountDatabase aDatabase;

        public AccountManager(ICryptographyService encryptionService, AccountDatabase aDatabase)
        {
            this.encryptionService = encryptionService;
            this.aDatabase = aDatabase;
        }
        /// <summary>
        /// Creates a VALKYRIE account.
        /// </summary>
        /// <param name="username">The account username.</param>
        /// <param name="password">The account password.</param>
        /// <param name="usedWindowsHello">Whether Windows Hello was used for authentication.</param>
        /// <param name="newuser">Whether the account is new.</param>
        /// <returns>The newly created account.</returns>
        public Account createAccount(string username, string password, bool usedWindowsHello, bool newuser)
        {
            string hashPassword = encryptionService.HashConstructor(password); // Hash the password before storing it in the new account.

            Account newVALKYRIEAccount = new Account()
            {
                AccountUsername = username,
                AccountPassword = hashPassword,
                UtilisedWindowsHello = usedWindowsHello,
                newUser = newuser
            };

            if (aDatabase.ExistingUser(username))
            {
                newVALKYRIEAccount.newUser = false; // Account already exists.
                throw new InvalidOperationException("Sorry, that username has already been registered. Please provide a new username.");
            }

            aDatabase.SaveAccount(newVALKYRIEAccount); // Save the new account to the account database, which is then encrypted.
            return newVALKYRIEAccount;
        }
    }
}