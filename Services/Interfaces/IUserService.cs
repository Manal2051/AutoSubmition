using GovAuto.DTOs;
using GovAuto.Responses;

namespace GovAuto.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<object>> GetUserAsync(string email);
        Task<ApiResponse<object>> CreateOrUpdateUserAsync(string email, UpdateUserRequest request);
    }
}
