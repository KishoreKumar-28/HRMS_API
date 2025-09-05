using System;
using System.Collections.Generic;
using HRMS_Domain.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Domain.Context;

public partial class HRMSDbContext : DbContext
{
    public HRMSDbContext(DbContextOptions<HRMSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AchievementType> AchievementTypes { get; set; }

    public virtual DbSet<AuthToken> AuthTokens { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<BranchAddress> BranchAddresses { get; set; }

    public virtual DbSet<CertificationCourse> CertificationCourses { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<DrivingDatum> DrivingData { get; set; }

    public virtual DbSet<EmployeeReference> EmployeeReferences { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<MaritalDatum> MaritalData { get; set; }

    public virtual DbSet<MedicalDatum> MedicalData { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<MenuTransaction> MenuTransactions { get; set; }

    public virtual DbSet<PersonalDatum> PersonalData { get; set; }

    public virtual DbSet<Reason> Reasons { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WeekSchedule> WeekSchedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AchievementType>(entity =>
        {
            entity.HasKey(e => e.AchievementTypeId).HasName("AchievementTypes_pkey");

            entity.Property(e => e.AchievementTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EditedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<AuthToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("AuthToken_pkey");

            entity.ToTable("AuthToken");

            entity.HasIndex(e => new { e.UserId, e.TokenHash }, "UQ_AuthToken_UserId_TokenHash").IsUnique();

            entity.Property(e => e.IssuedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("Branch_pkey");

            entity.ToTable("Branch");

            entity.Property(e => e.BranchId).HasDefaultValueSql("nextval('branch_id_seq'::regclass)");
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BranchAddress>(entity =>
        {
            entity.HasKey(e => e.BranchAddressId).HasName("BranchAddress_pkey");

            entity.ToTable("BranchAddress");

            entity.Property(e => e.BranchAddressId).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.BlockName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EditedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CertificationCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("CertificationCourse_pkey");

            entity.ToTable("CertificationCourse");

            entity.Property(e => e.CourseId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CertificationCourseName).HasMaxLength(200);
            entity.Property(e => e.CourseAppraisal).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(50);
            entity.Property(e => e.InstituteName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ValidUpto).HasMaxLength(10);
            entity.Property(e => e.YearOfPassing).HasMaxLength(10);

            entity.HasOne(d => d.Status).WithMany(p => p.CertificationCourses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_certificationcourse_status");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("City_pkey");

            entity.ToTable("City");

            entity.Property(e => e.CityId).HasDefaultValueSql("nextval('city_id_seq'::regclass)");
            entity.Property(e => e.CityName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("Company_pkey");

            entity.ToTable("Company");

            entity.Property(e => e.CompanyId).HasDefaultValueSql("nextval('company_id_seq'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("Country_pkey");

            entity.ToTable("Country");

            entity.Property(e => e.CountryId).HasDefaultValueSql("nextval('country_id_seq'::regclass)");
            entity.Property(e => e.CountryName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("Department_pkey");

            entity.ToTable("Department");

            entity.Property(e => e.DepartmentId).HasDefaultValueSql("nextval('department_id_seq'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("Designation_pkey");

            entity.ToTable("Designation");

            entity.Property(e => e.DesignationId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DesignationName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<DrivingDatum>(entity =>
        {
            entity.HasKey(e => e.Dlid).HasName("DrivingData_pkey");

            entity.Property(e => e.Dlid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("DLId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LicenseNo).HasMaxLength(20);
            entity.Property(e => e.PlaceOfIssue).HasMaxLength(20);
            entity.Property(e => e.ValidMonth).HasMaxLength(20);
            entity.Property(e => e.ValidYear).HasMaxLength(20);
        });

        modelBuilder.Entity<EmployeeReference>(entity =>
        {
            entity.HasKey(e => e.ReferenceId).HasName("EmployeeReference_pkey");

            entity.ToTable("EmployeeReference");

            entity.Property(e => e.ReferenceId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.CompanyCollegeName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNo).HasMaxLength(15);
            entity.Property(e => e.ReferrerName).HasMaxLength(100);

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeReferences)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employee_reference_status");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.LanguageId).HasName("Language_pkey");

            entity.ToTable("Language");

            entity.Property(e => e.LanguageId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LanguageName).HasMaxLength(50);
        });

        modelBuilder.Entity<MaritalDatum>(entity =>
        {
            entity.HasKey(e => e.MaritalInfoId).HasName("MaritalData_pkey");

            entity.Property(e => e.MaritalInfoId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EditedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.WeddingDate).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<MedicalDatum>(entity =>
        {
            entity.HasKey(e => e.MedicalId).HasName("MedicalData_pkey");

            entity.Property(e => e.MedicalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BloodGroup).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EyePowerLeft).HasMaxLength(50);
            entity.Property(e => e.EyePowerRight).HasMaxLength(50);
            entity.Property(e => e.Height).HasPrecision(4, 1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Weight).HasPrecision(5, 1);
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("Menu_pkey");

            entity.ToTable("Menu");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuName).HasMaxLength(100);
            entity.Property(e => e.Path).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.MenuParent).WithMany(p => p.InverseMenuParent)
                .HasForeignKey(d => d.MenuParentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_menu_parent");
        });

        modelBuilder.Entity<MenuTransaction>(entity =>
        {
            entity.HasKey(e => e.MenuTransactionId).HasName("MenuTransaction_pkey");

            entity.ToTable("MenuTransaction");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EditedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuId).HasColumnType("json");

            entity.HasOne(d => d.Role).WithMany(p => p.MenuTransactions)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_role");
        });

        modelBuilder.Entity<PersonalDatum>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PersonalData_pkey");

            entity.Property(e => e.PersonalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CountryOfBirth).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.Dob)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("DOB");
            entity.Property(e => e.DomicileState).HasMaxLength(50);
            entity.Property(e => e.EditedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.HighQualification).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.OfficialEmail).HasMaxLength(200);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.ShortName).HasMaxLength(50);
        });

        modelBuilder.Entity<Reason>(entity =>
        {
            entity.HasKey(e => e.ReasonId).HasName("Reason_pkey");

            entity.ToTable("Reason");

            entity.Property(e => e.ReasonId).UseIdentityAlwaysColumn();
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.NewValue).HasColumnType("jsonb");
            entity.Property(e => e.OldValue).HasColumnType("jsonb");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("Role_pkey");

            entity.ToTable("Role");

            entity.Property(e => e.RoleId).HasDefaultValueSql("nextval('role_id_seq'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("Shift_pkey");

            entity.ToTable("Shift");

            entity.Property(e => e.ShiftId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EndTime).HasPrecision(4, 2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftName).HasMaxLength(20);
            entity.Property(e => e.StartTime).HasPrecision(4, 2);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("State_pkey");

            entity.ToTable("State");

            entity.Property(e => e.StateId).HasDefaultValueSql("nextval('state_id_seq'::regclass)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StateName).HasMaxLength(50);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("Status_pkey");

            entity.ToTable("Status");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StatusAction).HasMaxLength(50);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamId).HasName("Teams_pkey");

            entity.Property(e => e.TeamId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TeamName).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("Users_pkey");

            entity.HasIndex(e => e.Email, "Users_Email_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsConfirmed).HasDefaultValue(false);
            entity.Property(e => e.IsProbation).HasDefaultValue(false);
            entity.Property(e => e.Password).HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(200);
        });

        modelBuilder.Entity<WeekSchedule>(entity =>
        {
            entity.HasKey(e => e.WeekScheduleId).HasName("WeekSchedule_pkey");

            entity.ToTable("WeekSchedule");

            entity.Property(e => e.WeekScheduleId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.EditedAt).HasColumnType("timestamp without time zone");
            entity.Property(e => e.EndDay).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ScheduleName).HasMaxLength(50);
            entity.Property(e => e.StartDay).HasMaxLength(20);
        });
        modelBuilder.HasSequence("branch_id_seq");
        modelBuilder.HasSequence("city_id_seq");
        modelBuilder.HasSequence("company_id_seq");
        modelBuilder.HasSequence("country_id_seq");
        modelBuilder.HasSequence("department_id_seq");
        modelBuilder.HasSequence("reasonid_seq");
        modelBuilder.HasSequence("role_id_seq");
        modelBuilder.HasSequence("state_id_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
