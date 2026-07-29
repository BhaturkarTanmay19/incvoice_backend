using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

[Table("MEDICAL_SERVICE")]
public partial class MedicalService
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("SERVICE_ID")]
    [StringLength(20)]
    [Unicode(false)]
    public string ServiceId { get; set; } = null!;

    [Column("SERVICE_CODE")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ServiceCode { get; set; }

    [Column("SERVICE_NAME")]
    [StringLength(50)]
    [Unicode(false)]
    public string? ServiceName { get; set; }

    [Column("DESCRIPTION")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("UNIT_PRICE", TypeName = "decimal(10, 2)")]
    public decimal? UnitPrice { get; set; }

    [Column("SERVICE_DATE", TypeName = "datetime")]
    public DateTime? ServiceDate { get; set; }

    [InverseProperty("Service")]
    public virtual ICollection<ClientService> ClientServices { get; set; } = new List<ClientService>();
}
