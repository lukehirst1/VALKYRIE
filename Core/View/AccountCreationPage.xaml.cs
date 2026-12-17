using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VALKYRIE;

namespace Core.View
{
    /// <summary>
    /// Interaction logic for AccountCreationPage.xaml
    /// </summary>
    public partial class AccountCreationPage : Window
    {
        private const int MaximumAllowedUsernameEmailChars = 30;
        private static readonly Regex UsernameRegEx = new Regex(@"^[A-Za-z0-9._-]{3,30}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegEx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PasswordRegEx = new Regex(@"^[A-Za-z0-9!${}#,@\/():;.|`=+*?&~%-]{4,128}$", RegexOptions.Compiled); // Only these characters are allowed, no others.

        private static readonly Regex AllowChars = new Regex(@"^[A-Za-z0-9._@-]+$", RegexOptions.Compiled);
        private bool usernameValid;
        private bool passwordValid, passwordsMatch;
        private bool agreedTerms = false;

        public AccountCreationPage()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs MBEA)
        {
            if (MBEA.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        /// <summary>
        /// Checks for validing usernames, and ensuring that they are correct and match against the RegEx.
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool usernameValidation(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            string trimmedUsername = username.Trim(); // Trims anything beyond 30 characters.

            if (trimmedUsername.Length > 30)
                return false;

            return UsernameRegEx.IsMatch(trimmedUsername) || EmailRegEx.IsMatch(trimmedUsername);
        }

        public bool passwordValidation(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            string trimmedPassword = password.Trim(); // Trims anything beyond 124 characters.
            return PasswordRegEx.IsMatch(trimmedPassword);
        }

        public void OnUsernameChanged(object sender, TextChangedEventArgs TCEA)
        {
            if (sender is not TextBox usernameBox)
            {
                return; // Clearly not the right box used.
            }

            string usernameInput = usernameBox.Text; // Retrieve the values of the usernameBox.

            if (string.IsNullOrWhiteSpace(usernameInput))
            {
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
            usernameValid = usernameValidation(usernameInput);
        }

        public void OnAgreement(object sender, RoutedEventArgs REA)
        {
            if (sender is not CheckBox checkBox)
            {
                return; // Not the right box.
            }

            if (agreedCheck.IsChecked != true)
            {
                agreedTerms = false;
                agreeTerms.Text = "To create an account with VALKYRIE, you must agree to the terms of the application.";
                agreeTerms.Visibility = Visibility.Visible;
                return;
            }

            agreedTerms = true;
            agreeTerms.Visibility = Visibility.Collapsed;
        }

        public void OnPasswordEntered(object sender, RoutedEventArgs REA)
        {
            if (sender is not PasswordBox passwordBox)
            {
                return; // Not the right box.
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
            passwordValid = passwordValidation(passwordBox.Password);
            VerifiedPasswords();
        }

        public void OnConfirmPassword(object sender, RoutedEventArgs REA)
        {
            if (sender is not PasswordBox)
            {
                return;
            }

            VerifiedPasswords();
        }

        private void VerifiedPasswords()
        {
            string initialPassword = passwordBox.Password;
            string verifiedPassword = passwordConfirmation.Password;

            if (string.IsNullOrWhiteSpace(verifiedPassword))
            {
                passwordsMatch = false;
                return;
            }

            if (!string.Equals(initialPassword, verifiedPassword, StringComparison.Ordinal))
            {
                passwordsMatch = false;
                passwordMismatch.Text = "These passwords do not match. Please try again.";
                passwordMismatch.Visibility = Visibility.Visible;
                return;
            }
            passwordsMatch = true;
            passwordMismatch.Visibility = Visibility.Collapsed;
        }

        private void OnExistingAccount(object sender, RoutedEventArgs REA)
        {
            if (sender is not Button accountVerified)
            {
                return;
            }

            invalidUsername.Visibility = Visibility.Collapsed;
            invalidPassword.Visibility = Visibility.Collapsed;
            passwordMismatch.Visibility = Visibility.Collapsed;
            LoginPage login = new LoginPage();
            login.Show();
            Close();
        }

        private void passwordConfirmation_PasswordChanged(object sender, RoutedEventArgs e)
        {

        }

        private void OnLoginWindow(object sender, RoutedEventArgs e)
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

            if (!passwordsMatch)
            {
                passwordMismatch.Text = "Sorry, these passwords do not match. Please ensure you have written both correctly.";
                passwordMismatch.Visibility = Visibility.Visible;
                return;
            }

            if (!agreedTerms)
            {
                agreeTerms.Text = "You may only create an account if you agree to the terms and conditions of VALKYRIE.";
                agreeTerms.Visibility = Visibility.Visible;
                return;
            }

            invalidUsername.Visibility = Visibility.Collapsed;
            invalidPassword.Visibility = Visibility.Collapsed;
            passwordMismatch.Visibility = Visibility.Collapsed;
            agreeTerms.Visibility = Visibility.Collapsed;
            LoginPage login = new LoginPage();
            login.Show();
            Close();
        }
    }
}
