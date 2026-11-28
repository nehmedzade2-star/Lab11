using UniversityEventsApp.Models;

namespace UniversityEventsApp.Services;

/// <summary>
/// Tədbirlərin idarə edilməsi üçün biznes məntiqi interfeysi.
/// </summary>
public interface IEventService
{
    void ValidateEvent(string name, DateTime eventDate, int maxParticipants);
    Event AddEvent(string name, DateTime eventDate, int maxParticipants);
    IReadOnlyList<Event> GetAllEvents();
    Event FindEventById(int id);
}
