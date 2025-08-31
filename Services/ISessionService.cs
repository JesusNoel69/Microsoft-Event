using EventEase.Models;
using System.Threading.Tasks;

public interface ISessionService
{
    Task SetCurrentUserAsync(UserModel user);
    Task<UserModel?> GetCurrentUserAsync();
    Task ClearAsync();
    bool IsAuthenticated { get; }
}
