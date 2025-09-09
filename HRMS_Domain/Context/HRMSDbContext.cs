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

    public virtual DbSet<AssignShift> AssignShifts { get; set; }

    public virtual DbSet<AttendanceDevice> AttendanceDevices { get; set; }

    public virtual DbSet<AttendanceException> AttendanceExceptions { get; set; }

    public virtual DbSet<AttendanceLocation> AttendanceLocations { get; set; }

    public virtual DbSet<AttendancePolicy> AttendancePolicies { get; set; }

    public virtual DbSet<AttendancePunches2025> AttendancePunches2025s { get; set; }

    public virtual DbSet<AttendancePunches2026> AttendancePunches2026s { get; set; }

    public virtual DbSet<AttendancePunches2027> AttendancePunches2027s { get; set; }

    public virtual DbSet<AttendancePunches2028> AttendancePunches2028s { get; set; }

    public virtual DbSet<AttendanceRegularization> AttendanceRegularizations { get; set; }

    public virtual DbSet<AttendanceStatusMaster> AttendanceStatusMasters { get; set; }

    public virtual DbSet<AuthToken> AuthTokens { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<BranchAddress> BranchAddresses { get; set; }

    public virtual DbSet<CertificationCourse> CertificationCourses { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<ConnectionTypeMaster> ConnectionTypeMasters { get; set; }

    public virtual DbSet<CoreSkill> CoreSkills { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<DailyAttendance2025> DailyAttendance2025s { get; set; }

    public virtual DbSet<DailyAttendance2026> DailyAttendance2026s { get; set; }

    public virtual DbSet<DailyAttendance2027> DailyAttendance2027s { get; set; }

    public virtual DbSet<DailyAttendance2028> DailyAttendance2028s { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Designation> Designations { get; set; }

    public virtual DbSet<DeviceTypeMaster> DeviceTypeMasters { get; set; }

    public virtual DbSet<DrivingDatum> DrivingData { get; set; }

    public virtual DbSet<EmployeeAchievement> EmployeeAchievements { get; set; }

    public virtual DbSet<EmployeeAttendancePolicy> EmployeeAttendancePolicies { get; set; }

    public virtual DbSet<EmployeeFamily> EmployeeFamilies { get; set; }

    public virtual DbSet<EmployeeOtherCourse> EmployeeOtherCourses { get; set; }

    public virtual DbSet<EmployeeReference> EmployeeReferences { get; set; }

    public virtual DbSet<EmployeeType> EmployeeTypes { get; set; }

    public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }

    public virtual DbSet<ExceptionTypeMaster> ExceptionTypeMasters { get; set; }

    public virtual DbSet<Language> Languages { get; set; }

    public virtual DbSet<LanguageDatum> LanguageData { get; set; }

    public virtual DbSet<LeaveTransaction> LeaveTransactions { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    public virtual DbSet<MaritalDatum> MaritalData { get; set; }

    public virtual DbSet<MasterMetum> MasterMeta { get; set; }

    public virtual DbSet<MedicalDatum> MedicalData { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<MenuTransaction> MenuTransactions { get; set; }

    public virtual DbSet<MonthlyAttendanceSummary2025> MonthlyAttendanceSummary2025s { get; set; }

    public virtual DbSet<MonthlyAttendanceSummary2026> MonthlyAttendanceSummary2026s { get; set; }

    public virtual DbSet<MonthlyAttendanceSummary2027> MonthlyAttendanceSummary2027s { get; set; }

    public virtual DbSet<MonthlyAttendanceSummary2028> MonthlyAttendanceSummary2028s { get; set; }

    public virtual DbSet<PassportDatum> PassportData { get; set; }

    public virtual DbSet<PersonalDatum> PersonalData { get; set; }

    public virtual DbSet<PreviousEmployment> PreviousEmployments { get; set; }

    public virtual DbSet<PunchModeMaster> PunchModeMasters { get; set; }

    public virtual DbSet<PunchTypeMaster> PunchTypeMasters { get; set; }

    public virtual DbSet<Reason202509> Reason202509s { get; set; }

    public virtual DbSet<Reason202510> Reason202510s { get; set; }

    public virtual DbSet<Reason202511> Reason202511s { get; set; }

    public virtual DbSet<Reason202512> Reason202512s { get; set; }

    public virtual DbSet<RegularizationTypeMaster> RegularizationTypeMasters { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<ShiftRoster> ShiftRosters { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VCurrentMonthAttendance> VCurrentMonthAttendances { get; set; }

    public virtual DbSet<VDailyAttendanceDashboard> VDailyAttendanceDashboards { get; set; }

    public virtual DbSet<VExceptionSummary> VExceptionSummaries { get; set; }

    public virtual DbSet<VPunchAnalysis> VPunchAnalyses { get; set; }

    public virtual DbSet<WeekSchedule> WeekSchedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reason>(entity =>
        {
            entity.ToTable("Reason");
            entity.HasKey(e => e.ReasonId);
        });

        modelBuilder.Entity<AchievementType>(entity =>
        {
            entity.HasKey(e => e.AchievementTypeId).HasName("AchievementTypes_pkey");

            entity.Property(e => e.AchievementTypeId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TypeName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AchievementTypeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AchievementTypeEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<AssignShift>(entity =>
        {
            entity.HasKey(e => e.AssignShiftId).HasName("AssignShift_pkey");

            entity.ToTable("AssignShift");

            entity.Property(e => e.AssignShiftId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AssignShiftCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_assignshift_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.AssignShiftEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_assignshift_editedby");

            entity.HasOne(d => d.Shift).WithMany(p => p.AssignShifts)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("fk_assignshift_shift");

            entity.HasOne(d => d.User).WithMany(p => p.AssignShiftUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_assignshift_user");
        });

        modelBuilder.Entity<AttendanceDevice>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("AttendanceDevices_pkey");

            entity.HasIndex(e => e.ConnectionTypeId, "IX_Devices_ConnectionType");

            entity.HasIndex(e => new { e.IsOnline, e.LastSyncTime }, "IX_Devices_Online");

            entity.HasIndex(e => new { e.DeviceTypeId, e.LocationId }, "IX_Devices_Type_Location");

            entity.Property(e => e.ApiEndpoint).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceName).HasMaxLength(100);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsOnline).HasDefaultValue(true);
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.Settings).HasColumnType("jsonb");

            entity.HasOne(d => d.ConnectionType).WithMany(p => p.AttendanceDevices)
                .HasForeignKey(d => d.ConnectionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Device_ConnectionType");

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendanceDevices)
                .HasForeignKey(d => d.DeviceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Device_Type");

            entity.HasOne(d => d.Location).WithMany(p => p.AttendanceDevices)
                .HasForeignKey(d => d.LocationId)
                .HasConstraintName("FK_Device_Location");
        });

        modelBuilder.Entity<AttendanceException>(entity =>
        {
            entity.HasKey(e => e.ExceptionId).HasName("AttendanceExceptions_pkey");

            entity.HasIndex(e => e.CreatedAt, "IX_Exceptions_Created").IsDescending();

            entity.HasIndex(e => new { e.ExceptionTypeId, e.Status }, "IX_Exceptions_Type_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_Exceptions_User_Date");

            entity.Property(e => e.AutoResolutionRule).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsAutoResolvable).HasDefaultValue(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying");

            entity.HasOne(d => d.ExceptionType).WithMany(p => p.AttendanceExceptions)
                .HasForeignKey(d => d.ExceptionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exception_Type");

            entity.HasOne(d => d.User).WithMany(p => p.AttendanceExceptions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exception_User");
        });

        modelBuilder.Entity<AttendanceLocation>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("AttendanceLocations_pkey");

            entity.HasIndex(e => new { e.CompanyId, e.BranchId }, "IX_AttendanceLocations_Company_Branch");

            entity.HasIndex(e => new { e.Latitude, e.Longitude }, "IX_AttendanceLocations_Coordinates").HasFilter("((\"Latitude\" IS NOT NULL) AND (\"Longitude\" IS NOT NULL))");

            entity.Property(e => e.AllowedIpranges).HasColumnName("AllowedIPRanges");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsGeoFencingEnabled).HasDefaultValue(true);
            entity.Property(e => e.IsIprestrictionEnabled)
                .HasDefaultValue(false)
                .HasColumnName("IsIPRestrictionEnabled");
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.LocationName).HasMaxLength(100);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);
            entity.Property(e => e.PinCode).HasMaxLength(10);
            entity.Property(e => e.RadiusMeters).HasDefaultValue(100);
            entity.Property(e => e.RequirePhotoCapture).HasDefaultValue(false);

            entity.HasOne(d => d.Branch).WithMany(p => p.AttendanceLocations)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_Location_Branch");

            entity.HasOne(d => d.City).WithMany(p => p.AttendanceLocations)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK_Location_City");

            entity.HasOne(d => d.Company).WithMany(p => p.AttendanceLocations)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Location_Company");

            entity.HasOne(d => d.Country).WithMany(p => p.AttendanceLocations)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("FK_Location_Country");

            entity.HasOne(d => d.State).WithMany(p => p.AttendanceLocations)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK_Location_State");
        });

        modelBuilder.Entity<AttendancePolicy>(entity =>
        {
            entity.HasKey(e => e.PolicyId).HasName("AttendancePolicies_pkey");

            entity.HasIndex(e => new { e.CompanyId, e.BranchId }, "IX_AttendancePolicies_Company_Branch");

            entity.Property(e => e.BreakTime)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("1.00");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyGoingAllowedMinutes).HasDefaultValue((short)30);
            entity.Property(e => e.GracePeriodMinutes).HasDefaultValue((short)15);
            entity.Property(e => e.HalfDayThresholdHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("4.00");
            entity.Property(e => e.HolidayOvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("2.50");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsBreakDeductible).HasDefaultValue(true);
            entity.Property(e => e.MaxLateAllowedMinutes).HasDefaultValue((short)60);
            entity.Property(e => e.MaxOvertimeHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("4.00");
            entity.Property(e => e.MaxWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("12.00");
            entity.Property(e => e.MinWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("6.00");
            entity.Property(e => e.OvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("1.50");
            entity.Property(e => e.OvertimeStartsAfter)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("8.00");
            entity.Property(e => e.PolicyName).HasMaxLength(100);
            entity.Property(e => e.StandardWorkingHours)
                .HasPrecision(4, 2)
                .HasDefaultValueSql("8.00");
            entity.Property(e => e.WeekendOvertimeMultiplier)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("2.00");

            entity.HasOne(d => d.Branch).WithMany(p => p.AttendancePolicies)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK_AttendancePolicy_Branch");

            entity.HasOne(d => d.Company).WithMany(p => p.AttendancePolicies)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendancePolicy_Company");
        });

        modelBuilder.Entity<AttendancePunches2025>(entity =>
        {
            entity.HasKey(e => new { e.PunchId, e.PunchDate }).HasName("AttendancePunches_2025_pkey");

            entity.ToTable("AttendancePunches_2025");

            entity.HasIndex(e => e.PunchDate, "IX_Punches_2025_Date");

            entity.HasIndex(e => e.IsProcessed, "IX_Punches_2025_Processed");

            entity.HasIndex(e => e.PunchTypeId, "IX_Punches_2025_Type");

            entity.HasIndex(e => new { e.UserId, e.PunchDateTime }, "IX_Punches_2025_User_DateTime").IsDescending(false, true);

            entity.Property(e => e.PunchId).HasDefaultValueSql("nextval('\"AttendancePunches_PunchId_seq\"'::regclass)");
            entity.Property(e => e.AppVersion).HasMaxLength(20);
            entity.Property(e => e.CardNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsProcessed).HasDefaultValue(false);
            entity.Property(e => e.IsValidPunch).HasDefaultValue(true);
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendancePunches2025s)
                .HasForeignKey(d => d.DeviceTypeId)
                .HasConstraintName("FK_Punch_DeviceType");

            entity.HasOne(d => d.PunchMode).WithMany(p => p.AttendancePunches2025s)
                .HasForeignKey(d => d.PunchModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Mode");

            entity.HasOne(d => d.PunchType).WithMany(p => p.AttendancePunches2025s)
                .HasForeignKey(d => d.PunchTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Type");
        });

        modelBuilder.Entity<AttendancePunches2026>(entity =>
        {
            entity.HasKey(e => new { e.PunchId, e.PunchDate }).HasName("AttendancePunches_2026_pkey");

            entity.ToTable("AttendancePunches_2026");

            entity.HasIndex(e => e.PunchDate, "IX_Punches_2026_Date");

            entity.HasIndex(e => e.IsProcessed, "IX_Punches_2026_Processed");

            entity.HasIndex(e => e.PunchTypeId, "IX_Punches_2026_Type");

            entity.HasIndex(e => new { e.UserId, e.PunchDateTime }, "IX_Punches_2026_User_DateTime").IsDescending(false, true);

            entity.Property(e => e.PunchId).HasDefaultValueSql("nextval('\"AttendancePunches_PunchId_seq\"'::regclass)");
            entity.Property(e => e.AppVersion).HasMaxLength(20);
            entity.Property(e => e.CardNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsProcessed).HasDefaultValue(false);
            entity.Property(e => e.IsValidPunch).HasDefaultValue(true);
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendancePunches2026s)
                .HasForeignKey(d => d.DeviceTypeId)
                .HasConstraintName("FK_Punch_DeviceType");

            entity.HasOne(d => d.PunchMode).WithMany(p => p.AttendancePunches2026s)
                .HasForeignKey(d => d.PunchModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Mode");

            entity.HasOne(d => d.PunchType).WithMany(p => p.AttendancePunches2026s)
                .HasForeignKey(d => d.PunchTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Type");
        });

        modelBuilder.Entity<AttendancePunches2027>(entity =>
        {
            entity.HasKey(e => new { e.PunchId, e.PunchDate }).HasName("AttendancePunches_2027_pkey");

            entity.ToTable("AttendancePunches_2027");

            entity.HasIndex(e => e.PunchDate, "IX_Punches_2027_Date");

            entity.HasIndex(e => e.IsProcessed, "IX_Punches_2027_Processed");

            entity.HasIndex(e => e.PunchTypeId, "IX_Punches_2027_Type");

            entity.HasIndex(e => new { e.UserId, e.PunchDateTime }, "IX_Punches_2027_User_DateTime").IsDescending(false, true);

            entity.Property(e => e.PunchId).HasDefaultValueSql("nextval('\"AttendancePunches_PunchId_seq\"'::regclass)");
            entity.Property(e => e.AppVersion).HasMaxLength(20);
            entity.Property(e => e.CardNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsProcessed).HasDefaultValue(false);
            entity.Property(e => e.IsValidPunch).HasDefaultValue(true);
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendancePunches2027s)
                .HasForeignKey(d => d.DeviceTypeId)
                .HasConstraintName("FK_Punch_DeviceType");

            entity.HasOne(d => d.PunchMode).WithMany(p => p.AttendancePunches2027s)
                .HasForeignKey(d => d.PunchModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Mode");

            entity.HasOne(d => d.PunchType).WithMany(p => p.AttendancePunches2027s)
                .HasForeignKey(d => d.PunchTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Type");
        });

        modelBuilder.Entity<AttendancePunches2028>(entity =>
        {
            entity.HasKey(e => new { e.PunchId, e.PunchDate }).HasName("AttendancePunches_2028_pkey");

            entity.ToTable("AttendancePunches_2028");

            entity.HasIndex(e => e.PunchDate, "IX_Punches_2028_Date");

            entity.HasIndex(e => e.IsProcessed, "IX_Punches_2028_Processed");

            entity.HasIndex(e => e.PunchTypeId, "IX_Punches_2028_Type");

            entity.HasIndex(e => new { e.UserId, e.PunchDateTime }, "IX_Punches_2028_User_DateTime").IsDescending(false, true);

            entity.Property(e => e.PunchId).HasDefaultValueSql("nextval('\"AttendancePunches_PunchId_seq\"'::regclass)");
            entity.Property(e => e.AppVersion).HasMaxLength(20);
            entity.Property(e => e.CardNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.Ipaddress).HasColumnName("IPAddress");
            entity.Property(e => e.IsProcessed).HasDefaultValue(false);
            entity.Property(e => e.IsValidPunch).HasDefaultValue(true);
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);

            entity.HasOne(d => d.DeviceType).WithMany(p => p.AttendancePunches2028s)
                .HasForeignKey(d => d.DeviceTypeId)
                .HasConstraintName("FK_Punch_DeviceType");

            entity.HasOne(d => d.PunchMode).WithMany(p => p.AttendancePunches2028s)
                .HasForeignKey(d => d.PunchModeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Mode");

            entity.HasOne(d => d.PunchType).WithMany(p => p.AttendancePunches2028s)
                .HasForeignKey(d => d.PunchTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Punch_Type");
        });

        modelBuilder.Entity<AttendanceRegularization>(entity =>
        {
            entity.HasKey(e => e.RegularizationId).HasName("AttendanceRegularization_pkey");

            entity.ToTable("AttendanceRegularization");

            entity.HasIndex(e => new { e.L1approverUserId, e.L2approverUserId }, "IX_Regularization_Approvers");

            entity.HasIndex(e => e.SubmittedAt, "IX_Regularization_Submitted").IsDescending();

            entity.HasIndex(e => new { e.RegularizationTypeId, e.Status }, "IX_Regularization_Type_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_Regularization_User_Date");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.L1approvedAt).HasColumnName("L1ApprovedAt");
            entity.Property(e => e.L1approverUserId).HasColumnName("L1ApproverUserId");
            entity.Property(e => e.L1comments).HasColumnName("L1Comments");
            entity.Property(e => e.L1status)
                .HasMaxLength(20)
                .HasColumnName("L1Status");
            entity.Property(e => e.L2approvedAt).HasColumnName("L2ApprovedAt");
            entity.Property(e => e.L2approverUserId).HasColumnName("L2ApproverUserId");
            entity.Property(e => e.L2comments).HasColumnName("L2Comments");
            entity.Property(e => e.L2status)
                .HasMaxLength(20)
                .HasColumnName("L2Status");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PENDING'::character varying");
            entity.Property(e => e.SubmittedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.RegularizationType).WithMany(p => p.AttendanceRegularizations)
                .HasForeignKey(d => d.RegularizationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Regularization_Type");

            entity.HasOne(d => d.User).WithMany(p => p.AttendanceRegularizations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Regularization_User");
        });

        modelBuilder.Entity<AttendanceStatusMaster>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("AttendanceStatusMaster_pkey");

            entity.ToTable("AttendanceStatusMaster");

            entity.HasIndex(e => e.StatusCode, "AttendanceStatusMaster_StatusCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayColor).HasMaxLength(7);
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsCountedAsPresent).HasDefaultValue(false);
            entity.Property(e => e.IsDeductible).HasDefaultValue(false);
            entity.Property(e => e.StatusCode).HasMaxLength(30);
            entity.Property(e => e.StatusName).HasMaxLength(100);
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
            entity.Property(e => e.Status).HasDefaultValue(true);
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

            entity.Property(e => e.CityId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CityName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CityCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CityEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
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

        modelBuilder.Entity<ConnectionTypeMaster>(entity =>
        {
            entity.HasKey(e => e.ConnectionTypeId).HasName("ConnectionTypeMaster_pkey");

            entity.ToTable("ConnectionTypeMaster");

            entity.HasIndex(e => e.ConnectionTypeCode, "ConnectionTypeMaster_ConnectionTypeCode_key").IsUnique();

            entity.Property(e => e.ConnectionTypeCode).HasMaxLength(20);
            entity.Property(e => e.ConnectionTypeName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsRealTime).HasDefaultValue(true);
            entity.Property(e => e.IsSecure).HasDefaultValue(true);
            entity.Property(e => e.RequiresInternet).HasDefaultValue(true);
        });

        modelBuilder.Entity<CoreSkill>(entity =>
        {
            entity.HasKey(e => e.SkillId).HasName("CoreSkills_pkey");

            entity.Property(e => e.SkillId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.SkillName).HasMaxLength(150);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CoreSkillCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CoreSkillEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_core_skills_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.CoreSkills)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_status");

            entity.HasOne(d => d.User).WithMany(p => p.CoreSkillUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_core_skills_user");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasName("Country_pkey");

            entity.ToTable("Country");

            entity.Property(e => e.CountryId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CountryName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CountryCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.CountryEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<DailyAttendance2025>(entity =>
        {
            entity.HasKey(e => new { e.AttendanceId, e.AttendanceDate }).HasName("DailyAttendance_2025_pkey");

            entity.ToTable("DailyAttendance_2025");

            entity.HasIndex(e => e.AttendanceDate, "IX_DailyAttendance_2025_Date");

            entity.HasIndex(e => e.AttendanceStatusId, "IX_DailyAttendance_2025_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_DailyAttendance_2025_User_Date").IsDescending(false, true);

            entity.Property(e => e.AttendanceId).HasDefaultValueSql("nextval('\"DailyAttendance_AttendanceId_seq\"'::regclass)");
            entity.Property(e => e.AttendanceStatusId).HasDefaultValue(2);
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CheckInIp).HasColumnName("CheckInIP");
            entity.Property(e => e.CheckOutIp).HasColumnName("CheckOutIP");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceInfo).HasColumnType("jsonb");
            entity.Property(e => e.EarlyLeaveMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsManualEntry).HasDefaultValue(false);
            entity.Property(e => e.LateMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(5, 2);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);

            entity.HasOne(d => d.AttendanceStatus).WithMany(p => p.DailyAttendance2025s)
                .HasForeignKey(d => d.AttendanceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyAttendance_Status");
        });

        modelBuilder.Entity<DailyAttendance2026>(entity =>
        {
            entity.HasKey(e => new { e.AttendanceId, e.AttendanceDate }).HasName("DailyAttendance_2026_pkey");

            entity.ToTable("DailyAttendance_2026");

            entity.HasIndex(e => e.AttendanceDate, "IX_DailyAttendance_2026_Date");

            entity.HasIndex(e => e.AttendanceStatusId, "IX_DailyAttendance_2026_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_DailyAttendance_2026_User_Date").IsDescending(false, true);

            entity.Property(e => e.AttendanceId).HasDefaultValueSql("nextval('\"DailyAttendance_AttendanceId_seq\"'::regclass)");
            entity.Property(e => e.AttendanceStatusId).HasDefaultValue(2);
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CheckInIp).HasColumnName("CheckInIP");
            entity.Property(e => e.CheckOutIp).HasColumnName("CheckOutIP");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceInfo).HasColumnType("jsonb");
            entity.Property(e => e.EarlyLeaveMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsManualEntry).HasDefaultValue(false);
            entity.Property(e => e.LateMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(5, 2);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);

            entity.HasOne(d => d.AttendanceStatus).WithMany(p => p.DailyAttendance2026s)
                .HasForeignKey(d => d.AttendanceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyAttendance_Status");
        });

        modelBuilder.Entity<DailyAttendance2027>(entity =>
        {
            entity.HasKey(e => new { e.AttendanceId, e.AttendanceDate }).HasName("DailyAttendance_2027_pkey");

            entity.ToTable("DailyAttendance_2027");

            entity.HasIndex(e => e.AttendanceDate, "IX_DailyAttendance_2027_Date");

            entity.HasIndex(e => e.AttendanceStatusId, "IX_DailyAttendance_2027_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_DailyAttendance_2027_User_Date").IsDescending(false, true);

            entity.Property(e => e.AttendanceId).HasDefaultValueSql("nextval('\"DailyAttendance_AttendanceId_seq\"'::regclass)");
            entity.Property(e => e.AttendanceStatusId).HasDefaultValue(2);
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CheckInIp).HasColumnName("CheckInIP");
            entity.Property(e => e.CheckOutIp).HasColumnName("CheckOutIP");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceInfo).HasColumnType("jsonb");
            entity.Property(e => e.EarlyLeaveMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsManualEntry).HasDefaultValue(false);
            entity.Property(e => e.LateMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(5, 2);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);

            entity.HasOne(d => d.AttendanceStatus).WithMany(p => p.DailyAttendance2027s)
                .HasForeignKey(d => d.AttendanceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyAttendance_Status");
        });

        modelBuilder.Entity<DailyAttendance2028>(entity =>
        {
            entity.HasKey(e => new { e.AttendanceId, e.AttendanceDate }).HasName("DailyAttendance_2028_pkey");

            entity.ToTable("DailyAttendance_2028");

            entity.HasIndex(e => e.AttendanceDate, "IX_DailyAttendance_2028_Date");

            entity.HasIndex(e => e.AttendanceStatusId, "IX_DailyAttendance_2028_Status");

            entity.HasIndex(e => new { e.UserId, e.AttendanceDate }, "IX_DailyAttendance_2028_User_Date").IsDescending(false, true);

            entity.Property(e => e.AttendanceId).HasDefaultValueSql("nextval('\"DailyAttendance_AttendanceId_seq\"'::regclass)");
            entity.Property(e => e.AttendanceStatusId).HasDefaultValue(2);
            entity.Property(e => e.BreakHours).HasPrecision(5, 2);
            entity.Property(e => e.CheckInIp).HasColumnName("CheckInIP");
            entity.Property(e => e.CheckOutIp).HasColumnName("CheckOutIP");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceInfo).HasColumnType("jsonb");
            entity.Property(e => e.EarlyLeaveMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsManualEntry).HasDefaultValue(false);
            entity.Property(e => e.LateMinutes).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(5, 2);
            entity.Property(e => e.TotalHours).HasPrecision(5, 2);
            entity.Property(e => e.WorkingHours).HasPrecision(5, 2);

            entity.HasOne(d => d.AttendanceStatus).WithMany(p => p.DailyAttendance2028s)
                .HasForeignKey(d => d.AttendanceStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DailyAttendance_Status");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("Department_pkey");

            entity.ToTable("Department");

            entity.Property(e => e.DepartmentId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DepartmentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DepartmentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.HasKey(e => e.DesignationId).HasName("Designation_pkey");

            entity.ToTable("Designation");

            entity.Property(e => e.DesignationId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DesignationName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DesignationCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.DesignationEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<DeviceTypeMaster>(entity =>
        {
            entity.HasKey(e => e.DeviceTypeId).HasName("DeviceTypeMaster_pkey");

            entity.ToTable("DeviceTypeMaster");

            entity.HasIndex(e => e.DeviceTypeCode, "DeviceTypeMaster_DeviceTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DeviceTypeCode).HasMaxLength(30);
            entity.Property(e => e.DeviceTypeName).HasMaxLength(100);
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPortable).HasDefaultValue(false);
            entity.Property(e => e.RequiresInstallation).HasDefaultValue(true);
            entity.Property(e => e.SupportedPunchModes).HasColumnType("character varying(100)[]");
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

        modelBuilder.Entity<EmployeeAchievement>(entity =>
        {
            entity.HasKey(e => e.AchievementId).HasName("EmployeeAchievements_pkey");

            entity.Property(e => e.AchievementId).UseIdentityAlwaysColumn();
            entity.Property(e => e.Achievement).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsAchievement).HasDefaultValue(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.AchievementType).WithMany(p => p.EmployeeAchievements)
                .HasForeignKey(d => d.AchievementTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_achievementtype");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeAchievementCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeAchievementEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_employeeachievements_editedby");

            entity.HasOne(d => d.Status).WithMany(p => p.EmployeeAchievements)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_status");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeAchievementUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeeachievements_user");
        });

        modelBuilder.Entity<EmployeeAttendancePolicy>(entity =>
        {
            entity.HasKey(e => e.MappingId).HasName("EmployeeAttendancePolicies_pkey");

            entity.HasIndex(e => new { e.UserId, e.EffectiveFrom }, "EmployeeAttendancePolicies_UserId_EffectiveFrom_key").IsUnique();

            entity.HasIndex(e => new { e.UserId, e.EffectiveFrom, e.EffectiveTo }, "IX_EmpPolicies_User_Effective");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Policy).WithMany(p => p.EmployeeAttendancePolicies)
                .HasForeignKey(d => d.PolicyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPolicy_Policy");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeAttendancePolicies)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpPolicy_User");
        });

        modelBuilder.Entity<EmployeeFamily>(entity =>
        {
            entity.HasKey(e => e.FamilyId).HasName("EmployeeFamily_pkey");

            entity.ToTable("EmployeeFamily");

            entity.Property(e => e.FamilyId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.GratuitySharePercentage).HasPrecision(5, 2);
            entity.Property(e => e.IncomePerAnnum).HasPrecision(18, 2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MemberName).HasMaxLength(50);
            entity.Property(e => e.NomineeForGratuity).HasDefaultValue(false);
            entity.Property(e => e.NomineeForPf)
                .HasDefaultValue(false)
                .HasColumnName("NomineeForPF");
            entity.Property(e => e.Occupation).HasMaxLength(200);
            entity.Property(e => e.PfsharePercentage)
                .HasPrecision(5, 2)
                .HasColumnName("PFSharePercentage");
            entity.Property(e => e.Relationship).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeFamilyCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeefamily_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeFamilyEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_employeefamily_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.EmployeeFamilyUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_employeefamily_user");
        });

        modelBuilder.Entity<EmployeeOtherCourse>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("EmployeeOtherCourses_pkey");

            entity.Property(e => e.CourseAppraisal).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Institute).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Qualification).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EmployeeOtherCourseCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.EmployeeOtherCourseEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .HasConstraintName("fk_editedby");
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

        modelBuilder.Entity<EmployeeType>(entity =>
        {
            entity.HasKey(e => e.EmpTypeId).HasName("employee_types_pkey");

            entity.ToTable("employee_types");

            entity.Property(e => e.EmpTypeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("emp_type_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EditedBy).HasColumnName("edited_by");
            entity.Property(e => e.EmpType)
                .HasMaxLength(50)
                .HasColumnName("emp_type");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.ReasonId).HasColumnName("reason_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ExceptionLogs_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<ExceptionTypeMaster>(entity =>
        {
            entity.HasKey(e => e.ExceptionTypeId).HasName("ExceptionTypeMaster_pkey");

            entity.ToTable("ExceptionTypeMaster");

            entity.HasIndex(e => e.ExceptionTypeCode, "ExceptionTypeMaster_ExceptionTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayColor).HasMaxLength(7);
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.ExceptionTypeCode).HasMaxLength(30);
            entity.Property(e => e.ExceptionTypeName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAutoResolvable).HasDefaultValue(false);
            entity.Property(e => e.NotificationRequired).HasDefaultValue(true);
            entity.Property(e => e.RequiresApproval).HasDefaultValue(true);
            entity.Property(e => e.Severity)
                .HasMaxLength(10)
                .HasDefaultValueSql("'MEDIUM'::character varying");
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasKey(e => e.LanguageId).HasName("Language_pkey");

            entity.ToTable("Language");

            entity.Property(e => e.LanguageId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LanguageName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.LanguageCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.LanguageEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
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

        modelBuilder.Entity<LeaveTransaction>(entity =>
        {
            entity.HasKey(e => e.LeaveTransactionId).HasName("leave_transactions_pkey");

            entity.ToTable("leave_transactions");

            entity.Property(e => e.LeaveTransactionId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("leave_transaction_id");
            entity.Property(e => e.ApprovedBy).HasColumnName("approved_by");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EditedBy).HasColumnName("edited_by");
            entity.Property(e => e.FromDate).HasColumnName("from_date");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsApproved)
                .HasDefaultValue(false)
                .HasColumnName("is_approved");
            entity.Property(e => e.LeaveDetail).HasColumnName("leave_detail");
            entity.Property(e => e.LeaveReason)
                .HasMaxLength(200)
                .HasColumnName("leave_reason");
            entity.Property(e => e.LeaveTypeId).HasColumnName("leave_type_id");
            entity.Property(e => e.NumberOfDays).HasColumnName("number_of_days");
            entity.Property(e => e.ReasonId).HasColumnName("reason_id");
            entity.Property(e => e.ToDate).HasColumnName("to_date");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.HasKey(e => e.LeaveTypeId).HasName("leave_types_pkey");

            entity.ToTable("leave_types");

            entity.Property(e => e.LeaveTypeId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("leave_type_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EditedBy).HasColumnName("edited_by");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LeaveLimit).HasColumnName("leave_limit");
            entity.Property(e => e.LeaveType1)
                .HasMaxLength(50)
                .HasColumnName("leave_type");
            entity.Property(e => e.ReasonId).HasColumnName("reason_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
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

        modelBuilder.Entity<MasterMetum>(entity =>
        {
            entity.HasKey(e => e.MasterId).HasName("MasterMeta_pkey");

            entity.Property(e => e.MasterId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MasterName).HasMaxLength(50);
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

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MenuEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");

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

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuTransactionCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.MenuTransactionEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");

            entity.HasOne(d => d.Role).WithMany(p => p.MenuTransactions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_menutr_role");
        });

        modelBuilder.Entity<MonthlyAttendanceSummary2025>(entity =>
        {
            entity.HasKey(e => new { e.SummaryId, e.SummaryDate }).HasName("MonthlyAttendanceSummary_2025_pkey");

            entity.ToTable("MonthlyAttendanceSummary_2025");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month }, "IX_MonthlySummary_2025_UserYearMonth");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month, e.SummaryDate }, "MonthlyAttendanceSummary_2025_UserId_Year_Month_SummaryDate_key").IsUnique();

            entity.Property(e => e.SummaryId).HasDefaultValueSql("nextval('\"MonthlyAttendanceSummary_SummaryId_seq\"'::regclass)");
            entity.Property(e => e.AbsentDays).HasDefaultValue((short)0);
            entity.Property(e => e.CompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyLeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.HalfDays).HasDefaultValue((short)0);
            entity.Property(e => e.HolidayDays).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.LateDays).HasDefaultValue((short)0);
            entity.Property(e => e.LeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(8, 2);
            entity.Property(e => e.PresentDays).HasDefaultValue((short)0);
            entity.Property(e => e.RegularHours).HasPrecision(8, 2);
            entity.Property(e => e.TotalEarlyLeaveMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalLateMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalWorkedHours).HasPrecision(8, 2);
            entity.Property(e => e.WeekendDays).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<MonthlyAttendanceSummary2026>(entity =>
        {
            entity.HasKey(e => new { e.SummaryId, e.SummaryDate }).HasName("MonthlyAttendanceSummary_2026_pkey");

            entity.ToTable("MonthlyAttendanceSummary_2026");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month }, "IX_MonthlySummary_2026_UserYearMonth");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month, e.SummaryDate }, "MonthlyAttendanceSummary_2026_UserId_Year_Month_SummaryDate_key").IsUnique();

            entity.Property(e => e.SummaryId).HasDefaultValueSql("nextval('\"MonthlyAttendanceSummary_SummaryId_seq\"'::regclass)");
            entity.Property(e => e.AbsentDays).HasDefaultValue((short)0);
            entity.Property(e => e.CompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyLeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.HalfDays).HasDefaultValue((short)0);
            entity.Property(e => e.HolidayDays).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.LateDays).HasDefaultValue((short)0);
            entity.Property(e => e.LeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(8, 2);
            entity.Property(e => e.PresentDays).HasDefaultValue((short)0);
            entity.Property(e => e.RegularHours).HasPrecision(8, 2);
            entity.Property(e => e.TotalEarlyLeaveMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalLateMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalWorkedHours).HasPrecision(8, 2);
            entity.Property(e => e.WeekendDays).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<MonthlyAttendanceSummary2027>(entity =>
        {
            entity.HasKey(e => new { e.SummaryId, e.SummaryDate }).HasName("MonthlyAttendanceSummary_2027_pkey");

            entity.ToTable("MonthlyAttendanceSummary_2027");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month }, "IX_MonthlySummary_2027_UserYearMonth");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month, e.SummaryDate }, "MonthlyAttendanceSummary_2027_UserId_Year_Month_SummaryDate_key").IsUnique();

            entity.Property(e => e.SummaryId).HasDefaultValueSql("nextval('\"MonthlyAttendanceSummary_SummaryId_seq\"'::regclass)");
            entity.Property(e => e.AbsentDays).HasDefaultValue((short)0);
            entity.Property(e => e.CompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyLeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.HalfDays).HasDefaultValue((short)0);
            entity.Property(e => e.HolidayDays).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.LateDays).HasDefaultValue((short)0);
            entity.Property(e => e.LeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(8, 2);
            entity.Property(e => e.PresentDays).HasDefaultValue((short)0);
            entity.Property(e => e.RegularHours).HasPrecision(8, 2);
            entity.Property(e => e.TotalEarlyLeaveMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalLateMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalWorkedHours).HasPrecision(8, 2);
            entity.Property(e => e.WeekendDays).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<MonthlyAttendanceSummary2028>(entity =>
        {
            entity.HasKey(e => new { e.SummaryId, e.SummaryDate }).HasName("MonthlyAttendanceSummary_2028_pkey");

            entity.ToTable("MonthlyAttendanceSummary_2028");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month }, "IX_MonthlySummary_2028_UserYearMonth");

            entity.HasIndex(e => new { e.UserId, e.Year, e.Month, e.SummaryDate }, "MonthlyAttendanceSummary_2028_UserId_Year_Month_SummaryDate_key").IsUnique();

            entity.Property(e => e.SummaryId).HasDefaultValueSql("nextval('\"MonthlyAttendanceSummary_SummaryId_seq\"'::regclass)");
            entity.Property(e => e.AbsentDays).HasDefaultValue((short)0);
            entity.Property(e => e.CompliancePercentage).HasPrecision(5, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EarlyLeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.HalfDays).HasDefaultValue((short)0);
            entity.Property(e => e.HolidayDays).HasDefaultValue((short)0);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.LateDays).HasDefaultValue((short)0);
            entity.Property(e => e.LeaveDays).HasDefaultValue((short)0);
            entity.Property(e => e.OvertimeHours).HasPrecision(8, 2);
            entity.Property(e => e.PresentDays).HasDefaultValue((short)0);
            entity.Property(e => e.RegularHours).HasPrecision(8, 2);
            entity.Property(e => e.TotalEarlyLeaveMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalLateMinutes).HasDefaultValue(0);
            entity.Property(e => e.TotalWorkedHours).HasPrecision(8, 2);
            entity.Property(e => e.WeekendDays).HasDefaultValue((short)0);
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
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.OfficialEmail).HasMaxLength(200);
            entity.Property(e => e.PersonalEmail).HasMaxLength(200);
            entity.Property(e => e.PlaceOfBirth).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.ShortName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PersonalDatumCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_personal_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PersonalDatumEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_personal_editedby");

            entity.HasOne(d => d.User).WithMany(p => p.PersonalDatumUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_personal_user");
        });

        modelBuilder.Entity<PreviousEmployment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PreviousEmployment_pkey");

            entity.ToTable("PreviousEmployment");

            entity.Property(e => e.CompanyName).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FunctionalArea).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Others).HasMaxLength(250);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PreviousEmploymentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_prevemp_createdby");

            entity.HasOne(d => d.Designation).WithMany(p => p.PreviousEmployments)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_designation");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.PreviousEmploymentEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_editedby");

            entity.HasOne(d => d.Role).WithMany(p => p.PreviousEmployments)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_prevemp_role");

            entity.HasOne(d => d.User).WithMany(p => p.PreviousEmploymentUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_prevemp_user");
        });

        modelBuilder.Entity<PunchModeMaster>(entity =>
        {
            entity.HasKey(e => e.PunchModeId).HasName("PunchModeMaster_pkey");

            entity.ToTable("PunchModeMaster");

            entity.HasIndex(e => e.PunchModeCode, "PunchModeMaster_PunchModeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsSecure).HasDefaultValue(true);
            entity.Property(e => e.PunchModeCode).HasMaxLength(20);
            entity.Property(e => e.PunchModeName).HasMaxLength(50);
            entity.Property(e => e.RequiresBiometric).HasDefaultValue(false);
            entity.Property(e => e.RequiresLocation).HasDefaultValue(false);
            entity.Property(e => e.RequiresPhoto).HasDefaultValue(false);
        });

        modelBuilder.Entity<PunchTypeMaster>(entity =>
        {
            entity.HasKey(e => e.PunchTypeId).HasName("PunchTypeMaster_pkey");

            entity.ToTable("PunchTypeMaster");

            entity.HasIndex(e => e.PunchTypeCode, "PunchTypeMaster_PunchTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsEntry).HasDefaultValue(true);
            entity.Property(e => e.PunchTypeCode).HasMaxLength(20);
            entity.Property(e => e.PunchTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<Reason202509>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_09_pkey");

            entity.ToTable("Reason_2025_09");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202510>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_10_pkey");

            entity.ToTable("Reason_2025_10");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202511>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_11_pkey");

            entity.ToTable("Reason_2025_11");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<Reason202512>(entity =>
        {
            entity.HasKey(e => new { e.ReasonId, e.EditedAt }).HasName("Reason_2025_12_pkey");

            entity.ToTable("Reason_2025_12");

            entity.Property(e => e.ReasonId).HasDefaultValueSql("nextval('\"Reason_ReasonId_seq\"'::regclass)");
            entity.Property(e => e.EditedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.TableName).HasMaxLength(150);
        });

        modelBuilder.Entity<RegularizationTypeMaster>(entity =>
        {
            entity.HasKey(e => e.RegularizationTypeId).HasName("RegularizationTypeMaster_pkey");

            entity.ToTable("RegularizationTypeMaster");

            entity.HasIndex(e => e.RegularizationTypeCode, "RegularizationTypeMaster_RegularizationTypeCode_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.DisplayOrder).HasDefaultValue((short)999);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxDaysAllowed).HasDefaultValue((short)30);
            entity.Property(e => e.RegularizationTypeCode).HasMaxLength(30);
            entity.Property(e => e.RegularizationTypeName).HasMaxLength(100);
            entity.Property(e => e.RequiresDocuments).HasDefaultValue(false);
            entity.Property(e => e.RequiresHrapproval)
                .HasDefaultValue(false)
                .HasColumnName("RequiresHRApproval");
            entity.Property(e => e.RequiresManagerApproval).HasDefaultValue(true);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("Role_pkey");

            entity.ToTable("Role");

            entity.Property(e => e.RoleId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("Shift_pkey");

            entity.ToTable("Shift");

            entity.Property(e => e.ShiftId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.EndTime).HasPrecision(4, 2);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftName).HasMaxLength(20);
            entity.Property(e => e.StartTime).HasPrecision(4, 2);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ShiftCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.ShiftEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
        });

        modelBuilder.Entity<ShiftRoster>(entity =>
        {
            entity.HasKey(e => e.RosterId).HasName("ShiftRoster_pkey");

            entity.ToTable("ShiftRoster");

            entity.HasIndex(e => new { e.IsActive, e.RosterDate }, "IX_Roster_Active").HasFilter("(\"IsActive\" = true)");

            entity.HasIndex(e => new { e.ShiftId, e.RosterDate }, "IX_Roster_Shift_Date");

            entity.HasIndex(e => new { e.UserId, e.RosterDate }, "IX_Roster_User_Date").IsDescending(false, true);

            entity.HasIndex(e => new { e.UserId, e.RosterDate }, "ShiftRoster_UserId_RosterDate_key").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CustomEndTime).HasColumnType("time with time zone");
            entity.Property(e => e.CustomStartTime).HasColumnType("time with time zone");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsHoliday).HasDefaultValue(false);
            entity.Property(e => e.IsOnCall).HasDefaultValue(false);
            entity.Property(e => e.IsTraining).HasDefaultValue(false);
            entity.Property(e => e.IsWeekOff).HasDefaultValue(false);

            entity.HasOne(d => d.Shift).WithMany(p => p.ShiftRosters)
                .HasForeignKey(d => d.ShiftId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Roster_Shift");

            entity.HasOne(d => d.User).WithMany(p => p.ShiftRosters)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Roster_User");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasName("State_pkey");

            entity.ToTable("State");

            entity.Property(e => e.StateId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StateName).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.StateCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.StateEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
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

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TeamCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_createdby");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.TeamEditedByNavigations)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_role_editedby");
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

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InverseCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_createdby");

            entity.HasOne(d => d.Department).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_department");

            entity.HasOne(d => d.Designation).WithMany(p => p.Users)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_designation");

            entity.HasOne(d => d.EditedByNavigation).WithMany(p => p.InverseEditedByNavigation)
                .HasForeignKey(d => d.EditedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_users_editedby");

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

        modelBuilder.Entity<VCurrentMonthAttendance>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CurrentMonthAttendance");

            entity.Property(e => e.DepartmentName).HasMaxLength(50);
            entity.Property(e => e.DesignationName).HasMaxLength(50);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.UserName).HasMaxLength(200);
        });

        modelBuilder.Entity<VDailyAttendanceDashboard>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_DailyAttendanceDashboard");
        });

        modelBuilder.Entity<VExceptionSummary>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ExceptionSummary");

            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.ExceptionTypeName).HasMaxLength(100);
            entity.Property(e => e.Severity).HasMaxLength(10);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(200);
        });

        modelBuilder.Entity<VPunchAnalysis>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_PunchAnalysis");

            entity.Property(e => e.DeviceTypeName).HasMaxLength(100);
            entity.Property(e => e.EmployeeCode).HasMaxLength(10);
            entity.Property(e => e.LocationName).HasMaxLength(100);
            entity.Property(e => e.PunchModeName).HasMaxLength(50);
            entity.Property(e => e.PunchTypeName).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(200);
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
        modelBuilder.HasSequence("Reason_ReasonId_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
