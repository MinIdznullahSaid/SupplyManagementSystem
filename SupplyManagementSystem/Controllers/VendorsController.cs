using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class VendorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public VendorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Pending approvals
    public async Task<IActionResult> PendingApprovals()
    {
        var pendingCompanies = await _context.Companies
            .Where(c => c.ApprovalStatus == "Pending")
            .ToListAsync();

        return View(pendingCompanies);
    }

    // POST: Approve company
    [HttpPost]
    public async Task<IActionResult> Approve(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }

        company.IsApproved = true;
        company.ApprovalStatus = "Approved";
        await _context.SaveChangesAsync();

        // Notify logistic manager for final approval
        return RedirectToAction(nameof(PendingApprovals));
    }

    // POST: Reject company
    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }

        company.IsApproved = false;
        company.ApprovalStatus = "Rejected";
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(PendingApprovals));
    }
}