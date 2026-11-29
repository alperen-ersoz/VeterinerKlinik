using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinik.ViewModels;

public class VeterinarianCreateViewModel
{
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Specialty { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Biography { get; set; }

    public bool IsActive { get; set; } = true;
}