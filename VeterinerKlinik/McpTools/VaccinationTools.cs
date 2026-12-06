using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.McpTools;

[McpServerToolType]
public static class VaccinationTools
{
    [McpServerTool]
    [Description("Gets the vaccination schedule of a pet owned by the authenticated user.")]
    public static async Task<string> GetVaccinationSchedule(
        [Description("Name of the pet")]
        string petName,
        ClaimsPrincipal? user,
        VaccinationService vaccinationService)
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

        return await vaccinationService
            .GetVaccinationScheduleAsync(userId, petName);
    }
}