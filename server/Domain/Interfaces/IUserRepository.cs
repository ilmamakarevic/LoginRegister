using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository
    {
        //CRUD
        Task<User?> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task DeleteAsync (int id);
        Task UpdateAsync (User user);

        //specificne metode za login/register
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> UsernameExistsAsync(string username);

    }
}