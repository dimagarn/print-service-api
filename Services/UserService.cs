using Microsoft.EntityFrameworkCore;
using PrintServiceApi.Models;
using PrintServiceApi.DTOs;

namespace PrintServiceApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        public UserService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<User>> GetAll()
        {
            var usersList = await _dbContext.Users
            .OrderBy(p => p.Id)
            .ToListAsync();
            return usersList;
        }
        public async Task<User?> GetById(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            return user;
        }
        public async Task Register(RegisterUserDto registerUserDto)
        {
            var user = new User
            {
                Username = registerUserDto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(registerUserDto.Password),
                Name = registerUserDto.Name,
                Surname = registerUserDto.Surname,
                Email = registerUserDto.Email,
                Address = registerUserDto.Address,
                PhoneNumber = registerUserDto.PhoneNumber
            };
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<string?> Login(LoginUserDto loginUserDto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == loginUserDto.Username);
            if (user is null) return null;
            bool success = BCrypt.Net.BCrypt.Verify(loginUserDto.Password, user.Password);
            if (!success)
            {
                return null;
            }
            else
            {
                return null; //TODO: Добавить JWT
            }
        }
        public async Task<bool> Delete(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user is null)
            {
                System.Console.WriteLine("Ошибка");
                return false;
            }
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
