using Microsoft.EntityFrameworkCore;
using WFC.API.Data;
using WFC.API.Models.Entities;
using WFC.API.Repositories.Interfaces;

namespace WFC.API.Repositories.Implementations
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminUser> GetByIdAsync(string adminId)
        {
            return await _context.AdminUsers.FindAsync(adminId);
        }

        public async Task<AdminUser> GetByUsernameAsync(string username)
        {
            return await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Username == username && a.IsActive);
        }

        public async Task<AdminUser> GetByEmailAsync(string email)
        {
            return await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == email && a.IsActive);
        }

        public async Task<IEnumerable<AdminUser>> GetAllAsync()
        {
            return await _context.AdminUsers
                .Where(a => a.IsActive)
                .ToListAsync();
        }

        public async Task<AdminUser> CreateAsync(AdminUser admin)
        {
            admin.CreatedAt = DateTime.Now;
            admin.IsActive = true;

            _context.AdminUsers.Add(admin);
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task<AdminUser> UpdateAsync(AdminUser admin)
        {
            _context.AdminUsers.Update(admin);
            await _context.SaveChangesAsync();
            return admin;
        }

        public async Task<bool> DeleteAsync(string adminId)
        {
            var admin = await _context.AdminUsers.FindAsync(adminId);
            if (admin == null) return false;

            // Soft delete
            admin.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateLastLoginAsync(string adminId)
        {
            var admin = await _context.AdminUsers.FindAsync(adminId);
            if (admin == null) return false;

            admin.LastLoginAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _context.AdminUsers
                .AnyAsync(a => a.Username == username);
        }
    }
}