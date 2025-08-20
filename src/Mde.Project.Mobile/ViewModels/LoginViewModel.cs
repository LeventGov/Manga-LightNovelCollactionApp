using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mde.Project.Mobile.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IFirebaseAuthService _authService;
        private readonly AppShell _shell;

        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;

        public event PropertyChangedEventHandler PropertyChanged;

        public string Email
        {
            get => _email;
            set { if (_email != value) { _email = value; OnPropertyChanged(); } }
        }

        public string Password
        {
            get => _password;
            set { if (_password != value) { _password = value; OnPropertyChanged(); } }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { if (_errorMessage != value) { _errorMessage = value; OnPropertyChanged(); } }
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel(IFirebaseAuthService authService, AppShell shell)
        {
            _authService = authService;
            _shell = shell;
            LoginCommand = new Command(async () => await LoginAsync());
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
        }

        private async System.Threading.Tasks.Task LoginAsync()
        {
            ErrorMessage = string.Empty;

            try
            {
                var userId = await _authService.LoginAsync(Email, Password);
                if (string.IsNullOrEmpty(userId))
                    ErrorMessage = "Login mislukt. Controleer je gegevens.";
                else
                    await _shell.SetMenuAsync();
            }
            catch
            {
                ErrorMessage = "Login mislukt. Probeer opnieuw.";
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
