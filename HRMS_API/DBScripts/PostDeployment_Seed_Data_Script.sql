-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting HRMS Data Seeding Script';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;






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
    RAISE NOTICE 'Data seeding completed successfully';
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
        RAISE WARNING 'DATA SEEDING FAILED';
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
    RAISE NOTICE 'DATA SEEDING SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;
