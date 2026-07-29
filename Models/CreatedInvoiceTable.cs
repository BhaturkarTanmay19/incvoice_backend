using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

[Table("CREATED_INVOICE_TABLE")]
public partial class CreatedInvoiceTable
{
    [Key]
    [Column("INVOICE_ID")]
    public int InvoiceId { get; set; }

    [Column("INVOICE_NUMBER")]
    [StringLength(30)]
    [Unicode(false)]
    public string? InvoiceNumber { get; set; }

    [Column("INVOICE_DATE", TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [Column("DUE_DATE", TypeName = "datetime")]
    public DateTime? DueDate { get; set; }

    [Column("PATIENT_ID")]
    public int? PatientId { get; set; }

    [Column("SERVICE_SUB_TOTAL", TypeName = "decimal(18, 2)")]
    public decimal? ServiceSubTotal { get; set; }

    [Column("SERVICE_TAX", TypeName = "decimal(18, 2)")]
    public decimal? ServiceTax { get; set; }

    [Column("SERVICE_DISCOUNT", TypeName = "decimal(18, 2)")]
    public decimal? ServiceDiscount { get; set; }

    [Column("SERVICE_TOTAL", TypeName = "decimal(18, 2)")]
    public decimal? ServiceTotal { get; set; }

    [Column("USERID")]
    public int? Userid { get; set; }

    [InverseProperty("MastInvoice")]
    public virtual ICollection<ClientService> ClientServices { get; set; } = new List<ClientService>();

    [ForeignKey("PatientId")]
    [InverseProperty("CreatedInvoiceTables")]
    public virtual InvoiceClientDatum? Patient { get; set; }

    [ForeignKey("Userid")]
    [InverseProperty("CreatedInvoiceTables")]
    public virtual UserProfile? User { get; set; }
}
