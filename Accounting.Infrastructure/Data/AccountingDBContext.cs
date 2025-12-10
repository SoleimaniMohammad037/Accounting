using System;
using System.Collections.Generic;
using Accounting.InfrastructureAcc.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Accounting.InfrastructureAcc.Data;

public partial class AccountingDBContext : DbContext
{
    public AccountingDBContext()
    {
    }

    public AccountingDBContext(DbContextOptions<AccountingDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<TblTransaction> TblTransactions { get; set; }

    public virtual DbSet<TblTransactionType> TblTransactionTypes { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<ViewTransaction> ViewTransactions { get; set; }

    public virtual DbSet<ViewUser> ViewUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=Accounting_DB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId);

            entity.ToTable("tbl_Customer");

            entity.HasIndex(e => e.Email, "UQ_tblCustomerEmail").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "UQ_tblCustomerPhone").IsUnique();

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CustomerImage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Fullname).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.RoleId);

            entity.ToTable("tbl_Roles");

            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("tbl_Transaction");

            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreatedTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.FkcustomerId).HasColumnName("FKCustomerID");
            entity.Property(e => e.FktransactionTypeId).HasColumnName("FKTransactionTypeID");
            entity.Property(e => e.Tax).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.Fkcustomer).WithMany(p => p.TblTransactions)
                .HasForeignKey(d => d.FkcustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbl_Transaction_tbl_Customer");

            entity.HasOne(d => d.FktransactionType).WithMany(p => p.TblTransactions)
                .HasForeignKey(d => d.FktransactionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbl_Transaction_tbl_TransactionType");
        });

        modelBuilder.Entity<TblTransactionType>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PK_TransactionType");

            entity.ToTable("tbl_TransactionType");

            entity.Property(e => e.TypeId)
                .ValueGeneratedNever()
                .HasColumnName("TypeID");
            entity.Property(e => e.TypeName).HasMaxLength(10);
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_tbl_Login");

            entity.ToTable("tbl_Users");

            entity.HasIndex(e => e.Username, "UQ_USERS_USERNAME").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.FkroleId).HasColumnName("FKRoleID");
            entity.Property(e => e.PasswordHashed).HasMaxLength(200);
            entity.Property(e => e.Username).HasMaxLength(40);

            entity.HasOne(d => d.Fkrole).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.FkroleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tbl_Users_tbl_Roles");
        });

        modelBuilder.Entity<ViewTransaction>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Transactions");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CreatedTime).HasColumnType("datetime");
            entity.Property(e => e.CustomerImage)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FkcustomerId).HasColumnName("FKCustomerID");
            entity.Property(e => e.FktransactionTypeId).HasColumnName("FKTransactionTypeID");
            entity.Property(e => e.Fullname).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Tax).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TransactionId).HasColumnName("TransactionID");
            entity.Property(e => e.TypeName).HasMaxLength(10);
        });

        modelBuilder.Entity<ViewUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_Users");

            entity.Property(e => e.FkroleId).HasColumnName("FKRoleID");
            entity.Property(e => e.PasswordHashed).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(100);
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Username).HasMaxLength(40);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
