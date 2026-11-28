# Laboratoriya İşi № 11 — Universitet Tədbirlərinin İdarə Edilməsi (.NET 8.0)

**Mövzu:** İstisnaların idarə edilməsi (Exception Handling), Logging və Debugging.

## Layihə Strukturu (Clean Architecture prinsipləri)

```text
UniversityEventsApp.sln
└── UniversityEventsApp/
    ├── UniversityEventsApp.csproj     # .NET 8.0 layihə konfiqurasiyası
    ├── Program.cs                     # Giriş nöqtəsi (Composition Root / DI)
    ├── Models/
    │   └── Event.cs                   # Tədbir modeli (Id, Name, EventDate, MaxParticipants)
    ├── Exceptions/
    │   └── InvalidEventException.cs   # Xüsusi (Custom) Exception sinfi
    ├── Logging/
    │   ├── IEventLogger.cs            # Logging interfeysi
    │   └── FileEventLogger.cs         # Thread-safe events-log.txt yazıcısı
    ├── Services/
    │   ├── IEventService.cs           # Biznes məntiqi interfeysi
    │   └── EventService.cs            # Validation, Add, List, Find əməliyyatları
    └── UI/
        └── ConsoleApp.cs              # Konsol menyusu və try-catch-finally idarəetməsi
```

## İşə Salma Qaydası

1. ZIP faylını istədiyiniz qovluğa çıxarın (**Extract All**).
2. **`UniversityEventsApp.sln`** faylına iki dəfə klikləyib Visual Studio 2022+ ilə açın.
3. **F5** (və ya yaşıl **Start** düyməsi) basaraq proqramı başladın.
4. Proqram işə düşəndə konsolun ən üstündə `events-log.txt` faylının dəqiq ünvanı çap olunacaq.

---

## Debugging və 3 Screenshot Təlimatı

1. `Services/EventService.cs` faylında qəsdən kiçik bir xəta yaradın (məsələn, `if (maxParticipants <= 0)` yerinə müvəqqəti olaraq `if (maxParticipants < 0)` yazın).
2. `ValidateEvent` metodunun ilk sətrinə **Breakpoint (F9)** qoyun və proqramı **F5** ilə işə salın.
3. Tədbir əlavə edərkən iştirakçı sayını `0` daxil edin:
   - **Screenshot 1 (Breakpoint + Locals):** Breakpoint-də dayananda aşağıdakı **Locals** pəncərəsində `name`, `eventDate`, `maxParticipants` dəyərlərini göstərən ekran görüntüsü çəkin.
   - **Screenshot 2 (Step Into / Step Over + Watch):** **F11 (Step Into)** və **F10 (Step Over)** ilə addımlayın, **Watch** pəncərəsinə `maxParticipants <= 0` ifadəsini əlavə edib ekran görüntüsü çəkin.
   - **Screenshot 3 (Call Stack):** Xəta atılan yerdə **Call Stack** pəncərəsində metodların çağırış zəncirini (`Program` → `ConsoleApp.Run` → `HandleAddEvent` → `AddEvent` → `ValidateEvent`) göstərən ekran görüntüsü çəkin.
4. Sonda qəsdən yaratdığınız xətanı geri `<= 0` olaraq düzəldin.

---

## Test Nəticələri

| № | Test | Daxil edilən məlumat | Nəticə | Status |
|---|---|---|---|---|
| 1 | Düzgün tədbir əlavə etmək | `AI Seminar`, `2026-12-20`, `50` | Tədbir əlavə olundu, log yazıldı | Keçdi |
| 2 | Boş tədbir adı daxil etmək | `""` | `InvalidEventException` tutuldu | Keçdi |
| 3 | İştirakçı sayını `-5` daxil etmək | `-5` | `InvalidEventException` tutuldu | Keçdi |
| 4 | Mövcud olmayan ID axtarmaq | `99` | `KeyNotFoundException` (`Event not found`) | Keçdi |
| 5 | ID yerinə hərf daxil etmək | `abc` | `FormatException` tutuldu, proqram davam etdi | Keçdi |

---

## Qısa Hesabat

- **Hansı xətalar aşkar edildi?** Boş tədbir adı, 0 və ya mənfi iştirakçı sayı, keçmiş tarix, yanlış tarix/rəqəm formatı (`FormatException`), ədəd həddinin aşılması (`OverflowException`) və siyahıda olmayan ID axtarışı (`KeyNotFoundException`).
- **Xətalar necə idarə olundu?** Biznes qaydaları üçün xüsusi `InvalidEventException` sinfi yaradıldı. Bütün istifadəçi əməliyyatları `UI/ConsoleApp.cs` daxilində `try-catch-finally` bloklarına alındı; xətalar proqramı dayandırmadan istifadəçiyə oxunaqlı mesajla göstərildi və `FileEventLogger` vasitəsilə `events-log.txt` faylına yazıldı.
- **Debugging zamanı hansı alətlərdən istifadə edildi?** Visual Studio-da `Breakpoint`, `Step Over (F10)`, `Step Into (F11)`, `Locals`, `Watch` və `Call Stack` alətlərindən istifadə olunaraq dəyişənlərin qiymətləri və metod çağırış ardıcıllığı izlənildi.
