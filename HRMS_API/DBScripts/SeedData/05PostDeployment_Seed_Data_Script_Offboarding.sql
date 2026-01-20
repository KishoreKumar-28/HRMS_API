-- =========================================================
-- HRMS DATA SEEDING – OFFBOARDING
-- =========================================================

DO $$
BEGIN
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';

    RAISE NOTICE 'Starting Data Seeding';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

BEGIN;

-- ================================
-- ClearanceType (Hardcoded)
-- ================================
INSERT INTO "ClearanceType"
("ClearanceTypeId", "ClearanceName", "CompanyId", "IsActive", "CreatedBy")
OVERRIDING SYSTEM VALUE
VALUES
(1, 'IT Clearance', NULL, TRUE, 1),
(2, 'Admin Clearance', NULL, TRUE, 1),
(3, 'HR Clearance', NULL, TRUE, 1);

-- ================================
-- OffboardingChecklistTemplate
-- ================================

-- IT Clearance
INSERT INTO "OffboardingChecklistTemplate"
("TemplateId", "ClearanceTypeId", "CompanyId", "ItemLabel", "DisplayOrder", "IsActive", "CreatedBy")
OVERRIDING SYSTEM VALUE
VALUES
(1, 1, NULL, 'Laptop/Computer Returned?', 1, TRUE, 1),
(2, 1, NULL, 'Mobile Phone Returned?', 2, TRUE, 1),
(3, 1, NULL, 'Keys/Access Cards Returned?', 3, TRUE, 1),
(4, 1, NULL, 'Other Equipment Returned?', 4, TRUE, 1),
(5, 1, NULL, 'Email Account Deactivated?', 5, TRUE, 1),
(6, 1, NULL, 'System Access Revoked?', 6, TRUE, 1),
(7, 1, NULL, 'VPN Access Revoked?', 7, TRUE, 1),
(8, 1, NULL, 'Software Licenses Deactivated?', 8, TRUE, 1);

-- Admin Clearance
INSERT INTO "OffboardingChecklistTemplate"
("TemplateId", "ClearanceTypeId", "CompanyId", "ItemLabel", "DisplayOrder", "IsActive", "CreatedBy")
OVERRIDING SYSTEM VALUE
VALUES
(9, 2, NULL, 'ID Card Collected?', 1, TRUE, 1),
(10, 2, NULL, 'Seating Area Cleared?', 2, TRUE, 1),
(11, 2, NULL, 'Locker Keys Returned?', 3, TRUE, 1),
(12, 2, NULL, 'Access Badge Disabled?', 4, TRUE, 1);

-- HR Clearance
INSERT INTO "OffboardingChecklistTemplate"
("TemplateId", "ClearanceTypeId", "CompanyId", "ItemLabel", "DisplayOrder", "IsActive", "CreatedBy")
OVERRIDING SYSTEM VALUE
VALUES
(14, 3, NULL, 'Final Settlement Initiated?', 2, TRUE, 1);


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
