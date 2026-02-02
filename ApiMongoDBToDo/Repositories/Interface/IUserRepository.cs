using ApiMongoDBToDo.Entity;

namespace ApiMongoDBToDo.Repositories.Interface
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUserAsync();
        Task<User> GetUserByIdAsync(string id);
        Task<User> GetByEmail(string email);
        Task<bool> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(string id, User user);
        Task<bool> DeleteUserAsync(string id);
        Task<User> GetByEmailAsync(string email);
    }
}
