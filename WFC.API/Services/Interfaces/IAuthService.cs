using WFC.API.Models.DTOs;
using WFC.API.Models.Entities;
using WFC.API.Models.Responses;

namespace WFC.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<ApiResponse<AdminLoginResponseDTO>> LoginAsync(AdminLoginDTO loginDto);
        Task<ApiResponse<bool>> ChangePasswordAsync(string adminId, string oldPassword, string newPassword);
        Task<ApiResponse<AdminUser>> GetAdminProfileAsync(string adminId);
    }
}