using Mde.Project.Mobile.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mde.Project.Mobile.Core.Interfaces
{
    public interface IUserProfileService
    {
        Task<UserProfile?> GetProfileAsync(string uid);
        Task SaveProfileAsync(UserProfile profile);
        Task DeleteProfileAsync(string uid);
    }
}
