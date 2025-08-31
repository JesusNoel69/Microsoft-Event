using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class AttendanceService : IAttendanceService
{
    private readonly ConcurrentDictionary<int, HashSet<int>> _attendance = new();

    public Task RegisterAttendanceAsync(int eventId, int userId)
    {
        var set = _attendance.GetOrAdd(eventId, _ => new HashSet<int>());
        lock (set)
        {
            set.Add(userId);
        }
        return Task.CompletedTask;
    }

    public Task<List<int>> GetAttendeesAsync(int eventId)
    {
        if (_attendance.TryGetValue(eventId, out var set))
            return Task.FromResult(set.ToList());
        return Task.FromResult(new List<int>());
    }

    public Task<bool> IsRegisteredAsync(int eventId, int userId)
    {
        if (_attendance.TryGetValue(eventId, out var set))
            return Task.FromResult(set.Contains(userId));
        return Task.FromResult(false);
    }
}
