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
        /// 
        private const int MaximumAllowedUsernameEmailChars = 30;
        private static readonly Regex UsernameRegEx = new Regex(@"^[A-Za-z0-9._-]{3,30}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegEx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PasswordRegEx = new Regex(@"^[A-Za-z0-9!${}#,@\/():;.|`=+*?&~%-]{4,128}$", RegexOptions.Compiled); // Only these characters are allowed, no others.

        private static readonly Regex AllowChars = new Regex(@"^[A-Za-z0-9._@-]+$", RegexOptions.Compiled);
        private bool usernameValid;
        private bool passwordValid;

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

        public bool UsernameValidation(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            string trimmedUsername = username.Trim(); // Trim anything beyond 30 characters.

            if (trimmedUsername.Length > 30)
            {
                return false;
            }
            return UsernameRegEx.IsMatch(trimmedUsername) || EmailRegEx.IsMatch(trimmedUsername);
        }

        public bool PasswordValidation(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            string trimmedVal = password.Trim();
            return PasswordRegEx.IsMatch(password);
        }

        public void OnUsernameChanged(object sender, TextChangedEventArgs TCEA)
        {
            if (sender is not TextBox usernameBox)
            {
                return;
            }

            string usernameInput = usernameBox.Text; // Get the text from the text box

            if (string.IsNullOrWhiteSpace(usernameInput))
            {
                // Cannot be empty or white space.
                usernameValid = false;
                invalidUsername.Text = "Sorry, usernames cannot be empty or contain whitespace.";
                invalidUsername.Visibility = Visibility.Visible;
                return;
            }

            if (!AllowChars.IsMatch(usernameInput))
            {
                // Invalid use of characters - illegal characters.
                usernameValid = false;
                invalidUsername.Text = "Sorry, it appears this username contains illegal characters.";
                invalidUsername.Visibility = Visibility.Visible;
                return;
            }

            if (usernameInput.Trim().Length > MaximumAllowedUsernameEmailChars)
            {
                usernameValid = false;
                invalidUsername.Text = "This username is too long. Please double check the username.";
                invalidUsername.Visibility = Visibility.Visible;
                return;
            }

            invalidUsername.Visibility = Visibility.Collapsed;
            usernameValid = UsernameValidation(usernameInput);
        }

        public void OnPasswordChanged(object sender, RoutedEventArgs REA)
        {
            if (sender is not PasswordBox passwordBox)
            {
                return;
            }

            string passwordInput = passwordBox.Password;

            if (string.IsNullOrWhiteSpace(passwordInput))
            {
                passwordValid = false;
                invalidPassword.Text = "Sorry, passwords cannot be empty or contain whitespace";
                invalidPassword.Visibility = Visibility.Visible;
                return;
            }

            if (!PasswordRegEx.IsMatch(passwordInput))
            {
                passwordValid = false;
                invalidPassword.Text = "Sorry, this password contains illegal characters";
                invalidPassword.Visibility = Visibility.Visible;
                return;
            }

            invalidPassword.Visibility = Visibility.Collapsed;
            passwordValid = PasswordValidation(passwordBox.Password);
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
            if (!usernameValid)
            {
                invalidUsername.Text = "Sorry, that is an invalid username. Please try again";
                invalidUsername.Visibility = Visibility.Visible;
                return;
            }

            if (!passwordValid)
            {
                invalidPassword.Text = "Sorry, that is an invalid password. Please try again";
                invalidPassword.Visibility = Visibility.Visible;
                return;
            }

            invalidUsername.Visibility = Visibility.Collapsed;
            invalidPassword.Visibility = Visibility.Collapsed;
            MainWindow mainPage = new MainWindow();
            mainPage.Show();
            Close();
        }
    }
}
