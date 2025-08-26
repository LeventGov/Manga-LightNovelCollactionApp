using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IFirebaseAuthService
    {
        Task<string?> LoginAsync(string email, string password);
        Task<string?> RegisterAsync(string email, string password);
        Task LogoutAsync();
        Task<string?> GetCurrentUserIdAsync();
        Task<bool> IsUserLoggedInAsync();
        Task<bool> ChangePasswordAsync(string newPassword);
        Task<bool> DeleteAccountAsync();
    }
}
