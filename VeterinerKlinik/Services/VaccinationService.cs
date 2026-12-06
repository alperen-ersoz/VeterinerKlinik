using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using System.Text.Json;

namespace VeterinerKlinik.Services;

public class VaccinationService
{
    private readonly ApplicationDbContext _context;

    public VaccinationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetVaccinationScheduleAsync(
        string ownerId, string petName)
    {
        if (string.IsNullOrWhiteSpace(petName))
            return "Hayvan adı zorunludur.";

        var pets = await _context.Pets
            .Where(p =>
                p.OwnerId == ownerId &&
                p.Name == petName.Trim() &&
                p.IsActive)
            .ToListAsync();

        if (pets.Count == 0)
            return "Hayvan bulunamadı.";

        if (pets.Count > 1)
            return "Aynı isimde birden fazla hayvan bulundu.";

        var pet = pets[0];

        var vaccinations = await _context.VaccinationRecords
            .Where(v => v.PetId == pet.Id)
            .OrderByDescending(v => v.VaccinationDate)
            .Select(v => new
            {
                v.VaccineName,
                v.VaccinationDate,
                v.NextDoseDate
            })
            .ToListAsync();

        return JsonSerializer.Serialize(new
        {
            PetId = pet.Id,
            PetName = pet.Name,
            Vaccinations = vaccinations
        });
    }
}