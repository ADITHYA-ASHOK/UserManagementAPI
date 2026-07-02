using UserManagementAPI.Models.Entities;

namespace UserManagementAPI.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task<User> CreateUser(User user);
    }
}