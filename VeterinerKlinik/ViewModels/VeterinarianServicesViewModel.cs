using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

public class VeterinarianServicesViewModel
{
    public int VeterinarianId { get; set; }

    public string VeterinarianName { get; set; } = string.Empty;

    public List<Service> AvailableServices { get; set; } = new();

    public List<int> SelectedServiceIds { get; set; } = new();
}