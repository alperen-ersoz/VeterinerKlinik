using VeterinerKlinik.Models;

namespace VeterinerKlinik.ViewModels;

public class PetHealthHistoryViewModel
{
    public int PetId { get; set; }

    public string PetName { get; set; } = string.Empty;

    public List<Appointment> Appointments { get; set; } = new();

    public List<VaccinationRecord> Vaccinations { get; set; } = new();
}