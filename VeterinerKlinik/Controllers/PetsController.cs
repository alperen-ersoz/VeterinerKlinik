
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinik.Models;
using VeterinerKlinik.Data;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using VeterinerKlinik.ViewModels;

[Authorize(Roles = "Member")]
public class PetsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private string CurrentUserId =>
    User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    public PetsController(
       ApplicationDbContext context,
       IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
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
    public async Task<IActionResult> Create(
    [Bind("Name,Species,Breed,BirthDate,Weight")] Pet pet,
    IFormFile? photo)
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
            pet.PhotoPath = await SavePhotoAsync(photo);

            if (!ModelState.IsValid)
            {
                return View(pet);
            }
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
    public async Task<IActionResult> Edit(
    int? id,
    [Bind("Id,Name,Species,Breed,BirthDate,Weight")] Pet pet,
    IFormFile? photo)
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
                if (photo != null)
                {
                    var newPhotoPath = await SavePhotoAsync(photo);

                    if (!ModelState.IsValid)
                    {
                        return View(pet);
                    }

                    existingPet.PhotoPath = newPhotoPath;
                }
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

    [HttpGet]
    public async Task<IActionResult> Photo(int id)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == id && p.OwnerId == CurrentUserId);

        if (pet == null || string.IsNullOrEmpty(pet.PhotoPath))
        {
            return NotFound();
        }

        var fileName = Path.GetFileName(pet.PhotoPath);

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "Uploads", "Pets", fileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        var contentType = Path.GetExtension(fileName)
            .ToLowerInvariant() == ".png"
            ? "image/png"
            : "image/jpeg";

        return PhysicalFile(filePath, contentType);
    }
    private async Task<string?> SavePhotoAsync(IFormFile? photo)
    {
        if (photo == null)
        {
            return null;
        }

        if (photo.Length == 0 || photo.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError("Photo",
                "Fotoğraf boyutu 2 MB'ı aşamaz ve dosya boş olamaz.");

            return null;
        }

        var extension = Path.GetExtension(photo.FileName)
            .ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png")
        {
            ModelState.AddModelError("Photo",
                "Yalnızca JPEG ve PNG dosyaları yüklenebilir.");

            return null;
        }

        using var inputStream = photo.OpenReadStream();
        var header = new byte[8];

        if (photo.Length < header.Length)
        {
            ModelState.AddModelError("Photo",
                "Geçersiz fotoğraf dosyası.");
            return null;
        }

        await inputStream.ReadExactlyAsync(header);

        bool isJpeg = header[0] == 0xFF &&
                      header[1] == 0xD8 &&
                      header[2] == 0xFF;

        bool isPng = header.SequenceEqual(new byte[]
        {
    0x89, 0x50, 0x4E, 0x47,
    0x0D, 0x0A, 0x1A, 0x0A
        });

        bool validFormat = extension == ".png"
            ? isPng
            : isJpeg;

        if (!validFormat)
        {
            ModelState.AddModelError("Photo",
                "Dosya içeriği fotoğraf formatıyla uyuşmuyor.");
            return null;
        }
        var folder = Path.Combine(
            _environment.ContentRootPath, "Uploads", "Pets");

        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid().ToString() + extension;

        var filePath = Path.Combine(folder, fileName);

        using var stream = new FileStream(
            filePath, FileMode.CreateNew);

        await photo.CopyToAsync(stream);

        return fileName;
    }
    private bool PetExists(int? id)
    {
        return _context.Pets.Any(e =>
    e.Id == id && e.OwnerId == CurrentUserId);
    }
    [HttpGet]
    public async Task<IActionResult> HealthHistory(int id)
    {
        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == id &&
                p.OwnerId == CurrentUserId);

        if (pet == null)
            return NotFound();

        var model = new PetHealthHistoryViewModel
        {
            PetId = pet.Id,
            PetName = pet.Name,

            Appointments = await _context.Appointments
                .Where(a =>
                    a.PetId == id &&
                    a.Status == AppointmentStatus.Completed)
                .Include(a => a.Service)
                .Include(a => a.Veterinarian)
                    .ThenInclude(v => v.User)
                .OrderByDescending(a => a.StartDateTime)
                .ToListAsync(),

            Vaccinations = await _context.VaccinationRecords
                .Where(v => v.PetId == id)
                .OrderByDescending(v => v.VaccinationDate)
                .ToListAsync()
        };

        return View(model);
    }
}
