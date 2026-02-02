using ApiMongoDBToDo.Entity;
using ApiMongoDBToDo.Entity.Dto.RequestDto;
using ApiMongoDBToDo.Entity.Dto.ResponseDto;

namespace ApiMongoDBToDo.Services.Interface
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(string id);
        Task<User> GetByEmail(string email);
        Task<bool> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(string id, User user);
        Task<bool> DeleteUserAsync(string id);
        Task<LoginResponseDto> LoginAsync(string email, string password);
    }
}
