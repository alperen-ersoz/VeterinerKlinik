
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin")]
public class VeterinarianAvailabilitiesController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinarianAvailabilitiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VETERINARIANAVAILABILITYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.VeterinarianAvailabilities
    .Include(a => a.Veterinarian)
    .ThenInclude(v => v.User)
    .OrderBy(a => a.VeterinarianId)
    .ThenBy(a => a.DayOfWeek)
    .ThenBy(a => a.StartTime)
    .ToListAsync());
    }

    // GET: VETERINARIANAVAILABILITYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarianavailability = await _context.VeterinarianAvailabilities
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinarianavailability == null)
        {
            return NotFound();
        }

        return View(veterinarianavailability);
    }

    // GET: VETERINARIANAVAILABILITYS/Create
    public async Task<IActionResult> Create()
    {
        await LoadVeterinariansAsync();
        return View();
    }

    // POST: VETERINARIANAVAILABILITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VeterinarianId,DayOfWeek,StartTime,EndTime")] VeterinarianAvailability veterinarianavailability)
    {
        await ValidateAvailabilityAsync(veterinarianavailability);
        if (ModelState.IsValid)
        {
            _context.Add(veterinarianavailability);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await LoadVeterinariansAsync();
        return View(veterinarianavailability);
    }

    // GET: VETERINARIANAVAILABILITYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarianavailability = await _context.VeterinarianAvailabilities.FindAsync(id);
        if (veterinarianavailability == null)
        {
            return NotFound();
        }
        return View(veterinarianavailability);
    }

    // POST: VETERINARIANAVAILABILITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,VeterinarianId,DayOfWeek,StartTime,EndTime")] VeterinarianAvailability veterinarianavailability)
    {
        if (id != veterinarianavailability.Id)
        {
            return NotFound();
        }
        await ValidateAvailabilityAsync(veterinarianavailability);
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(veterinarianavailability);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeterinarianAvailabilityExists(veterinarianavailability.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        await LoadVeterinariansAsync();
        return View(veterinarianavailability);
    }

    // GET: VETERINARIANAVAILABILITYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarianavailability = await _context.VeterinarianAvailabilities
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinarianavailability == null)
        {
            return NotFound();
        }

        return View(veterinarianavailability);
    }

    // POST: VETERINARIANAVAILABILITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var veterinarianavailability = await _context.VeterinarianAvailabilities.FindAsync(id);
        if (veterinarianavailability != null)
        {
            _context.VeterinarianAvailabilities.Remove(veterinarianavailability);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadVeterinariansAsync()
    {
        var veterinarians = await _context.Veterinarians
            .Include(v => v.User)
            .Select(v => new
            {
                v.Id,
                FullName = v.User.FirstName + " " + v.User.LastName
            })
            .ToListAsync();

        ViewBag.VeterinarianId = new SelectList(
            veterinarians, "Id", "FullName");
    }

    private async Task ValidateAvailabilityAsync(
    VeterinarianAvailability availability)
    {
        ModelState.Remove(nameof(VeterinarianAvailability.Veterinarian));

        if (!await _context.Veterinarians
            .AnyAsync(v => v.Id == availability.VeterinarianId))
        {
            ModelState.AddModelError("VeterinarianId",
                "Geçersiz veteriner seçimi.");
        }

        if (!Enum.IsDefined(availability.DayOfWeek))
        {
            ModelState.AddModelError("DayOfWeek",
                "Geçersiz gün seçimi.");
        }

        if (availability.StartTime >= availability.EndTime)
        {
            ModelState.AddModelError("EndTime",
                "Bitiş saati başlangıç saatinden sonra olmalıdır.");

            return;
        }

        bool overlap = await _context.VeterinarianAvailabilities
            .AnyAsync(a =>
                a.VeterinarianId == availability.VeterinarianId &&
                a.DayOfWeek == availability.DayOfWeek &&
                a.Id != availability.Id &&
                a.StartTime < availability.EndTime &&
                a.EndTime > availability.StartTime);

        if (overlap)
        {
            ModelState.AddModelError(string.Empty,
                "Bu çalışma saatleri mevcut programla çakışıyor.");
        }
        var clinicHours = await _context.ClinicWorkingHours
    .AnyAsync(c =>
        c.DayOfWeek == availability.DayOfWeek &&
        c.StartTime <= availability.StartTime &&
        c.EndTime >= availability.EndTime);

        if (!clinicHours)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veteriner çalışma saatleri kliniğin çalışma saatleri içinde olmalıdır.");
        }
    }

    private bool VeterinarianAvailabilityExists(int? id)
    {
        return _context.VeterinarianAvailabilities.Any(e => e.Id == id);
    }
}
