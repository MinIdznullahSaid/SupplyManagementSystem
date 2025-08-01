// Models/Vendor.cs
using System;

namespace SupplyManagementSystem.Models
{
    public class Vendor
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public int BusinessFieldId { get; set; }
        public BusinessField BusinessField { get; set; }
        public int CompanyTypeId { get; set; }
        public CompanyType CompanyType { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string ApprovedBy { get; set; }
    }
}