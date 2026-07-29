using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

[Table("CLIENT_SERVICES")]
public partial class ClientService
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("SERVICE_ID")]
    public int? ServiceId { get; set; }

    [Column("SERVICE_QUANTITY")]
    public int? ServiceQuantity { get; set; }

    [Column("SERVICE_DATE", TypeName = "datetime")]
    public DateTime? ServiceDate { get; set; }

    [Column("SERVICE_DURATION")]
    public int? ServiceDuration { get; set; }

    [Column("MAST_INVOICE_ID")]
    public int? MastInvoiceId { get; set; }

    [Column("USERID")]
    public int? Userid { get; set; }

    [ForeignKey("MastInvoiceId")]
    [InverseProperty("ClientServices")]
    public virtual CreatedInvoiceTable? MastInvoice { get; set; }

    [ForeignKey("ServiceId")]
    [InverseProperty("ClientServices")]
    public virtual MedicalService? Service { get; set; }

    [ForeignKey("Userid")]
    [InverseProperty("ClientServices")]
    public virtual UserProfile? User { get; set; }
}
