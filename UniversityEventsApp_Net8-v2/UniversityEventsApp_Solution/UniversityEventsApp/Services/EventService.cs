using UniversityEventsApp.Exceptions;
using UniversityEventsApp.Logging;
using UniversityEventsApp.Models;

namespace UniversityEventsApp.Services;

/// <summary>
/// Universitet tədbirlərinin yaradılması, yoxlanması və axtarışını icra edən servis.
/// </summary>
public sealed class EventService : IEventService
{
    private readonly List<Event> _events = [];
    private readonly IEventLogger _logger;
    private int _nextId = 1;

    public EventService(IEventLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Tədbir məlumatlarının doğruluğunu yoxlayır. Xəta olduqda InvalidEventException atır.
    /// </summary>
    public void ValidateEvent(string name, DateTime eventDate, int maxParticipants)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidEventException("Tədbirin adı boş daxil edilə bilməz.");
        }

        if (maxParticipants <= 0)
        {
            throw new InvalidEventException("Maksimum iştirakçı sayı 0-dan böyük olmalıdır.");
        }

        if (eventDate < DateTime.Now)
        {
            throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
        }
    }

    /// <summary>
    /// Məlumatları yoxlayır, yeni tədbir yaradır və siyahıya əlavə edir.
    /// </summary>
    public Event AddEvent(string name, DateTime eventDate, int maxParticipants)
    {
        ValidateEvent(name, eventDate, maxParticipants);

        var newEvent = new Event
        {
            Id = _nextId++,
            Name = name.Trim(),
            EventDate = eventDate,
            MaxParticipants = maxParticipants
        };

        _events.Add(newEvent);
        _logger.LogSuccess("Add Event");

        return newEvent;
    }

    /// <summary>
    /// Bütün qeydiyyatdan keçmiş tədbirlərin oxunaqlı siyahısını qaytarır.
    /// </summary>
    public IReadOnlyList<Event> GetAllEvents()
    {
        _logger.LogSuccess("List Events");
        return _events.AsReadOnly();
    }

    /// <summary>
    /// Verilmiş ID-yə görə tədbiri tapır. Tapılmadıqda KeyNotFoundException atır.
    /// </summary>
    public Event FindEventById(int id)
    {
        Event? foundEvent = _events.FirstOrDefault(e => e.Id == id);

        if (foundEvent is null)
        {
            throw new KeyNotFoundException("Event not found");
        }

        _logger.LogSuccess("Find Event");
        return foundEvent;
    }
}
