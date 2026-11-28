// Services/Implementations/AuthService.cs
using System.IdentityModel.Tokens.Jwt;
using WFC.API.Models.DTOs;
using WFC.API.Models.Entities;
using WFC.API.Models.Responses;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly JwtHelper _jwtHelper;
        private readonly PasswordHelper _passwordHelper;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAdminRepository adminRepository,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _adminRepository = adminRepository;
            _jwtHelper = new JwtHelper(configuration);
            _passwordHelper = new PasswordHelper();
            _logger = logger;
        }

        public async Task<ApiResponse<AdminLoginResponseDTO>> LoginAsync(AdminLoginDTO loginDto)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
                {
                    return ApiResponse<AdminLoginResponseDTO>.ErrorResponse("Username and password are required");
                }

                // Get admin by username
                var admin = await _adminRepository.GetByUsernameAsync(loginDto.Username);
                if (admin == null)
                {
                    return ApiResponse<AdminLoginResponseDTO>.ErrorResponse("Invalid username or password");
                }

                // Verify password
                if (!_passwordHelper.VerifyPassword(loginDto.Password, admin.PasswordHash))
                {
                    return ApiResponse<AdminLoginResponseDTO>.ErrorResponse("Invalid username or password");
                }

                // Transparent upgrade: if this account still has an old SHA-256 hash,
                // re-hash the (now verified) password with BCrypt so it's upgraded silently.
                if (_passwordHelper.NeedsRehash(admin.PasswordHash))
                {
                    admin.PasswordHash = _passwordHelper.HashPassword(loginDto.Password);
                    await _adminRepository.UpdateAsync(admin);
                }

                // Check if admin is active
                if (!admin.IsActive)
                {
                    return ApiResponse<AdminLoginResponseDTO>.ErrorResponse("Account is inactive. Please contact support.");
                }

                // Update last login
                await _adminRepository.UpdateLastLoginAsync(admin.AdminId);

                // Generate JWT token
                var token = _jwtHelper.GenerateToken(admin.Username, admin.AdminId);

                var response = new AdminLoginResponseDTO
                {
                    Token = token,
                    Username = admin.Username,
                    Email = admin.Email
                };

                return ApiResponse<AdminLoginResponseDTO>.SuccessResponse(response, "Login successful");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during admin login for username: {Username}", loginDto.Username);
                return ApiResponse<AdminLoginResponseDTO>.ErrorResponse(
                    "An error occurred during login",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(string adminId, string oldPassword, string newPassword)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
                {
                    return ApiResponse<bool>.ErrorResponse("Old password and new password are required");
                }

                if (newPassword.Length < 8)
                {
                    return ApiResponse<bool>.ErrorResponse("New password must be at least 8 characters long");
                }

                // Get admin
                var admin = await _adminRepository.GetByIdAsync(adminId);
                if (admin == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Admin not found");
                }

                // Verify old password
                if (!_passwordHelper.VerifyPassword(oldPassword, admin.PasswordHash))
                {
                    return ApiResponse<bool>.ErrorResponse("Current password is incorrect");
                }

                // Update password
                admin.PasswordHash = _passwordHelper.HashPassword(newPassword);
                await _adminRepository.UpdateAsync(admin);

                return ApiResponse<bool>.SuccessResponse(true, "Password changed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for admin: {AdminId}", adminId);
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while changing password",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<AdminUser>> GetAdminProfileAsync(string adminId)
        {
            try
            {
                var admin = await _adminRepository.GetByIdAsync(adminId);
                if (admin == null)
                {
                    return ApiResponse<AdminUser>.ErrorResponse("Admin not found");
                }

                // Don't return password hash
                admin.PasswordHash = null;

                return ApiResponse<AdminUser>.SuccessResponse(admin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin profile: {AdminId}", adminId);
                return ApiResponse<AdminUser>.ErrorResponse(
                    "An error occurred while retrieving profile",
                    new List<string> { ex.Message });
            }
        }
    }
}