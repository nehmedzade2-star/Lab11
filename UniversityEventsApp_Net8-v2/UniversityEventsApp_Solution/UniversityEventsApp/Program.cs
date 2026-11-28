using System.Text;
using UniversityEventsApp.Logging;
using UniversityEventsApp.Services;
using UniversityEventsApp.UI;

// Azərbaycan əlifbasının konsolda düzgün görünməsi üçün UTF-8 kodlaşdırması
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Dependency Injection (Composition Root)
IEventLogger logger = new FileEventLogger("events-log.txt");
IEventService eventService = new EventService(logger);
ConsoleApp app = new ConsoleApp(eventService, logger);

app.Run();
