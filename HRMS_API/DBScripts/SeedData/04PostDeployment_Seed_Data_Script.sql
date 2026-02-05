-- =========================================================
-- HRMS DATA SEEDING – BIOMETRIC & PERMISSIONS
-- =========================================================

DO $$
BEGIN
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';

    RAISE NOTICE 'Starting Data Seeding';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

BEGIN;

------------------------------------------------------------
-- BIOMETRIC CONNECTION MASTER SEED
------------------------------------------------------------
INSERT INTO "BiometricConnectionMaster"
(
    "CompanyId",
    "BranchId",
    "DeviceTypeId",
    "EncryptedConnectionString",
    "CreatedBy"
)
SELECT
    'b875bb95-e2c6-4415-bdd0-da6d8b659123',
    1,
    5,
    pgp_sym_encrypt(
        'Server=172.16.36.242;Database=etimetracklite1;User Id=HRMS;Password=Krypt0$@12345;Encrypt=True;TrustServerCertificate=True;',
        'BIO_DB_SECRET_2026'
    ),
    1
WHERE NOT EXISTS
(
    SELECT 1
    FROM "BiometricConnectionMaster"
    WHERE "CompanyId" = 'b875bb95-e2c6-4415-bdd0-da6d8b659123'
      AND "BranchId" = 1
      AND "DeviceTypeId" = 5
);

------------------------------------------------------------
-- BIOMETRIC PUNCH TABLE CONFIG
------------------------------------------------------------
INSERT INTO "BiometricPunchTableConfig"
(
    "BiometricConnectionId",
    "TablePattern",
    "UserColumnName",
    "DateTimeColumnName",
    "DirectionColumnName",
    "IsActive",
    "CreatedBy",
    "CreatedAt"
)
SELECT
    bcm."Id",
    'DeviceLogs_{MM}_{YYYY}',
    'UserId',
    'LogDate',
    'Direction',
    TRUE,
    1,
    NOW()
FROM "BiometricConnectionMaster" bcm
WHERE bcm."CompanyId" = 'b875bb95-e2c6-4415-bdd0-da6d8b659123'
  AND bcm."DeviceTypeId" = 5
  AND NOT EXISTS
  (
      SELECT 1
      FROM "BiometricPunchTableConfig" bpt
      WHERE bpt."BiometricConnectionId" = bcm."Id"
  );

------------------------------------------------------------
-- PERMISSION MODULES
------------------------------------------------------------
INSERT INTO "PermissionModules"
("ModuleId","ModuleName","Description","IsActive","CreatedBy","CreatedAt")
VALUES
(19,'Company','Company-level configuration and settings management',TRUE,1,NOW()),
(20,'AttendanceReport','Attendance reporting permissions',TRUE,1,NOW()),
(21, 'Manual Attendance', 'Permission to update attendance records by admin and HR Manager', true, 1, NOW());
ON CONFLICT ("ModuleId") DO NOTHING;

------------------------------------------------------------
-- ATTEDNANCE STATUS MASTER - NEW LEAVE TYPES
------------------------------------------------------------
INSERT INTO "AttendanceStatusMaster" (
    "StatusId",
    "StatusCode",
    "StatusName",
    "ShortCode",
    "IsActive",
    "CreatedBy",
    "CreatedAt",
    "IsPresent",
    "IsAbsent",
    "IsLeave",
    "IsWeekOff",
    "IsHoliday",
    "IsWFH",
    "IsLossOfPay",
    "CountsAsPaid",
    "IsHalfDayApplicable"
)
VALUES (
    22,
    'SPOUSE_BIRTHDAY',
    'Spouse Birthday',
    'SB',
    TRUE,
    1,
    CURRENT_TIMESTAMP,
    FALSE,
    FALSE,
    TRUE,
    FALSE,
    FALSE,
    FALSE,
    FALSE,
    TRUE,
    TRUE
);
INSERT INTO "AttendanceStatusMaster" (
    "StatusId",
    "StatusCode",
    "StatusName",
    "ShortCode",
    "IsActive",
    "CreatedBy",
    "CreatedAt",
    "IsPresent",
    "IsAbsent",
    "IsLeave",
    "IsWeekOff",
    "IsHoliday",
    "IsWFH",
    "IsLossOfPay",
    "CountsAsPaid",
    "IsHalfDayApplicable"
)
VALUES (
    23,
    'WEDDING_ANNIVERSARY',
    'Wedding Anniversary',
    'WA',
    TRUE,
    1,
    CURRENT_TIMESTAMP,
    FALSE,
    FALSE,
    TRUE,
    FALSE,
    FALSE,
    FALSE,
    FALSE,
    TRUE,
    TRUE
);

------------------------------------------------------------
-- PERMISSIONS
------------------------------------------------------------
INSERT INTO "Permissions"
("PermissionName","Description","IsActive","CreatedBy","CreatedAt","ModuleId")
VALUES
('company.view.config','View company configuration',TRUE,1,NOW(),19),
('company.manage.config','Manage company configuration',TRUE,1,NOW(),19),
('attendance.report.listview.all','View attendance list all',TRUE,1,NOW(),20),
('attendance.report.listview.team','View attendance list team',TRUE,1,NOW(),20),
('attendance.report.listview.own','View attendance list own',TRUE,1,NOW(),20),
('attendance.report.summaryview.all','View summary all',TRUE,1,NOW(),20),
('attendance.report.summaryview.team','View summary team',TRUE,1,NOW(),20),
('attendance.report.summaryview.own','View summary own',TRUE,1,NOW(),20),
('attendance.report.lateview.all','View late report all',TRUE,1,NOW(),20),
('attendance.report.lateview.team','View late report team',TRUE,1,NOW(),20)
-- HR Manual Attendance Override
('attendance.manual.override',
'Manually override employee attendance',
TRUE, 1, NOW(), 21),
 
-- Attendance Freeze / Unfreeze
('attendance.freeze',
'Freeze attendance for employees',
TRUE, 1, NOW(), 21),
 
('attendance.unfreeze',
'Unfreeze attendance for employees',
TRUE, 1, NOW(), 21),
 
-- View Freeze / Unfreeze Status
('attendance.freeze.view',
'View frozen or unfrozen attendance records',
TRUE, 1, NOW(), 21)
ON CONFLICT DO NOTHING;

------------------------------------------------------------
-- ALIGN SERIAL SEQUENCES
------------------------------------------------------------
DO $$
DECLARE r RECORD;
BEGIN
    FOR r IN
        SELECT pg_get_serial_sequence(format('%I.%I', schemaname, tablename), columnname) seq
        FROM pg_tables t
        JOIN information_schema.columns c
          ON c.table_name = t.tablename
         AND c.table_schema = t.schemaname
        WHERE schemaname = 'public'
          AND pg_get_serial_sequence(format('%I.%I', schemaname, tablename), columnname) IS NOT NULL
    LOOP
        EXECUTE format(
            'SELECT setval(%L, COALESCE(MAX(id),1), true) FROM %s',
            r.seq, split_part(r.seq,'.',1)
        );
    END LOOP;
END $$;

COMMIT;

DO $$
BEGIN
    RAISE NOTICE 'DATA SEEDING COMPLETED SUCCESSFULLY';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;
