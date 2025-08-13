using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mde.Project.Mobile.Core.Interfaces;
using Firebase.Auth;
using Firebase.Auth.Providers;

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
            return user?.User?.Uid;
        }

        public async Task<string?> RegisterAsync(string email, string password)
        {
            var user = await _client.CreateUserWithEmailAndPasswordAsync(email, password);
            return user?.User?.Uid;
        }

        public async Task LogoutAsync()
        {
            _client.SignOut();
            await Task.CompletedTask;
        }

        public async Task<string?> GetCurrentUserIdAsync()
        {
            var user = _client.User;
            return user?.Uid;
        }
    }
}
