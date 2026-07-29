using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Invoice_Application.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ClientService> ClientServices { get; set; }

    public virtual DbSet<CreatedInvoiceTable> CreatedInvoiceTables { get; set; }

    public virtual DbSet<InvoiceClientDatum> InvoiceClientData { get; set; }

    public virtual DbSet<MedicalService> MedicalServices { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=TANMAY\\MSSQLSERVER01;Database=INVOICE_APPLICATION;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CLIENT_S__3214EC275549F234");

            entity.HasOne(d => d.MastInvoice).WithMany(p => p.ClientServices).HasConstraintName("FK_CLIENTSERVICES_INVOICE");

            entity.HasOne(d => d.Service).WithMany(p => p.ClientServices).HasConstraintName("FK_CLIENTSERVICES_MEDICALSERVICE");

            entity.HasOne(d => d.User).WithMany(p => p.ClientServices).HasConstraintName("FK_CLIENT_USER_SERVICES");
        });

        modelBuilder.Entity<CreatedInvoiceTable>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__CREATED___0CE91F08CEF4A88E");

            entity.HasOne(d => d.Patient).WithMany(p => p.CreatedInvoiceTables).HasConstraintName("FK_CREATED_INVOICE_PATIENT");

            entity.HasOne(d => d.User).WithMany(p => p.CreatedInvoiceTables).HasConstraintName("FK_CREATED_INVOICE_CLIENT_USER");
        });

        modelBuilder.Entity<InvoiceClientDatum>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PK__INVOICE___1ED67F69041AF828");

            entity.HasOne(d => d.User).WithMany(p => p.InvoiceClientData).HasConstraintName("FK_INVOICE_CLIENT_USER");
        });

        modelBuilder.Entity<MedicalService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MEDICAL___3214EC27DEF30408");
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USER_PRO__F3BEEBFFD8930391");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
