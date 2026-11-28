using WFC.API.Models.Entities;

namespace WFC.API.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminUser> GetByIdAsync(string adminId);
        Task<AdminUser> GetByUsernameAsync(string username);
        Task<AdminUser> GetByEmailAsync(string email);
        Task<IEnumerable<AdminUser>> GetAllAsync();
        Task<AdminUser> CreateAsync(AdminUser admin);
        Task<AdminUser> UpdateAsync(AdminUser admin);
        Task<bool> DeleteAsync(string adminId);
        Task<bool> UpdateLastLoginAsync(string adminId);
        Task<bool> UsernameExistsAsync(string username);
    }
}