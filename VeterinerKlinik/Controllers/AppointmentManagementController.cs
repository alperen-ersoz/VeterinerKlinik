using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinerKlinik.Data;
using VeterinerKlinik.Models;
using VeterinerKlinik.Services;

namespace VeterinerKlinik.Controllers;

[Authorize(Roles = "Admin,Veterinarian")]
public class AppointmentManagementController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly AppointmentService _appointmentService;

    public AppointmentManagementController(
        ApplicationDbContext context,
        AppointmentService appointmentService)
    {
        _context = context;
        _appointmentService = appointmentService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public async Task<IActionResult> Index()
    {
        var query = _context.Appointments
            .Include(a => a.Pet)
                .ThenInclude(p => p.Owner)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            query = query.Where(a =>
                a.Veterinarian.UserId == CurrentUserId &&
                a.Veterinarian.IsActive);
        }

        var appointments = await query
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

        return View(appointments);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
    int id,
    AppointmentStatus newStatus,
    string? examinationNote)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Geçersiz işlem.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _appointmentService.ChangeStatusAsync(
            id,
            newStatus,
            User,
            examinationNote);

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
}
