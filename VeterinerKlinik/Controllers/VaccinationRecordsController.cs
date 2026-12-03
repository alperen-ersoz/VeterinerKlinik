
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin,Veterinarian")]
public class VaccinationRecordsController : Controller
{
    private readonly ApplicationDbContext _context;
    private string CurrentUserId =>
    User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public VaccinationRecordsController(ApplicationDbContext context)
    {
        _context = context;

    }
    private IQueryable<Pet> GetAuthorizedPets()
    {
        var query = _context.Pets.AsQueryable();

        if (User.IsInRole("Admin"))
            return query;

        return query.Where(p =>
            _context.Appointments.Any(a =>
                a.PetId == p.Id &&
                a.Veterinarian.UserId == CurrentUserId &&
                a.Veterinarian.IsActive &&
                (a.Status == AppointmentStatus.Approved ||
                 a.Status == AppointmentStatus.Completed)));

    }

    private IQueryable<VaccinationRecord> GetAuthorizedRecords()
    {
        return _context.VaccinationRecords
            .Include(v => v.Pet)
            .Where(v => GetAuthorizedPets()
                .Any(p => p.Id == v.PetId));
    }
    private async Task LoadPetsAsync(int? selectedPetId = null)
    {
        var pets = await GetAuthorizedPets()
            .Where(p => p.IsActive)
            .Select(p => new
            {
                p.Id,
                DisplayName = p.Name + " - " +
                    p.Owner.FirstName + " " +
                    p.Owner.LastName
            })
            .ToListAsync();

        ViewBag.PetId = new SelectList(
            pets, "Id", "DisplayName", selectedPetId);
    }

    private void ValidateVaccinationDates(
    VaccinationRecord record)
    {
        if (record.VaccinationDate > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                "VaccinationDate",
                "Aşı uygulama tarihi gelecekte olamaz.");
        }

        if (record.NextDoseDate.HasValue &&
            record.NextDoseDate.Value <= record.VaccinationDate)
        {
            ModelState.AddModelError(
                "NextDoseDate",
                "Sonraki doz tarihi uygulama tarihinden sonra olmalıdır.");
        }
    }

    // GET: VACCINATIONRECORDS
    public async Task<IActionResult> Index()    
    {
        return View(await GetAuthorizedRecords()
     .OrderByDescending(v => v.VaccinationDate)
     .ToListAsync());
    }

    // GET: VACCINATIONRECORDS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vaccinationrecord = await GetAuthorizedRecords()
        .FirstOrDefaultAsync(m => m.Id == id);
        if (vaccinationrecord == null)
        {
            return NotFound();
        }

        return View(vaccinationrecord);
    }

    // GET: VACCINATIONRECORDS/Create
    public async Task<IActionResult> Create()
    {
        await LoadPetsAsync();

        return View(new VaccinationRecord
        {
            VaccinationDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    // POST: VACCINATIONRECORDS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
      [Bind("PetId,VaccineName,VaccinationDate,NextDoseDate")]
    VaccinationRecord vaccinationrecord)
    {
        ModelState.Remove("Pet");

        bool isAuthorized = await GetAuthorizedPets()
            .AnyAsync(p =>
                p.Id == vaccinationrecord.PetId &&
                p.IsActive);

        if (!isAuthorized)
            return NotFound();

        ValidateVaccinationDates(vaccinationrecord);

        if (ModelState.IsValid)
        {
            _context.Add(vaccinationrecord);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await LoadPetsAsync(vaccinationrecord.PetId);

        return View(vaccinationrecord);
    }

    // GET: VACCINATIONRECORDS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vaccinationrecord = await GetAuthorizedRecords()
     .FirstOrDefaultAsync(m => m.Id == id);
        if (vaccinationrecord == null)
        {
            return NotFound();
        }
        ViewBag.PetName = vaccinationrecord.Pet.Name;
        return View(vaccinationrecord);
    }

    // POST: VACCINATIONRECORDS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    int? id,
    [Bind("Id,VaccineName,VaccinationDate,NextDoseDate")]
    VaccinationRecord vaccinationrecord)
    {
        if (id != vaccinationrecord.Id)
            return NotFound();

        var existingRecord = await GetAuthorizedRecords()
            .FirstOrDefaultAsync(v => v.Id == id);

        if (existingRecord == null)
            return NotFound();

        ModelState.Remove("Pet");
        ModelState.Remove("PetId");

        ValidateVaccinationDates(vaccinationrecord);

        if (ModelState.IsValid)
        {
            existingRecord.VaccineName =
                vaccinationrecord.VaccineName;

            existingRecord.VaccinationDate =
                vaccinationrecord.VaccinationDate;

            existingRecord.NextDoseDate =
                vaccinationrecord.NextDoseDate;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.PetName = existingRecord.Pet.Name;

        return View(vaccinationrecord);
    }

    // GET: VACCINATIONRECORDS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var vaccinationrecord = await GetAuthorizedRecords()
     .FirstOrDefaultAsync(m => m.Id == id);
        if (vaccinationrecord == null)
        {
            return NotFound();
        }

        return View(vaccinationrecord);
    }

    // POST: VACCINATIONRECORDS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var vaccinationrecord = await GetAuthorizedRecords()
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vaccinationrecord == null)
            return NotFound();

        _context.VaccinationRecords.Remove(vaccinationrecord);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool VaccinationRecordExists(int? id)
    {
        return _context.VaccinationRecords.Any(e => e.Id == id);
    }
}
