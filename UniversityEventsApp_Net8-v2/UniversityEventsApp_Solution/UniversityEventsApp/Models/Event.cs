namespace UniversityEventsApp.Models;

/// <summary>
/// Universitet tədbirini təmsil edən əsas domen modeli.
/// </summary>
public sealed class Event
{
    /// <summary>
    /// Tədbirin unikal identifikasiya nömrəsi.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tədbirin adı.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Tədbirin keçirilmə tarixi və saatı.
    /// </summary>
    public DateTime EventDate { get; set; }

    /// <summary>
    /// Tədbirdə iştirak edə biləcək maksimum iştirakçı sayı.
    /// </summary>
    public int MaxParticipants { get; set; }

    public override string ToString()
    {
        return $"[ID: {Id}] {Name} | Tarix: {EventDate:yyyy-MM-dd HH:mm} | Maks. İştirakçı: {MaxParticipants}";
    }
}
