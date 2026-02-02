using ApiMongoDBToDo.Entity;
using ApiMongoDBToDo.Entity.Dto.ResponseDto;
using ApiMongoDBToDo.Repositories.Interface;
using ApiMongoDBToDo.Services.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ApiMongoDBToDo.Services.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDto> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            // SECURITY WARNING: Storing and comparing passwords in plain text is highly insecure.
            // Consider implementing password hashing using a library like BCrypt.Net.
            if (user == null || user.Password != password)
            {
                return null; // Return null if user not found or password doesn't match
            }

            // --- JWT Generation ---
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(2), // Token expiration
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            
            var response = new LoginResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                Email = user.Email
            };

            return response;
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Password))
            {
                throw new ArgumentException("Email and password cannot be empty.");
            }
            return await _userRepository.CreateUserAsync(user);
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            var existingUser = await GetUserByIdAsync(id);
            if (existingUser == null)
            {
                return false;
            }
            return await _userRepository.DeleteUserAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUserAsync();
        }

        public async Task<User> GetUserByIdAsync(string id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }

        public async Task<bool> UpdateUserAsync(string id, User user)
        {
            var existingUser = await GetUserByIdAsync(id);
            if (existingUser == null)
            {
                return false;
            }
            user.Id = id;
            return await _userRepository.UpdateUserAsync(id, user);
        }

        public async Task<User> GetByEmail(string email)
        {
            return await _userRepository.GetByEmailAsync(email);

        }
    }
}
