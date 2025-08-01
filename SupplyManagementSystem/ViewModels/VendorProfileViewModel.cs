// ViewModels/VendorProfileViewModel.cs
using SupplyManagementSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SupplyManagementSystem.ViewModels
{
    public class VendorProfileViewModel
    {
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Bidang usaha harus dipilih")]
        [Display(Name = "Bidang Usaha")]
        public int BusinessFieldId { get; set; }

        [Required(ErrorMessage = "Jenis perusahaan harus dipilih")]
        [Display(Name = "Jenis Perusahaan")]
        public int CompanyTypeId { get; set; }

        public List<BusinessField> BusinessFields { get; set; }
        public List<CompanyType> CompanyTypes { get; set; }
    }
}