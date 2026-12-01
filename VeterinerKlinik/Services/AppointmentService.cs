using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using System.Data;
using Microsoft.Data.SqlClient;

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
    DateTime startDateTime)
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
    service.DurationMinutes);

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
       (a.VeterinarianId == veterinarianId ||
 a.PetId == petId) &&
        a.Status != AppointmentStatus.Rejected &&
        a.Status != AppointmentStatus.Cancelled &&
        a.StartDateTime < endDateTime &&
        a.StartDateTime.AddMinutes(a.DurationMinutes) > startDateTime);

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
}