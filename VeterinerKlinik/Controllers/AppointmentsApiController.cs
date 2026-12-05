using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinerKlinik.Data;
using VeterinerKlinik.Dtos;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers;

[ApiController]
[Route("api/appointments")]
[Authorize(Roles = "Member")]
public class AppointmentsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly AppointmentService _appointmentService;

    public AppointmentsApiController(
     ApplicationDbContext context,
     AppointmentService appointmentService)
    {
        _context = context;
        _appointmentService = appointmentService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<ActionResult<List<AppointmentDto>>>
        GetAppointments()
    {
        var appointments = await _context.Appointments
            .Where(a => a.Pet.OwnerId == CurrentUserId)
            .OrderByDescending(a => a.StartDateTime)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                PetName = a.Pet.Name,
                ServiceName = a.Service.Name,
                VeterinarianName =
                    a.Veterinarian.User.FirstName + " " +
                    a.Veterinarian.User.LastName,
                StartDateTime = a.StartDateTime,
                DurationMinutes = a.DurationMinutes,
                Price = a.Price,
                Status = a.Status.ToString()
            })
            .ToListAsync();

        return Ok(appointments);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAppointment(
    [FromBody] AppointmentCreateDto model)
    {
        var result = await _appointmentService
            .CreateAppointmentAsync(
                CurrentUserId,
                model.PetId,
                model.ServiceId,
                model.VeterinarianId,
                model.StartDateTime!.Value);

        if (!result.Success)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        return CreatedAtAction(
            nameof(GetAppointment),
            new { id = result.AppointmentId },
            new
            {
                id = result.AppointmentId,
                message = result.Message
            });
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>>
    GetAppointment(int id)
    {
        var appointment = await _context.Appointments
            .Where(a =>
                a.Id == id &&
                a.Pet.OwnerId == CurrentUserId)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                PetName = a.Pet.Name,
                ServiceName = a.Service.Name,
                VeterinarianName =
                    a.Veterinarian.User.FirstName + " " +
                    a.Veterinarian.User.LastName,
                StartDateTime = a.StartDateTime,
                DurationMinutes = a.DurationMinutes,
                Price = a.Price,
                Status = a.Status.ToString()
            })
            .FirstOrDefaultAsync();

        if (appointment == null)
            return NotFound();

        return Ok(appointment);
    }
}