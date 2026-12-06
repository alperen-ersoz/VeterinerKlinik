namespace VeterinerKlinik.Dtos;

public class AvailableSlotDto
{
    public int VeterinarianId { get; set; }

    public string VeterinarianName { get; set; } = string.Empty;

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }
}