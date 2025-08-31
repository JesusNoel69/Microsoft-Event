using EventEase.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class UserService : IUserService
{
    private readonly List<UserModel> _users = new();

    public Task<UserModel> CreateAsync(UserModel user)
    {
        user.Id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
        _users.Add(new UserModel
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        });
        return Task.FromResult(user);
    }

    public Task<UserModel?> GetByIdAsync(int id)
        => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<UserModel?> GetByEmailAsync(string email)
        => Task.FromResult(_users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower()));

    public Task<List<UserModel>> GetAllAsync()
        => Task.FromResult(_users.Select(u => new UserModel { Id = u.Id, Name = u.Name, Email = u.Email }).ToList());
}
