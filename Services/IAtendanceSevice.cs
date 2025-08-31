using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAttendanceService
{
    Task RegisterAttendanceAsync(int eventId, int userId);
    Task<List<int>> GetAttendeesAsync(int eventId);
    Task<bool> IsRegisteredAsync(int eventId, int userId);
}
