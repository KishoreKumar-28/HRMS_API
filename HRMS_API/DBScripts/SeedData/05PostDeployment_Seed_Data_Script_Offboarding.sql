-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting HRMS Data Seeding Script 03';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;

----------------------------------------------------------
-- OFFBOARDING 
----------------------------------------------------------


-- ================================
-- TemplateTypeMaster
-- ================================
INSERT INTO public."TemplateTypeMaster" VALUES (4, 'Relieving', true, 1, CURRENT_TIMESTAMP, NULL, NULL);


-- ================================
-- OffboardExitType
-- ================================
INSERT INTO public."OffboardExitType" OVERRIDING SYSTEM VALUE VALUES (1, 'Resignation', 'R', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitType" OVERRIDING SYSTEM VALUE VALUES (2, 'Termination', 'TERM', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);

-- ================================
-- OffboardExitReason 
-- ================================
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (1, 'Better Opportunity', 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (2, 'Career Change', 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (3, 'Relocation', 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (4, 'Company Reasons', 2, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (5, 'Medical Reason', 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."OffboardExitReason" OVERRIDING SYSTEM VALUE VALUES (6, 'Relocation', 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);

-- ================================
-- ClearanceType 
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

-- ================================
-- ExitInterviewQuestion
-- ================================

INSERT INTO "ExitInterviewQuestion"
("QuestionText", "QuestionType", "IsRequired", "DisplayOrder", "CompanyId", "CreatedBy")
VALUES
('Reason for Leaving', 'Dropdown', TRUE, 1, NULL, 1),
('Experience With Manager', 'Rating', TRUE, 2, NULL, 1),
('Role Satisfaction', 'Rating', TRUE, 3, NULL, 1),
('Work Environment Feedback', 'Text', FALSE, 4, NULL, 1),
('Areas for Improvement', 'Text', FALSE, 5, NULL, 1),
('What Did You Like the Most?', 'Text', FALSE, 6, NULL, 1),
('Would You Consider Rejoining?', 'YesNo', TRUE, 7, NULL, 1),
('Additional Comments', 'Text', FALSE, 8, NULL, 1);



--------------------------------------
-- SET NEXT VALs for insert record
--------------------------------------
DO $$
DECLARE
    r RECORD;
    v_max BIGINT;
BEGIN
    FOR r IN
        SELECT
            n.nspname AS schema_name,
            c.relname AS table_name,
            a.attname AS column_name,
            pg_get_serial_sequence(
                format('%I.%I', n.nspname, c.relname),
                a.attname
            ) AS seq_name
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        JOIN pg_attribute a ON a.attrelid = c.oid
        WHERE c.relkind = 'r'
          AND n.nspname NOT IN ('pg_catalog', 'information_schema')
          AND a.attnum > 0
          AND NOT a.attisdropped
          AND pg_get_serial_sequence(
                format('%I.%I', n.nspname, c.relname),
                a.attname
              ) IS NOT NULL
    LOOP
        EXECUTE format(
            'SELECT MAX(%I) FROM %I.%I',
            r.column_name,
            r.schema_name,
            r.table_name
        )
        INTO v_max;

        EXECUTE format(
            'SELECT setval(%L, %s, true)',
            r.seq_name,
            COALESCE(v_max, 1)
        );
    END LOOP;
END $$;


-- =============================================
-- Error Handling and Commit
-- =============================================

-- Check for any errors during execution
DO $$
DECLARE
    error_occurred BOOLEAN := FALSE;
    error_message TEXT;
    error_detail TEXT;
    error_hint TEXT;
BEGIN
    -- If we reach here without errors, log success
    RAISE NOTICE '05 Data seeding completed successfully';
    RAISE NOTICE 'All records has beencreated/updated';
    RAISE NOTICE 'Timestamp: %', NOW();
    
EXCEPTION
    WHEN OTHERS THEN
        -- Capture error details
        GET STACKED DIAGNOSTICS
            error_message = MESSAGE_TEXT,
            error_detail = PG_EXCEPTION_DETAIL,
            error_hint = PG_EXCEPTION_HINT;
        
        -- Log comprehensive error information
        RAISE WARNING '========================================';
        RAISE WARNING '05 DATA SEEDING FAILED';
        RAISE WARNING '========================================';
        RAISE WARNING 'Error Message: %', error_message;
        RAISE WARNING 'Error Detail: %', COALESCE(error_detail, 'No additional details');
        RAISE WARNING 'Error Hint: %', COALESCE(error_hint, 'No hints available');
        RAISE WARNING 'Timestamp: %', NOW();
        RAISE WARNING '========================================';
        RAISE WARNING 'INITIATING ROLLBACK OF ALL CHANGES';
        RAISE WARNING '========================================';
        
        -- Re-raise the exception to trigger ROLLBACK
        RAISE EXCEPTION 'Data seeding failed: %', error_message;
END $$;

-- Commit all record changes atomically
-- If any error occurred above, this COMMIT will not be reached
-- and PostgreSQL will automatically ROLLBACK the entire transaction
COMMIT;

-- Final success message
DO $$
BEGIN
    RAISE NOTICE '========================================';
    RAISE NOTICE '05 DATA SEEDING SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;
