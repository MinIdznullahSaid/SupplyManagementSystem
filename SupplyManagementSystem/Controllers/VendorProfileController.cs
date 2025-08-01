using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplyManagementSystem.Models;
using SupplyManagementSystem.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SupplyManagementSystem.Controllers
{
    [Authorize]
    public class VendorProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VendorProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> CompleteProfile()
        {
            var userEmail = User.Identity.Name;
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Email == userEmail && c.IsApproved);

            if (company == null)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            var viewModel = new VendorProfileViewModel
            {
                CompanyId = company.Id,
                BusinessFields = await _context.BusinessFields.ToListAsync(),
                CompanyTypes = await _context.CompanyTypes.ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteProfile(VendorProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var vendor = new Vendor
                {
                    CompanyId = model.CompanyId,
                    BusinessFieldId = model.BusinessFieldId,
                    CompanyTypeId = model.CompanyTypeId,
                    ApprovalDate = DateTime.Now
                };

                _context.Vendors.Add(vendor);
                await _context.SaveChangesAsync();

                return RedirectToAction("ProfileCompleted");
            }

            // Reload dropdown data jika validasi gagal
            model.BusinessFields = await _context.BusinessFields.ToListAsync();
            model.CompanyTypes = await _context.CompanyTypes.ToListAsync();
            return View(model);
        }

        public IActionResult ProfileCompleted()
        {
            return View();
        }
    }
}