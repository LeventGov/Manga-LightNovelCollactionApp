using Mde.Project.Mobile.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mde.Project.Mobile.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private readonly IFirebaseAuthService _authService;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private readonly AppShell _appShell;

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

        public ICommand RegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public RegisterViewModel(IFirebaseAuthService authService, AppShell appShell)
        {
            _authService = authService;
            _appShell = appShell;
            RegisterCommand = new Command(async () => await RegisterAsync());
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        }

        private async System.Threading.Tasks.Task RegisterAsync()
        {
            ErrorMessage = string.Empty;

            try
            {
                var userId = await _authService.RegisterAsync(Email, Password);
                if (string.IsNullOrEmpty(userId))
                    ErrorMessage = "Registratie mislukt. Probeer een ander e-mail adres!";
                else
                    await _appShell.SetMenuAsync();
                    await Shell.Current.GoToAsync("//LoginPage");
            }
            catch
            {
                ErrorMessage = "Registratie mislukt. Probeer opnieuw.";
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
