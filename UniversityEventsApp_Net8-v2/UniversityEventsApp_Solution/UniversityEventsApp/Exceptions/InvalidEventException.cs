namespace UniversityEventsApp.Exceptions;

/// <summary>
/// Tədbir məlumatları biznes qaydalarına (validation) uyğun olmadıqda atılan xüsusi istisna (Custom Exception).
/// </summary>
public sealed class InvalidEventException : Exception
{
    public InvalidEventException()
    {
    }

    public InvalidEventException(string message)
        : base(message)
    {
    }

    public InvalidEventException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
