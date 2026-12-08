using System;
using System.Collections.Generic;
using System.Text;
using VALKYRIE.Core.Models.Algorithms;

namespace VALKYRIE.Core.Models.AccountClasses
{
    public class AccountDatabase
    {
        private readonly FileEncryptionDecryption fileEncrypt = new FileEncryptionDecryption();
        private Dictionary<string, Account> currentAccounts = new Dictionary<string, Account>(); // Current list of accounts stored in database.


        public void SaveAccount(Account newAccount)
        {
            // if the account username is the same as the one being checked, return true (therefore block the registration). Otherwise, return false (allowing the account to exist.
            if (currentAccounts.ContainsKey(newAccount.AccountUsername))
            {
                throw new InvalidOperationException("Sorry, that username has already been registered. Please provide a new username.");
            }
            currentAccounts.Add(newAccount.AccountUsername, newAccount); // Add the account to the database.

            fileEncrypt.EncryptFile(); // Encrypt the file before saving it to the database.
        }

        public bool ExistingUser(string username)
        {
            return currentAccounts.ContainsKey(username); // Check if the account username already exists in the database before proceeding.
        }

        public void LoadAccounts(Dictionary<string, Account> accounts)
        {
            // Before loading the dictionary, request the saved file from SaveAccount(). If no file exists, request a new one.
        }
    }
}
