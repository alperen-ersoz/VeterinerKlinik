using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Data;
using VeterinerKlinik.Dtos;

namespace VeterinerKlinik.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ServicesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceDto>>> GetServices()
    {
        var services = await _context.Services
            .Where(s => s.IsActive)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price
            })
            .ToListAsync();

        return Ok(services);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceDto>> GetService(int id)
    {
        var service = await _context.Services
            .Where(s => s.Id == id && s.IsActive)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price
            })
            .FirstOrDefaultAsync();

        if (service == null)
            return NotFound();

        return Ok(service);
    }

    [HttpGet("{id:int}/veterinarians")]
    public async Task<ActionResult<List<VeterinarianDto>>>
    GetVeterinarians(int id)
    {
        bool serviceExists = await _context.Services
            .AnyAsync(s => s.Id == id && s.IsActive);

        if (!serviceExists)
            return NotFound();

        var veterinarians = await _context.VeterinarianServices
            .Where(vs =>
                vs.ServiceId == id &&
                vs.Service.IsActive &&
                vs.Veterinarian.IsActive)
            .Select(vs => new VeterinarianDto
            {
                Id = vs.VeterinarianId,
                FullName = vs.Veterinarian.User.FirstName + " " +
                           vs.Veterinarian.User.LastName,
                Specialty = vs.Veterinarian.Specialty
            })
            .ToListAsync();

        return Ok(veterinarians);
    }
}