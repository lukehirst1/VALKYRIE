using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using VALKYRIE;

namespace Core.View
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    /// 
    public partial class LoginPage : Window
    {
        /// <summary>
        /// Checks that the username and email matches the allowed characters.
        /// </summary>
        private static readonly Regex UsernameRegEx = new Regex(@"^[A-Za-z0-9._-]{3,30}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegEx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PasswordRegEx = new Regex(@"^\S{4,128}$", RegexOptions.Compiled);

        private bool usernameAllowed;
        private bool usernameValid;
        private bool passwordAllowed;
        private bool passwordValid;

        public bool UsernameValidation(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                usernameAllowed = false;
                return false;
            }

            string trimmedVals = username.Trim(); // Trim anything beyond 30 characters.
            usernameAllowed = true;
            return UsernameRegEx.IsMatch(trimmedVals) || EmailRegEx.IsMatch(trimmedVals);
        }

        public bool PasswordValidation(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                passwordAllowed = false;
                return false;
            }
            passwordAllowed = true;
            return PasswordRegEx.IsMatch(password);
        }

        public LoginPage()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs eventArg)
        {
            if(eventArg.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        public void OnUsernameChanged(object sender, TextChangedEventArgs TCEA)
        {
            if (usernameAllowed)
            {
                // Allow the first step of the login process.
                usernameValid = true;
            }
        }

        public void OnPasswordChanged(object sender, TextChangedEventArgs TECA)
        {
            if (passwordAllowed)
            {
                passwordValid = true;
            }
        }

        public void OnForgottenPassword(object sender, RoutedEventArgs REA)
        {

        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }

        public void OnNewAccount(object sender, RoutedEventArgs REA)
        {

        }
        
        /// <summary>
        /// Opens the MainWindow.xaml file of the VALKYRIE application, and closes the LoginPage.xaml file.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMainWindow(Object sender, RoutedEventArgs e)
        {
            if (usernameValid && passwordValid)
            {
                MainWindow mainPage = new MainWindow();
                mainPage.Show();
                Close();
            }
        }
    }
}
