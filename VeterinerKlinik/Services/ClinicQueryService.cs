using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Dtos;
using System.Text.Json;

namespace VeterinerKlinik.Services;

public class ClinicQueryService
{
    private readonly ApplicationDbContext _context;

    public ClinicQueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetMyPetsAsync(string ownerId)
    {
        var pets = await _context.Pets
            .Where(p => p.OwnerId == ownerId && p.IsActive)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Species,
                p.Breed
            })
            .ToListAsync();

        return JsonSerializer.Serialize(pets);
    }

    public async Task<List<ServiceDto>> GetServicesAsync()
    {
        return await _context.Services
            .Where(s => s.IsActive)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price
            })
            .ToListAsync();
    }
}