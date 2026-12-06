using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using System.Globalization;
using System.Text.Json;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.McpTools;

[McpServerToolType]
public static class AppointmentTools
{
    [McpServerTool]
    [Description("Creates a pending appointment for the authenticated user's pet after the user confirms the booking.")]
    public static async Task<string> CreateAppointment(
        [Description("ID of the pet")]
        int petId,

        [Description("ID of the requested service")]
        int serviceId,

        [Description("ID of the veterinarian")]
        int veterinarianId,

        [Description("Local appointment date and time in yyyy-MM-dd HH:mm format")]
        string startDateTime,

        ClaimsPrincipal? user,
        AppointmentService appointmentService)
    {
        if (user?.Identity?.IsAuthenticated != true ||
            !user.IsInRole("Member"))
        {
            return "Yetkisiz erişim.";
        }

        var userId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return "Kullanıcı kimliği bulunamadı.";

        if (petId <= 0 || serviceId <= 0 ||
            veterinarianId <= 0)
        {
            return "Geçersiz ID değeri.";
        }

        if (!DateTime.TryParseExact(
            startDateTime,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var appointmentDate))
        {
            return "Tarih formatı yyyy-MM-dd HH:mm olmalıdır.";
        }

        var result = await appointmentService
            .CreateAppointmentAsync(
                userId,
                petId,
                serviceId,
                veterinarianId,
                appointmentDate);

        return JsonSerializer.Serialize(new
        {
            result.Success,
            result.Message,
            result.AppointmentId
        });
    }

    [McpServerTool]
    [Description("Finds available appointment times for an authenticated user's pet, requested service and date.")]
    public static async Task<string> GetAvailableSlots(
    [Description("ID of the user's pet")]
    int petId,

    [Description("ID of the requested service")]
    int serviceId,

    [Description("Appointment date in yyyy-MM-dd format")]
    string date,

    ClaimsPrincipal? user,
    AppointmentService appointmentService)
    {
        if (user?.Identity?.IsAuthenticated != true ||
            !user.IsInRole("Member"))
        {
            return "Yetkisiz erişim.";
        }

        var userId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return "Kullanıcı kimliği bulunamadı.";

        if (petId <= 0 || serviceId <= 0)
            return "Geçersiz ID değeri.";

        if (!DateOnly.TryParseExact(
            date,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var appointmentDate))
        {
            return "Tarih formatı yyyy-MM-dd olmalıdır.";
        }

        var slots = await appointmentService
            .GetAvailableSlotsAsync(
                userId,
                petId,
                serviceId,
                appointmentDate);

        return JsonSerializer.Serialize(new
        {
            Date = date,
            Count = slots.Count,
            AvailableSlots = slots
        });
    }
}