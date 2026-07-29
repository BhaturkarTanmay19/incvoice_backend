using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

[Table("INVOICE_CLIENT_DATA")]
public partial class InvoiceClientDatum
{
    [Key]
    [Column("CLIENT_ID")]
    public int ClientId { get; set; }

    [Column("PATIENT_ID")]
    [StringLength(50)]
    public string? PatientId { get; set; }

    [Column("PATIENT_NAME")]
    [StringLength(100)]
    public string? PatientName { get; set; }

    [Column("AGE")]
    public int? Age { get; set; }

    [Column("GENDER")]
    [StringLength(10)]
    public string? Gender { get; set; }

    [Column("DATE_OF_BIRTH")]
    public DateOnly? DateOfBirth { get; set; }

    [Column("CONTACT_NUMBER")]
    [StringLength(20)]
    public string? ContactNumber { get; set; }

    [Column("EMAIL")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Column("ADDRESS")]
    [StringLength(200)]
    public string? Address { get; set; }

    [Column("CITY")]
    [StringLength(100)]
    public string? City { get; set; }

    [Column("POSTAL_CODE")]
    [StringLength(20)]
    public string? PostalCode { get; set; }

    [Column("INSURANCE_PROVIDER")]
    [StringLength(100)]
    public string? InsuranceProvider { get; set; }

    [Column("INSURANCE_POLICY_NUMBER")]
    [StringLength(50)]
    public string? InsurancePolicyNumber { get; set; }

    [Column("MEDICAL_HISTORY")]
    public string? MedicalHistory { get; set; }

    [Column("ALLERGIES")]
    public string? Allergies { get; set; }

    [Column("EMERGENCY_CONTACT_NAME")]
    [StringLength(100)]
    public string? EmergencyContactName { get; set; }

    [Column("EMERGENCY_CONTACT_NUMBER")]
    public long? EmergencyContactNumber { get; set; }

    [Column("REGISTRATION_DATE")]
    public DateOnly? RegistrationDate { get; set; }

    [Column("STATUS")]
    [StringLength(20)]
    public string? Status { get; set; }

    [Column("USERID")]
    public int? Userid { get; set; }

    [InverseProperty("Patient")]
    public virtual ICollection<CreatedInvoiceTable> CreatedInvoiceTables { get; set; } = new List<CreatedInvoiceTable>();

    [ForeignKey("Userid")]
    [InverseProperty("InvoiceClientData")]
    public virtual UserProfile? User { get; set; }
}
