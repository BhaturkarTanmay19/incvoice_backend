using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

[Table("USER_PROFILE")]
public partial class UserProfile
{
    [Key]
    [Column("USER_ID")]
    public int UserId { get; set; }

    [Column("CLINIC_NAME")]
    [StringLength(150)]
    public string ClinicName { get; set; } = null!;

    [Column("LICENSE_NUMBER")]
    [StringLength(50)]
    public string LicenseNumber { get; set; } = null!;

    [Column("DOCTOR_NAME")]
    [StringLength(100)]
    public string DoctorName { get; set; } = null!;

    [Column("SPECIALIZATION")]
    [StringLength(100)]
    public string? Specialization { get; set; }

    [Column("CONTACT_NUMBER")]
    [StringLength(30)]
    public string? ContactNumber { get; set; }

    [Column("EMAIL")]
    [StringLength(150)]
    public string? Email { get; set; }

    [Column("ADDRESS_LINE")]
    [StringLength(200)]
    public string? AddressLine { get; set; }

    [Column("CITY")]
    [StringLength(100)]
    public string? City { get; set; }

    [Column("BANK_NAME")]
    [StringLength(100)]
    public string? BankName { get; set; }

    [Column("ACCOUNT_NUMBER")]
    [StringLength(50)]
    public string? AccountNumber { get; set; }

    [Column("CREATED_AT")]
    public DateTime? CreatedAt { get; set; }

    [Column("UPDATED_AT")]
    public DateTime? UpdatedAt { get; set; }

    [Column("PASSWORD_HASH")]
    [StringLength(255)]
    public string? PasswordHash { get; set; }

    [Column("USERNAME")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Username { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<ClientService> ClientServices { get; set; } = new List<ClientService>();

    [InverseProperty("User")]
    public virtual ICollection<CreatedInvoiceTable> CreatedInvoiceTables { get; set; } = new List<CreatedInvoiceTable>();

    [InverseProperty("User")]
    public virtual ICollection<InvoiceClientDatum> InvoiceClientData { get; set; } = new List<InvoiceClientDatum>();
}
