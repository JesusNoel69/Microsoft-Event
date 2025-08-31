using EventEase.Models;
using System.Threading.Tasks;

public class SessionService : ISessionService
{
    private UserModel? _current;

    public bool IsAuthenticated => _current != null;

    public Task SetCurrentUserAsync(UserModel user)
    {
        _current = user;
        return Task.CompletedTask;
    }

    public Task<UserModel?> GetCurrentUserAsync() => Task.FromResult(_current);

    public Task ClearAsync()
    {
        _current = null;
        return Task.CompletedTask;
    }
}
