using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using VeterinerKlinik.Services;
using VeterinerKlinik.ViewModels;

namespace VeterinerKlinik.Controllers;

[Authorize(Roles = "Member")]
public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AppointmentService _appointmentService;

    public AppointmentsController(
        ApplicationDbContext context,
        AppointmentService appointmentService)
    {
        _context = context;
        _appointmentService = appointmentService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private async Task LoadSelectionsAsync(int serviceId = 0)
    {
        var pets = await _context.Pets
            .Where(p => p.OwnerId == CurrentUserId && p.IsActive)
            .ToListAsync();

        ViewBag.PetId = new SelectList(
            pets, "Id", "Name");

        var services = await _context.Services
            .Where(s => s.IsActive)
            .ToListAsync();

        ViewBag.ServiceId = new SelectList(
            services, "Id", "Name");

        var veterinarians = await _context.Veterinarians
            .Where(v => v.IsActive &&
    _context.VeterinarianServices.Any(vs =>
        vs.VeterinarianId == v.Id &&
        vs.ServiceId == serviceId &&
        vs.Service.IsActive))
            .Select(v => new
            {
                v.Id,
                FullName = v.User.FirstName + " " + v.User.LastName
            })
            .ToListAsync();

        ViewBag.VeterinarianId = new SelectList(
            veterinarians, "Id", "FullName");

    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadSelectionsAsync();

        return View(new AppointmentCreateViewModel());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    AppointmentCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _appointmentService
                .CreateAppointmentAsync(
                    CurrentUserId,
                    model.PetId,
                    model.ServiceId,
                    model.VeterinarianId,
                    model.StartDateTime);

            if (result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty, result.Message);
        }

        await LoadSelectionsAsync(model.ServiceId);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetVeterinarians(int serviceId)
    {
        var veterinarians = await _context.VeterinarianServices
            .Where(vs =>
                vs.ServiceId == serviceId &&
                vs.Service.IsActive &&
                vs.Veterinarian.IsActive)
            .Select(vs => new
            {
                id = vs.VeterinarianId,
                name = vs.Veterinarian.User.FirstName + " " +
                       vs.Veterinarian.User.LastName
            })
            .ToListAsync();

        return Json(veterinarians);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a =>
                a.Id == id &&
                a.Pet.OwnerId == CurrentUserId);

        if (appointment == null)
            return NotFound();

        if (appointment.StartDateTime <= DateTime.Now ||
            (appointment.Status != AppointmentStatus.Pending &&
             appointment.Status != AppointmentStatus.Approved))
        {
            return BadRequest("Bu randevu düzenlenemez.");
        }

        var model = new AppointmentEditViewModel
        {
            Id = appointment.Id,
            StartDateTime = appointment.StartDateTime
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    AppointmentEditViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _appointmentService
                .RescheduleAppointmentAsync(
                    model.Id,
                    CurrentUserId,
                    model.StartDateTime);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty, result.Message);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _appointmentService.ChangeStatusAsync(
            id,
            AppointmentStatus.Cancelled,
            User);

        if (result.Success)
        {
            TempData["Success"] = result.Message;
        }
        else
        {
            TempData["Error"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Index()
    {
        var appointments = await _context.Appointments
            .Where(a => a.Pet.OwnerId == CurrentUserId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

        return View(appointments);
    }
}

