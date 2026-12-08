using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using VALKYRIE.Core.Models.AccountClasses;

namespace VALKYRIE.Core.Models.Services
{
    public static class VALKYRIEAccountHelper
    {
        private const string ACCOUNT_USERNAME_KEY = "accountInformation.json";
        private static string ACCOUNT_PATH = Path.Combine();
        public static List<Account> AccountList = [];
    }
}
