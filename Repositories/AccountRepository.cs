using Microsoft.EntityFrameworkCore;
using RealEstate.Data;
using RealEstate.Models;
using RealEstate.Repositories.Interfaces;

namespace RealEstate.Repositories
{
    public class AccountRepository : Repository<Account>, IAccountRepository
    {
        public AccountRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Tìm tài khoản theo tên đăng nhập
        public async Task<Account?> GetByUsernameAsync(string username)
        {
            return await _dbSet.Include(a => a.Role).FirstOrDefaultAsync(a => a.Username == username);
        }

        // Tìm tài khoản theo email
        public async Task<Account?> GetByEmailAsync(string email)
        {
            return await _dbSet.Include(a => a.Role).FirstOrDefaultAsync(a => a.Email == email);
        }

        // Lấy tài khoản kèm thông tin quyền
        public async Task<Account?> GetByIdWithRoleAsync(int id)
        {
            return await _dbSet.Include(a => a.Role).FirstOrDefaultAsync(a => a.Id == id);
        }

        // Kiểm tra tên đăng nhập đã tồn tại
        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _dbSet.AnyAsync(a => a.Username == username);
        }

        // Kiểm tra email đã tồn tại
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(a => a.Email == email);
        }

        // Tìm quyền theo tên
        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Set<Role>().AsNoTracking().FirstOrDefaultAsync(r => r.Name == roleName);
        }
    }
}
