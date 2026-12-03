using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

public class AppointmentEditViewModel
{
    public int Id { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }
}