
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using VeterinerKlinik.ViewModels;

[Authorize(Roles = "Admin")]
public class VeterinariansController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinariansController(
     ApplicationDbContext context,
     UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: VETERINARIANS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Veterinarians
            .Include(v => v.User)
            .ToListAsync());
    }

    // GET: VETERINARIANS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarian = await _context.Veterinarians
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinarian == null)
        {
            return NotFound();
        }

        return View(veterinarian);
    }

    // GET: VETERINARIANS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VETERINARIANS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinarianCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            UserName = model.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Veterinarian");

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();

            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var veterinarian = new Veterinarian
        {
            UserId = user.Id,
            Specialty = model.Specialty,
            Biography = model.Biography,
            IsActive = model.IsActive
        };

        _context.Veterinarians.Add(veterinarian);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: VETERINARIANS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarian = await _context.Veterinarians.FindAsync(id);
        if (veterinarian == null)
        {
            return NotFound();
        }
        return View(veterinarian);
    }

    // POST: VETERINARIANS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Specialty,Biography,IsActive")] Veterinarian veterinarian)
    {
        if (id != veterinarian.Id)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(Veterinarian.User));
        ModelState.Remove(nameof(Veterinarian.UserId));
        if (ModelState.IsValid)
        {
            try
            {
                var existingVeterinarian = await _context.Veterinarians.FindAsync(id);

                if (existingVeterinarian == null)
                {
                    return NotFound();
                }

                existingVeterinarian.Specialty = veterinarian.Specialty;
                existingVeterinarian.Biography = veterinarian.Biography;
                existingVeterinarian.IsActive = veterinarian.IsActive;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeterinarianExists(veterinarian.Id))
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
        return View(veterinarian);
    }

    // GET: VETERINARIANS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinarian = await _context.Veterinarians
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinarian == null)
        {
            return NotFound();
        }

        return View(veterinarian);
    }

    // POST: VETERINARIANS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var veterinarian = await _context.Veterinarians.FindAsync(id);
        if (veterinarian != null)
        {
            veterinarian.IsActive = false;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ManageServices(int id)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
        {
            return NotFound();
        }

        var model = new VeterinarianServicesViewModel
        {
            VeterinarianId = veterinarian.Id,

            VeterinarianName =
                $"{veterinarian.User.FirstName} {veterinarian.User.LastName}",

            AvailableServices = await _context.Services
                .Where(s => s.IsActive)
                .ToListAsync(),

            SelectedServiceIds = await _context.VeterinarianServices
                .Where(vs => vs.VeterinarianId == id)
                .Select(vs => vs.ServiceId)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManageServices(
    int veterinarianId, List<int>? selectedServiceIds)
    {
        if (!await _context.Veterinarians
            .AnyAsync(v => v.Id == veterinarianId))
        {
            return NotFound();
        }

        var selectedIds = (selectedServiceIds ?? new List<int>())
            .Distinct()
            .ToList();

        var validIds = await _context.Services
            .Where(s => s.IsActive && selectedIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        if (validIds.Count != selectedIds.Count)
        {
            return BadRequest("Geçersiz hizmet seçimi.");
        }

        var existingServices = await _context.VeterinarianServices
            .Where(vs => vs.VeterinarianId == veterinarianId)
            .ToListAsync();

        _context.VeterinarianServices.RemoveRange(
            existingServices.Where(vs => !validIds.Contains(vs.ServiceId)));

        foreach (var serviceId in validIds)
        {
            if (!existingServices.Any(vs => vs.ServiceId == serviceId))
            {
                _context.VeterinarianServices.Add(new VeterinarianService
                {
                    VeterinarianId = veterinarianId,
                    ServiceId = serviceId
                });
            }
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool VeterinarianExists(int? id)
    {
        return _context.Veterinarians.Any(e => e.Id == id);
    }
}
