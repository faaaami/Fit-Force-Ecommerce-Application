using SupplementStore.Application.DTOs.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IProfileService
    {
        Task<ProfileResponse> GetProfileAsync(Guid userId);

        Task UpdateProfileAsync(
            Guid userId,
            UpdateProfileRequest request);

        Task ChangePasswordAsync(
            Guid userId,
            ChangePasswordRequest request);
    }
}
