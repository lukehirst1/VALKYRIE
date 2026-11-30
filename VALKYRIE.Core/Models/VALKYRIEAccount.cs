using System;
using System.Collections.Generic;
using System.Text;

namespace VALKYRIE.Desktop.VALKYRIE.Core.Models
{
    public class Account
    {
        public string AccountUsername { get; set; }
        public string AccountPassword { get; set; }
        public bool RememberMe { get; set; }
        public bool UtilisedWindowsHello { get; set; }
    }
}
