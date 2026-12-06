using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.McpTools;

[McpServerToolType]
public static class ClinicTools
{
    [McpServerTool]
    [Description("Lists the authenticated user's active pets and their IDs.")]
    public static async Task<string> GetMyPets(
        ClaimsPrincipal? user,
        ClinicQueryService clinicService)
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

        return await clinicService.GetMyPetsAsync(userId);
    }

    [McpServerTool]
    [Description("Lists active clinic services, IDs, prices and durations.")]
    public static async Task<string> GetClinicServices(
        ClinicQueryService clinicService)
    {
        var services = await clinicService.GetServicesAsync();

        return JsonSerializer.Serialize(services);
    }
}