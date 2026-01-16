using Daily_Expenses.DTOs.User;
using Daily_Expenses.Models;

namespace Daily_Expenses.Interfaces
{
    public interface IUsersRepositories
    {
        Task<IEnumerable<Users>> GetAllAsync();

        Task<List<UserResponseDTO>> GetUsersForDropdown();
        Task AddAsync(Users user);
        Task SaveAsync();
    }
}
