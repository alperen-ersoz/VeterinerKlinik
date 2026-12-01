using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

public class AppointmentCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int PetId { get; set; }

    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    [Range(1, int.MaxValue)]
    public int VeterinarianId { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }
}