using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using VeterinerKlinik.Dtos;

namespace VeterinerKlinik.Services;

public class AppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<string?> ValidateAppointmentAsync(
      string ownerId,
      int petId,
      int serviceId,
      int veterinarianId,
      DateTime startDateTime,
      int? excludedAppointmentId = null,
      int? durationOverride = null)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == petId &&
                p.OwnerId == ownerId &&
                p.IsActive);

        if (pet == null)
            return "Geçersiz veya pasif hayvan.";

        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == serviceId && s.IsActive);

        if (service == null)
            return "Geçersiz veya pasif hizmet.";

        var veterinarian = await _context.Veterinarians
            .FirstOrDefaultAsync(v =>
                v.Id == veterinarianId && v.IsActive);

        if (veterinarian == null)
            return "Geçersiz veya pasif veteriner.";

        bool providesService = await _context.VeterinarianServices
            .AnyAsync(vs =>
                vs.VeterinarianId == veterinarianId &&
                vs.ServiceId == serviceId);

        if (!providesService)
            return "Veteriner bu hizmeti vermiyor.";

        if (startDateTime <= DateTime.Now)
            return "Geçmiş tarihe randevu alınamaz.";

        var endDateTime = startDateTime.AddMinutes(
        durationOverride ?? service.DurationMinutes);

        var startTime = TimeOnly.FromDateTime(startDateTime);
        var endTime = TimeOnly.FromDateTime(endDateTime);


        if (startDateTime.Date != endDateTime.Date)
        {
            return "Randevu aynı gün içerisinde tamamlanmalıdır.";
        }
        bool isAvailable = await _context.VeterinarianAvailabilities
    .AnyAsync(a =>
        a.VeterinarianId == veterinarianId &&
        a.DayOfWeek == startDateTime.DayOfWeek &&
        a.StartTime <= startTime &&
        a.EndTime >= endTime);

        if (!isAvailable)
        {
            return "Randevu veterinerin çalışma saatleri dışında.";
        }
        bool hasConflict = await _context.Appointments
    .AnyAsync(a =>
    (!excludedAppointmentId.HasValue ||
 a.Id != excludedAppointmentId.Value) &&
       (a.VeterinarianId == veterinarianId ||
 a.PetId == petId) &&
        a.Status != AppointmentStatus.Rejected &&
        a.Status != AppointmentStatus.Cancelled &&
        a.StartDateTime < endDateTime &&
        a.StartDateTime.AddMinutes(a.DurationMinutes) > startDateTime);

        bool isClinicOpen = await _context.ClinicWorkingHours
    .AnyAsync(c =>
        c.ClinicId == service.ClinicId &&
        c.DayOfWeek == startDateTime.DayOfWeek &&
        c.StartTime <= startTime &&
        c.EndTime >= endTime);

        if (!isClinicOpen)
            return "Randevu kliniğin çalışma saatleri dışında.";

        if (hasConflict)
        {
            return "Seçilen saat başka bir randevuyla çakışıyor.";
        }
        return null;
    }
    public async Task<(bool Success, string Message, int? AppointmentId)>
    CreateAppointmentAsync(
        string ownerId,
        int petId,
        int serviceId,
        int veterinarianId,
        DateTime startDateTime)
    {
        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var error = await ValidateAppointmentAsync(
                ownerId,
                petId,
                serviceId,
                veterinarianId,
                startDateTime);

            if (error != null)
            {
                return (false, error, null);
            }

            var service = await _context.Services
                .FirstAsync(s => s.Id == serviceId);

            var appointment = new Appointment
            {
                PetId = petId,
                ServiceId = serviceId,
                VeterinarianId = veterinarianId,
                StartDateTime = startDateTime,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Status = AppointmentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Randevu başarıyla oluşturuldu.",
                appointment.Id);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 1205 })
        {
            return (false, "Eşzamanlı işlem nedeniyle randevu oluşturulamadı. Tekrar deneyiniz.", null);
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return (false, "Eşzamanlı işlem nedeniyle randevu oluşturulamadı. Tekrar deneyiniz.", null);
        }
    }
    private static bool CanChangeStatus(
    AppointmentStatus currentStatus,
    AppointmentStatus newStatus)
    {
        return (currentStatus, newStatus) switch
        {
            (AppointmentStatus.Pending,
             AppointmentStatus.Approved) => true,

            (AppointmentStatus.Pending,
             AppointmentStatus.Rejected) => true,

            (AppointmentStatus.Pending,
             AppointmentStatus.Cancelled) => true,

            (AppointmentStatus.Approved,
             AppointmentStatus.Completed) => true,

            (AppointmentStatus.Approved,
             AppointmentStatus.Cancelled) => true,

            _ => false
        };
    }
    public async Task<(bool Success, string Message)>
    ChangeStatusAsync(
        int appointmentId,
        AppointmentStatus newStatus,
        ClaimsPrincipal user,
        string? examinationNote = null)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return (false, "Oturum bulunamadı.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return (false, "Randevu bulunamadı.");

        bool isAdmin = user.IsInRole("Admin");

        bool isAssignedVet =
            user.IsInRole("Veterinarian") &&
            appointment.Veterinarian.UserId == userId &&
            appointment.Veterinarian.IsActive;

        bool isOwner =
            user.IsInRole("Member") &&
            appointment.Pet.OwnerId == userId;

        bool isAuthorized = newStatus switch
        {
            AppointmentStatus.Approved => isAdmin || isAssignedVet,
            AppointmentStatus.Rejected => isAdmin || isAssignedVet,
            AppointmentStatus.Cancelled => isAdmin || isOwner,
            AppointmentStatus.Completed => isAssignedVet,
            _ => false
        };

        if (!isAuthorized)
            return (false, "Bu işlem için yetkiniz yok.");

        if (!CanChangeStatus(appointment.Status, newStatus))
            return (false, "Geçersiz randevu durum değişikliği.");

        if ((newStatus == AppointmentStatus.Approved ||
             newStatus == AppointmentStatus.Cancelled) &&
            appointment.StartDateTime <= DateTime.Now)
        {
            return (false, "Başlamış randevuda bu işlem yapılamaz.");
        }

        if (newStatus == AppointmentStatus.Completed)
        {
            if (appointment.StartDateTime > DateTime.Now)
                return (false, "Henüz başlamamış randevu tamamlanamaz.");

            if (string.IsNullOrWhiteSpace(examinationNote))
                return (false, "Muayene notu zorunludur.");

            if (examinationNote.Length > 4000)
                return (false, "Muayene notu 4000 karakteri aşamaz.");

            appointment.ExaminationNote = examinationNote.Trim();
        }
        if (newStatus == AppointmentStatus.Approved)
        {
            var validationError = await ValidateAppointmentAsync(
                appointment.Pet.OwnerId,
                appointment.PetId,
                appointment.ServiceId,
                appointment.VeterinarianId,
                appointment.StartDateTime,
                appointment.Id,
                appointment.DurationMinutes);

            if (validationError != null)
                return (false, validationError);
        }
        appointment.Status = newStatus;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return (true, "Randevu durumu güncellendi.");
    }
    public async Task<(bool Success, string Message)>
    RescheduleAppointmentAsync(
        int appointmentId,
        string ownerId,
        DateTime newStartDateTime)
    {
        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a =>
                    a.Id == appointmentId &&
                    a.Pet.OwnerId == ownerId);

            if (appointment == null)
                return (false, "Randevu bulunamadı.");

            if (appointment.Status != AppointmentStatus.Pending &&
                appointment.Status != AppointmentStatus.Approved)
            {
                return (false, "Bu randevu düzenlenemez.");
            }

            if (appointment.StartDateTime <= DateTime.Now)
                return (false, "Başlamış randevu düzenlenemez.");

            var error = await ValidateAppointmentAsync(
                ownerId,
                appointment.PetId,
                appointment.ServiceId,
                appointment.VeterinarianId,
                newStartDateTime,
                appointment.Id,
                appointment.DurationMinutes);

            if (error != null)
                return (false, error);

            appointment.StartDateTime = newStartDateTime;
            appointment.Status = AppointmentStatus.Pending;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Randevu güncellendi.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 1205 })
        {
            return (false, "Eşzamanlı işlem oluştu. Tekrar deneyiniz.");
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return (false, "Eşzamanlı işlem oluştu. Tekrar deneyiniz.");
        }
    }
    public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(
    string ownerId,
    int petId,
    int serviceId,
    DateOnly date)
    {
        var slots = new List<AvailableSlotDto>();

        var petExists = await _context.Pets.AnyAsync(p =>
            p.Id == petId &&
            p.OwnerId == ownerId &&
            p.IsActive);

        if (!petExists)
            return slots;

        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == serviceId && s.IsActive);

        if (service == null)
            return slots;

        if (date < DateOnly.FromDateTime(DateTime.Today) ||
            date > DateOnly.FromDateTime(DateTime.Today.AddYears(1)))
        {
            return slots;
        }

        var clinicHours = await _context.ClinicWorkingHours
    .FirstOrDefaultAsync(c =>
        c.ClinicId == service.ClinicId &&
        c.DayOfWeek == date.DayOfWeek);

        if (clinicHours == null)
            return slots;

        var availabilities = await _context.VeterinarianAvailabilities
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .Where(a =>
                a.DayOfWeek == date.DayOfWeek &&
                a.Veterinarian.IsActive &&
                _context.VeterinarianServices.Any(vs =>
                    vs.VeterinarianId == a.VeterinarianId &&
                    vs.ServiceId == serviceId))
            .ToListAsync();

        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var appointments = await _context.Appointments
            .Where(a =>
                a.Status != AppointmentStatus.Rejected &&
                a.Status != AppointmentStatus.Cancelled &&
                a.StartDateTime < dayEnd &&
                a.StartDateTime.AddMinutes(a.DurationMinutes) > dayStart)
            .ToListAsync();

        var now = DateTime.Now;

        foreach (var availability in availabilities)
        {
            var effectiveStart =
    availability.StartTime > clinicHours.StartTime
        ? availability.StartTime
        : clinicHours.StartTime;

            var effectiveEnd =
                availability.EndTime < clinicHours.EndTime
                    ? availability.EndTime
                    : clinicHours.EndTime;

            var start = date.ToDateTime(effectiveStart);
            var end = date.ToDateTime(effectiveEnd);

            while (start.AddMinutes(service.DurationMinutes) <= end)
            {
                var slotEnd = start.AddMinutes(service.DurationMinutes);

                bool hasConflict = appointments.Any(a =>
                    (a.VeterinarianId == availability.VeterinarianId ||
                     a.PetId == petId) &&
                    a.StartDateTime < slotEnd &&
                    a.StartDateTime.AddMinutes(a.DurationMinutes) > start);

                if (!hasConflict && start > now)
                {
                    slots.Add(new AvailableSlotDto
                    {
                        VeterinarianId = availability.VeterinarianId,
                        VeterinarianName =
                            availability.Veterinarian.User.FirstName + " " +
                            availability.Veterinarian.User.LastName,
                        StartDateTime = start,
                        EndDateTime = slotEnd
                    });
                }

                start = start.AddMinutes(15);
            }
        }

        return slots
            .OrderBy(s => s.StartDateTime)
            .ThenBy(s => s.VeterinarianId)
            .ToList();
    }
}