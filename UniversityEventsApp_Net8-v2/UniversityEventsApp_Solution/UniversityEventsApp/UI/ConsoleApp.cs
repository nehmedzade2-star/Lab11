using System.Globalization;
using UniversityEventsApp.Exceptions;
using UniversityEventsApp.Logging;
using UniversityEventsApp.Models;
using UniversityEventsApp.Services;

namespace UniversityEventsApp.UI;

/// <summary>
/// İstifadəçi ilə konsol interfeysi üzərindən əlaqəni və try-catch-finally xəta idarəetməsini təmin edir.
/// </summary>
public sealed class ConsoleApp
{
    private static readonly string[] SupportedDateFormats =
    [
        "yyyy-MM-dd HH:mm",
        "yyyy-MM-dd",
        "dd.MM.yyyy HH:mm",
        "dd.MM.yyyy"
    ];

    private readonly IEventService _eventService;
    private readonly IEventLogger _logger;

    public ConsoleApp(IEventService eventService, IEventLogger logger)
    {
        _eventService = eventService ?? throw new ArgumentNullException(nameof(eventService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Run()
    {
        bool isRunning = true;

        PrintHeader("Universitet Tədbirlərinin İdarə Edilməsi Sistemi (.NET 8.0)");
        PrintInfo($"Log faylının ünvanı: {_logger.LogFilePath}");

        while (isRunning)
        {
            PrintMenu();
            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    HandleAddEvent();
                    break;
                case "2":
                    HandleListEvents();
                    break;
                case "3":
                    HandleFindEvent();
                    break;
                case "4":
                    HandleViewLogs();
                    break;
                case "0":
                    isRunning = false;
                    PrintInfo("Proqramdan çıxılır. Sağ olun!");
                    break;
                default:
                    PrintError("Yanlış seçim! Zəhmət olmasa 0-4 arası rəqəm daxil edin.");
                    break;
            }
        }
    }

    private void HandleAddEvent()
    {
        try
        {
            Console.WriteLine();
            Console.Write("Tədbirin adı: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Tədbirin tarixi (Məs: 2026-12-25 14:00 və ya 2026-12-25): ");
            string dateInput = Console.ReadLine()?.Trim() ?? string.Empty;

            if (!DateTime.TryParseExact(
                    dateInput,
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime eventDate))
            {
                throw new InvalidEventException("Tarix formatı etibarsızdır (Nümunə: 2026-12-25 və ya 2026-12-25 14:00).");
            }

            Console.Write("Maksimum iştirakçı sayı: ");
            string participantsInput = Console.ReadLine()?.Trim() ?? string.Empty;
            int maxParticipants = int.Parse(participantsInput, CultureInfo.InvariantCulture);

            Event createdEvent = _eventService.AddEvent(name, eventDate, maxParticipants);
            PrintSuccess($"Tədbir uğurla əlavə edildi: {createdEvent}");
        }
        catch (InvalidEventException ex)
        {
            PrintError($"Doğrulama xətası: {ex.Message}");
            _logger.LogError("Add Event", ex.Message);
        }
        catch (FormatException)
        {
            PrintError("Format xətası: Maksimum iştirakçı sayı yalnız tam rəqəm olmalıdır.");
            _logger.LogError("Add Event", "Invalid number format for MaxParticipants");
        }
        catch (OverflowException)
        {
            PrintError("Xəta: Daxil edilən iştirakçı sayı yol verilən həddən böyükdür.");
            _logger.LogError("Add Event", "Overflow error for MaxParticipants");
        }
        catch (Exception ex)
        {
            PrintError($"Gözlənilməz xəta baş verdi: {ex.Message}");
            _logger.LogError("Add Event", ex.Message);
        }
        finally
        {
            PrintInfo("--- Yeni tədbir əlavə etmə əməliyyatı yekunlaşdı ---");
        }
    }

    private void HandleListEvents()
    {
        try
        {
            IReadOnlyList<Event> events = _eventService.GetAllEvents();

            Console.WriteLine();
            if (events.Count == 0)
            {
                PrintInfo("Sistemdə hələ heç bir tədbir yoxdur.");
                return;
            }

            PrintHeader($"Bütün Tədbirlər (Cəmi: {events.Count})");
            foreach (Event ev in events)
            {
                Console.WriteLine($"  {ev}");
            }
        }
        catch (Exception ex)
        {
            PrintError($"Tədbirlər siyahıya alınarkən xəta baş verdi: {ex.Message}");
            _logger.LogError("List Events", ex.Message);
        }
        finally
        {
            PrintInfo("--- Siyahılama əməliyyatı yekunlaşdı ---");
        }
    }

    private void HandleFindEvent()
    {
        try
        {
            Console.WriteLine();
            Console.Write("Axtarılan tədbirin ID nömrəsi: ");
            string idInput = Console.ReadLine()?.Trim() ?? string.Empty;

            int id = int.Parse(idInput, CultureInfo.InvariantCulture);
            Event foundEvent = _eventService.FindEventById(id);

            PrintSuccess($"Tədbir tapıldı: {foundEvent}");
        }
        catch (FormatException)
        {
            PrintError("Format xətası: ID yalnız tam rəqəm olmalıdır (hərf və ya simvol daxil etmək olmaz).");
            _logger.LogError("Find Event", "Invalid ID format");
        }
        catch (OverflowException)
        {
            PrintError("Xəta: Daxil edilən ID rəqəmi yol verilən həddi aşır.");
            _logger.LogError("Find Event", "ID overflow");
        }
        catch (KeyNotFoundException ex)
        {
            PrintError($"Tapılmadı: {ex.Message} (Belə ID-li tədbir mövcud deyil).");
            _logger.LogError("Find Event", ex.Message);
        }
        catch (Exception ex)
        {
            PrintError($"Gözlənilməz xəta baş verdi: {ex.Message}");
            _logger.LogError("Find Event", ex.Message);
        }
        finally
        {
            PrintInfo("--- Axtarış əməliyyatı yekunlaşdı ---");
        }
    }

    private void HandleViewLogs()
    {
        try
        {
            Console.WriteLine();
            string logs = _logger.ReadLogs();

            if (string.IsNullOrWhiteSpace(logs))
            {
                PrintInfo("Log faylı hələ boşdur.");
                return;
            }

            PrintHeader("events-log.txt Məzmunu");
            Console.WriteLine(logs);
        }
        catch (Exception ex)
        {
            PrintError($"Log faylı oxunarkən xəta baş verdi: {ex.Message}");
        }
        finally
        {
            PrintInfo("--- Log oxuma əməliyyatı yekunlaşdı ---");
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=========================================");
        Console.WriteLine("  1. Yeni tədbir əlavə et");
        Console.WriteLine("  2. Bütün tədbirləri göstər");
        Console.WriteLine("  3. ID-yə görə tədbir tap");
        Console.WriteLine("  4. Log faylını göstər (events-log.txt)");
        Console.WriteLine("  0. Çıxış");
        Console.WriteLine("=========================================");
        Console.Write("Seçiminiz: ");
    }

    private static void PrintHeader(string message)
    {
        ConsoleColor prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== {message} ===");
        Console.ForegroundColor = prev;
    }

    private static void PrintSuccess(string message)
    {
        ConsoleColor prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] {message}");
        Console.ForegroundColor = prev;
    }

    private static void PrintError(string message)
    {
        ConsoleColor prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[XƏTA] {message}");
        Console.ForegroundColor = prev;
    }

    private static void PrintInfo(string message)
    {
        ConsoleColor prev = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(message);
        Console.ForegroundColor = prev;
    }
}
