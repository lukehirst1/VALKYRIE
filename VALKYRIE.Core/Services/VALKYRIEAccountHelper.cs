using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using VALKYRIE.Desktop.VALKYRIE.Core.Models;
using Windows.Storage;

namespace VALKYRIE.Desktop.VALKYRIE.Core.Services
{
    public static class VALKYRIEAccountHelper
    {
        private const string ACCOUNT_USERNAME_KEY = "accountInformation.json";
        private static string ACCOUNT_PATH = Path.Combine(ApplicationData.Current.LocalFolder.Path, ACCOUNT_USERNAME_KEY);
        public static List<Account> AccountList = [];


        private static async void SaveAccountListAsync()
        {
            string accountXML = 
        }
    }
}
