using Mde.Project.Mobile.Core.Interfaces;
using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mde.Project.Mobile.ViewModels
{
    public class ProfilePageViewModel : INotifyPropertyChanged
    {
        private readonly IFirebaseAuthService _authService;
        private readonly IUserProfileService _profileService;
        private readonly IProfileImageService _imageService;
        private readonly ICollectionService _collectionService;
        private readonly IAniListService _aniListService;

        public event PropertyChangedEventHandler PropertyChanged;

        public UserProfile Profile
        {
            get => _profile;
            set { _profile = value; OnPropertyChanged(); }
        }
        private UserProfile _profile = new();

        public ObservableCollection<string> PopularAvatars { get; } = new();
        public ObservableCollection<string> SearchedCharacters { get; } = new();

        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                if (_isEditing != value)
                {
                    _isEditing = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsNotEditing));
                }
            }
        }
        public bool IsNotEditing => !IsEditing;

        private string _characterSearch = "";
        public string CharacterSearch
        {
            get => _characterSearch;
            set { _characterSearch = value; OnPropertyChanged(); }
        }

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasError)); }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

        public ICommand EditCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ClearCollectionCommand { get; }
        public ICommand SelectAvatarCommand { get; }
        public ICommand PickDeviceImageCommand { get; }
        public ICommand ChangePasswordCommand { get; }
        public ICommand DeleteAccountCommand { get; }
        public ICommand SearchCharacterCommand { get; }

        public ProfilePageViewModel(
            IFirebaseAuthService authService,
            IUserProfileService profileService,
            IProfileImageService imageService,
            ICollectionService collectionService,
            IAniListService aniListService)
        {
            _authService = authService;
            _profileService = profileService;
            _imageService = imageService;
            _collectionService = collectionService;
            _aniListService = aniListService;
            EditCommand = new Command(() => { ErrorMessage = ""; IsEditing = true; });
            SaveCommand = new Command(async () => await SaveAsync());
            CancelEditCommand = new Command(async () => await LoadAsync());
            LogoutCommand = new Command(async () => await LogoutAsync());
            ClearCollectionCommand = new Command(async () => await ClearCollectionAsync());
            SelectAvatarCommand = new Command<string>(OnAvatarSelected);
            PickDeviceImageCommand = new Command(async () => await PickDeviceImageAsync());
            DeleteAccountCommand = new Command(async () => await DeleteAccountFlowAsync());
            SearchCharacterCommand = new Command(async () => await SearchCharacterAsync());
        }

        public async Task LoadAsync()
        {
            ErrorMessage = "";
            SearchedCharacters.Clear();
            CharacterSearch = "";
            var uid = await _authService.GetCurrentUserIdAsync();
            Profile = await _profileService.GetProfileAsync(uid) ?? new UserProfile { Id = uid, Username = "Nieuw" };
            PopularAvatars.Clear();
            if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
            {
                try
                {
                    var avatars = await _aniListService.GetPopularCharacterImagesAsync();
                    foreach (var url in avatars.Take(4))
                        PopularAvatars.Add(url);
                }
                catch
                {
                    ErrorMessage = "Avatar opties niet beschikbaar (geen internet).";
                }
            }
            OnPropertyChanged(nameof(PopularAvatars));
            OnPropertyChanged(nameof(Profile));
            IsEditing = false;
        }

        private void OnAvatarSelected(string url)
        {
            Profile.AvatarUrl = url;
            OnPropertyChanged(nameof(Profile));
        }

        private async Task PickDeviceImageAsync()
        {
            var path = await _imageService.PickImageFromDeviceAsync();
            if (!string.IsNullOrEmpty(path))
            {
                Profile.AvatarUrl = path;
                OnPropertyChanged(nameof(Profile));
            }
        }

        private async Task SearchCharacterAsync()
        {
            ErrorMessage = "";
            SearchedCharacters.Clear();
            if (string.IsNullOrWhiteSpace(CharacterSearch))
            {
                ErrorMessage = "Voer een naam in om te zoeken.";
                return;
            }
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                ErrorMessage = "Geen internetverbinding.";
                return;
            }
            try
            {
                var results = await _aniListService.SearchCharactersAsync(CharacterSearch);
                foreach (var url in results.Take(6))
                    SearchedCharacters.Add(url);
                if (SearchedCharacters.Count == 0)
                    ErrorMessage = "Geen afbeeldingen gevonden voor deze character.";
            }
            catch
            {
                ErrorMessage = "Fout bij zoeken. Probeer opnieuw.";
            }
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Profile.Username))
            {
                ErrorMessage = "Gebruikersnaam is verplicht.";
                return;
            }
            await _profileService.SaveProfileAsync(Profile);
            IsEditing = false;
            CharacterSearch = "";
            SearchedCharacters.Clear();
            ErrorMessage = "";
            OnPropertyChanged(nameof(Profile));
        }

        private async Task ClearCollectionAsync()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Let op!", "Weet je zeker dat je je volledige collectie wilt verwijderen?", "Ja", "Annuleren");
            if (confirm)
            {
                await _collectionService.ClearAsync();
                ErrorMessage = "Collectie leeggemaakt.";
            }
        }

        private async Task LogoutAsync()
        {
            await _authService.LogoutAsync();

            if (Application.Current.MainPage is AppShell appShell)
                await appShell.SetMenuAsync();

            await Shell.Current.GoToAsync("///LoginPage", true);
        }

        private async Task DeleteAccountFlowAsync()
        {
            string currentPassword = await PromptPasswordAsync("Voer je wachtwoord opnieuw in om je account te verwijderen:");
            if (string.IsNullOrEmpty(currentPassword)) return;
            var email = await PromptEmailAsync("Voer je e-mailadres in:");
            var loginResult = await _authService.LoginAsync(email, currentPassword);
            if (string.IsNullOrEmpty(loginResult))
            {
                ErrorMessage = "Reauthenticatie mislukt.";
                return;
            }
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Account definitief verwijderen?",
                "Dit kan niet ongedaan worden gemaakt. Weet je het 100% zeker?",
                "Ja", "Annuleren");
            if (!confirm) return;
            var result = await _authService.DeleteAccountAsync();
            if (result)
            {
                await _profileService.DeleteProfileAsync(Profile.Id);

                if (Application.Current.MainPage is AppShell appShell)
                    await appShell.SetMenuAsync();

                await Shell.Current.GoToAsync("///LoginPage", true);
            }
            else
            {
                ErrorMessage = "Account verwijderen mislukt.";
            }
        }

        private async Task<string> PromptPasswordAsync(string message)
        {
            return await Application.Current.MainPage.DisplayPromptAsync(
                "Bevestiging vereist", message, "OK", "Annuleer");
        }

        private async Task<string> PromptEmailAsync(string message)
        {
            return await Application.Current.MainPage.DisplayPromptAsync(
                "Bevestiging vereist", message, "OK", "Annuleer");
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
