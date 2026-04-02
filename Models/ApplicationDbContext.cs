using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Milk1.Models;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Credit> Credits { get; set; }

    public virtual DbSet<CreditPayment1> CreditPayments { get; set; }

    public virtual DbSet<Creditpayment> Creditpayments { get; set; }

    public virtual DbSet<Salary> Salaries { get; set; }

    public virtual DbSet<View1> View1s { get; set; }

    public virtual DbSet<Бюджет> Бюджетs { get; set; }

    public virtual DbSet<ГотоваяПродукция> ГотоваяПродукцияs { get; set; }

    public virtual DbSet<Должности> Должностиs { get; set; }

    public virtual DbSet<ЕдиницыИзмерения> ЕдиницыИзмеренияs { get; set; }

    public virtual DbSet<ЗакупкаСырья> ЗакупкаСырьяs { get; set; }

    public virtual DbSet<Ингредиенты> Ингредиентыs { get; set; }

    public virtual DbSet<ПродажаПродукции> ПродажаПродукцииs { get; set; }

    public virtual DbSet<ПроизводствоПродукции> ПроизводствоПродукцииs { get; set; }

    public virtual DbSet<Роли> Ролиs { get; set; }

    public virtual DbSet<Сотрудники> Сотрудникиs { get; set; }

    public virtual DbSet<Сырьё> Сырьёs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-440VLAP;Database=milk;User Id=temirova;Password=123456;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Credit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__credit__3213E83F65C97BF7");

            entity.ToTable("credit");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.AnnualRate)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("annual_rate");
            entity.Property(e => e.PenaltyRate)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("penalty_rate");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Years).HasColumnName("years");
        });

        modelBuilder.Entity<CreditPayment1>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__CreditPa__9B556A58CAB71662");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.FinalAmount).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.InterestAmount).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PenaltyAmount).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PrincipalAmount).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RemainingPrincipal).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.TotalPayment).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<Creditpayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__creditpa__3213E83F26AD15C9");

            entity.ToTable("creditpayment");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreditId).HasColumnName("credit_id");
            entity.Property(e => e.DaysOverdue).HasColumnName("days_overdue");
            entity.Property(e => e.FinalAmount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("final_amount");
            entity.Property(e => e.InterestPart)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("interest_part");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.PenaltyAmount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("penalty_amount");
            entity.Property(e => e.PrincipalPart)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("principal_part");
            entity.Property(e => e.RemainingPrincipal)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("remaining_principal");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("total_amount");

            entity.HasOne(d => d.Credit).WithMany(p => p.Creditpayments)
                .HasForeignKey(d => d.CreditId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_creditpayment_credit");
        });

        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Salary__3214EC27F248A146");

            entity.ToTable("Salary");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Bonus).HasColumnName("bonus");
            entity.Property(e => e.IdSotr).HasColumnName("ID_sotr");
            entity.Property(e => e.Month).HasColumnName("month");
            entity.Property(e => e.QuaProdajaProdukcii).HasColumnName("qua_prodaja_produkcii");
            entity.Property(e => e.QuaProizvodstvoProdukcii).HasColumnName("qua_proizvodstvo_produkcii");
            entity.Property(e => e.QuaZakupkaSyrya).HasColumnName("qua_zakupka_syrya");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TotalQua).HasColumnName("total_qua");
            entity.Property(e => e.TotalSalary).HasColumnName("total_salary");
            entity.Property(e => e.Year).HasColumnName("year");

            entity.HasOne(d => d.IdSotrNavigation).WithMany(p => p.Salaries)
                .HasForeignKey(d => d.IdSotr)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salary_Сотрудники");
        });

        modelBuilder.Entity<View1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_1");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.КолВоЗакупокЗаПериод).HasColumnName("Кол-во закупок за период");
            entity.Property(e => e.Фио)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ФИО");
        });

        modelBuilder.Entity<Бюджет>(entity =>
        {
            entity.ToTable("Бюджет");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Процент).HasColumnName("процент");
            entity.Property(e => e.СуммаБюджета).HasColumnName("сумма бюджета");
        });

        modelBuilder.Entity<ГотоваяПродукция>(entity =>
        {
            entity.ToTable("Готовая продукция");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ЕдиницаИзмерения1).HasColumnName("единица измерения1");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Наименование)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("наименование");
            entity.Property(e => e.Сумма).HasColumnName("сумма");

            entity.HasOne(d => d.ЕдиницаИзмерения1Navigation).WithMany(p => p.ГотоваяПродукцияs)
                .HasForeignKey(d => d.ЕдиницаИзмерения1)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Готовая продукция_Единицы измерения");
        });

        modelBuilder.Entity<Должности>(entity =>
        {
            entity.ToTable("Должности");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Должность)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("должность");
        });

        modelBuilder.Entity<ЕдиницыИзмерения>(entity =>
        {
            entity.ToTable("Единицы измерения");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Наименование)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("наименование");
        });

        modelBuilder.Entity<ЗакупкаСырья>(entity =>
        {
            entity.ToTable("Закупка сырья");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Дата).HasColumnName("дата");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Сотрудник).HasColumnName("сотрудник");
            entity.Property(e => e.Сумма).HasColumnName("сумма");
            entity.Property(e => e.Сырье).HasColumnName("сырье");

            entity.HasOne(d => d.СотрудникNavigation).WithMany(p => p.ЗакупкаСырьяs)
                .HasForeignKey(d => d.Сотрудник)
                .HasConstraintName("FK_Закупка сырья_Сотрудники");

            entity.HasOne(d => d.СырьеNavigation).WithMany(p => p.ЗакупкаСырьяs)
                .HasForeignKey(d => d.Сырье)
                .HasConstraintName("FK_Закупка сырья_Сырьё");
        });

        modelBuilder.Entity<Ингредиенты>(entity =>
        {
            entity.ToTable("Ингредиенты");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Продукция).HasColumnName("продукция");
            entity.Property(e => e.Сырье).HasColumnName("сырье");

            entity.HasOne(d => d.ПродукцияNavigation).WithMany(p => p.Ингредиентыs)
                .HasForeignKey(d => d.Продукция)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Ингредиенты_Готовая продукция");

            entity.HasOne(d => d.СырьеNavigation).WithMany(p => p.Ингредиентыs)
                .HasForeignKey(d => d.Сырье)
                .HasConstraintName("FK_Ингредиенты_Сырьё");
        });

        modelBuilder.Entity<ПродажаПродукции>(entity =>
        {
            entity.ToTable("Продажа продукции", tb => tb.HasTrigger("trg_UpdateAfterSale1"));

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Дата).HasColumnName("дата");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Продукция).HasColumnName("продукция");
            entity.Property(e => e.Сотрудник).HasColumnName("сотрудник");
            entity.Property(e => e.Сумма).HasColumnName("сумма");

            entity.HasOne(d => d.ПродукцияNavigation).WithMany(p => p.ПродажаПродукцииs)
                .HasForeignKey(d => d.Продукция)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Продажа продукции_Готовая продукция1");

            entity.HasOne(d => d.СотрудникNavigation).WithMany(p => p.ПродажаПродукцииs)
                .HasForeignKey(d => d.Сотрудник)
                .HasConstraintName("FK_Продажа продукции_Сотрудники");
        });

        modelBuilder.Entity<ПроизводствоПродукции>(entity =>
        {
            entity.ToTable("Производство продукции");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Дата).HasColumnName("дата");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Продукция).HasColumnName("продукция");
            entity.Property(e => e.Сотрудник).HasColumnName("сотрудник");

            entity.HasOne(d => d.ПродукцияNavigation).WithMany(p => p.ПроизводствоПродукцииs)
                .HasForeignKey(d => d.Продукция)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Производство продукции_Готовая продукция");

            entity.HasOne(d => d.СотрудникNavigation).WithMany(p => p.ПроизводствоПродукцииs)
                .HasForeignKey(d => d.Сотрудник)
                .HasConstraintName("FK_Производство продукции_Сотрудники");
        });

        modelBuilder.Entity<Роли>(entity =>
        {
            entity.ToTable("Роли");
        });

        modelBuilder.Entity<Сотрудники>(entity =>
        {
            entity.ToTable("Сотрудники");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Адрес)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("адрес");
            entity.Property(e => e.Должность).HasColumnName("должность");
            entity.Property(e => e.Оклад)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("оклад");
            entity.Property(e => e.Телефон)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("телефон");
            entity.Property(e => e.Фио)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ФИО");

            entity.HasOne(d => d.ДолжностьNavigation).WithMany(p => p.Сотрудникиs)
                .HasForeignKey(d => d.Должность)
                .HasConstraintName("FK_Сотрудники_Должности");
        });

        modelBuilder.Entity<Сырьё>(entity =>
        {
            entity.ToTable("Сырьё");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ЕдиницаИзмерения).HasColumnName("единица измерения");
            entity.Property(e => e.Количество).HasColumnName("количество");
            entity.Property(e => e.Наименование)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("наименование");
            entity.Property(e => e.Сумма).HasColumnName("сумма");

            entity.HasOne(d => d.ЕдиницаИзмеренияNavigation).WithMany(p => p.Сырьёs)
                .HasForeignKey(d => d.ЕдиницаИзмерения)
                .HasConstraintName("FK_Сырьё_Единицы измерения");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
