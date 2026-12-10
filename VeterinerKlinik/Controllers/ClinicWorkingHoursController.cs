
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class ClinicWorkingHoursController : Controller
{
    private readonly ApplicationDbContext _context;

    private async Task ValidateWorkingHourAsync(
    ClinicWorkingHour workingHour)
    {
        ModelState.Remove("Clinic");

        if (!Enum.IsDefined(workingHour.DayOfWeek))
        {
            ModelState.AddModelError(
                "DayOfWeek", "Geçersiz gün.");
        }

        if (workingHour.StartTime >= workingHour.EndTime)
        {
            ModelState.AddModelError(
                "EndTime",
                "Kapanış saati açılış saatinden sonra olmalıdır.");
        }

        bool dayExists = await _context.ClinicWorkingHours
            .AnyAsync(c =>
                c.ClinicId == workingHour.ClinicId &&
                c.DayOfWeek == workingHour.DayOfWeek &&
                c.Id != workingHour.Id);

        if (dayExists)
        {
            ModelState.AddModelError(
                "DayOfWeek",
                "Bu gün için çalışma saati zaten tanımlanmış.");
        }
        bool hasInvalidAvailability =
    await _context.VeterinarianAvailabilities
        .AnyAsync(a =>
            a.DayOfWeek == workingHour.DayOfWeek &&
            (a.StartTime < workingHour.StartTime ||
             a.EndTime > workingHour.EndTime));

        if (hasInvalidAvailability)
        {
            ModelState.AddModelError(
                string.Empty,
                "Mevcut veteriner çalışma saatleri bu aralığın dışına çıkıyor.");
        }
    }
    public ClinicWorkingHoursController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CLINICWORKINGHOURS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.ClinicWorkingHours.ToListAsync());
    }

    // GET: CLINICWORKINGHOURS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicworkinghour = await _context.ClinicWorkingHours
            .FirstOrDefaultAsync(m => m.Id == id);
        if (clinicworkinghour == null)
        {
            return NotFound();
        }

        return View(clinicworkinghour);
    }

    // GET: CLINICWORKINGHOURS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CLINICWORKINGHOURS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
      [Bind("DayOfWeek,StartTime,EndTime")]
    ClinicWorkingHour workingHour)
    {
        var clinic = await _context.Clinics
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync();

        if (clinic == null)
            return BadRequest("Klinik bulunamadı.");

        workingHour.ClinicId = clinic.Id;

        ModelState.Remove("ClinicId");

        await ValidateWorkingHourAsync(workingHour);


        if (ModelState.IsValid)
        {
            _context.Add(workingHour);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        return View(workingHour);
    }

    // GET: CLINICWORKINGHOURS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicworkinghour = await _context.ClinicWorkingHours.FindAsync(id);
        if (clinicworkinghour == null)
        {
            return NotFound();
        }
        return View(clinicworkinghour);
    }

    // POST: CLINICWORKINGHOURS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    int id,
    [Bind("Id,DayOfWeek,StartTime,EndTime")]
    ClinicWorkingHour workingHour)
    {
        if (id != workingHour.Id)
            return NotFound();

        var existingRecord = await _context.ClinicWorkingHours
            .FindAsync(id);

        if (existingRecord == null)
            return NotFound();

        workingHour.ClinicId = existingRecord.ClinicId;

        ModelState.Remove("ClinicId");

        await ValidateWorkingHourAsync(workingHour);
        if (existingRecord.DayOfWeek != workingHour.DayOfWeek)
        {
            bool hasAvailability =
                await _context.VeterinarianAvailabilities
                    .AnyAsync(a =>
                        a.DayOfWeek == existingRecord.DayOfWeek);

            if (hasAvailability)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Eski güne ait veteriner çalışma saatleri bulunduğu için gün değiştirilemez.");
            }
        }

        if (ModelState.IsValid)
        {
            existingRecord.DayOfWeek = workingHour.DayOfWeek;
            existingRecord.StartTime = workingHour.StartTime;
            existingRecord.EndTime = workingHour.EndTime;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(workingHour);
    }

    // GET: CLINICWORKINGHOURS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var clinicworkinghour = await _context.ClinicWorkingHours
            .FirstOrDefaultAsync(m => m.Id == id);
        if (clinicworkinghour == null)
        {
            return NotFound();
        }

        return View(clinicworkinghour);
    }

    // POST: CLINICWORKINGHOURS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var clinicworkinghour = await _context.ClinicWorkingHours.FindAsync(id);
        if (clinicworkinghour != null)
        {
            bool hasAvailability =
    await _context.VeterinarianAvailabilities
        .AnyAsync(a =>
            a.DayOfWeek == clinicworkinghour.DayOfWeek);

            if (hasAvailability)
            {
                TempData["Error"] =
                    "Bu güne ait veteriner çalışma saatleri bulunduğu için kayıt silinemez.";

                return RedirectToAction(nameof(Index));
            }
            _context.ClinicWorkingHours.Remove(clinicworkinghour);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClinicWorkingHourExists(int? id)
    {
        return _context.ClinicWorkingHours.Any(e => e.Id == id);
    }
}
