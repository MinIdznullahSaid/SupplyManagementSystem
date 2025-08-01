// Models/Company.cs
using Microsoft.AspNetCore.Http; // Tambahkan using directive ini
using System.ComponentModel.DataAnnotations.Schema;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PhotoPath { get; set; }

    [NotMapped] // Tidak akan disimpan di database
    public IFormFile CompanyPhoto { get; set; } // Properti baru untuk file upload

    public DateTime RegistrationDate { get; set; } = DateTime.Now;
    public bool IsApproved { get; set; } = false;
    public string ApprovalStatus { get; set; } = "Pending";
}