
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Authorize(Roles = "Member")]
public class PetsController : Controller
{
    private readonly ApplicationDbContext _context;
    private string CurrentUserId =>
    User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public PetsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PETS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Pets
     .Where(p => p.OwnerId == CurrentUserId)
     .ToListAsync());
    }

    // GET: PETS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(m =>
    m.Id == id && m.OwnerId == CurrentUserId);
        if (pet == null)
        {
            return NotFound();
        }

        return View(pet);
    }

    // GET: PETS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PETS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Species,Breed,BirthDate,Weight")] Pet pet)
    {
        pet.OwnerId = CurrentUserId;
        pet.IsActive = true;

        ModelState.Remove(nameof(Pet.OwnerId));
        ModelState.Remove(nameof(Pet.Owner));

        if (pet.BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError("BirthDate",
                "Doğum tarihi gelecekte olamaz.");
        }
        if (ModelState.IsValid)
        {
            _context.Add(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pet);
    }

    // GET: PETS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets
     .FirstOrDefaultAsync(p =>
         p.Id == id && p.OwnerId == CurrentUserId);
        if (pet == null)
        {
            return NotFound();
        }
        return View(pet);
    }

    // POST: PETS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Species,Breed,BirthDate,Weight")] Pet pet)
    {
        if (id != pet.Id)
        {
            return NotFound();
        }
        var existingPet = await _context.Pets
    .FirstOrDefaultAsync(p =>
        p.Id == id && p.OwnerId == CurrentUserId);

        if (existingPet == null)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(Pet.OwnerId));
        ModelState.Remove(nameof(Pet.Owner));

        if (pet.BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError("BirthDate",
                "Doğum tarihi gelecekte olamaz.");
        }
        if (ModelState.IsValid)
        {
            try
            {
                existingPet.Name = pet.Name;
                existingPet.Species = pet.Species;
                existingPet.Breed = pet.Breed;
                existingPet.BirthDate = pet.BirthDate;
                existingPet.Weight = pet.Weight;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PetExists(pet.Id))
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
        return View(pet);
    }

    // GET: PETS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(m =>
    m.Id == id && m.OwnerId == CurrentUserId);
        if (pet == null)
        {
            return NotFound();
        }

        return View(pet);
    }

    // POST: PETS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var pet = await _context.Pets
      .FirstOrDefaultAsync(p =>
          p.Id == id && p.OwnerId == CurrentUserId);

        if (pet == null)
        {
            return NotFound();
        }

        pet.IsActive = false;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PetExists(int? id)
    {
        return _context.Pets.Any(e =>
    e.Id == id && e.OwnerId == CurrentUserId);
    }
}
