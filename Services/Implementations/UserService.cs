using AutoMapper;
using GovAuto.DTOs;
using GovAuto.Responses;
using GovAuto.Services.Interfaces;
using GovAuto.UOW;

namespace GovAuto.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<ApiResponse<object>> GetUserAsync(string email)
        {
            var user = await _uow.Users.GetByEmailAsync(email);
            if (user == null)
                return ApiResponse<object>.FailResponse("User not found");

            if (!user.IsProfileComplete)
                return ApiResponse<object>.SuccessResponse(user.Profile, "User profile is incomplete.");

            return ApiResponse<object>.SuccessResponse(user.Profile, "User retrieved successfully");
        }

        public async Task<ApiResponse<object>> CreateOrUpdateUserAsync(string email, UpdateUserRequest request)
        {
            var user = await _uow.Users.GetByEmailAsync(email);
            if (user == null)
                return ApiResponse<object>.FailResponse("User not found");

            string message = user.IsProfileComplete
                ? "User updated successfully"
                : "User created successfully";

            // ✅ استخدم AutoMapper بدل التعيين اليدوي
            _mapper.Map(request, user.Profile);

            user.IsProfileComplete = true;

            await _uow.Users.UpdateAsync(user);
            await _uow.CommitAsync();

            return ApiResponse<object>.SuccessResponse(user.Profile, message);
        }
    }
}
