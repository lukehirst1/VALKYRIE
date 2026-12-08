using System.Configuration;
using System.Data;
using System.Windows;
using VALKYRIE.Tests;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
/// 
namespace VALKYRIE
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var cryptographyTest = new ICryptographyServiceTest();
            cryptographyTest.TestConsole();
        }
    }
}
