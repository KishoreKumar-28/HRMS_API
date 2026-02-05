-- =============================================
-- OFFBOARDING Schema Deployment Script
-- =============================================

-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting OFFBOARDING Schema Deployment Script';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;


-- ================================
-- EmployeeNoticePeriod
-- ================================
CREATE TABLE IF NOT EXISTS "EmployeeNoticePeriod" (
    "EmpNoticeId"           INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
	"EmpTypeId" 		   INT NOT NULL,
    "NoticeDays"           INT NOT NULL,
	"CompanyId" 		   UUID  NULL, 
	"IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
	"CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT
	
	-- Add ForeignKey References
);

-- ================================
-- EmployeeOffboards
-- ================================
CREATE TABLE IF NOT EXISTS "EmployeeOffboards" (
    "OffboardId"           BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "EmpId"                INT NOT NULL,
	"CompanyId" 		   UUID  NULL,    
    "ResignationDate"      DATE NOT NULL, -- Mostly current date
	"ExitTypeId"           INT NOT NULL,
	"ExitReasonId"		   INT NOT NULL,
	"EmployeeRemarks"      VARCHAR(500) NULL DEFAULT NULL,
	"PersonalEmail" 	   VARCHAR(50) NOT NULL,
	"PersonalNumber"       BIGINT NOT NULL,
    "RequestedEndDate"     DATE NULL DEFAULT NULL,
    "NoticeDays"           INT NOT NULL,
    "EmploymentEndDate"    DATE NOT NULL,
	"EmploymentEndDateChangedBy" INT DEFAULT NULL,
    "IsNoticeWaived"       BOOLEAN DEFAULT FALSE,
	"IsNoticeWaivedChangedBy" INT DEFAULT NULL,
    "OffboardingStatus" VARCHAR(50) NOT NULL, -- Initiated, Withdrawn, Approved, InProgress, Completed
	"RelievingLetterUrl" VARCHAR(200) DEFAULT NULL,
    "RelievingLetterSentAt" TIMESTAMPTZ DEFAULT NULL,
	"RelievingLetterSentBy" INT DEFAULT NULL,
	"IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
	"CreatedBy" INT NOT NULL,
    "EditedBy" INT DEFAULT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,
	
	-- Add ForeignKey References
	  CONSTRAINT fk_employeeoffboards_user
		FOREIGN KEY ("EmpId") REFERENCES "Users"("UserId")
		ON DELETE CASCADE,
		
    CONSTRAINT fk_employeeoffboards_audit 
        FOREIGN KEY ("AuditId") REFERENCES "AuditLog"("AuditId")
        ON DELETE CASCADE
		
);

-- ================================
-- OffboardApprovals
-- ================================
CREATE TABLE IF NOT EXISTS "OffboardApprovals" (
	 "ApprovalId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "OffboardId" BIGINT NOT NULL,
    "ApproverId" INT NOT NULL,
    "ApproverRole" VARCHAR(50) NOT NULL, 
        -- Manager | SkipLevel | HR | CFO

    "Decision" VARCHAR(20) NOT NULL DEFAULT 'Pending',
        -- Pending | Approved | Rejected

    "Feedback" TEXT,
    "DecidedAt" TIMESTAMPTZ,

    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT
);


-- ================================
-- OffboardExitType
-- ================================
CREATE TABLE IF NOT EXISTS "OffboardExitType" (
    "ExitTypeId" INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "ExitTypeName" VARCHAR(50) NOT NULL,
	"ShortCode" VARCHAR(10) NOT NULL,
	"CompanyId" UUID NULL,
	
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,
    
    CONSTRAINT fk_offboardexittype_audit 
        FOREIGN KEY ("AuditId") 
        REFERENCES "AuditLog"("AuditId")
        ON DELETE CASCADE
);

-- ================================
-- OffboardExitReason
-- ================================
CREATE TABLE IF NOT EXISTS "OffboardExitReason" (
    "ExitReasonId" INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "ExitReasonName" VARCHAR(50) NOT NULL,
	"ExitTypeId" INT NOT NULL,
	"CompanyId" UUID NULL,
	
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,
    
	CONSTRAINT fk_offboardexitreason_exittype 
        FOREIGN KEY ("ExitTypeId") REFERENCES "OffboardExitType"("ExitTypeId")
        ON DELETE CASCADE,
		
    CONSTRAINT fk_offboardexitreason_audit 
        FOREIGN KEY ("AuditId") 
        REFERENCES "AuditLog"("AuditId")
        ON DELETE CASCADE
);


ALTER TABLE public."EmployeeOffboards"
    ADD CONSTRAINT fk_employeeoffboards_exitType
    FOREIGN KEY ("ExitTypeId") REFERENCES "OffboardExitType"("ExitTypeId");
	
	
ALTER TABLE public."EmployeeOffboards"
    ADD CONSTRAINT fk_employeeoffboards_exitReason
    FOREIGN KEY ("ExitReasonId") REFERENCES "OffboardExitReason"("ExitReasonId");

-- ================================
-- ClearanceType -- Static Master
-- ================================	
CREATE TABLE IF NOT EXISTS "ClearanceType" (
    "ClearanceTypeId" INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "ClearanceName" VARCHAR(100) NOT NULL, -- IT Clearance, HR Clearance, Admin Clearance
	"CompanyId" 		   UUID  NULL, 
	"IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT
    
);


-- ================================
-- OffboardingChecklistTemplate - Static Master
-- ================================

CREATE TABLE IF NOT EXISTS "OffboardingChecklistTemplate" (
	"TemplateId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "ClearanceTypeId" INT NOT NULL,
	"CompanyId" 		   UUID  NULL, 
    "ItemLabel" VARCHAR(200) NOT NULL,
    "DisplayOrder" INT NOT NULL,

    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,

    CONSTRAINT fk_template_clearance_type
        FOREIGN KEY ("ClearanceTypeId")
        REFERENCES "ClearanceType"("ClearanceTypeId")
        ON DELETE CASCADE
);
	
-- ================================
-- EmployeeOffboardingClearance -- one row per clearance per offboarding -- ITClearance is one clearance, HR Clearance is another one so 2 in total
-- ================================

CREATE TABLE IF NOT EXISTS "EmployeeOffboardingClearance" (
	"EmployeeClearanceId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "OffboardId" BIGINT NOT NULL,

    "ClearanceTypeId" INT NOT NULL,

    "Status" VARCHAR(30) NOT NULL,
    "CompletedAt" TIMESTAMPTZ,
    "CompletedBy" INT,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,

    CONSTRAINT fk_emp_clearance_offboard
        FOREIGN KEY ("OffboardId")
        REFERENCES "EmployeeOffboards"("OffboardId")
        ON DELETE CASCADE,

    CONSTRAINT fk_emp_clearance_type
        FOREIGN KEY ("ClearanceTypeId")
        REFERENCES "ClearanceType"("ClearanceTypeId")
		
);

-- ================================
-- EmployeeOffboardingChecklist
-- ================================
CREATE TABLE IF NOT EXISTS "EmployeeOffboardingChecklist" (
    "ChecklistId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "EmployeeClearanceId" BIGINT NOT NULL,

    "ItemLabel" VARCHAR(200) NOT NULL,
    "IsChecked" BOOLEAN, -- NULL = not answered, TRUE = Yes, FALSE = No
	
    "UpdatedBy" INT,
    "UpdatedAt" TIMESTAMPTZ,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT fk_emp_clearance_checklist
        FOREIGN KEY ("EmployeeClearanceId")
        REFERENCES "EmployeeOffboardingClearance"("EmployeeClearanceId")
        ON DELETE CASCADE
);

-- ================================
-- ExitInterviewQuestion
-- ================================
CREATE TABLE IF NOT EXISTS "ExitInterviewQuestion" (
    "QuestionId" SMALLINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "QuestionText" VARCHAR(300) NOT NULL,
    "QuestionType" VARCHAR(30) NOT NULL, -- Dropdown, Rating, Text, YesNo

    "IsRequired" BOOLEAN NOT NULL DEFAULT TRUE,
    "DisplayOrder" INT NOT NULL,
	"CompanyId" UUID  NULL DEFAULT NULL, 
	
	"IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT
	
);

-- ================================
-- ExitInterviewResponse
-- ================================
CREATE TABLE IF NOT EXISTS "ExitInterviewResponse" (
    "ResponseId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "OffboardId" BIGINT NOT NULL,
    "EmpId" INT NOT NULL,
    "QuestionId" SMALLINT NOT NULL,

    "AnswerText" VARCHAR(1000),
    "AnswerRating" INT,
    "AnswerBoolean" BOOLEAN,

    "CreatedBy" INT NOT NULL,
    "EditedBy" INT,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMPTZ,
    "AuditId" BIGINT,
	
	CONSTRAINT fk_exitinterview_offboard
        FOREIGN KEY ("OffboardId")
        REFERENCES "EmployeeOffboards"("OffboardId")
        ON DELETE CASCADE,

    CONSTRAINT fk_exitinterview_question
        FOREIGN KEY ("QuestionId")
        REFERENCES "ExitInterviewQuestion" ("QuestionId")
        ON DELETE CASCADE
		
);


-- ================================
-- EmployeeOffboardStateHistory
-- ================================
CREATE TABLE IF NOT EXISTS  "EmployeeOffboardStateHistory" (
    "HistoryId" BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "OffboardId" BIGINT NOT NULL,
    "FromStatus" VARCHAR(50) NOT NULL,
    "ToStatus" VARCHAR(50) NOT NULL,
    "Remarks" TEXT,
    "ChangedBy" VARCHAR(200) NOT NULL,
    "ChangedAt" TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Title" VARCHAR(150),
    "Description" VARCHAR(200),

    CONSTRAINT fk_offboard_history
        FOREIGN KEY ("OffboardId")
        REFERENCES "EmployeeOffboards"("OffboardId")
        ON DELETE CASCADE
);


ALTER TABLE "OffboardApprovals" ADD COLUMN "ApprovalType" VARCHAR(100) NOT NULL;

ALTER TABLE "OffboardApprovals" ALTER COLUMN "ApproverId" DROP NOT NULL;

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
    RAISE NOTICE 'Schema deployment completed successfully';
    RAISE NOTICE 'All database objects created/updated';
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
        RAISE WARNING 'SCHEMA DEPLOYMENT FAILED';
        RAISE WARNING '========================================';
        RAISE WARNING 'Error Message: %', error_message;
        RAISE WARNING 'Error Detail: %', COALESCE(error_detail, 'No additional details');
        RAISE WARNING 'Error Hint: %', COALESCE(error_hint, 'No hints available');
        RAISE WARNING 'Timestamp: %', NOW();
        RAISE WARNING '========================================';
        RAISE WARNING 'INITIATING ROLLBACK OF ALL CHANGES';
        RAISE WARNING '========================================';
        
        -- Re-raise the exception to trigger ROLLBACK
        RAISE EXCEPTION 'Schema deployment failed: %', error_message;
END $$;

-- Commit all schema changes atomically
-- If any error occurred above, this COMMIT will not be reached
-- and PostgreSQL will automatically ROLLBACK the entire transaction
COMMIT;

-- Final success message
DO $$
BEGIN
    RAISE NOTICE '========================================';
    RAISE NOTICE 'SCHEMA DEPLOYMENT SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;