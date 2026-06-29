using PrintServiceApi.Models;
using PrintServiceApi.DTOs;

namespace PrintServiceApi.Services
{
    public interface IUserService
    {
        public Task<List<User>> GetAll();
        public Task<User?> GetById(int id);
        public Task Register(RegisterUserDto registerUserDto);
        public Task<string?> Login(string username, string password);
        public Task<bool> Delete(int id);
    }
}