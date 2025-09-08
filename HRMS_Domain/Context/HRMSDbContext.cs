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
    public virtual DbSet<Reason> Reasons { get; set; }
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

    public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageDatum> LanguageData { get; set; }

    public virtual DbSet<MaritalDatum> MaritalData { get; set; }

    public virtual DbSet<MedicalDatum> MedicalData { get; set; }
    
    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<MenuTransaction> MenuTransactions { get; set; }

    public virtual DbSet<PassportDatum> PassportData { get; set; }

    public virtual DbSet<PersonalDatum> PersonalData { get; set; }

    public virtual DbSet<Reason202509> Reason202509s { get; set; }

    public virtual DbSet<Reason202510> Reason202510s { get; set; }

    public virtual DbSet<Reason202511> Reason202511s { get; set; }

    public virtual DbSet<Reason202512> Reason202512s { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WeekSchedule> WeekSchedules { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reason>(entity =>
        {
            entity.ToTable("Reason"); // Parent partitioned table
            entity.HasKey(e => e.ReasonId);
        });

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

            entity.HasIndex(e => e.UserId, "idx_authtoken_user");

            entity.HasIndex(e => new { e.UserId, e.TokenHash }, "uq_authtoken_user_token").IsUnique();

            entity.Property(e => e.IssuedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.User).WithMany(p => p.AuthTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_authtoken_user");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("Branch_pkey");

            entity.ToTable("Branch");

            entity.HasIndex(e => e.CompanyId, "idx_branch_company");

            entity.Property(e => e.BranchId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Company).WithMany(p => p.Branches)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_branch_company");
        });

        modelBuilder.Entity<BranchAddress>(entity =>
        {
            entity.HasKey(e => e.BranchAddressId).HasName("BranchAddress_pkey");

            entity.ToTable("BranchAddress");

            entity.HasIndex(e => e.BranchId, "idx_branchaddress_branch");

            entity.HasIndex(e => e.CityId, "idx_branchaddress_city");

            entity.HasIndex(e => e.CountryId, "idx_branchaddress_country");

            entity.HasIndex(e => e.StateId, "idx_branchaddress_state");

            entity.Property(e => e.BranchAddressId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.BlockName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Branch).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("fk_branchaddress_branch");

            entity.HasOne(d => d.City).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.CityId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_city");

            entity.HasOne(d => d.Country).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_country");

            entity.HasOne(d => d.State).WithMany(p => p.BranchAddresses)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_branchaddress_state");
        });

        modelBuilder.Entity<CertificationCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("CertificationCourse_pkey");

            entity.ToTable("CertificationCourse");

            entity.HasIndex(e => e.StatusId, "idx_cfc_status");

            entity.HasIndex(e => e.UserId, "idx_cfc_user");

            entity.Property(e => e.CourseId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CertificationCourseName).HasMaxLength(200);
            entity.Property(e => e.CourseAppraisal).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(50);
            entity.Property(e => e.InstituteName).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ValidUpto).HasMaxLength(10);
            entity.Property(e => e.YearOfPassing).HasMaxLength(10);

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.CertificationCourses)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_cfc_status");

            entity.HasOne(d => d.User).WithMany(p => p.CertificationCourses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_cfc_user");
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

            entity.Property(e => e.CompanyId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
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
            entity.Property(e => e.Designation).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PhoneNo).HasMaxLength(15);
            entity.Property(e => e.ReferrerName).HasMaxLength(100);

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeReferences)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employee_reference_status");
        });

        modelBuilder.Entity<DrivingDatum>(entity =>
        {
            entity.HasKey(e => e.Dlid).HasName("DrivingData_pkey");

            entity.HasIndex(e => e.UserId, "idx_driving_user");

            entity.Property(e => e.Dlid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("DLId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LicenseNo).HasMaxLength(20);
            entity.Property(e => e.PlaceOfIssue).HasMaxLength(50);
            entity.Property(e => e.ValidMonth).HasMaxLength(20);
            entity.Property(e => e.ValidYear).HasMaxLength(20);

            entity.HasOne(d => d.User).WithMany(p => p.DrivingData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_driving_user");
        });

        modelBuilder.Entity<EmployeeReference>(entity =>
        {
            entity.HasKey(e => e.ReferenceId).HasName("EmployeeReference_pkey");

            entity.ToTable("EmployeeReference");

            entity.HasIndex(e => e.StatusId, "idx_empref_status");

            entity.HasIndex(e => e.UserId, "idx_empref_user");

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
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_empref_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeReferences)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_empref_user");
        });

        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ExceptionLogs_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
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

        modelBuilder.Entity<LanguageDatum>(entity =>
        {
            entity.HasKey(e => e.LanguageDataId).HasName("LanguageData_pkey");

            entity.HasIndex(e => e.LanguageId, "idx_langdata_language");

            entity.HasIndex(e => e.UserId, "idx_langdata_user");

            entity.Property(e => e.LanguageDataId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Language).WithMany(p => p.LanguageData)
                .HasForeignKey(d => d.LanguageId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_langdata_language");

            entity.HasOne(d => d.User).WithMany(p => p.LanguageData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_langdata_user");
        });

        modelBuilder.Entity<MaritalDatum>(entity =>
        {
            entity.HasKey(e => e.MaritalInfoId).HasName("MaritalData_pkey");

            entity.HasIndex(e => e.UserId, "idx_marital_user");

            entity.Property(e => e.MaritalInfoId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);

            entity.HasOne(d => d.User).WithMany(p => p.MaritalData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_marital_user");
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

        modelBuilder.Entity<MedicalDatum>(entity =>
        {
            entity.HasKey(e => e.MedicalId).HasName("MedicalData_pkey");

            entity.HasIndex(e => e.UserId, "idx_medical_user");

            entity.Property(e => e.MedicalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.BloodGroup).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EyePowerLeft).HasMaxLength(50);
            entity.Property(e => e.EyePowerRight).HasMaxLength(50);
            entity.Property(e => e.Height).HasPrecision(4, 1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Weight).HasPrecision(5, 1);

            entity.HasOne(d => d.User).WithMany(p => p.MedicalData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_medical_user");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("Menu_pkey");

            entity.ToTable("Menu");

            entity.HasIndex(e => e.MenuParentId, "idx_menu_parent");

            entity.Property(e => e.MenuId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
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

            entity.HasIndex(e => e.RoleId, "idx_menutr_role");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MenuId).HasColumnType("json");

            entity.HasOne(d => d.Role).WithMany(p => p.MenuTransactions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_menutr_role");
        });

        modelBuilder.Entity<PassportDatum>(entity =>
        {
            entity.HasKey(e => e.PassportId).HasName("PassportData_pkey");

            entity.HasIndex(e => e.UserId, "idx_passport_user");

            entity.Property(e => e.PassportId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Ecnrstatus).HasColumnName("ECNRStatus");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.PassportNumber).HasMaxLength(20);
            entity.Property(e => e.PlaceOfIssue).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.PassportData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_passport_user");
        });

        modelBuilder.Entity<PersonalDatum>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PersonalData_pkey");

            entity.HasIndex(e => e.UserId, "idx_personal_user");

            entity.Property(e => e.PersonalId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CountryOfBirth).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.DomicileState).HasMaxLength(50);
            entity.Property(e => e.HighQualification).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.OfficialEmail).HasMaxLength(200);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.ShortName).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.PersonalData)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_personal_user");
        });

        modelBuilder.Entity<Reason202509>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_09_pkey");

            entity.ToTable("Reason_2025_09");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.NewValue).HasColumnType("jsonb");
            entity.Property(e => e.OldValue).HasColumnType("jsonb");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202510>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_10_pkey");

            entity.ToTable("Reason_2025_10");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.NewValue).HasColumnType("jsonb");
            entity.Property(e => e.OldValue).HasColumnType("jsonb");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202511>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_11_pkey");

            entity.ToTable("Reason_2025_11");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.NewValue).HasColumnType("jsonb");
            entity.Property(e => e.OldValue).HasColumnType("jsonb");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202512>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_12_pkey");

            entity.ToTable("Reason_2025_12");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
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

            entity.Property(e => e.StatusId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StatusAction).HasMaxLength(50);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamId).HasName("Teams_pkey");

            entity.Property(e => e.TeamId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TeamName).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("Users_pkey");

            entity.HasIndex(e => e.Email, "Users_Email_key").IsUnique();

            entity.HasIndex(e => e.BranchId, "idx_users_branch");

            entity.HasIndex(e => e.DepartmentId, "idx_users_department");

            entity.HasIndex(e => e.DesignationId, "idx_users_designation");

            entity.HasIndex(e => e.ReportingTo, "idx_users_reporting");

            entity.HasIndex(e => e.RoleId, "idx_users_role");

            entity.HasIndex(e => e.ShiftId, "idx_users_shift");

            entity.HasIndex(e => e.TeamId, "idx_users_team");

            entity.HasIndex(e => e.WeekScheduleId, "idx_users_week");

            entity.Property(e => e.UserId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsConfirmed).HasDefaultValue(false);
            entity.Property(e => e.IsProbation).HasDefaultValue(false);
            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.UserName).HasMaxLength(200);

            entity.HasOne(d => d.Branch).WithMany(p => p.Users)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_branch");

            entity.HasOne(d => d.Department).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_department");

            entity.HasOne(d => d.Designation).WithMany(p => p.Users)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_designation");

            entity.HasOne(d => d.ReportingToNavigation).WithMany(p => p.InverseReportingToNavigation)
                .HasForeignKey(d => d.ReportingTo)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_reporting");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_role");

            entity.HasOne(d => d.Shift).WithMany(p => p.Users)
                .HasForeignKey(d => d.ShiftId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_shift");

            entity.HasOne(d => d.Team).WithMany(p => p.Users)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_team");

            entity.HasOne(d => d.WeekSchedule).WithMany(p => p.Users)
                .HasForeignKey(d => d.WeekScheduleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_week");
        });

        modelBuilder.Entity<WeekSchedule>(entity =>
        {
            entity.HasKey(e => e.WeekScheduleId).HasName("WeekSchedule_pkey");

            entity.ToTable("WeekSchedule");

            entity.Property(e => e.WeekScheduleId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EndDay).HasMaxLength(20);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ScheduleName).HasMaxLength(50);
            entity.Property(e => e.StartDay).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
