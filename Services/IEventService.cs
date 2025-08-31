using EventEase.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEventService
{
  Task<List<EventModel>> GetAllAsync();
  Task<EventModel?> GetByIdAsync(int id);
  Task SaveAsync(EventModel ev);
}
