using Daily_Expenses.Data;
using Daily_Expenses.DTOs.User;
using Daily_Expenses.Interfaces;
using Daily_Expenses.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Daily_Expenses.Repositories
{
    public class UsersRepository(AppDbContext _context) : IUsersRepositories
    {
        public async Task AddAsync(Users user)
        {
            await _context.users.AddAsync(user);
        }

        public Task<UserResponseDTO> AddUser(UserCreateDto user)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Users>> GetAllAsync()
        {
            return await _context.users.ToListAsync();
        }

        public Task<List<UserResponseDTO>> GetUsersForDropdown()
        {
            return _context.users.
                AsNoTracking()
                .Select(x => new UserResponseDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                })
                .ToListAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
