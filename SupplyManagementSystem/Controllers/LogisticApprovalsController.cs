using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "LogisticManager")]
public class LogisticApprovalsController : Controller
{
    private readonly ApplicationDbContext _context;

    public LogisticApprovalsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> PendingVendors()
    {
        var pendingVendors = await _context.Vendors
            .Include(v => v.Company)
            .Include(v => v.BusinessField)
            .Include(v => v.CompanyType)
            .Where(v => v.ApprovedBy == null) // Belum disetujui manager
            .ToListAsync();

        return View(pendingVendors);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveVendor(int id)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null)
        {
            return NotFound();
        }

        vendor.ApprovedBy = User.Identity.Name;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(PendingVendors));
    }
}