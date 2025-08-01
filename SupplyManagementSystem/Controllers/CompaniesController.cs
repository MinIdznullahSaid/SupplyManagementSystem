using Microsoft.AspNetCore.Mvc;

public class CompaniesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _hostEnvironment;

    public CompaniesController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
    {
        _context = context;
        _hostEnvironment = hostEnvironment;
    }

    // GET: Companies/Create
    public IActionResult Register()
    {
        return View();
    }

    // POST: Companies/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([Bind("Name,Email,PhoneNumber,CompanyPhoto")] Company company)
    {
        if (ModelState.IsValid)
        {
            // Handle file upload
            if (company.CompanyPhoto != null)
            {
                string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads");
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + company.CompanyPhoto.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                Directory.CreateDirectory(uploadsFolder);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await company.CompanyPhoto.CopyToAsync(fileStream);
                }

                company.PhotoPath = uniqueFileName;
            }

            _context.Add(company);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(RegistrationSuccess));
        }
        return View(company);
    }

    public IActionResult RegistrationSuccess()
    {
        return View();
    }
}