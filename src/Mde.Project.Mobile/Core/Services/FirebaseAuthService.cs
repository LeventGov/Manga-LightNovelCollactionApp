using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Interfaces;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Microsoft.Maui.Storage;

namespace Mde.Project.Mobile.Core.Services
{
    internal class FirebaseAuthService : IFirebaseAuthService
    {
        private readonly FirebaseAuthClient _client;

        public FirebaseAuthService()
        {
            _client = new FirebaseAuthClient(new FirebaseAuthConfig
            {
                ApiKey = "AIzaSyDCzc_jeVWOq1OEgTJ3y5KFtAyvZa1cY9k",
                AuthDomain = "mde-ek2.firebaseapp.com",
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            });
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            var user = await _client.SignInWithEmailAndPasswordAsync(email, password);
            if (user?.User?.Uid != null)
                await SecureStorage.SetAsync("UserUid", user.User.Uid);
            return user?.User?.Uid;
        }

        public async Task<string?> RegisterAsync(string email, string password)
        {
            var user = await _client.CreateUserWithEmailAndPasswordAsync(email, password);
            if (user?.User?.Uid != null)
                await SecureStorage.SetAsync("UserUid", user.User.Uid);
            return user?.User?.Uid;
        }

        public async Task LogoutAsync()
        {
            try
            {
                if (_client.User != null)
                {
                    try
                    {
                        _client.SignOut();
                    }
                    catch (Exception exInner)
                    {
                        System.Diagnostics.Debug.WriteLine($"Inner SignOut error: {exInner.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }
            SecureStorage.Remove("UserUid");
            await Task.CompletedTask;
        }

        public async Task<string?> GetCurrentUserIdAsync()
        {
            var storedUid = await SecureStorage.GetAsync("UserUid");
            if (!string.IsNullOrEmpty(storedUid))
                return storedUid;

            var user = _client.User;
            return user?.Uid;
        }

        public async Task<bool> IsUserLoggedInAsync() =>
            !string.IsNullOrEmpty(await GetCurrentUserIdAsync());

        public async Task<bool> ChangePasswordAsync(string newPassword)
        {
            try
            {
                if (_client.User == null)
                    return false;
                await _client.User.ChangePasswordAsync(newPassword);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAccountAsync()
        {
            try
            {
                if (_client.User == null)
                    return false;
                await _client.User.DeleteAsync();
                SecureStorage.Remove("UserUid");
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
