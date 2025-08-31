using EventEase.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserService
{
    Task<UserModel> CreateAsync(UserModel user);
    Task<UserModel?> GetByIdAsync(int id);
    Task<UserModel?> GetByEmailAsync(string email);
    Task<List<UserModel>> GetAllAsync();
}
