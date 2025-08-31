using EventEase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EventService : IEventService
{
  private readonly List<EventModel> _store = new List<EventModel>();

  public EventService()
  {
    _store.AddRange(new[]
    {
      new EventModel { Id = 1, Name = "Annual Summit", Date = DateTime.Today.AddDays(10), Location = "Hotel Riviera" },
      new EventModel { Id = 2, Name = "Product Launch", Date = DateTime.Today.AddDays(20), Location = "Expo Center" },
      new EventModel { Id = 3, Name = "Networking Night", Date = DateTime.Today.AddDays(5), Location = "Downtown Hub" }
    });
  }

  public Task<List<EventModel>> GetAllAsync()
  {
    return Task.FromResult(_store.Select(e => new EventModel {
      Id = e.Id, Name = e.Name, Date = e.Date, Location = e.Location
    }).ToList());
  }

  public Task<EventModel?> GetByIdAsync(int id)
  {
    var found = _store.FirstOrDefault(e => e.Id == id);
    return Task.FromResult(found is null ? null : new EventModel {
      Id = found.Id, Name = found.Name, Date = found.Date, Location = found.Location
    });
  }

  public Task SaveAsync(EventModel ev)
  {
    var idx = _store.FindIndex(x => x.Id == ev.Id);
    if (idx >= 0) _store[idx] = ev;
    else
    {
      ev.Id = (_store.Any() ? _store.Max(x => x.Id) : 0) + 1;
      _store.Add(ev);
    }
    return Task.CompletedTask;
  }
}
