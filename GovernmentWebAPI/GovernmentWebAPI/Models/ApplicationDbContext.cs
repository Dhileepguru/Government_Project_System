using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Complaint> Complaints { get; set; }

    public virtual DbSet<FundTransaction> FundTransactions { get; set; }

    public virtual DbSet<Officer> Officers { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<Public> Publics { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-MDHQ29H\\SQLEXPRESS;Database=GovDB;Trusted_Connection=True; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__Admin__719FE4E8CCDBC447");

            entity.HasOne(d => d.User).WithOne(p => p.Admin)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Admin__UserID__59063A47");
        });

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasKey(e => e.ComplaintId).HasName("PK__Complain__740D89AF29B24A52");

            entity.Property(e => e.ComplaintStatus).HasDefaultValue("Pending");
            entity.Property(e => e.RaisedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Project).WithMany(p => p.Complaints).HasConstraintName("FK__Complaint__Proje__6477ECF3");

            entity.HasOne(d => d.Public).WithMany(p => p.Complaints).HasConstraintName("FK__Complaint__Publi__656C112C");
        });

        modelBuilder.Entity<FundTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__FundTran__55433A4B9A65E0D4");

            entity.Property(e => e.TransactionDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Admin).WithMany(p => p.FundTransactions).HasConstraintName("FK__FundTrans__Admin__6A30C649");

            entity.HasOne(d => d.Project).WithMany(p => p.FundTransactions).HasConstraintName("FK__FundTrans__Proje__693CA210");
        });

        modelBuilder.Entity<Officer>(entity =>
        {
            entity.HasKey(e => e.OfficerId).HasName("PK__Officer__2E65579A14CFFA4D");

            entity.HasOne(d => d.User).WithOne(p => p.Officer)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Officer__UserID__5535A963");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__Project__761ABED0F99C629C");

            entity.Property(e => e.FundSpent).HasDefaultValue(0m);
            entity.Property(e => e.ProgressPercentage).HasDefaultValue(0);
            entity.Property(e => e.ProjectStatus).HasDefaultValue("Ongoing");

            entity.HasOne(d => d.Admin).WithMany(p => p.Projects).HasConstraintName("FK__Project__AdminID__5FB337D6");

            entity.HasOne(d => d.Officer).WithMany(p => p.Projects).HasConstraintName("FK__Project__Officer__5EBF139D");
        });

        modelBuilder.Entity<Public>(entity =>
        {
            entity.HasKey(e => e.PublicId).HasName("PK__Public__87F1F3F8E2324770");

            entity.Property(e => e.AadharNo).IsFixedLength();

            entity.HasOne(d => d.User).WithOne(p => p.Public)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Public__UserID__5165187F");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC65132E23");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
