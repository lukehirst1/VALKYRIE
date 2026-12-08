using System;
using System.Collections.Generic;
using System.Text;

namespace VALKYRIE.Core.Models.AccountClasses
{
    public class Account
    {
        public required string AccountUsername { get; set; }
        public required string AccountPassword { get; set; }
        public bool RememberMe { get; set; }
        public bool UtilisedWindowsHello { get; set; }
        public bool newUser { get; set; }
    }
}
