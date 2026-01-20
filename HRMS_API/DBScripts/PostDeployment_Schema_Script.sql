-- =============================================
-- PostgreSQL Schema Deployment Script
-- Description: Creates HRMS database schema with all tables, sequences, constraints, and indexes
-- Usage: Execute in PostgreSQL database
-- =============================================

-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting HRMS Schema Deployment Script';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;

--
-- TOC entry 218 (class 1259 OID 84323)
-- Name: AchievementTypes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AchievementTypes" (
    "AchievementTypeId" integer NOT NULL,
    "TypeName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."AchievementTypes" OWNER TO postgres;

--
-- TOC entry 217 (class 1259 OID 84322)
-- Name: AchievementTypes_AchievementTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."AchievementTypes" ALTER COLUMN "AchievementTypeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."AchievementTypes_AchievementTypeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 220 (class 1259 OID 84331)
-- Name: ApproveCheckList; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."ApproveCheckList" (
    "ApproveCheckListId" smallint NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CompanyId" uuid NOT NULL,
    "CheckListId" integer
);


ALTER TABLE public."ApproveCheckList" OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 84330)
-- Name: ApproveCheckList_ApproveCheckListId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."ApproveCheckList" ALTER COLUMN "ApproveCheckListId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ApproveCheckList_ApproveCheckListId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 222 (class 1259 OID 84339)
-- Name: AssignShift; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AssignShift" (
    "AssignShiftId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "ShiftId" smallint NOT NULL,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer,
    "ShiftDate" date NOT NULL
);


ALTER TABLE public."AssignShift" OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 84338)
-- Name: AssignShift_AssignShiftId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."AssignShift" ALTER COLUMN "AssignShiftId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."AssignShift_AssignShiftId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 224 (class 1259 OID 84347)
-- Name: AttendanceDevices; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendanceDevices" (
    "DeviceId" integer NOT NULL,
    "DeviceName" character varying(100) NOT NULL,
    "DeviceTypeId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."AttendanceDevices" OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 84346)
-- Name: AttendanceDevices_DeviceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendanceDevices_DeviceId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendanceDevices_DeviceId_seq" OWNER TO postgres;

--
-- TOC entry 6582 (class 0 OID 0)
-- Dependencies: 223
-- Name: AttendanceDevices_DeviceId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendanceDevices_DeviceId_seq" OWNED BY public."AttendanceDevices"."DeviceId";


--
-- TOC entry 226 (class 1259 OID 84356)
-- Name: AttendanceLocations; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendanceLocations" (
    "LocationId" integer NOT NULL,
    "LocationName" character varying(100) NOT NULL,
    "Latitude" numeric(9,6),
    "Longitude" numeric(9,6),
    "RadiusMeters" integer DEFAULT 200 NOT NULL,
    "IsGeoFencingEnabled" boolean DEFAULT false NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."AttendanceLocations" OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 84355)
-- Name: AttendanceLocations_LocationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendanceLocations_LocationId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendanceLocations_LocationId_seq" OWNER TO postgres;

--
-- TOC entry 6583 (class 0 OID 0)
-- Dependencies: 225
-- Name: AttendanceLocations_LocationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendanceLocations_LocationId_seq" OWNED BY public."AttendanceLocations"."LocationId";


--
-- TOC entry 228 (class 1259 OID 84367)
-- Name: AttendancePolicies; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendancePolicies" (
    "PolicyId" integer NOT NULL,
    "PolicyName" character varying(100) NOT NULL,
    "Description" text,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "StandardWorkingHours" numeric(4,2) DEFAULT 8.00 NOT NULL,
    "MinWorkingHours" numeric(4,2) DEFAULT 6.00 NOT NULL,
    "MaxWorkingHours" numeric(4,2) DEFAULT 12.00 NOT NULL,
    "BreakTime" numeric(4,2) DEFAULT 1.00 NOT NULL,
    "IsBreakDeductible" boolean DEFAULT true NOT NULL,
    "GracePeriodMinutes" smallint DEFAULT 15 NOT NULL,
    "MaxLateAllowedMinutes" smallint DEFAULT 60 NOT NULL,
    "EarlyGoingAllowedMinutes" smallint DEFAULT 30 NOT NULL,
    "OvertimeStartsAfter" numeric(4,2) DEFAULT 8.00 NOT NULL,
    "OvertimeMultiplier" numeric(3,2) DEFAULT 1.50 NOT NULL,
    "MaxOvertimeHours" numeric(4,2) DEFAULT 4.00 NOT NULL,
    "WeekendOvertimeMultiplier" numeric(3,2) DEFAULT 2.00 NOT NULL,
    "HolidayOvertimeMultiplier" numeric(3,2) DEFAULT 2.50 NOT NULL,
    "HalfDayThresholdHours" numeric(4,2) DEFAULT 4.00 NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "EffectiveFrom" date NOT NULL,
    "EffectiveTo" date,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "EnforceLateCheckinStrictly" boolean NOT NULL,
    "EnforceEarlyCheckoutStrictly" boolean NOT NULL
);


ALTER TABLE public."AttendancePolicies" OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 84366)
-- Name: AttendancePolicies_PolicyId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendancePolicies_PolicyId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendancePolicies_PolicyId_seq" OWNER TO postgres;

--
-- TOC entry 6584 (class 0 OID 0)
-- Dependencies: 227
-- Name: AttendancePolicies_PolicyId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendancePolicies_PolicyId_seq" OWNED BY public."AttendancePolicies"."PolicyId";


--
-- TOC entry 230 (class 1259 OID 84392)
-- Name: AttendancePunches; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendancePunches" (
    "PunchId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "PunchDate" date NOT NULL,
    "PunchDateTime" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "PunchTypeId" integer NOT NULL,
    "PunchModeId" integer NOT NULL,
    "DeviceId" integer,
    "LocationId" integer,
    "Latitude" numeric(9,6),
    "Longitude" numeric(9,6),
    "IPAddress" inet,
    "IsProcessed" boolean DEFAULT false NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public."AttendancePunches" OWNER TO postgres;

--
-- TOC entry 229 (class 1259 OID 84391)
-- Name: AttendancePunches_PunchId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendancePunches_PunchId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendancePunches_PunchId_seq" OWNER TO postgres;

--
-- TOC entry 6585 (class 0 OID 0)
-- Dependencies: 229
-- Name: AttendancePunches_PunchId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendancePunches_PunchId_seq" OWNED BY public."AttendancePunches"."PunchId";


--
-- TOC entry 232 (class 1259 OID 84406)
-- Name: AttendanceRegularization; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendanceRegularization" (
    "RegularizationId" bigint NOT NULL,
    "AttendanceId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "RegularizationTypeId" integer NOT NULL,
    "StatusId" integer NOT NULL,
    "Remarks" text,
    "ReviewerUserId" integer,
    "ReviewerComments" text,
    "ReviewedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "AttendanceDate" date NOT NULL,
    "IsRead" boolean
);


ALTER TABLE public."AttendanceRegularization" OWNER TO postgres;

--
-- TOC entry 231 (class 1259 OID 84405)
-- Name: AttendanceRegularization_RegularizationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendanceRegularization_RegularizationId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendanceRegularization_RegularizationId_seq" OWNER TO postgres;

--
-- TOC entry 6586 (class 0 OID 0)
-- Dependencies: 231
-- Name: AttendanceRegularization_RegularizationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendanceRegularization_RegularizationId_seq" OWNED BY public."AttendanceRegularization"."RegularizationId";


--
-- TOC entry 234 (class 1259 OID 84417)
-- Name: AttendanceStatusMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AttendanceStatusMaster" (
    "StatusId" integer NOT NULL,
    "StatusCode" character varying(30) NOT NULL,
    "StatusName" character varying(100) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."AttendanceStatusMaster" OWNER TO postgres;

--
-- TOC entry 233 (class 1259 OID 84416)
-- Name: AttendanceStatusMaster_StatusId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AttendanceStatusMaster_StatusId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AttendanceStatusMaster_StatusId_seq" OWNER TO postgres;

--
-- TOC entry 6587 (class 0 OID 0)
-- Dependencies: 233
-- Name: AttendanceStatusMaster_StatusId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AttendanceStatusMaster_StatusId_seq" OWNED BY public."AttendanceStatusMaster"."StatusId";


--
-- TOC entry 236 (class 1259 OID 84428)
-- Name: AuditLog; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AuditLog" (
    "AuditId" bigint NOT NULL,
    "TableName" character varying(150),
    "RecordId" text,
    "OldValue" text,
    "NewValue" text,
    "AuditInfo" text,
    "EditBy" integer,
    "EditedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public."AuditLog" OWNER TO postgres;

--
-- TOC entry 235 (class 1259 OID 84427)
-- Name: AuditLog_AuditId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."AuditLog" ALTER COLUMN "AuditId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."AuditLog_AuditId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 238 (class 1259 OID 84437)
-- Name: AuthToken; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."AuthToken" (
    "Id" bigint NOT NULL,
    "UserId" integer,
    "TokenHash" text NOT NULL,
    "IssuedAt" timestamp with time zone DEFAULT now(),
    "ExpiresAt" timestamp with time zone NOT NULL,
    "RevokedAt" timestamp with time zone,
    "ReplacedByHash" text,
    "IpAddress" inet,
    "UserAgent" text,
    "DeviceId" text,
    "TempUserId" integer
);


ALTER TABLE public."AuthToken" OWNER TO postgres;

--
-- TOC entry 237 (class 1259 OID 84436)
-- Name: AuthToken_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."AuthToken_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."AuthToken_Id_seq" OWNER TO postgres;

--
-- TOC entry 6588 (class 0 OID 0)
-- Dependencies: 237
-- Name: AuthToken_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."AuthToken_Id_seq" OWNED BY public."AuthToken"."Id";


--
-- TOC entry 240 (class 1259 OID 84449)
-- Name: Branch; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Branch" (
    "BranchId" smallint NOT NULL,
    "BranchName" character varying(50) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."Branch" OWNER TO postgres;

--
-- TOC entry 242 (class 1259 OID 84457)
-- Name: BranchAddress; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."BranchAddress" (
    "BranchAddressId" smallint NOT NULL,
    "Address" character varying(200),
    "CityId" smallint,
    "StateId" smallint,
    "CountryId" smallint,
    "Pincode" bigint,
    "BranchId" smallint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."BranchAddress" OWNER TO postgres;

--
-- TOC entry 241 (class 1259 OID 84456)
-- Name: BranchAddress_BranchAddressId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."BranchAddress" ALTER COLUMN "BranchAddressId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."BranchAddress_BranchAddressId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 239 (class 1259 OID 84448)
-- Name: Branch_BranchId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Branch" ALTER COLUMN "BranchId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Branch_BranchId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 244 (class 1259 OID 84465)
-- Name: CandidateExperience; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CandidateExperience" (
    "ExperienceId" integer NOT NULL,
    "Experience" character varying(200),
    "JobTitle" character varying(200),
    "CompanyName" character varying(200),
    "StartDate" date,
    "EndDate" date,
    "Address" character varying(300),
    "ContactInfo" character varying(150),
    "CandidateId" integer NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."CandidateExperience" OWNER TO postgres;

--
-- TOC entry 243 (class 1259 OID 84464)
-- Name: CandidateExperience_ExperienceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."CandidateExperience_ExperienceId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."CandidateExperience_ExperienceId_seq" OWNER TO postgres;

--
-- TOC entry 6589 (class 0 OID 0)
-- Dependencies: 243
-- Name: CandidateExperience_ExperienceId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."CandidateExperience_ExperienceId_seq" OWNED BY public."CandidateExperience"."ExperienceId";


--
-- TOC entry 246 (class 1259 OID 84476)
-- Name: CandidateOfferStatus; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CandidateOfferStatus" (
    "Id" integer NOT NULL,
    "CandidateId" integer NOT NULL,
    "IsOfferReleased" boolean,
    "IsOfferAccepted" boolean,
    "OfferLetterUrl" text,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."CandidateOfferStatus" OWNER TO postgres;

--
-- TOC entry 245 (class 1259 OID 84475)
-- Name: CandidateOfferStatus_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."CandidateOfferStatus_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."CandidateOfferStatus_Id_seq" OWNER TO postgres;

--
-- TOC entry 6590 (class 0 OID 0)
-- Dependencies: 245
-- Name: CandidateOfferStatus_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."CandidateOfferStatus_Id_seq" OWNED BY public."CandidateOfferStatus"."Id";


--
-- TOC entry 248 (class 1259 OID 84487)
-- Name: CandidateScreening; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CandidateScreening" (
    "CandidateId" integer NOT NULL,
    "MRFId" integer NOT NULL,
    "CandidateName" character varying(200) NOT NULL,
    "Gender" character varying(20) NOT NULL,
    "DOB" date NOT NULL,
    "EmailId" character varying(200) NOT NULL,
    "ContactNumber" character varying(20) NOT NULL,
    "HighestQualification" character varying(200) NOT NULL,
    "Specialization" character varying(200) NOT NULL,
    "Institution" character varying(200) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CurrentCTC" character varying(50) NOT NULL,
    "ExpectedCTC" character varying(50) NOT NULL,
    "Location" character varying(200) NOT NULL,
    "HRRemark" text NOT NULL,
    "EmployeeSource" character varying(100) NOT NULL,
    "ReferralEmployeeId" integer,
    "StatusId" integer,
    "ApprovedBy" integer,
    "IsOfferReleased" boolean,
    "DepartmentId" smallint,
    "CompanyId" uuid,
    "BranchId" smallint,
    "NoticePeriod" character varying(50),
    "IsAddCandidate" boolean DEFAULT false,
    "Percentage" numeric(5,2),
    "EducationStartDate" date,
    "EducationEndDate" date,
    "ResumeName" character varying(255),
    "ResumeUrl" character varying(500),
    "OverallStatusId" integer,
    "Reason" text,
    "AddressLine1" character varying(300),
    "AddressLine2" character varying(300),
    "AddressLine3" character varying(300),
    "CityId" smallint,
    "StateId" smallint,
    "CountryId" smallint,
    "AlternateContactNumber" character varying(20),
    "EmergencyContactPersonName" character varying(100),
    "EmergencyContactNumber" character varying(20),
    "Domicile" character varying(50),
    "PlaceOfBirth" character varying(50),
    "Religion" character varying(20),
    "IsSpeciallyAbled" boolean,
    "Nationality" character varying(50),
    "ReasonId" bigint
);


ALTER TABLE public."CandidateScreening" OWNER TO postgres;

--
-- TOC entry 247 (class 1259 OID 84486)
-- Name: CandidateScreening_CandidateId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CandidateScreening" ALTER COLUMN "CandidateId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."CandidateScreening_CandidateId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 250 (class 1259 OID 84498)
-- Name: CategoryMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CategoryMaster" (
    "CategoryId" integer NOT NULL,
    "CategoryName" character varying(100) NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedBy" integer,
    "UpdatedAt" timestamp with time zone
);


ALTER TABLE public."CategoryMaster" OWNER TO postgres;

--
-- TOC entry 249 (class 1259 OID 84497)
-- Name: CategoryMaster_CategoryId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."CategoryMaster_CategoryId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."CategoryMaster_CategoryId_seq" OWNER TO postgres;

--
-- TOC entry 6591 (class 0 OID 0)
-- Dependencies: 249
-- Name: CategoryMaster_CategoryId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."CategoryMaster_CategoryId_seq" OWNED BY public."CategoryMaster"."CategoryId";


--
-- TOC entry 252 (class 1259 OID 84506)
-- Name: CertificateReimbursement; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CertificateReimbursement" (
    "CertificateReimbursementId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "TotalAmount" numeric(18,2),
    "CertificateName" character varying(50),
    "CertificateDate" date,
    "BillPeriod" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "StatusId" integer NOT NULL,
    "FinanceStatusId" integer,
    "ReportingHeadApprovedBy" integer,
    "ReportingHeadApprovedAt" timestamp with time zone,
    "HRManagerApprovedBy" integer,
    "HRManagerApprovedAt" timestamp with time zone,
    "FinanceApprovedBy" integer,
    "FinanceApprovedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer
);


ALTER TABLE public."CertificateReimbursement" OWNER TO postgres;

--
-- TOC entry 251 (class 1259 OID 84505)
-- Name: CertificateReimbursement_CertificateReimbursementId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CertificateReimbursement" ALTER COLUMN "CertificateReimbursementId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."CertificateReimbursement_CertificateReimbursementId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 254 (class 1259 OID 84515)
-- Name: CertificationCourse; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CertificationCourse" (
    "CourseId" integer NOT NULL,
    "IsCertification" boolean NOT NULL,
    "CertificationCourseName" character varying(200),
    "Institute" character varying(50),
    "InstituteName" character varying(200),
    "ValidUpto" character varying(10),
    "YearOfPassing" character varying(10),
    "CourseAppraisal" character varying(50),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "ReasonId" bigint,
    "UserId" integer NOT NULL,
    "IsActive" boolean DEFAULT true,
    "StatusId" integer
);


ALTER TABLE public."CertificationCourse" OWNER TO postgres;

--
-- TOC entry 253 (class 1259 OID 84514)
-- Name: CertificationCourse_CourseId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CertificationCourse" ALTER COLUMN "CourseId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."CertificationCourse_CourseId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 256 (class 1259 OID 84525)
-- Name: CheckList; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CheckList" (
    "CheckListId" integer NOT NULL,
    "CheckListName" character varying(100) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."CheckList" OWNER TO postgres;

--
-- TOC entry 255 (class 1259 OID 84524)
-- Name: CheckList_CheckListId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CheckList" ALTER COLUMN "CheckListId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."CheckList_CheckListId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 258 (class 1259 OID 84533)
-- Name: City; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."City" (
    "CityId" smallint NOT NULL,
    "CityName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "StateId" smallint
);


ALTER TABLE public."City" OWNER TO postgres;

--
-- TOC entry 257 (class 1259 OID 84532)
-- Name: City_CityId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."City" ALTER COLUMN "CityId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."City_CityId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 260 (class 1259 OID 84541)
-- Name: CompOffMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CompOffMaster" (
    "CompOffId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "WorkDate" date NOT NULL,
    "WorkedHours" numeric(5,2) NOT NULL,
    "RequiredHours" numeric(5,2) NOT NULL,
    "StatusId" integer NOT NULL,
    "ExpiryDate" date,
    "Remarks" text,
    "ApprovedBy" integer,
    "ApprovedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "IsRead" boolean
);


ALTER TABLE public."CompOffMaster" OWNER TO postgres;

--
-- TOC entry 259 (class 1259 OID 84540)
-- Name: CompOffMaster_CompOffId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."CompOffMaster_CompOffId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."CompOffMaster_CompOffId_seq" OWNER TO postgres;

--
-- TOC entry 6592 (class 0 OID 0)
-- Dependencies: 259
-- Name: CompOffMaster_CompOffId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."CompOffMaster_CompOffId_seq" OWNED BY public."CompOffMaster"."CompOffId";


--
-- TOC entry 261 (class 1259 OID 84551)
-- Name: Company; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Company" (
    "CompanyId" uuid DEFAULT gen_random_uuid() NOT NULL,
    "Name" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."Company" OWNER TO postgres;

--
-- TOC entry 263 (class 1259 OID 84560)
-- Name: ContactAddress; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."ContactAddress" (
    "AddressId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Address" character varying(200),
    "CountryId" smallint,
    "StateId" smallint,
    "CityId" smallint,
    "CityOthers" character varying(100),
    "PinCode" character varying(10),
    "MobileNo" character varying(15),
    "IsSameAsPermanent" boolean,
    "PermanentAddress" character varying(200),
    "PermanentCountryId" smallint,
    "PermanentStateId" smallint,
    "PermanentCityId" smallint,
    "PermanentCityOthers" character varying(100),
    "PermanentPinCode" character varying(10),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer,
    "EditedBy" integer,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true,
    "StatusId" integer
);


ALTER TABLE public."ContactAddress" OWNER TO postgres;

--
-- TOC entry 262 (class 1259 OID 84559)
-- Name: ContactAddress_AddressId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."ContactAddress" ALTER COLUMN "AddressId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ContactAddress_AddressId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 265 (class 1259 OID 84570)
-- Name: CoreSkills; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CoreSkills" (
    "SkillId" integer NOT NULL,
    "SkillName" character varying(150) NOT NULL,
    "Notes" character varying(500) NOT NULL,
    "LevelOfProficiency" integer NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "UserId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "StatusId" integer NOT NULL
);


ALTER TABLE public."CoreSkills" OWNER TO postgres;

--
-- TOC entry 264 (class 1259 OID 84569)
-- Name: CoreSkills_SkillId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CoreSkills" ALTER COLUMN "SkillId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."CoreSkills_SkillId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 267 (class 1259 OID 84580)
-- Name: CostCenter; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."CostCenter" (
    "CostCenterId" bigint NOT NULL,
    "CostCenterName" character varying(500) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CostCenterCode" character varying(15) NOT NULL
);


ALTER TABLE public."CostCenter" OWNER TO postgres;

--
-- TOC entry 266 (class 1259 OID 84579)
-- Name: CostCenter_CostCenterId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."CostCenter" ALTER COLUMN "CostCenterId" ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME public."CostCenter_CostCenterId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 269 (class 1259 OID 84589)
-- Name: Country; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Country" (
    "CountryId" smallint NOT NULL,
    "CountryName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."Country" OWNER TO postgres;

--
-- TOC entry 268 (class 1259 OID 84588)
-- Name: Country_CountryId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Country" ALTER COLUMN "CountryId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Country_CountryId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 271 (class 1259 OID 84597)
-- Name: DailyAttendance; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DailyAttendance" (
    "AttendanceId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "AttendanceDate" date NOT NULL,
    "CheckInTime" timestamp with time zone,
    "CheckOutTime" timestamp with time zone,
    "TotalHours" numeric(5,2),
    "WorkingHours" numeric(5,2),
    "BreakHours" numeric(5,2),
    "AttendanceStatusId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."DailyAttendance" OWNER TO postgres;

--
-- TOC entry 270 (class 1259 OID 84596)
-- Name: DailyAttendance_AttendanceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."DailyAttendance_AttendanceId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."DailyAttendance_AttendanceId_seq" OWNER TO postgres;

--
-- TOC entry 6593 (class 0 OID 0)
-- Dependencies: 270
-- Name: DailyAttendance_AttendanceId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."DailyAttendance_AttendanceId_seq" OWNED BY public."DailyAttendance"."AttendanceId";


--
-- TOC entry 273 (class 1259 OID 84608)
-- Name: DataReimbursement; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DataReimbursement" (
    "DataReimbursementId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "TotalAmount" numeric(18,2),
    "BillNo" character varying(50),
    "BillDate" date,
    "BillPeriod" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "StatusId" integer NOT NULL,
    "FinanceStatusId" integer,
    "ReportingHeadApprovedBy" integer,
    "ReportingHeadApprovedAt" timestamp with time zone,
    "HRManagerApprovedBy" integer,
    "HRManagerApprovedAt" timestamp with time zone,
    "FinanceApprovedBy" integer,
    "FinanceApprovedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer
);


ALTER TABLE public."DataReimbursement" OWNER TO postgres;

--
-- TOC entry 272 (class 1259 OID 84607)
-- Name: DataReimbursement_DataReimbursementId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."DataReimbursement" ALTER COLUMN "DataReimbursementId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."DataReimbursement_DataReimbursementId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 275 (class 1259 OID 84617)
-- Name: Department; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Department" (
    "DepartmentId" smallint NOT NULL,
    "DepartmentName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CompanyId" uuid NOT NULL
);


ALTER TABLE public."Department" OWNER TO postgres;

--
-- TOC entry 274 (class 1259 OID 84616)
-- Name: Department_DepartmentId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Department" ALTER COLUMN "DepartmentId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Department_DepartmentId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 277 (class 1259 OID 84625)
-- Name: Designation; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Designation" (
    "DesignationId" smallint NOT NULL,
    "DesignationName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CompanyId" uuid NOT NULL
);


ALTER TABLE public."Designation" OWNER TO postgres;

--
-- TOC entry 276 (class 1259 OID 84624)
-- Name: Designation_DesignationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Designation" ALTER COLUMN "DesignationId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Designation_DesignationId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 279 (class 1259 OID 84633)
-- Name: DeviceTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DeviceTypeMaster" (
    "DeviceTypeId" integer NOT NULL,
    "DeviceTypeCode" character varying(30) NOT NULL,
    "DeviceTypeName" character varying(100) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."DeviceTypeMaster" OWNER TO postgres;

--
-- TOC entry 278 (class 1259 OID 84632)
-- Name: DeviceTypeMaster_DeviceTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."DeviceTypeMaster_DeviceTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."DeviceTypeMaster_DeviceTypeId_seq" OWNER TO postgres;

--
-- TOC entry 6594 (class 0 OID 0)
-- Dependencies: 278
-- Name: DeviceTypeMaster_DeviceTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."DeviceTypeMaster_DeviceTypeId_seq" OWNED BY public."DeviceTypeMaster"."DeviceTypeId";


--
-- TOC entry 281 (class 1259 OID 84644)
-- Name: DeviceUserMap; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DeviceUserMap" (
    "DeviceUserMapId" integer NOT NULL,
    "DeviceId" integer NOT NULL,
    "DeviceUserCode" character varying(100) NOT NULL,
    "UserId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


ALTER TABLE public."DeviceUserMap" OWNER TO postgres;

--
-- TOC entry 280 (class 1259 OID 84643)
-- Name: DeviceUserMap_DeviceUserMapId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."DeviceUserMap_DeviceUserMapId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."DeviceUserMap_DeviceUserMapId_seq" OWNER TO postgres;

--
-- TOC entry 6595 (class 0 OID 0)
-- Dependencies: 280
-- Name: DeviceUserMap_DeviceUserMapId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."DeviceUserMap_DeviceUserMapId_seq" OWNED BY public."DeviceUserMap"."DeviceUserMapId";


--
-- TOC entry 283 (class 1259 OID 84655)
-- Name: DocumentType; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DocumentType" (
    "DocumentTypeId" integer NOT NULL,
    "DocumentTypeMasterId" integer NOT NULL,
    "DocumentTypeName" character varying(250) NOT NULL,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint
);


ALTER TABLE public."DocumentType" OWNER TO postgres;

--
-- TOC entry 285 (class 1259 OID 84664)
-- Name: DocumentTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DocumentTypeMaster" (
    "DocumentTypeMasterId" integer NOT NULL,
    "DocumentTypeMasterName" character varying(250) NOT NULL,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint NULL,
    "Type" character varying(50)
);


ALTER TABLE public."DocumentTypeMaster" OWNER TO postgres;

--
-- TOC entry 284 (class 1259 OID 84663)
-- Name: DocumentTypeMaster_DocumentTypeMasterId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."DocumentTypeMaster" ALTER COLUMN "DocumentTypeMasterId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."DocumentTypeMaster_DocumentTypeMasterId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 282 (class 1259 OID 84654)
-- Name: DocumentType_DocumentTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."DocumentType" ALTER COLUMN "DocumentTypeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."DocumentType_DocumentTypeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 287 (class 1259 OID 84673)
-- Name: DrivingData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."DrivingData" (
    "DLId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "HasLicense" boolean,
    "TwoWheeler" boolean,
    "FourWheeler" boolean,
    "National" boolean,
    "International" boolean,
    "LicenseNo" character varying(20),
    "IsActive" boolean DEFAULT true,
    "PlaceOfIssue" character varying(50),
    "ValidMonth" character varying(50),
    "ValidYear" character varying(50),
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."DrivingData" OWNER TO postgres;

--
-- TOC entry 286 (class 1259 OID 84672)
-- Name: DrivingData_DLId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."DrivingData" ALTER COLUMN "DLId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."DrivingData_DLId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 289 (class 1259 OID 84681)
-- Name: EmailConfiguration; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmailConfiguration" (
    "EmailConfigId" bigint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "ModuleName" character varying(150) NOT NULL,
    "SubModuleName" character varying(150),
    "Subject" character varying(255) NOT NULL,
    "FromAddress" character varying(255) NOT NULL,
    "ToAddress" text,
    "CcAddress" text,
    "BccAddress" text,
    "Body" text NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "FromName" character varying(150)
);


ALTER TABLE public."EmailConfiguration" OWNER TO postgres;

--
-- TOC entry 288 (class 1259 OID 84680)
-- Name: EmailConfiguration_EmailConfigId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EmailConfiguration_EmailConfigId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EmailConfiguration_EmailConfigId_seq" OWNER TO postgres;

--
-- TOC entry 6596 (class 0 OID 0)
-- Dependencies: 288
-- Name: EmailConfiguration_EmailConfigId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EmailConfiguration_EmailConfigId_seq" OWNED BY public."EmailConfiguration"."EmailConfigId";


--
-- TOC entry 291 (class 1259 OID 84692)
-- Name: EmployeeAchievements; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeAchievements" (
    "AchievementId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "AchievementApplicable" boolean NOT NULL,
    "Achievement" character varying(100),
    "AchievementTypeId" integer,
    "Notes" character varying(500),
    "StatusId" integer NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true
);


ALTER TABLE public."EmployeeAchievements" OWNER TO postgres;

--
-- TOC entry 290 (class 1259 OID 84691)
-- Name: EmployeeAchievements_AchievementId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeAchievements" ALTER COLUMN "AchievementId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeAchievements_AchievementId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 293 (class 1259 OID 84702)
-- Name: EmployeeAttendancePolicies; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeAttendancePolicies" (
    "MappingId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "PolicyId" integer NOT NULL,
    "EffectiveFrom" date NOT NULL,
    "EffectiveTo" date,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."EmployeeAttendancePolicies" OWNER TO postgres;

--
-- TOC entry 292 (class 1259 OID 84701)
-- Name: EmployeeAttendancePolicies_MappingId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EmployeeAttendancePolicies_MappingId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EmployeeAttendancePolicies_MappingId_seq" OWNER TO postgres;

--
-- TOC entry 6597 (class 0 OID 0)
-- Dependencies: 292
-- Name: EmployeeAttendancePolicies_MappingId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EmployeeAttendancePolicies_MappingId_seq" OWNED BY public."EmployeeAttendancePolicies"."MappingId";


--
-- TOC entry 295 (class 1259 OID 84713)
-- Name: EmployeeBand; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeBand" (
    "BandId" bigint NOT NULL,
    "BandName" character varying(100) NOT NULL,
    "BandCode" character varying(20) NOT NULL,
    "Description" text,
    "MinSalary" numeric(12,2),
    "MaxSalary" numeric(12,2),
    "CompanyId" uuid,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."EmployeeBand" OWNER TO postgres;

--
-- TOC entry 294 (class 1259 OID 84712)
-- Name: EmployeeBand_BandId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeBand" ALTER COLUMN "BandId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeBand_BandId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 297 (class 1259 OID 84725)
-- Name: EmployeeBankInfo; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeBankInfo" (
    "BankInfoId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "EffectiveDate" date NOT NULL,
    "PaymentTransaction" character varying(50) NOT NULL,
    "IFSCCode" character varying(15) NOT NULL,
    "BranchName" character varying(100) NOT NULL,
    "BankAccountName" character varying(100) NOT NULL,
    "BankAccountNo" character varying(30) NOT NULL,
    "AccountName" character varying(100) NOT NULL,
    "AttachmentFilePath" character varying(250) NOT NULL,
    "StatusId" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true,
    "ReasonId" bigint,
    "AttachmentFilePathName" character varying(250)
);


ALTER TABLE public."EmployeeBankInfo" OWNER TO postgres;

--
-- TOC entry 296 (class 1259 OID 84724)
-- Name: EmployeeBankInfo_BankInfoId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeBankInfo" ALTER COLUMN "BankInfoId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeBankInfo_BankInfoId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 299 (class 1259 OID 84735)
-- Name: EmployeeFamily; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeFamily" (
    "FamilyId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "MemberName" character varying(50) NOT NULL,
    "Relationship" character varying(50) NOT NULL,
    "DateOfBirth" timestamp with time zone,
    "Occupation" character varying(200),
    "IncomePerAnnum" numeric(18,2),
    "NomineeForPF" boolean DEFAULT false,
    "PFSharePercentage" numeric(5,2),
    "NomineeForGratuity" boolean DEFAULT false,
    "GratuitySharePercentage" numeric(5,2),
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "StatusId" integer DEFAULT 3 NOT NULL
);


ALTER TABLE public."EmployeeFamily" OWNER TO postgres;

--
-- TOC entry 298 (class 1259 OID 84734)
-- Name: EmployeeFamily_FamilyId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeFamily" ALTER COLUMN "FamilyId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeFamily_FamilyId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 301 (class 1259 OID 84746)
-- Name: EmployeeGrades; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeGrades" (
    "GradeId" bigint NOT NULL,
    "GradeCode" character varying(20) NOT NULL,
    "GradeName" character varying(100) NOT NULL,
    "Description" character varying(300),
    "CompanyId" uuid,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "BandId" bigint
);


ALTER TABLE public."EmployeeGrades" OWNER TO postgres;

--
-- TOC entry 300 (class 1259 OID 84745)
-- Name: EmployeeGrades_GradeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeGrades" ALTER COLUMN "GradeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeGrades_GradeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 303 (class 1259 OID 84756)
-- Name: EmployeeNoticePeriod; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeNoticePeriod" (
    "EmpNoticeId" integer NOT NULL,
    "EmpTypeId" integer NOT NULL,
    "NoticeDays" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."EmployeeNoticePeriod" OWNER TO postgres;

--
-- TOC entry 302 (class 1259 OID 84755)
-- Name: EmployeeNoticePeriod_EmpNoticeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeNoticePeriod" ALTER COLUMN "EmpNoticeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeNoticePeriod_EmpNoticeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 305 (class 1259 OID 84764)
-- Name: EmployeeOffboards; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeOffboards" (
    "OffboardId" bigint NOT NULL,
    "EmpId" integer NOT NULL,
    "ResignationDate" date NOT NULL,
    "RequestedEndDate" date,
    "NoticeDays" integer NOT NULL,
    "EmploymentEndDate" date NOT NULL,
    "IsNoticeWaived" boolean DEFAULT false,
    "Remarks" text,
    "ExitInterviewRemarks" text,
    "OffboardingStatus" character varying(50) NOT NULL,
    "RelievingLetterSentAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "CompanyId" uuid
);


ALTER TABLE public."EmployeeOffboards" OWNER TO postgres;

--
-- TOC entry 304 (class 1259 OID 84763)
-- Name: EmployeeOffboards_OffboardId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeOffboards" ALTER COLUMN "OffboardId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeOffboards_OffboardId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 307 (class 1259 OID 84775)
-- Name: EmployeeOtherCourses; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeOtherCourses" (
    "CourseId" integer NOT NULL,
    "UserId" integer,
    "Qualification" character varying(100),
    "Institute" character varying(100),
    "YearOfPassing" integer,
    "CourseAppraisal" character varying(100),
    "Status" boolean,
    "IsActive" boolean DEFAULT true,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsOtherCourse" boolean,
    "ReasonId" bigint,
    "StatusId" integer DEFAULT 3
);


ALTER TABLE public."EmployeeOtherCourses" OWNER TO postgres;

--
-- TOC entry 306 (class 1259 OID 84774)
-- Name: EmployeeOtherCourses_CourseId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EmployeeOtherCourses_CourseId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EmployeeOtherCourses_CourseId_seq" OWNER TO postgres;

--
-- TOC entry 6598 (class 0 OID 0)
-- Dependencies: 306
-- Name: EmployeeOtherCourses_CourseId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EmployeeOtherCourses_CourseId_seq" OWNED BY public."EmployeeOtherCourses"."CourseId";


--
-- TOC entry 309 (class 1259 OID 84785)
-- Name: EmployeePrefixMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeePrefixMaster" (
    "PrefixId" integer NOT NULL,
    "Prefix" character varying(10) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "EmpTypeId" integer NOT NULL,
    "Sequence" integer DEFAULT 0 NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."EmployeePrefixMaster" OWNER TO postgres;

--
-- TOC entry 308 (class 1259 OID 84784)
-- Name: EmployeePrefixMaster_PrefixId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EmployeePrefixMaster_PrefixId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EmployeePrefixMaster_PrefixId_seq" OWNER TO postgres;

--
-- TOC entry 6599 (class 0 OID 0)
-- Dependencies: 308
-- Name: EmployeePrefixMaster_PrefixId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EmployeePrefixMaster_PrefixId_seq" OWNED BY public."EmployeePrefixMaster"."PrefixId";


--
-- TOC entry 311 (class 1259 OID 84797)
-- Name: EmployeeQualification; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeQualification" (
    "QualificationId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Qualification" character varying(200) NOT NULL,
    "Specialization" character varying(100),
    "University" character varying(100),
    "Institute" character varying(100),
    "MediumOfInstruction" character varying(100),
    "YearOfPassing" integer,
    "CourseType" character varying(100),
    "CourseAppraisal" character varying(50),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "IsActive" boolean DEFAULT true,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "ReasonId" bigint,
    "StatusId" integer DEFAULT 3 NOT NULL
);


ALTER TABLE public."EmployeeQualification" OWNER TO postgres;

--
-- TOC entry 310 (class 1259 OID 84796)
-- Name: EmployeeQualification_QualificationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeQualification" ALTER COLUMN "QualificationId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeQualification_QualificationId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 313 (class 1259 OID 84808)
-- Name: EmployeeReference; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeReference" (
    "ReferenceId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "ReferrerName" character varying(100) NOT NULL,
    "CompanyCollegeName" character varying(100) NOT NULL,
    "Designation" character varying(100) NOT NULL,
    "Address" character varying(250) NOT NULL,
    "PhoneNo" character varying(15) NOT NULL,
    "StatusId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "ReasonId" bigint
);


ALTER TABLE public."EmployeeReference" OWNER TO postgres;

--
-- TOC entry 312 (class 1259 OID 84807)
-- Name: EmployeeReference_ReferenceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeReference" ALTER COLUMN "ReferenceId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeReference_ReferenceId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 315 (class 1259 OID 84818)
-- Name: EmployeeTypes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EmployeeTypes" (
    "EmpTypeId" integer NOT NULL,
    "EmpTypeName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "CompanyId" uuid
);


ALTER TABLE public."EmployeeTypes" OWNER TO postgres;

--
-- TOC entry 314 (class 1259 OID 84817)
-- Name: EmployeeTypes_EmpTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EmployeeTypes" ALTER COLUMN "EmpTypeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EmployeeTypes_EmpTypeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 317 (class 1259 OID 84826)
-- Name: EventAuditLog; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EventAuditLog" (
    "AuditId" bigint NOT NULL,
    "EntityType" character varying(50) NOT NULL,
    "EntityId" integer NOT NULL,
    "Action" character varying(20) NOT NULL,
    "Changes" jsonb,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL
);


ALTER TABLE public."EventAuditLog" OWNER TO postgres;

--
-- TOC entry 316 (class 1259 OID 84825)
-- Name: EventAuditLog_AuditId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EventAuditLog_AuditId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EventAuditLog_AuditId_seq" OWNER TO postgres;

--
-- TOC entry 6600 (class 0 OID 0)
-- Dependencies: 316
-- Name: EventAuditLog_AuditId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EventAuditLog_AuditId_seq" OWNED BY public."EventAuditLog"."AuditId";


--
-- TOC entry 319 (class 1259 OID 84836)
-- Name: EventFeedbacks; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EventFeedbacks" (
    "FeedbackId" integer NOT NULL,
    "EventId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Comments" character varying(500),
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."EventFeedbacks" OWNER TO postgres;

--
-- TOC entry 318 (class 1259 OID 84835)
-- Name: EventFeedbacks_FeedbackId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EventFeedbacks_FeedbackId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EventFeedbacks_FeedbackId_seq" OWNER TO postgres;

--
-- TOC entry 6601 (class 0 OID 0)
-- Dependencies: 318
-- Name: EventFeedbacks_FeedbackId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EventFeedbacks_FeedbackId_seq" OWNED BY public."EventFeedbacks"."FeedbackId";


--
-- TOC entry 321 (class 1259 OID 84847)
-- Name: EventGreeting; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EventGreeting" (
    "GreetingId" bigint NOT NULL,
    "TemplateId" integer NOT NULL,
    "SenderUserId" integer NOT NULL,
    "RecipientUserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "GreetingImageUrl" character varying(500) NOT NULL,
    "SentNote" character varying(200)
);


ALTER TABLE public."EventGreeting" OWNER TO postgres;

--
-- TOC entry 320 (class 1259 OID 84846)
-- Name: EventGreeting_GreetingId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EventGreeting_GreetingId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EventGreeting_GreetingId_seq" OWNER TO postgres;

--
-- TOC entry 6602 (class 0 OID 0)
-- Dependencies: 320
-- Name: EventGreeting_GreetingId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EventGreeting_GreetingId_seq" OWNED BY public."EventGreeting"."GreetingId";


--
-- TOC entry 323 (class 1259 OID 84858)
-- Name: EventTemplate; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EventTemplate" (
    "TemplateId" integer NOT NULL,
    "EventsOptionId" smallint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "TemplateName" character varying(150) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "TemplateImageUrl" character varying(500) NOT NULL,
    "TemplateDescription" character varying(250)
);


ALTER TABLE public."EventTemplate" OWNER TO postgres;

--
-- TOC entry 322 (class 1259 OID 84857)
-- Name: EventTemplate_TemplateId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."EventTemplate_TemplateId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."EventTemplate_TemplateId_seq" OWNER TO postgres;

--
-- TOC entry 6603 (class 0 OID 0)
-- Dependencies: 322
-- Name: EventTemplate_TemplateId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."EventTemplate_TemplateId_seq" OWNED BY public."EventTemplate"."TemplateId";


--
-- TOC entry 325 (class 1259 OID 84871)
-- Name: Events; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Events" (
    "EventId" integer NOT NULL,
    "BranchId" smallint[],
    "UserId" integer,
    "Title" character varying(200) NOT NULL,
    "Description" text,
    "EventType" character varying(100),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "CreatedBy" integer,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean,
    "MediaUrl" text,
    "CompanyId" uuid[] NOT NULL,
    "FromDate" date,
    "ToDate" date,
    "CreatedByRole" character varying(255)
);


ALTER TABLE public."Events" OWNER TO postgres;

--
-- TOC entry 327 (class 1259 OID 84880)
-- Name: EventsOption; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."EventsOption" (
    "EventsOptionId" smallint NOT NULL,
    "EventOptionName" character varying(100) NOT NULL,
    "EventAuditLog" bigint DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."EventsOption" OWNER TO postgres;

--
-- TOC entry 326 (class 1259 OID 84879)
-- Name: EventsOption_EventsOptionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."EventsOption" ALTER COLUMN "EventsOptionId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."EventsOption_EventsOptionId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 324 (class 1259 OID 84870)
-- Name: Events_EventId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Events" ALTER COLUMN "EventId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Events_EventId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 329 (class 1259 OID 84889)
-- Name: GoalKRA; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."GoalKRA" (
    "KRAId" integer NOT NULL,
    "GoalId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "StatusId" integer NOT NULL,
    "KraTitle" character varying(255) NOT NULL,
    "WeightagePercent" numeric(5,2) NOT NULL,
    "KpiDescription" text NOT NULL,
    "MeasurementCriteria" text,
    "Remarks" text,
    "StartDate" date NOT NULL,
    "EndDate" date NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone NOT NULL,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."GoalKRA" OWNER TO postgres;

--
-- TOC entry 331 (class 1259 OID 84899)
-- Name: GoalKRAOverallComment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."GoalKRAOverallComment" (
    "OverallCommentId" bigint NOT NULL,
    "ParentCommentId" bigint,
    "UserId" integer NOT NULL,
    "CommentText" text NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "QuarterlyReviewId" integer NOT NULL,
    "RevieweeId" integer
);


ALTER TABLE public."GoalKRAOverallComment" OWNER TO postgres;

--
-- TOC entry 330 (class 1259 OID 84898)
-- Name: GoalKRAOverallComment_OverallCommentId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."GoalKRAOverallComment_OverallCommentId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."GoalKRAOverallComment_OverallCommentId_seq" OWNER TO postgres;

--
-- TOC entry 6604 (class 0 OID 0)
-- Dependencies: 330
-- Name: GoalKRAOverallComment_OverallCommentId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."GoalKRAOverallComment_OverallCommentId_seq" OWNED BY public."GoalKRAOverallComment"."OverallCommentId";


--
-- TOC entry 333 (class 1259 OID 84910)
-- Name: GoalKRAReview; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."GoalKRAReview" (
    "ReviewId" bigint NOT NULL,
    "KRAId" integer NOT NULL,
    "ReviewerId" integer NOT NULL,
    "EvaluationType" character varying(30) NOT NULL,
    "RatingId" smallint NOT NULL,
    "SummaryComment" text,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "StatusId" integer DEFAULT 0 NOT NULL,
    "QuarterlyReviewId" integer NOT NULL
);


ALTER TABLE public."GoalKRAReview" OWNER TO postgres;

--
-- TOC entry 335 (class 1259 OID 84922)
-- Name: GoalKRAReviewComment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."GoalKRAReviewComment" (
    "CommentId" bigint NOT NULL,
    "ReviewId" bigint NOT NULL,
    "ParentCommentId" bigint,
    "UserId" integer NOT NULL,
    "CommentText" text NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."GoalKRAReviewComment" OWNER TO postgres;

--
-- TOC entry 334 (class 1259 OID 84921)
-- Name: GoalKRAReviewComment_CommentId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."GoalKRAReviewComment_CommentId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."GoalKRAReviewComment_CommentId_seq" OWNER TO postgres;

--
-- TOC entry 6605 (class 0 OID 0)
-- Dependencies: 334
-- Name: GoalKRAReviewComment_CommentId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."GoalKRAReviewComment_CommentId_seq" OWNED BY public."GoalKRAReviewComment"."CommentId";


--
-- TOC entry 332 (class 1259 OID 84909)
-- Name: GoalKRAReview_ReviewId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."GoalKRAReview_ReviewId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."GoalKRAReview_ReviewId_seq" OWNER TO postgres;

--
-- TOC entry 6606 (class 0 OID 0)
-- Dependencies: 332
-- Name: GoalKRAReview_ReviewId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."GoalKRAReview_ReviewId_seq" OWNED BY public."GoalKRAReview"."ReviewId";


--
-- TOC entry 328 (class 1259 OID 84888)
-- Name: GoalKRA_KRAId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."GoalKRA_KRAId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."GoalKRA_KRAId_seq" OWNER TO postgres;

--
-- TOC entry 6607 (class 0 OID 0)
-- Dependencies: 328
-- Name: GoalKRA_KRAId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."GoalKRA_KRAId_seq" OWNED BY public."GoalKRA"."KRAId";


--
-- TOC entry 337 (class 1259 OID 84933)
-- Name: HRAllocation; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."HRAllocation" (
    "AllocationId" integer NOT NULL,
    "MRFId" integer NOT NULL,
    "AllocatedTo" integer NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CompanyId" uuid,
    "BranchId" smallint,
    "IsAssigned" boolean DEFAULT false
);


ALTER TABLE public."HRAllocation" OWNER TO postgres;

--
-- TOC entry 336 (class 1259 OID 84932)
-- Name: HRAllocation_AllocationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."HRAllocation_AllocationId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."HRAllocation_AllocationId_seq" OWNER TO postgres;

--
-- TOC entry 6608 (class 0 OID 0)
-- Dependencies: 336
-- Name: HRAllocation_AllocationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."HRAllocation_AllocationId_seq" OWNED BY public."HRAllocation"."AllocationId";


--
-- TOC entry 339 (class 1259 OID 84943)
-- Name: Holidays; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Holidays" (
    "HolidayId" smallint NOT NULL,
    "Year" integer NOT NULL,
    "HolidayType" character varying(50) NOT NULL,
    "HolidayName" character varying(50) NOT NULL,
    "Date" date NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."Holidays" OWNER TO postgres;

--
-- TOC entry 338 (class 1259 OID 84942)
-- Name: Holidays_HolidayId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Holidays" ALTER COLUMN "HolidayId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Holidays_HolidayId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 341 (class 1259 OID 84951)
-- Name: HrmsAppMetadata; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."HrmsAppMetadata" (
    id integer NOT NULL,
    versioncode numeric(10,2) NOT NULL,
    versionname character varying(50) NOT NULL,
    applink character varying(255) NOT NULL,
    os character varying(20) NOT NULL,
    createdat timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    updatedat timestamp with time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."HrmsAppMetadata" OWNER TO postgres;

--
-- TOC entry 340 (class 1259 OID 84950)
-- Name: HrmsAppMetadata_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."HrmsAppMetadata_id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."HrmsAppMetadata_id_seq" OWNER TO postgres;

--
-- TOC entry 6609 (class 0 OID 0)
-- Dependencies: 340
-- Name: HrmsAppMetadata_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."HrmsAppMetadata_id_seq" OWNED BY public."HrmsAppMetadata".id;


--
-- TOC entry 343 (class 1259 OID 84960)
-- Name: IdCardTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."IdCardTypeMaster" (
    "IdCardId" integer NOT NULL,
    "IdCardTypeName" character varying(100) NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "UpdatedBy" integer,
    "UpdatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP
);


ALTER TABLE public."IdCardTypeMaster" OWNER TO postgres;

--
-- TOC entry 342 (class 1259 OID 84959)
-- Name: IdCardTypeMaster_IdCardId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."IdCardTypeMaster_IdCardId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."IdCardTypeMaster_IdCardId_seq" OWNER TO postgres;

--
-- TOC entry 6610 (class 0 OID 0)
-- Dependencies: 342
-- Name: IdCardTypeMaster_IdCardId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."IdCardTypeMaster_IdCardId_seq" OWNED BY public."IdCardTypeMaster"."IdCardId";


--
-- TOC entry 345 (class 1259 OID 84969)
-- Name: IdentificationDetails; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."IdentificationDetails" (
    "IdentificationId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "PanNo" character varying(20) NOT NULL,
    "NameAsPerPanNo" character varying(255) NOT NULL,
    "PanFileName" character varying(255),
    "AadharNo" character varying(20) NOT NULL,
    "NameAsPerAadhar" character varying(255) NOT NULL,
    "AadharFileName" character varying(255),
    "PFNo" character varying(50),
    "ESINo" character varying(50),
    "ElectionCardNo" character varying(50),
    "RationCardNo" character varying(50),
    "NationalPopulationRegister" character varying(50),
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "PanFileUrl" character varying(500),
    "AadharFileUrl" character varying(500),
    "IsAdharVerified" boolean
);


ALTER TABLE public."IdentificationDetails" OWNER TO postgres;

--
-- TOC entry 344 (class 1259 OID 84968)
-- Name: IdentificationDetails_IdentificationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."IdentificationDetails_IdentificationId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."IdentificationDetails_IdentificationId_seq" OWNER TO postgres;

--
-- TOC entry 6611 (class 0 OID 0)
-- Dependencies: 344
-- Name: IdentificationDetails_IdentificationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."IdentificationDetails_IdentificationId_seq" OWNED BY public."IdentificationDetails"."IdentificationId";


--
-- TOC entry 347 (class 1259 OID 84980)
-- Name: IntervalsTokens; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."IntervalsTokens" (
    "Id" integer NOT NULL,
    "Base64Token" text NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "UpdatedAt" timestamp without time zone
);


ALTER TABLE public."IntervalsTokens" OWNER TO postgres;

--
-- TOC entry 346 (class 1259 OID 84979)
-- Name: IntervalsTokens_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."IntervalsTokens_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."IntervalsTokens_Id_seq" OWNER TO postgres;

--
-- TOC entry 6612 (class 0 OID 0)
-- Dependencies: 346
-- Name: IntervalsTokens_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."IntervalsTokens_Id_seq" OWNED BY public."IntervalsTokens"."Id";


--
-- TOC entry 349 (class 1259 OID 84991)
-- Name: Interview; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Interview" (
    "InterviewId" integer NOT NULL,
    "CandidateScreeningId" integer NOT NULL,
    "InterviewRound" character varying(100) NOT NULL,
    "ScheduledDate" date NOT NULL,
    "PrimaryInterviewer" integer NOT NULL,
    "SecondaryInterviewer" integer,
    "Feedback" text,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "MeetingLink" text,
    "FeedbackBy" integer,
    "StatusId" integer,
    "CompanyId" uuid,
    "BranchId" smallint,
    "InterviewModeId" smallint NOT NULL,
    "FromTime" text,
    "ToTime" text,
    "IsInterviewComplete" boolean
);


ALTER TABLE public."Interview" OWNER TO postgres;

--
-- TOC entry 351 (class 1259 OID 85002)
-- Name: InterviewMode; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."InterviewMode" (
    "InterviewModeId" smallint NOT NULL,
    "InterviewModeName" character varying(100) NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "Isactive" boolean DEFAULT true NOT NULL,
    "ReasonId" integer
);


ALTER TABLE public."InterviewMode" OWNER TO postgres;

--
-- TOC entry 350 (class 1259 OID 85001)
-- Name: InterviewMode_InterviewModeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."InterviewMode" ALTER COLUMN "InterviewModeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."InterviewMode_InterviewModeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 348 (class 1259 OID 84990)
-- Name: Interview_InterviewId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Interview_InterviewId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Interview_InterviewId_seq" OWNER TO postgres;

--
-- TOC entry 6613 (class 0 OID 0)
-- Dependencies: 348
-- Name: Interview_InterviewId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Interview_InterviewId_seq" OWNED BY public."Interview"."InterviewId";


--
-- TOC entry 488 (class 1259 OID 104967)
-- Name: KnowledgeBaseConfig; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."KnowledgeBaseConfig" (
    "KBConfigId" bigint NOT NULL,
    "KBId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" integer
);


ALTER TABLE public."KnowledgeBaseConfig" OWNER TO postgres;

--
-- TOC entry 487 (class 1259 OID 104966)
-- Name: KnowledgeBaseConfig_KBConfigId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."KnowledgeBaseConfig" ALTER COLUMN "KBConfigId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."KnowledgeBaseConfig_KBConfigId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 490 (class 1259 OID 104999)
-- Name: KnowledgeBaseData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."KnowledgeBaseData" (
    "KBDataId" bigint NOT NULL,
    "KBConfigId" bigint NOT NULL,
    "FileName" character varying(255) NOT NULL,
    "FileUrl" text NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" integer
);


ALTER TABLE public."KnowledgeBaseData" OWNER TO postgres;

--
-- TOC entry 489 (class 1259 OID 104998)
-- Name: KnowledgeBaseData_KBDataId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."KnowledgeBaseData" ALTER COLUMN "KBDataId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."KnowledgeBaseData_KBDataId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 486 (class 1259 OID 104940)
-- Name: KnowledgeBaseMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."KnowledgeBaseMaster" (
    "KBId" integer NOT NULL,
    "ModuleName" character varying(200) NOT NULL,
    "Description" text,
    "ParentId" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" integer
);


ALTER TABLE public."KnowledgeBaseMaster" OWNER TO postgres;

--
-- TOC entry 485 (class 1259 OID 104939)
-- Name: KnowledgeBaseMaster_KBId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."KnowledgeBaseMaster" ALTER COLUMN "KBId" ADD GENERATED BY DEFAULT AS IDENTITY (
    SEQUENCE NAME public."KnowledgeBaseMaster_KBId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 353 (class 1259 OID 85010)
-- Name: Language; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Language" (
    "LanguageId" smallint NOT NULL,
    "LanguageName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."Language" OWNER TO postgres;

--
-- TOC entry 355 (class 1259 OID 85018)
-- Name: LanguageData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LanguageData" (
    "LanguageDataId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "LanguageId" smallint NOT NULL,
    "Read" boolean,
    "Write" boolean,
    "Speak" boolean,
    "CreatedBy" integer,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "StatusId" integer
);


ALTER TABLE public."LanguageData" OWNER TO postgres;

--
-- TOC entry 354 (class 1259 OID 85017)
-- Name: LanguageData_LanguageDataId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LanguageData" ALTER COLUMN "LanguageDataId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LanguageData_LanguageDataId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 352 (class 1259 OID 85009)
-- Name: Language_LanguageId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Language" ALTER COLUMN "LanguageId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Language_LanguageId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 357 (class 1259 OID 85026)
-- Name: LeaveEntitlement; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LeaveEntitlement" (
    "LeaveEntitlementId" bigint NOT NULL,
    "EmpId" integer NOT NULL,
    "LeaveTypeId" integer NOT NULL,
    "EmpTypeId" integer NOT NULL,
    "TotalAllocated" numeric(4,1) NOT NULL,
    "MonthAllocation" numeric(4,1),
    "Year" smallint NOT NULL,
    "LastCreditedMonth" smallint NOT NULL,
    "TotalUsed" numeric(4,1) NOT NULL,
    "Balance" numeric(4,1) NOT NULL,
    "IsExpired" boolean DEFAULT false NOT NULL,
    "ExpiresOn" timestamp with time zone,
    "IsCarryForwardExpired" boolean,
    "CarryForward" numeric(4,1),
    "CarryForwardExpiry" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."LeaveEntitlement" OWNER TO postgres;

--
-- TOC entry 356 (class 1259 OID 85025)
-- Name: LeaveEntitlement_LeaveEntitlementId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LeaveEntitlement" ALTER COLUMN "LeaveEntitlementId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LeaveEntitlement_LeaveEntitlementId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 359 (class 1259 OID 85035)
-- Name: LeavePolicy; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LeavePolicy" (
    "LeavePolicyId" bigint NOT NULL,
    "EmpTypeId" integer NOT NULL,
    "LeaveTypeId" integer NOT NULL,
    "YearlyLeaveLimit" numeric(4,1) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "Gender" character varying(10),
    "IsMonthlyCredit" boolean DEFAULT false NOT NULL,
    "MonthlyCredit" numeric(4,1),
    "CarryForwardType" character varying(100) NOT NULL,
    "CarryForwardExpiry" smallint,
    "ExpiryType" character varying(100) NOT NULL,
    "ExpiryPeriod" smallint,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "AllowFutureDate" boolean DEFAULT true NOT NULL,
    "IsSandwichCheck" boolean DEFAULT false NOT NULL,
    "GradeId" bigint NOT NULL,
    "EffectiveFrom" date DEFAULT CURRENT_DATE NOT NULL,
    "EffectiveTo" date,
    "RequiresManagerApproval" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."LeavePolicy" OWNER TO postgres;

--
-- TOC entry 360 (class 1259 OID 85046)
-- Name: LeavePolicyMaritalStatuses; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LeavePolicyMaritalStatuses" (
    "LeavePolicyId" bigint NOT NULL,
    "MaritalStatusId" integer NOT NULL
);


ALTER TABLE public."LeavePolicyMaritalStatuses" OWNER TO postgres;

--
-- TOC entry 358 (class 1259 OID 85034)
-- Name: LeavePolicy_LeavePolicyId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LeavePolicy" ALTER COLUMN "LeavePolicyId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LeavePolicy_LeavePolicyId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 362 (class 1259 OID 85052)
-- Name: LeaveTransactions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LeaveTransactions" (
    "LeaveTransactionId" bigint NOT NULL,
    "EmpId" integer NOT NULL,
    "LeaveTypeId" integer NOT NULL,
    "FromDate" date NOT NULL,
    "FromLeaveDayPart" integer NOT NULL,
    "ToDate" date NOT NULL,
    "ToLeaveDayPart" integer,
    "NumberOfDays" numeric(4,1) NOT NULL,
    "LeaveReason" character varying(200) NOT NULL,
    "Remarks" character varying(500),
    "LeaveStatus" integer NOT NULL,
    "StatusChangedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "IsMedicalLeave" boolean DEFAULT false NOT NULL,
    "LeaveDocument" character varying(500),
    "EmergencyContact" character varying(50) DEFAULT NULL::character varying,
    "IsRead" boolean DEFAULT false,
    "EmployeeContactNumber" character varying(20)
);


ALTER TABLE public."LeaveTransactions" OWNER TO postgres;

--
-- TOC entry 361 (class 1259 OID 85051)
-- Name: LeaveTransactions_LeaveTransactionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LeaveTransactions" ALTER COLUMN "LeaveTransactionId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LeaveTransactions_LeaveTransactionId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 364 (class 1259 OID 85065)
-- Name: LeaveTypes; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LeaveTypes" (
    "LeaveTypeId" integer NOT NULL,
    "LeaveTypeName" character varying(50) NOT NULL,
    "ShortCode" character varying(10) NOT NULL,
    "IsPaidLeave" boolean NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "CompanyId" uuid
);


ALTER TABLE public."LeaveTypes" OWNER TO postgres;

--
-- TOC entry 363 (class 1259 OID 85064)
-- Name: LeaveTypes_LeaveTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LeaveTypes" ALTER COLUMN "LeaveTypeId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LeaveTypes_LeaveTypeId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 366 (class 1259 OID 85073)
-- Name: LocalConveyance; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."LocalConveyance" (
    "LocalConveyanceId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "TotalAmount" numeric(18,2),
    "BillNo" character varying(50),
    "BillDate" date,
    "BillPeriod" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "StatusId" integer NOT NULL,
    "FinanceStatusId" integer,
    "ReportingHeadApprovedBy" integer,
    "ReportingHeadApprovedAt" timestamp with time zone,
    "HRManagerApprovedBy" integer,
    "HRManagerApprovedAt" timestamp with time zone,
    "FinanceApprovedBy" integer,
    "FinanceApprovedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer
);


ALTER TABLE public."LocalConveyance" OWNER TO postgres;

--
-- TOC entry 365 (class 1259 OID 85072)
-- Name: LocalConveyance_LocalConveyanceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."LocalConveyance" ALTER COLUMN "LocalConveyanceId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LocalConveyance_LocalConveyanceId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 368 (class 1259 OID 85082)
-- Name: MRFMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MRFMaster" (
    "MRFId" integer NOT NULL,
    "ReqDate" timestamp with time zone NOT NULL,
    "RequestedBy" integer NOT NULL,
    "PositionName" character varying(200) NOT NULL,
    "NoOfPositions" integer NOT NULL,
    "Justification" text,
    "RequiredBy" timestamp with time zone,
    "IsBudgeted" boolean NOT NULL,
    "ReasonId" bigint,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "MrfNumber" character varying(50),
    "CompanyId" uuid,
    "BranchId" smallint,
    "TeamId" smallint,
    "DesignationId" smallint,
    "RoleId" smallint,
    "Location" character varying(255),
    "ReportingManagerId" integer,
    "EmploymentTypeId" integer,
    "Currency" character varying(10),
    "AnnualCTCFrom" character varying(50),
    "AnnualCTCTo" character varying(50),
    "PayrollType" character varying(100),
    "Qualification" character varying(255),
    "KeyRequirements" text,
    "ExperienceFrom" character varying(50),
    "ExperienceTo" character varying(50),
    "JobDescription" text,
    "IsOpenForEmployeeReferral" boolean DEFAULT false,
    "IsOpenForInternalJobPost" boolean DEFAULT false,
    "Priority" character varying(50) DEFAULT 'High'::character varying,
    "HiringType" character varying(100),
    "ExistingEmployeeId" integer
);


ALTER TABLE public."MRFMaster" OWNER TO postgres;

--
-- TOC entry 367 (class 1259 OID 85081)
-- Name: MRFMaster_MRFId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MRFMaster" ALTER COLUMN "MRFId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MRFMaster_MRFId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 370 (class 1259 OID 85095)
-- Name: MRFStatusHistory; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MRFStatusHistory" (
    "HistoryId" integer NOT NULL,
    "StatusId" integer NOT NULL,
    "ApprovedBy" integer,
    "ActionDate" timestamp with time zone DEFAULT now(),
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "MRFId" integer,
    "Reason" text
);


ALTER TABLE public."MRFStatusHistory" OWNER TO postgres;

--
-- TOC entry 369 (class 1259 OID 85094)
-- Name: MRFStatusHistory_HistoryId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MRFStatusHistory" ALTER COLUMN "HistoryId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MRFStatusHistory_HistoryId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 372 (class 1259 OID 85106)
-- Name: MaritalData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MaritalData" (
    "MaritalInfoId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "WeddingDate" timestamp with time zone,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true,
    "MaritalStatusId" integer
);


ALTER TABLE public."MaritalData" OWNER TO postgres;

--
-- TOC entry 371 (class 1259 OID 85105)
-- Name: MaritalData_MaritalInfoId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MaritalData" ALTER COLUMN "MaritalInfoId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MaritalData_MaritalInfoId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 374 (class 1259 OID 85114)
-- Name: MaritalStatusMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MaritalStatusMaster" (
    "MaritalStatusId" integer NOT NULL,
    "MaritalStatusName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."MaritalStatusMaster" OWNER TO postgres;

--
-- TOC entry 373 (class 1259 OID 85113)
-- Name: MaritalStatusMaster_MaritalStatusId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MaritalStatusMaster" ALTER COLUMN "MaritalStatusId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MaritalStatusMaster_MaritalStatusId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 376 (class 1259 OID 85122)
-- Name: MasterMeta; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MasterMeta" (
    "MasterId" smallint NOT NULL,
    "MasterName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "ColumnName" character varying(50) NOT NULL,
    "EndpointName" character varying(50) NOT NULL,
    "ColumnId" character varying(50)
);


ALTER TABLE public."MasterMeta" OWNER TO postgres;

--
-- TOC entry 375 (class 1259 OID 85121)
-- Name: MasterMeta_MasterId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MasterMeta" ALTER COLUMN "MasterId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MasterMeta_MasterId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 378 (class 1259 OID 85130)
-- Name: MedicalData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MedicalData" (
    "MedicalId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "BloodGroup" character varying(20),
    "EyePowerRight" character varying(6),
    "EyePowerLeft" character varying(6),
    "Height" character varying(6),
    "Weight" character varying(6),
    "Hospitalization" text,
    "IsActive" boolean DEFAULT true,
    "History" text,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."MedicalData" OWNER TO postgres;

--
-- TOC entry 377 (class 1259 OID 85129)
-- Name: MedicalData_MedicalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MedicalData" ALTER COLUMN "MedicalId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MedicalData_MedicalId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 380 (class 1259 OID 85140)
-- Name: Membership; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Membership" (
    "MembershipId" integer NOT NULL,
    "IsMember" boolean,
    "Name" character varying(50),
    "MembershipNo" character varying(100),
    "Category" character varying(100),
    "SubCategory" character varying(100),
    "Status" boolean,
    "MembershipFrom" timestamp with time zone,
    "MembershipTenureYears" integer,
    "MembershipTenureMonths" integer,
    "Notes" character varying(500),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer,
    "EditedBy" integer,
    "ReasonId" bigint,
    "UserId" integer,
    "IsActive" boolean DEFAULT true,
    "StatusId" integer
);


ALTER TABLE public."Membership" OWNER TO postgres;

--
-- TOC entry 379 (class 1259 OID 85139)
-- Name: Membership_MembershipId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Membership" ALTER COLUMN "MembershipId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Membership_MembershipId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 382 (class 1259 OID 85150)
-- Name: Menu; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Menu" (
    "MenuId" integer NOT NULL,
    "MenuName" character varying(100) NOT NULL,
    "Path" character varying(255),
    "MenuParentId" integer,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone
);


ALTER TABLE public."Menu" OWNER TO postgres;

--
-- TOC entry 384 (class 1259 OID 85158)
-- Name: MenuTransaction; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MenuTransaction" (
    "MenuTransactionId" bigint NOT NULL,
    "RoleId" smallint,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "MenuId" integer,
    "CompanyId" uuid
);


ALTER TABLE public."MenuTransaction" OWNER TO postgres;

--
-- TOC entry 383 (class 1259 OID 85157)
-- Name: MenuTransaction_MenuTransactionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."MenuTransaction_MenuTransactionId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."MenuTransaction_MenuTransactionId_seq" OWNER TO postgres;

--
-- TOC entry 6614 (class 0 OID 0)
-- Dependencies: 383
-- Name: MenuTransaction_MenuTransactionId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."MenuTransaction_MenuTransactionId_seq" OWNED BY public."MenuTransaction"."MenuTransactionId";


--
-- TOC entry 381 (class 1259 OID 85149)
-- Name: Menu_MenuId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Menu" ALTER COLUMN "MenuId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Menu_MenuId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 386 (class 1259 OID 85167)
-- Name: MobileBillReimbursement; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MobileBillReimbursement" (
    "MobileBillReimbursementId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "BillNo" character varying(50),
    "BillDate" date,
    "StatusId" integer NOT NULL,
    "BillPeriod" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer,
    "ReportingHeadApprovedBy" integer,
    "HRManagerApprovedBy" integer,
    "FinanceApprovedBy" integer,
    "ReportingHeadStatusId" integer DEFAULT 3,
    "HRManagerStatusId" integer DEFAULT 3,
    "FinanceStatusId" integer DEFAULT 3
);


ALTER TABLE public."MobileBillReimbursement" OWNER TO postgres;

--
-- TOC entry 385 (class 1259 OID 85166)
-- Name: MobileBillReimbursement_MobileBillReimbursementId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."MobileBillReimbursement" ALTER COLUMN "MobileBillReimbursementId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MobileBillReimbursement_MobileBillReimbursementId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 388 (class 1259 OID 85179)
-- Name: MrfPrefixMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."MrfPrefixMaster" (
    "PrefixId" integer NOT NULL,
    "Prefix" character varying(10) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "Sequence" integer DEFAULT 0,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."MrfPrefixMaster" OWNER TO postgres;

--
-- TOC entry 387 (class 1259 OID 85178)
-- Name: MrfPrefixMaster_PrefixId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."MrfPrefixMaster_PrefixId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."MrfPrefixMaster_PrefixId_seq" OWNER TO postgres;

--
-- TOC entry 6615 (class 0 OID 0)
-- Dependencies: 387
-- Name: MrfPrefixMaster_PrefixId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."MrfPrefixMaster_PrefixId_seq" OWNED BY public."MrfPrefixMaster"."PrefixId";


--
-- TOC entry 479 (class 1259 OID 96302)
-- Name: NineBoxMatrixMaster; Type: TABLE; Schema: public;
--

CREATE TABLE IF NOT EXISTS public."NineBoxMatrixMaster" (
    "NineBoxId" integer NOT NULL,
    "PerformanceLevel" smallint NOT NULL,
    "PotentialLevel" smallint NOT NULL,
    "CategoryName" character varying(200) NOT NULL,
    "Description" text,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedBy" integer,
    "UpdatedAt" timestamp with time zone,
    CONSTRAINT "NineBoxMatrixMaster_PerformanceLevel_check" CHECK ((("PerformanceLevel" >= 1) AND ("PerformanceLevel" <= 3))),
    CONSTRAINT "NineBoxMatrixMaster_PotentialLevel_check" CHECK ((("PotentialLevel" >= 1) AND ("PotentialLevel" <= 3)))
);


--
-- TOC entry 478 (class 1259 OID 96301)
-- Name: NineBoxMatrixMaster_NineBoxId_seq; Type: SEQUENCE; Schema: public;
--

CREATE SEQUENCE public."NineBoxMatrixMaster_NineBoxId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

--
-- TOC entry 6616 (class 0 OID 0)
-- Dependencies: 478
-- Name: NineBoxMatrixMaster_NineBoxId_seq; Type: SEQUENCE OWNED BY; Schema: public;
--

ALTER SEQUENCE public."NineBoxMatrixMaster_NineBoxId_seq" OWNED BY public."NineBoxMatrixMaster"."NineBoxId";


--
-- TOC entry 390 (class 1259 OID 85189)
-- Name: NotificationConfiguration; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."NotificationConfiguration" (
    "NotificationConfigId" bigint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" integer,
    "ModuleName" character varying(150) NOT NULL,
    "SubModuleName" character varying(150) NOT NULL,
    "Title" character varying(255) NOT NULL,
    "Description" text NOT NULL,
    "Action" character varying(100) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."NotificationConfiguration" OWNER TO postgres;

--
-- TOC entry 389 (class 1259 OID 85188)
-- Name: NotificationConfiguration_NotificationConfigId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."NotificationConfiguration" ALTER COLUMN "NotificationConfigId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."NotificationConfiguration_NotificationConfigId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 392 (class 1259 OID 85200)
-- Name: Notifications; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Notifications" (
    "NotificationId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "DeviceTypeId" integer,
    "Title" character varying(200) NOT NULL,
    "Message" text NOT NULL,
    "IsRead" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "Action" character varying(100),
    "EntityId" character varying(100),
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."Notifications" OWNER TO postgres;

--
-- TOC entry 391 (class 1259 OID 85199)
-- Name: Notifications_NotificationId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Notifications_NotificationId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Notifications_NotificationId_seq" OWNER TO postgres;

--
-- TOC entry 6617 (class 0 OID 0)
-- Dependencies: 391
-- Name: Notifications_NotificationId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Notifications_NotificationId_seq" OWNED BY public."Notifications"."NotificationId";


--
-- TOC entry 394 (class 1259 OID 85212)
-- Name: OffboardApprovals; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."OffboardApprovals" (
    "ApprovalId" bigint NOT NULL,
    "OffboardId" bigint NOT NULL,
    "ApproverId" integer NOT NULL,
    "ApproverRole" character varying(50) NOT NULL,
    "Decision" character varying(20) NOT NULL,
    "Remarks" text,
    "DecidedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."OffboardApprovals" OWNER TO postgres;

--
-- TOC entry 393 (class 1259 OID 85211)
-- Name: OffboardApprovals_ApprovalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."OffboardApprovals" ALTER COLUMN "ApprovalId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."OffboardApprovals_ApprovalId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 396 (class 1259 OID 85222)
-- Name: OffboardTasks; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."OffboardTasks" (
    "TaskId" bigint NOT NULL,
    "OffboardId" bigint NOT NULL,
    "Task Type" character varying(200) NOT NULL,
    "Description" text,
    "AssignedBy" integer NOT NULL,
    "AssignedTo" integer NOT NULL,
    "DueDate" timestamp with time zone NOT NULL,
    "IsCompleted" boolean DEFAULT false,
    "CompletedAt" timestamp with time zone,
    "Remarks" text,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."OffboardTasks" OWNER TO postgres;

--
-- TOC entry 395 (class 1259 OID 85221)
-- Name: OffboardTasks_TaskId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."OffboardTasks" ALTER COLUMN "TaskId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."OffboardTasks_TaskId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 398 (class 1259 OID 85233)
-- Name: PanelMembers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PanelMembers" (
    "Id" integer NOT NULL,
    "PrimaryMembers" smallint[],
    "SecondaryMembers" smallint[],
    "IsActive" boolean NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "CompanyId" uuid,
    "BranchId" smallint
);


ALTER TABLE public."PanelMembers" OWNER TO postgres;

--
-- TOC entry 397 (class 1259 OID 85232)
-- Name: PanelMembers_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PanelMembers_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PanelMembers_Id_seq" OWNER TO postgres;

--
-- TOC entry 6618 (class 0 OID 0)
-- Dependencies: 397
-- Name: PanelMembers_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PanelMembers_Id_seq" OWNED BY public."PanelMembers"."Id";


--
-- TOC entry 400 (class 1259 OID 85242)
-- Name: PassportData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PassportData" (
    "PassportId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "HasPassport" boolean,
    "PassportNumber" character varying(20),
    "Name" character varying(200),
    "PlaceOfIssue" character varying(50),
    "IssuedOn" timestamp with time zone,
    "IsActive" boolean DEFAULT true,
    "ValidityExpired" timestamp with time zone,
    "ECNRStatus" boolean,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."PassportData" OWNER TO postgres;

--
-- TOC entry 399 (class 1259 OID 85241)
-- Name: PassportData_PassportId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PassportData" ALTER COLUMN "PassportId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PassportData_PassportId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 402 (class 1259 OID 85250)
-- Name: PasswordResetTokens; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PasswordResetTokens" (
    "Id" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "Token" character varying(200) NOT NULL,
    "ExpiresAt" timestamp with time zone NOT NULL,
    "IsUsed" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "CompanyId" uuid DEFAULT gen_random_uuid() NOT NULL,
    "BranchId" smallint,
    "LastRequestedAt" timestamp with time zone,
    "AttemptCount" integer DEFAULT 1 NOT NULL
);


ALTER TABLE public."PasswordResetTokens" OWNER TO postgres;

--
-- TOC entry 401 (class 1259 OID 85249)
-- Name: PasswordResetTokens_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PasswordResetTokens_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PasswordResetTokens_Id_seq" OWNER TO postgres;

--
-- TOC entry 6619 (class 0 OID 0)
-- Dependencies: 401
-- Name: PasswordResetTokens_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PasswordResetTokens_Id_seq" OWNED BY public."PasswordResetTokens"."Id";


--
-- TOC entry 404 (class 1259 OID 85261)
-- Name: PermissionModules; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PermissionModules" (
    "ModuleId" smallint NOT NULL,
    "ModuleName" character varying(150) NOT NULL,
    "Description" character varying(255),
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."PermissionModules" OWNER TO postgres;

--
-- TOC entry 403 (class 1259 OID 85260)
-- Name: PermissionModules_ModuleId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PermissionModules_ModuleId_seq"
    AS smallint
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PermissionModules_ModuleId_seq" OWNER TO postgres;

--
-- TOC entry 6620 (class 0 OID 0)
-- Dependencies: 403
-- Name: PermissionModules_ModuleId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PermissionModules_ModuleId_seq" OWNED BY public."PermissionModules"."ModuleId";


--
-- TOC entry 406 (class 1259 OID 85270)
-- Name: Permissions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Permissions" (
    "PermissionId" integer NOT NULL,
    "PermissionName" character varying(200) NOT NULL,
    "Description" text,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ModuleId" smallint
);


ALTER TABLE public."Permissions" OWNER TO postgres;

--
-- TOC entry 405 (class 1259 OID 85269)
-- Name: Permissions_PermissionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."Permissions_PermissionId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."Permissions_PermissionId_seq" OWNER TO postgres;

--
-- TOC entry 6621 (class 0 OID 0)
-- Dependencies: 405
-- Name: Permissions_PermissionId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."Permissions_PermissionId_seq" OWNED BY public."Permissions"."PermissionId";


--
-- TOC entry 408 (class 1259 OID 85283)
-- Name: PersonalData; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PersonalData" (
    "PersonalId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Name" character varying(150),
    "ShortName" character varying(50),
    "DOB" timestamp with time zone,
    "OfficialEmail" character varying(200),
    "PersonalEmail" character varying(200),
    "CountryOfBirth" character varying(20),
    "DomicileState" character varying(50),
    "PlaceOfBirth" character varying(50),
    "HighQualification" character varying(150),
    "IsSpeciallyAbled" boolean,
    "Religion" character varying(20),
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true,
    "ContactNumber" character varying(20),
    "AlternateContactNumber" character varying(20),
    "EmergencyContactName" character varying(100),
    "EmergencyContactNumber" character varying(20)
);


ALTER TABLE public."PersonalData" OWNER TO postgres;

--
-- TOC entry 407 (class 1259 OID 85282)
-- Name: PersonalData_PersonalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PersonalData" ALTER COLUMN "PersonalId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PersonalData_PersonalId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 410 (class 1259 OID 85293)
-- Name: PostofferApproval; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PostofferApproval" (
    "PostofferApprovalId" bigint NOT NULL,
    "PostofferEmpDocId" bigint NOT NULL,
    "StatusId" integer,
    "StatusDate" timestamp with time zone,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "Comments" character varying(1000)
);


ALTER TABLE public."PostofferApproval" OWNER TO postgres;

--
-- TOC entry 409 (class 1259 OID 85292)
-- Name: PostofferApproval_PostofferApprovalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PostofferApproval" ALTER COLUMN "PostofferApprovalId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PostofferApproval_PostofferApprovalId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 412 (class 1259 OID 85304)
-- Name: PostofferEmployeeDocuments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PostofferEmployeeDocuments" (
    "PostofferEmpDocId" bigint NOT NULL,
    "PreofferCompanyDocId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "FilePath" character varying(500) NOT NULL,
    "DocStatusId" integer,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "FileName" character varying(500)
);


ALTER TABLE public."PostofferEmployeeDocuments" OWNER TO postgres;

--
-- TOC entry 411 (class 1259 OID 85303)
-- Name: PostofferEmployeeDocuments_PostofferEmpDocId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PostofferEmployeeDocuments" ALTER COLUMN "PostofferEmpDocId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PostofferEmployeeDocuments_PostofferEmpDocId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 414 (class 1259 OID 85315)
-- Name: PreofferApproval; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreofferApproval" (
    "PreofferApprovalId" bigint NOT NULL,
    "PreofferEmpDocId" bigint NOT NULL,
    "StatusId" integer,
    "StatusDate" timestamp with time zone,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "Comments" character varying(1000)
);


ALTER TABLE public."PreofferApproval" OWNER TO postgres;

--
-- TOC entry 413 (class 1259 OID 85314)
-- Name: PreofferApproval_PreofferApprovalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PreofferApproval" ALTER COLUMN "PreofferApprovalId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PreofferApproval_PreofferApprovalId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 416 (class 1259 OID 85326)
-- Name: PreofferCompanyDocuments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreofferCompanyDocuments" (
    "PreofferCompanyDocId" bigint NOT NULL,
    "DocumentTypeId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "IsRequired" boolean
);


ALTER TABLE public."PreofferCompanyDocuments" OWNER TO postgres;

--
-- TOC entry 415 (class 1259 OID 85325)
-- Name: PreofferCompanyDocuments_PreofferCompanyDocId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PreofferCompanyDocuments" ALTER COLUMN "PreofferCompanyDocId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PreofferCompanyDocuments_PreofferCompanyDocId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 418 (class 1259 OID 85335)
-- Name: PreofferEmployeeDetail; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreofferEmployeeDetail" (
    "PreofferEmpDetailId" bigint NOT NULL,
    "TempUserId" integer NOT NULL,
    "DOJ" timestamp with time zone NOT NULL,
    "OfferDate" timestamp with time zone NOT NULL,
    "OfferValidity" smallint NOT NULL,
    "BandId" integer NOT NULL,
    "GradeId" bigint NOT NULL,
    "CostCenterId" integer NOT NULL,
    "EmpTypId" integer NOT NULL,
    "ProbationPeriod" smallint,
    "TranineePeriod" smallint,
    "EndDate" timestamp with time zone,
    "AnnualCTC" numeric,
    "Basic" numeric,
    "HRA" numeric,
    " Conveyance" numeric,
    "MedicalAllowance" numeric,
    "SpecialAllowance" numeric,
    "ProvidentFund" numeric,
    "ESI" numeric,
    "Gratuity" numeric,
    " PerformanceLinkedPay" numeric,
    " RetentionPay" numeric,
    "HealthInsurance" numeric,
    "GrossSalary" numeric,
    "CandidateName" character varying(250),
    "HasESI" boolean,
    "PayFrequency" character varying(100),
    "SplitMethod" character varying(100),
    "PreofferStatusId" integer,
    "PostofferStatusId" integer,
    "IsActive" boolean,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "PreOfferUrl" text,
    "PostOfferUrl" text
);


ALTER TABLE public."PreofferEmployeeDetail" OWNER TO postgres;

--
-- TOC entry 417 (class 1259 OID 85334)
-- Name: PreofferEmployeeDetail_PreofferEmpDetailId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PreofferEmployeeDetail" ALTER COLUMN "PreofferEmpDetailId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PreofferEmployeeDetail_PreofferEmpDetailId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 420 (class 1259 OID 85343)
-- Name: PreofferEmployeeDocuments; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreofferEmployeeDocuments" (
    "PreofferEmpDocId" bigint NOT NULL,
    "PreofferCompanyDocId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "FilePath" character varying(500) NOT NULL,
    "DocStatusId" integer,
    "CreatedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "ReasonId" bigint,
    "FileName" character varying(500)
);


ALTER TABLE public."PreofferEmployeeDocuments" OWNER TO postgres;

--
-- TOC entry 419 (class 1259 OID 85342)
-- Name: PreofferEmployeeDocuments_PreofferEmpDocId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."PreofferEmployeeDocuments" ALTER COLUMN "PreofferEmpDocId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."PreofferEmployeeDocuments_PreofferEmpDocId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 422 (class 1259 OID 85354)
-- Name: PreofferTemplate; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreofferTemplate" (
    "PreofferId" smallint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "TemplateUrl" text NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone NOT NULL,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    "TemplateName" text
);


ALTER TABLE public."PreofferTemplate" OWNER TO postgres;

--
-- TOC entry 421 (class 1259 OID 85353)
-- Name: PreofferTemplate_PreofferId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PreofferTemplate_PreofferId_seq"
    AS smallint
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PreofferTemplate_PreofferId_seq" OWNER TO postgres;

--
-- TOC entry 6622 (class 0 OID 0)
-- Dependencies: 421
-- Name: PreofferTemplate_PreofferId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PreofferTemplate_PreofferId_seq" OWNED BY public."PreofferTemplate"."PreofferId";


--
-- TOC entry 424 (class 1259 OID 85363)
-- Name: PreviousEmployment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PreviousEmployment" (
    "Id" integer NOT NULL,
    "CompanyName" character varying(50) NOT NULL,
    "FromDate" timestamp with time zone NOT NULL,
    "ToDate" timestamp with time zone,
    "RoleId" smallint,
    "DesignationId" smallint,
    "Salary" double precision,
    "FunctionalArea" character varying(150),
    "Location" character varying(50),
    "Others" character varying(250),
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "UserId" integer,
    "ReasonId" bigint,
    "IsActive" boolean DEFAULT true NOT NULL,
    "StatusId" integer DEFAULT 3 NOT NULL
);


ALTER TABLE public."PreviousEmployment" OWNER TO postgres;

--
-- TOC entry 423 (class 1259 OID 85362)
-- Name: PreviousEmployment_Id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PreviousEmployment_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PreviousEmployment_Id_seq" OWNER TO postgres;

--
-- TOC entry 6623 (class 0 OID 0)
-- Dependencies: 423
-- Name: PreviousEmployment_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PreviousEmployment_Id_seq" OWNED BY public."PreviousEmployment"."Id";


--
-- TOC entry 426 (class 1259 OID 85375)
-- Name: PunchModeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PunchModeMaster" (
    "PunchModeId" integer NOT NULL,
    "PunchModeCode" character varying(30) NOT NULL,
    "PunchModeName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."PunchModeMaster" OWNER TO postgres;

--
-- TOC entry 425 (class 1259 OID 85374)
-- Name: PunchModeMaster_PunchModeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PunchModeMaster_PunchModeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PunchModeMaster_PunchModeId_seq" OWNER TO postgres;

--
-- TOC entry 6624 (class 0 OID 0)
-- Dependencies: 425
-- Name: PunchModeMaster_PunchModeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PunchModeMaster_PunchModeId_seq" OWNED BY public."PunchModeMaster"."PunchModeId";


--
-- TOC entry 428 (class 1259 OID 85386)
-- Name: PunchTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."PunchTypeMaster" (
    "PunchTypeId" integer NOT NULL,
    "PunchTypeCode" character varying(20) NOT NULL,
    "PunchTypeName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."PunchTypeMaster" OWNER TO postgres;

--
-- TOC entry 427 (class 1259 OID 85385)
-- Name: PunchTypeMaster_PunchTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."PunchTypeMaster_PunchTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."PunchTypeMaster_PunchTypeId_seq" OWNER TO postgres;

--
-- TOC entry 6625 (class 0 OID 0)
-- Dependencies: 427
-- Name: PunchTypeMaster_PunchTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."PunchTypeMaster_PunchTypeId_seq" OWNED BY public."PunchTypeMaster"."PunchTypeId";


--
-- TOC entry 430 (class 1259 OID 85397)
-- Name: QuarterMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."QuarterMaster" (
    "QId" integer NOT NULL,
    "Title" character varying(50) NOT NULL,
    "FromMonth" character varying(20) NOT NULL,
    "EndMonth" character varying(20) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."QuarterMaster" OWNER TO postgres;

--
-- TOC entry 429 (class 1259 OID 85396)
-- Name: QuarterMaster_QId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."QuarterMaster_QId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."QuarterMaster_QId_seq" OWNER TO postgres;

--
-- TOC entry 6626 (class 0 OID 0)
-- Dependencies: 429
-- Name: QuarterMaster_QId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."QuarterMaster_QId_seq" OWNED BY public."QuarterMaster"."QId";


--
-- TOC entry 432 (class 1259 OID 85406)
-- Name: QuarterlyGoals; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."QuarterlyGoals" (
    "GoalId" integer NOT NULL,
    "QId" integer NOT NULL,
    "GoalTitle" character varying(255) NOT NULL,
    "YearRange" character varying(20) NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."QuarterlyGoals" OWNER TO postgres;

--
-- TOC entry 431 (class 1259 OID 85405)
-- Name: QuarterlyGoals_GoalId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."QuarterlyGoals_GoalId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."QuarterlyGoals_GoalId_seq" OWNER TO postgres;

--
-- TOC entry 6627 (class 0 OID 0)
-- Dependencies: 431
-- Name: QuarterlyGoals_GoalId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."QuarterlyGoals_GoalId_seq" OWNED BY public."QuarterlyGoals"."GoalId";


--
-- TOC entry 483 (class 1259 OID 96359)
-- Name: QuarterlyReviewOutcome; Type: TABLE; Schema: public;
--

CREATE TABLE IF NOT EXISTS public."QuarterlyReviewOutcome" (
    "OutcomeId" integer NOT NULL,
    "QuarterlyReviewId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "PerformanceScore" numeric(5,2) NOT NULL,
    "PerformanceLevel" smallint NOT NULL,
    "PotentialLevel" smallint NOT NULL,
    "NineBoxId" integer NOT NULL,
    "CategoryName" character varying(200) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "CreatedBy" integer NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "UpdatedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL,
    CONSTRAINT "QuarterlyReviewOutcome_PerformanceLevel_check" CHECK ((("PerformanceLevel" >= 1) AND ("PerformanceLevel" <= 3))),
    CONSTRAINT "QuarterlyReviewOutcome_PotentialLevel_check" CHECK ((("PotentialLevel" >= 1) AND ("PotentialLevel" <= 3)))
);

--
-- TOC entry 482 (class 1259 OID 96358)
-- Name: QuarterlyReviewOutcome_OutcomeId_seq; Type: SEQUENCE; Schema: public;
--

CREATE SEQUENCE public."QuarterlyReviewOutcome_OutcomeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

--
-- TOC entry 6628 (class 0 OID 0)
-- Dependencies: 482
-- Name: QuarterlyReviewOutcome_OutcomeId_seq; Type: SEQUENCE OWNED BY; Schema: public;
--

ALTER SEQUENCE public."QuarterlyReviewOutcome_OutcomeId_seq" OWNED BY public."QuarterlyReviewOutcome"."OutcomeId";


--
-- TOC entry 481 (class 1259 OID 96327)
-- Name: QuarterlyReviewPotentialInput; Type: TABLE; Schema: public;
--

CREATE TABLE IF NOT EXISTS public."QuarterlyReviewPotentialInput" (
    "PotentialId" integer NOT NULL,
    "QuarterlyReviewId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "ManagerId" integer NOT NULL,
    "PotentialLevel" smallint NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "CreatedBy" integer NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "UpdatedBy" integer,
    CONSTRAINT "QuarterlyReviewPotentialInput_PotentialLevel_check" CHECK ((("PotentialLevel" >= 1) AND ("PotentialLevel" <= 3)))
);

--
-- TOC entry 480 (class 1259 OID 96326)
-- Name: QuarterlyReviewPotentialInput_PotentialId_seq; Type: SEQUENCE; Schema: public;
--

CREATE SEQUENCE public."QuarterlyReviewPotentialInput_PotentialId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

--
-- TOC entry 6629 (class 0 OID 0)
-- Dependencies: 480
-- Name: QuarterlyReviewPotentialInput_PotentialId_seq; Type: SEQUENCE OWNED BY; Schema:
--

ALTER SEQUENCE public."QuarterlyReviewPotentialInput_PotentialId_seq" OWNED BY public."QuarterlyReviewPotentialInput"."PotentialId";


--
-- TOC entry 434 (class 1259 OID 85415)
-- Name: QuarterlyReviews; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."QuarterlyReviews" (
    "ReviewId" integer NOT NULL,
    "QId" integer NOT NULL,
    "ReviewTitle" character varying(255) NOT NULL,
    "YearRange" character varying(20) NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."QuarterlyReviews" OWNER TO postgres;

--
-- TOC entry 433 (class 1259 OID 85414)
-- Name: QuarterlyReviews_ReviewId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."QuarterlyReviews_ReviewId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."QuarterlyReviews_ReviewId_seq" OWNER TO postgres;

--
-- TOC entry 6630 (class 0 OID 0)
-- Dependencies: 433
-- Name: QuarterlyReviews_ReviewId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."QuarterlyReviews_ReviewId_seq" OWNED BY public."QuarterlyReviews"."ReviewId";


--
-- TOC entry 436 (class 1259 OID 85424)
-- Name: RatingDefinitions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."RatingDefinitions" (
    "RatingId" smallint NOT NULL,
    "RatingName" character varying(100) NOT NULL,
    "Score" smallint NOT NULL,
    "Description" character varying(200),
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."RatingDefinitions" OWNER TO postgres;

--
-- TOC entry 435 (class 1259 OID 85423)
-- Name: RatingDefinitions_RatingId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."RatingDefinitions" ALTER COLUMN "RatingId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."RatingDefinitions_RatingId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 438 (class 1259 OID 85432)
-- Name: RegularizationTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."RegularizationTypeMaster" (
    "RegularizationTypeId" integer NOT NULL,
    "RegularizationTypeCode" character varying(40) NOT NULL,
    "RegularizationTypeName" character varying(100) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."RegularizationTypeMaster" OWNER TO postgres;

--
-- TOC entry 437 (class 1259 OID 85431)
-- Name: RegularizationTypeMaster_RegularizationTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."RegularizationTypeMaster_RegularizationTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."RegularizationTypeMaster_RegularizationTypeId_seq" OWNER TO postgres;

--
-- TOC entry 6631 (class 0 OID 0)
-- Dependencies: 437
-- Name: RegularizationTypeMaster_RegularizationTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."RegularizationTypeMaster_RegularizationTypeId_seq" OWNED BY public."RegularizationTypeMaster"."RegularizationTypeId";


--
-- TOC entry 440 (class 1259 OID 85443)
-- Name: RelocationAllowances; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."RelocationAllowances" (
    "RelocationAllowancesId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "TotalAmount" numeric(18,2),
    "BillNo" character varying(50),
    "BillDate" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "StatusId" integer NOT NULL,
    "ReportingHeadStatusId" integer,
    "HRManagerStatusId" integer,
    "FinanceStatusId" integer,
    "ReportingHeadApprovedBy" integer,
    "ReportingHeadApprovedAt" timestamp with time zone,
    "HRManagerApprovedBy" integer,
    "HRManagerApprovedAt" timestamp with time zone,
    "FinanceApprovedBy" integer,
    "FinanceApprovedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer
);


ALTER TABLE public."RelocationAllowances" OWNER TO postgres;

--
-- TOC entry 439 (class 1259 OID 85442)
-- Name: RelocationAllowances_RelocationAllowancesId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."RelocationAllowances" ALTER COLUMN "RelocationAllowancesId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."RelocationAllowances_RelocationAllowancesId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 442 (class 1259 OID 85452)
-- Name: Role; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Role" (
    "RoleId" smallint NOT NULL,
    "RoleName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CompanyId" uuid NOT NULL,
    "IsSuperAdmin" boolean
);


ALTER TABLE public."Role" OWNER TO postgres;

--
-- TOC entry 444 (class 1259 OID 85460)
-- Name: RolePermissions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."RolePermissions" (
    "RolePermissionId" integer NOT NULL,
    "RoleId" smallint NOT NULL,
    "PermissionId" integer NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone
);


ALTER TABLE public."RolePermissions" OWNER TO postgres;

--
-- TOC entry 443 (class 1259 OID 85459)
-- Name: RolePermissions_RolePermissionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."RolePermissions_RolePermissionId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."RolePermissions_RolePermissionId_seq" OWNER TO postgres;

--
-- TOC entry 6632 (class 0 OID 0)
-- Dependencies: 443
-- Name: RolePermissions_RolePermissionId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."RolePermissions_RolePermissionId_seq" OWNED BY public."RolePermissions"."RolePermissionId";


--
-- TOC entry 441 (class 1259 OID 85451)
-- Name: Role_RoleId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Role" ALTER COLUMN "RoleId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Role_RoleId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 446 (class 1259 OID 85471)
-- Name: Shift; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Shift" (
    "ShiftId" smallint NOT NULL,
    "ShiftCode" character varying(30) NOT NULL,
    "ShiftName" character varying(100) NOT NULL,
    "StartTime" numeric(4,2) NOT NULL,
    "EndTime" numeric(4,2) NOT NULL,
    "CrossMidnight" boolean DEFAULT false NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "ShiftTypeId" integer DEFAULT 1 NOT NULL,
    "CompanyId" uuid
);


ALTER TABLE public."Shift" OWNER TO postgres;

--
-- TOC entry 448 (class 1259 OID 85481)
-- Name: ShiftAllowances; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."ShiftAllowances" (
    "ShiftAllowancesId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "TotalAmount" numeric(18,2),
    "Period" character varying(50),
    "Date" date,
    "DocumentUrl" character varying(500),
    "Description" character varying(500),
    "StatusId" integer NOT NULL,
    "ReportingHeadStatusId" integer,
    "HRManagerStatusId" integer,
    "FinanceStatusId" integer,
    "ReportingHeadApprovedBy" integer,
    "ReportingHeadApprovedAt" timestamp with time zone,
    "HRManagerApprovedBy" integer,
    "HRManagerApprovedAt" timestamp with time zone,
    "FinanceApprovedBy" integer,
    "FinanceApprovedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedAt" timestamp with time zone,
    "EditedBy" integer
);


ALTER TABLE public."ShiftAllowances" OWNER TO postgres;

--
-- TOC entry 447 (class 1259 OID 85480)
-- Name: ShiftAllowances_ShiftAllowancesId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."ShiftAllowances" ALTER COLUMN "ShiftAllowancesId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ShiftAllowances_ShiftAllowancesId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 450 (class 1259 OID 85490)
-- Name: ShiftChangeRequest; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."ShiftChangeRequest" (
    "RequestId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CurrentShiftId" smallint NOT NULL,
    "RequestedShiftId" smallint NOT NULL,
    "ShiftDate" date NOT NULL,
    "Reason" text,
    "Status" character varying(20) DEFAULT 'Pending'::character varying NOT NULL,
    "ManagerId" integer,
    "ResponseRemarks" text,
    "CreatedAt" timestamp with time zone DEFAULT now(),
    "CreatedBy" integer NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "UpdatedBy" integer,
    "AssignShiftId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL
);


ALTER TABLE public."ShiftChangeRequest" OWNER TO postgres;

--
-- TOC entry 449 (class 1259 OID 85489)
-- Name: ShiftChangeRequest_RequestId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."ShiftChangeRequest_RequestId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."ShiftChangeRequest_RequestId_seq" OWNER TO postgres;

--
-- TOC entry 6633 (class 0 OID 0)
-- Dependencies: 449
-- Name: ShiftChangeRequest_RequestId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."ShiftChangeRequest_RequestId_seq" OWNED BY public."ShiftChangeRequest"."RequestId";


--
-- TOC entry 452 (class 1259 OID 85501)
-- Name: ShiftType; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."ShiftType" (
    "ShiftTypeId" integer NOT NULL,
    "ShiftTypeName" character varying(200) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint
);


ALTER TABLE public."ShiftType" OWNER TO postgres;

--
-- TOC entry 451 (class 1259 OID 85500)
-- Name: ShiftType_ShiftTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."ShiftType_ShiftTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."ShiftType_ShiftTypeId_seq" OWNER TO postgres;

--
-- TOC entry 6634 (class 0 OID 0)
-- Dependencies: 451
-- Name: ShiftType_ShiftTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."ShiftType_ShiftTypeId_seq" OWNED BY public."ShiftType"."ShiftTypeId";


--
-- TOC entry 445 (class 1259 OID 85470)
-- Name: Shift_ShiftId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Shift" ALTER COLUMN "ShiftId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Shift_ShiftId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 454 (class 1259 OID 85510)
-- Name: State; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."State" (
    "StateId" smallint NOT NULL,
    "StateName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CountryId" smallint
);


ALTER TABLE public."State" OWNER TO postgres;

--
-- TOC entry 453 (class 1259 OID 85509)
-- Name: State_StateId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."State" ALTER COLUMN "StateId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."State_StateId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 456 (class 1259 OID 85518)
-- Name: Status; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Status" (
    "StatusId" integer NOT NULL,
    "StatusAction" character varying(50) NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "CreatedBy" integer,
    "EditedBy" integer,
    "IsActive" boolean DEFAULT true NOT NULL
);


ALTER TABLE public."Status" OWNER TO postgres;

--
-- TOC entry 455 (class 1259 OID 85517)
-- Name: Status_StatusId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

-- If execution reaches here, all operations succeeded
-- Commit the transaction
COMMIT;

ALTER TABLE public."Status" ALTER COLUMN "StatusId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Status_StatusId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 458 (class 1259 OID 85526)
-- Name: Teams; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Teams" (
    "TeamId" smallint NOT NULL,
    "TeamName" character varying(50) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "CompanyId" uuid NOT NULL,
    "DepartmentId" smallint NOT NULL
);


ALTER TABLE public."Teams" OWNER TO postgres;

--
-- TOC entry 457 (class 1259 OID 85525)
-- Name: Teams_TeamId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Teams" ALTER COLUMN "TeamId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Teams_TeamId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 460 (class 1259 OID 85534)
-- Name: TempUsers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."TempUsers" (
    "TempUserId" integer NOT NULL,
    "EmployeeCode" character varying(50) NOT NULL,
    "UserName" character varying(150) NOT NULL,
    "Email" character varying(150) NOT NULL,
    "DepartmentId" smallint,
    "PasswordHash" text NOT NULL,
    "EmpTypeId" integer,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "IsConfirmed" boolean DEFAULT false NOT NULL,
    "IsProbation" boolean DEFAULT true NOT NULL,
    "JoiningDate" date NOT NULL,
    "Gender" character varying(20) DEFAULT 'N/A'::character varying,
    "FirstLogin" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "EditedBy" integer,
    "EditedAt" timestamp with time zone,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CandidateId" integer NOT NULL,
    "RoleId" smallint
);


ALTER TABLE public."TempUsers" OWNER TO postgres;

--
-- TOC entry 459 (class 1259 OID 85533)
-- Name: TempUsers_TempUserId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TempUsers_TempUserId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TempUsers_TempUserId_seq" OWNER TO postgres;

--
-- TOC entry 6635 (class 0 OID 0)
-- Dependencies: 459
-- Name: TempUsers_TempUserId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TempUsers_TempUserId_seq" OWNED BY public."TempUsers"."TempUserId";


--
-- TOC entry 462 (class 1259 OID 85551)
-- Name: TemplateMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."TemplateMaster" (
    "TemplateId" integer NOT NULL,
    "TemplateTypeId" integer NOT NULL,
    "Name" character varying(255) NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "TemplateUrl" text NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "UpdatedBy" integer,
    "UpdatedAt" timestamp with time zone
);


ALTER TABLE public."TemplateMaster" OWNER TO postgres;

--
-- TOC entry 461 (class 1259 OID 85550)
-- Name: TemplateMaster_TemplateId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TemplateMaster_TemplateId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TemplateMaster_TemplateId_seq" OWNER TO postgres;

--
-- TOC entry 6636 (class 0 OID 0)
-- Dependencies: 461
-- Name: TemplateMaster_TemplateId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TemplateMaster_TemplateId_seq" OWNED BY public."TemplateMaster"."TemplateId";


--
-- TOC entry 464 (class 1259 OID 85562)
-- Name: TemplateTypeMaster; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."TemplateTypeMaster" (
    "TemplateTypeId" integer NOT NULL,
    "Name" character varying(255) NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "UpdatedBy" integer,
    "UpdatedAt" timestamp with time zone
);


ALTER TABLE public."TemplateTypeMaster" OWNER TO postgres;

--
-- TOC entry 463 (class 1259 OID 85561)
-- Name: TemplateTypeMaster_TemplateTypeId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."TemplateTypeMaster_TemplateTypeId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."TemplateTypeMaster_TemplateTypeId_seq" OWNER TO postgres;

--
-- TOC entry 6637 (class 0 OID 0)
-- Dependencies: 463
-- Name: TemplateTypeMaster_TemplateTypeId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."TemplateTypeMaster_TemplateTypeId_seq" OWNED BY public."TemplateTypeMaster"."TemplateTypeId";


--
-- TOC entry 466 (class 1259 OID 85571)
-- Name: UserDevices; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."UserDevices" (
    "UserDeviceId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint NOT NULL,
    "DeviceTypeId" integer NOT NULL,
    "FcmToken" text NOT NULL,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "UpdatedAt" timestamp with time zone
);


ALTER TABLE public."UserDevices" OWNER TO postgres;

--
-- TOC entry 465 (class 1259 OID 85570)
-- Name: UserDevices_UserDeviceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."UserDevices_UserDeviceId_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."UserDevices_UserDeviceId_seq" OWNER TO postgres;

--
-- TOC entry 6638 (class 0 OID 0)
-- Dependencies: 465
-- Name: UserDevices_UserDeviceId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."UserDevices_UserDeviceId_seq" OWNED BY public."UserDevices"."UserDeviceId";


--
-- TOC entry 468 (class 1259 OID 85582)
-- Name: Users; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."Users" (
    "UserId" integer NOT NULL,
    "UserName" character varying(200) NOT NULL,
    "Email" character varying(200) NOT NULL,
    "Password" character varying(200) NOT NULL,
    "EmployeeCode" character varying(10),
    "RoleId" smallint,
    "BranchId" smallint,
    "DepartmentId" smallint,
    "TeamId" smallint,
    "DesignationId" smallint,
    "ReportingTo" integer,
    "ShiftId" smallint,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "ReasonId" bigint,
    "IsProbation" boolean DEFAULT false NOT NULL,
    "IsConfirmed" boolean DEFAULT false NOT NULL,
    "ConfirmedDate" date,
    "RelievedDate" date,
    "ProbationMonths" integer,
    "JoiningDate" date,
    "CompanyId" uuid NOT NULL,
    "EmpTypeId" integer,
    "ProfileImage" character varying(500),
    "Gender" character varying(10) NOT NULL,
    "PersonalEmail" character varying(200),
    "FirstLogin" boolean,
    "GradeId" bigint,
    "TempUserId" integer
);


ALTER TABLE public."Users" OWNER TO postgres;

--
-- TOC entry 467 (class 1259 OID 85581)
-- Name: Users_UserId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."Users" ALTER COLUMN "UserId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Users_UserId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 470 (class 1259 OID 85596)
-- Name: WfhBalance; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."WfhBalance" (
    "WfhBalanceId" bigint NOT NULL,
    "EmpId" integer NOT NULL,
    "Year" smallint NOT NULL,
    "Month" smallint NOT NULL,
    "WfhUsedInMonth" numeric(5,2) DEFAULT 0 NOT NULL,
    "WfhUsedInYear" numeric(5,2) DEFAULT 0 NOT NULL,
    "Balance" numeric(4,1) NOT NULL,
    "LastUpdatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "AuditId" bigint
);


ALTER TABLE public."WfhBalance" OWNER TO postgres;

--
-- TOC entry 469 (class 1259 OID 85595)
-- Name: WfhBalance_WfhBalanceId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."WfhBalance" ALTER COLUMN "WfhBalanceId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."WfhBalance_WfhBalanceId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 472 (class 1259 OID 85607)
-- Name: WfhPolicy; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."WfhPolicy" (
    "WfhPolicyId" bigint NOT NULL,
    "GradeId" bigint NOT NULL,
    "CompanyId" uuid NOT NULL,
    "BranchId" smallint,
    "WfhPolicyName" character varying(200) NOT NULL,
    "MaxWfhPerMonth" smallint,
    "MaxWfhPerYear" smallint,
    "RequiresManagerApproval" boolean DEFAULT true NOT NULL,
    "EffectiveFrom" date DEFAULT CURRENT_DATE NOT NULL,
    "EffectiveTo" date,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint
);


ALTER TABLE public."WfhPolicy" OWNER TO postgres;

--
-- TOC entry 471 (class 1259 OID 85606)
-- Name: WfhPolicy_WfhPolicyId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."WfhPolicy" ALTER COLUMN "WfhPolicyId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."WfhPolicy_WfhPolicyId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 474 (class 1259 OID 85617)
-- Name: WfhTransactions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."WfhTransactions" (
    "WfhTransactionId" bigint NOT NULL,
    "EmpId" integer NOT NULL,
    "FromDate" date NOT NULL,
    "ToDate" date NOT NULL,
    "NumberOfDays" numeric(4,1) NOT NULL,
    "WfhReason" character varying(200) NOT NULL,
    "Remarks" character varying(500),
    "Status" integer NOT NULL,
    "StatusChangedBy" integer,
    "IsMedical" boolean DEFAULT false NOT NULL,
    "WfhReasonDocument" character varying(500),
    "EmergencyContact" character varying(50) DEFAULT NULL::character varying,
    "IsActive" boolean DEFAULT true NOT NULL,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "AuditId" bigint,
    "IsRead" boolean DEFAULT false
);


ALTER TABLE public."WfhTransactions" OWNER TO postgres;

--
-- TOC entry 473 (class 1259 OID 85616)
-- Name: WfhTransactions_WfhTransactionId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public."WfhTransactions" ALTER COLUMN "WfhTransactionId" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."WfhTransactions_WfhTransactionId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- TOC entry 476 (class 1259 OID 85630)
-- Name: WorkforceSignOffComment; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE IF NOT EXISTS public."WorkforceSignOffComment" (
    "SignOffId" bigint NOT NULL,
    "UserId" integer NOT NULL,
    "CommentText" text NOT NULL,
    "IsActive" boolean DEFAULT true,
    "CreatedBy" integer NOT NULL,
    "EditedBy" integer,
    "CreatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP,
    "EditedAt" timestamp with time zone,
    "QuarterlyReviewId" integer NOT NULL
);


ALTER TABLE public."WorkforceSignOffComment" OWNER TO postgres;

--
-- TOC entry 475 (class 1259 OID 85629)
-- Name: WorkforceSignOffComment_SignOffId_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public."WorkforceSignOffComment_SignOffId_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public."WorkforceSignOffComment_SignOffId_seq" OWNER TO postgres;

--
-- TOC entry 6639 (class 0 OID 0)
-- Dependencies: 475
-- Name: WorkforceSignOffComment_SignOffId_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public."WorkforceSignOffComment_SignOffId_seq" OWNED BY public."WorkforceSignOffComment"."SignOffId";


--
-- TOC entry 484 (class 1259 OID 104844)
-- Name: vw_CaptureAttendance; Type: VIEW; Schema: public;
--

CREATE VIEW public."vw_CaptureAttendance" AS
 SELECT da."AttendanceId",
    da."UserId",
    u."EmployeeCode",
    u."UserName",
    u."Email",
    u."PersonalEmail",
    u."Gender",
    u."BranchId",
    b."BranchName",
    u."DepartmentId",
    d."DepartmentName",
    u."DesignationId",
    desig."DesignationName",
    u."TeamId" AS "DivisionId",
    t."TeamName" AS "DivisionName",
    u."RoleId",
    r."RoleName",
    u."ReportingTo",
    mgr."UserName" AS "ReportingManager",
    u."ShiftId" AS "DefaultShiftId",
    sh_def."ShiftName" AS "DefaultShiftName",
    u."EmpTypeId",
    et."EmpTypeName",
    u."JoiningDate",
    u."CompanyId",
    c."Name" AS "CompanyName",
    da."AttendanceDate",
    da."CheckInTime",
    da."CheckOutTime",
    da."WorkingHours",
    da."TotalHours",
    da."BreakHours",
    st."StatusCode" AS "AttendanceStatus",
    COALESCE(regst."StatusCode", ''::character varying) AS "RegularizationStatus",
    COALESCE(ar."Remarks", ''::text) AS "RegularizationReason",
    lt."LeaveStatus",
    lt."LeaveTypeId",
    ltype."LeaveTypeName",
    lt."FromLeaveDayPart",
    lt."ToLeaveDayPart",
    sh."ShiftName" AS "AssignedShiftName"
   FROM (((((((((((((((((public."DailyAttendance" da
     JOIN public."Users" u ON (((u."UserId" = da."UserId") AND (u."IsActive" = true))))
     LEFT JOIN public."Users" mgr ON ((mgr."UserId" = u."ReportingTo")))
     LEFT JOIN public."Department" d ON ((d."DepartmentId" = u."DepartmentId")))
     LEFT JOIN public."Designation" desig ON ((desig."DesignationId" = u."DesignationId")))
     LEFT JOIN public."Teams" t ON ((t."TeamId" = u."TeamId")))
     LEFT JOIN public."Shift" sh_def ON ((sh_def."ShiftId" = u."ShiftId")))
     LEFT JOIN public."Role" r ON ((r."RoleId" = u."RoleId")))
     LEFT JOIN public."Company" c ON ((c."CompanyId" = u."CompanyId")))
     LEFT JOIN public."Branch" b ON ((b."BranchId" = u."BranchId")))
     LEFT JOIN public."EmployeeTypes" et ON ((et."EmpTypeId" = u."EmpTypeId")))
     LEFT JOIN public."AttendanceStatusMaster" st ON ((st."StatusId" = da."AttendanceStatusId")))
     LEFT JOIN LATERAL ( SELECT ar_1."AttendanceId",
            ar_1."StatusId",
            ar_1."Remarks"
           FROM public."AttendanceRegularization" ar_1
          WHERE ((ar_1."AttendanceId" = da."AttendanceId") AND (ar_1."IsActive" = true))
          ORDER BY ar_1."CreatedAt" DESC
         LIMIT 1) ar ON (true))
     LEFT JOIN public."AttendanceStatusMaster" regst ON ((regst."StatusId" = ar."StatusId")))
     LEFT JOIN public."AssignShift" asg ON (((asg."UserId" = da."UserId") AND (asg."ShiftDate" = da."AttendanceDate") AND (asg."IsActive" = true))))
     LEFT JOIN public."Shift" sh ON ((sh."ShiftId" = asg."ShiftId")))
     LEFT JOIN public."LeaveTransactions" lt ON (((lt."EmpId" = da."UserId") AND (da."AttendanceDate" >= lt."FromDate") AND (da."AttendanceDate" <= lt."ToDate") AND (lt."IsActive" = true))))
     LEFT JOIN public."LeaveTypes" ltype ON ((ltype."LeaveTypeId" = lt."LeaveTypeId")))
  WHERE (da."IsActive" = true);

--
-- TOC entry 477 (class 1259 OID 88408)
-- Name: vw_whats_new; Type: VIEW; Schema: public; Owner: postgres
--

CREATE VIEW public.vw_whats_new AS
 SELECT (eo."EventOptionName")::text AS section,
    u."CompanyId",
    u."BranchId",
    pd."UserId",
    pd."Name" AS "UserName",
    u."ProfileImage",
    d."DesignationName" AS designation,
    (pd."DOB")::date AS eventdata,
    NULL::text AS extra_info,
    eo."EventsOptionId",
    et."TemplateId"
   FROM ((((public."PersonalData" pd
     JOIN public."Users" u ON ((u."UserId" = pd."UserId")))
     LEFT JOIN public."Designation" d ON ((d."DesignationId" = u."DesignationId")))
     JOIN public."EventsOption" eo ON (((eo."EventOptionName")::text ~~* '%Birthday%'::text)))
     LEFT JOIN public."EventTemplate" et ON (((et."EventsOptionId" = eo."EventsOptionId") AND (et."IsActive" = true))))
  WHERE ((pd."IsActive" = true) AND (pd."DOB" IS NOT NULL) AND (EXTRACT(month FROM pd."DOB") = EXTRACT(month FROM CURRENT_DATE)) AND (EXTRACT(day FROM pd."DOB") = EXTRACT(day FROM CURRENT_DATE)))
UNION ALL
 SELECT (eo."EventOptionName")::text AS section,
    u."CompanyId",
    u."BranchId",
    u."UserId",
    u."UserName",
    u."ProfileImage",
    d."DesignationName" AS designation,
    u."JoiningDate" AS eventdata,
    NULL::text AS extra_info,
    eo."EventsOptionId",
    et."TemplateId"
   FROM (((public."Users" u
     LEFT JOIN public."Designation" d ON ((d."DesignationId" = u."DesignationId")))
     JOIN public."EventsOption" eo ON (((eo."EventOptionName")::text ~~* '%New Joinee%'::text)))
     LEFT JOIN public."EventTemplate" et ON (((et."EventsOptionId" = eo."EventsOptionId") AND (et."IsActive" = true))))
  WHERE ((u."IsActive" = true) AND (u."JoiningDate" = CURRENT_DATE))
UNION ALL
 SELECT (eo."EventOptionName")::text AS section,
    u."CompanyId",
    u."BranchId",
    u."UserId",
    u."UserName",
    u."ProfileImage",
    d."DesignationName" AS designation,
    u."JoiningDate" AS eventdata,
    (EXTRACT(year FROM age((CURRENT_DATE)::timestamp without time zone, (u."JoiningDate")::timestamp without time zone)) || ' Year(s)'::text) AS extra_info,
    eo."EventsOptionId",
    et."TemplateId"
   FROM (((public."Users" u
     LEFT JOIN public."Designation" d ON ((d."DesignationId" = u."DesignationId")))
     JOIN public."EventsOption" eo ON (((eo."EventOptionName")::text ~~* '%Joining Anniversary%'::text)))
     LEFT JOIN public."EventTemplate" et ON (((et."EventsOptionId" = eo."EventsOptionId") AND (et."IsActive" = true))))
  WHERE ((u."IsActive" = true) AND (u."JoiningDate" IS NOT NULL) AND (EXTRACT(month FROM u."JoiningDate") = EXTRACT(month FROM CURRENT_DATE)) AND (EXTRACT(day FROM u."JoiningDate") = EXTRACT(day FROM CURRENT_DATE)) AND (date_part('year'::text, age((CURRENT_DATE)::timestamp with time zone, (u."JoiningDate")::timestamp with time zone)) >= (1)::double precision))
UNION ALL
 SELECT (eo."EventOptionName")::text AS section,
    u."CompanyId",
    u."BranchId",
    m."UserId",
    u."UserName",
    u."ProfileImage",
    d."DesignationName" AS designation,
    (m."WeddingDate")::date AS eventdata,
    (EXTRACT(year FROM age((CURRENT_DATE)::timestamp without time zone, (m."WeddingDate")::timestamp without time zone)) || ' Year(s)'::text) AS extra_info,
    eo."EventsOptionId",
    et."TemplateId"
   FROM ((((public."MaritalData" m
     JOIN public."Users" u ON ((u."UserId" = m."UserId")))
     LEFT JOIN public."Designation" d ON ((d."DesignationId" = u."DesignationId")))
     JOIN public."EventsOption" eo ON (((eo."EventOptionName")::text ~~* '%Wedding Anniversary%'::text)))
     LEFT JOIN public."EventTemplate" et ON (((et."EventsOptionId" = eo."EventsOptionId") AND (et."IsActive" = true))))
  WHERE ((m."IsActive" = true) AND (m."WeddingDate" IS NOT NULL) AND (EXTRACT(month FROM m."WeddingDate") = EXTRACT(month FROM CURRENT_DATE)) AND (EXTRACT(day FROM m."WeddingDate") = EXTRACT(day FROM CURRENT_DATE)) AND (date_part('year'::text, age((CURRENT_DATE)::timestamp with time zone, m."WeddingDate")) >= (1)::double precision))
UNION ALL
 SELECT (eo."EventOptionName")::text AS section,
    u."CompanyId",
    u."BranchId",
    lt."EmpId" AS "UserId",
    u."UserName",
    u."ProfileImage",
    d."DesignationName" AS designation,
    CURRENT_DATE AS eventdata,
    lt."LeaveReason" AS extra_info,
    eo."EventsOptionId",
    et."TemplateId"
   FROM ((((public."LeaveTransactions" lt
     JOIN public."Users" u ON ((u."UserId" = lt."EmpId")))
     LEFT JOIN public."Designation" d ON ((d."DesignationId" = u."DesignationId")))
     JOIN public."EventsOption" eo ON (((eo."EventOptionName")::text ~~* '%Leave%'::text)))
     LEFT JOIN public."EventTemplate" et ON (((et."EventsOptionId" = eo."EventsOptionId") AND (et."IsActive" = true))))
  WHERE ((lt."IsActive" = true) AND (lt."LeaveStatus" = 1) AND (CURRENT_DATE >= lt."FromDate") AND (CURRENT_DATE <= lt."ToDate"));


ALTER VIEW public.vw_whats_new OWNER TO postgres;

--
-- TOC entry 5167 (class 2604 OID 84350)
-- Name: AttendanceDevices DeviceId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceDevices" ALTER COLUMN "DeviceId" SET DEFAULT nextval('public."AttendanceDevices_DeviceId_seq"'::regclass);


--
-- TOC entry 5170 (class 2604 OID 84359)
-- Name: AttendanceLocations LocationId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceLocations" ALTER COLUMN "LocationId" SET DEFAULT nextval('public."AttendanceLocations_LocationId_seq"'::regclass);


--
-- TOC entry 5175 (class 2604 OID 84370)
-- Name: AttendancePolicies PolicyId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePolicies" ALTER COLUMN "PolicyId" SET DEFAULT nextval('public."AttendancePolicies_PolicyId_seq"'::regclass);


--
-- TOC entry 5192 (class 2604 OID 84395)
-- Name: AttendancePunches PunchId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches" ALTER COLUMN "PunchId" SET DEFAULT nextval('public."AttendancePunches_PunchId_seq"'::regclass);


--
-- TOC entry 5198 (class 2604 OID 84409)
-- Name: AttendanceRegularization RegularizationId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization" ALTER COLUMN "RegularizationId" SET DEFAULT nextval('public."AttendanceRegularization_RegularizationId_seq"'::regclass);


--
-- TOC entry 5201 (class 2604 OID 84420)
-- Name: AttendanceStatusMaster StatusId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceStatusMaster" ALTER COLUMN "StatusId" SET DEFAULT nextval('public."AttendanceStatusMaster_StatusId_seq"'::regclass);


--
-- TOC entry 5205 (class 2604 OID 84440)
-- Name: AuthToken Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuthToken" ALTER COLUMN "Id" SET DEFAULT nextval('public."AuthToken_Id_seq"'::regclass);


--
-- TOC entry 5211 (class 2604 OID 84468)
-- Name: CandidateExperience ExperienceId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateExperience" ALTER COLUMN "ExperienceId" SET DEFAULT nextval('public."CandidateExperience_ExperienceId_seq"'::regclass);


--
-- TOC entry 5214 (class 2604 OID 84479)
-- Name: CandidateOfferStatus Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateOfferStatus" ALTER COLUMN "Id" SET DEFAULT nextval('public."CandidateOfferStatus_Id_seq"'::regclass);


--
-- TOC entry 5220 (class 2604 OID 84501)
-- Name: CategoryMaster CategoryId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CategoryMaster" ALTER COLUMN "CategoryId" SET DEFAULT nextval('public."CategoryMaster_CategoryId_seq"'::regclass);


--
-- TOC entry 5229 (class 2604 OID 84544)
-- Name: CompOffMaster CompOffId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster" ALTER COLUMN "CompOffId" SET DEFAULT nextval('public."CompOffMaster_CompOffId_seq"'::regclass);


--
-- TOC entry 5242 (class 2604 OID 84600)
-- Name: DailyAttendance AttendanceId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance" ALTER COLUMN "AttendanceId" SET DEFAULT nextval('public."DailyAttendance_AttendanceId_seq"'::regclass);


--
-- TOC entry 5250 (class 2604 OID 84636)
-- Name: DeviceTypeMaster DeviceTypeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceTypeMaster" ALTER COLUMN "DeviceTypeId" SET DEFAULT nextval('public."DeviceTypeMaster_DeviceTypeId_seq"'::regclass);


--
-- TOC entry 5253 (class 2604 OID 84647)
-- Name: DeviceUserMap DeviceUserMapId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceUserMap" ALTER COLUMN "DeviceUserMapId" SET DEFAULT nextval('public."DeviceUserMap_DeviceUserMapId_seq"'::regclass);


--
-- TOC entry 5264 (class 2604 OID 84684)
-- Name: EmailConfiguration EmailConfigId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration" ALTER COLUMN "EmailConfigId" SET DEFAULT nextval('public."EmailConfiguration_EmailConfigId_seq"'::regclass);


--
-- TOC entry 5269 (class 2604 OID 84705)
-- Name: EmployeeAttendancePolicies MappingId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAttendancePolicies" ALTER COLUMN "MappingId" SET DEFAULT nextval('public."EmployeeAttendancePolicies_MappingId_seq"'::regclass);


--
-- TOC entry 5288 (class 2604 OID 84778)
-- Name: EmployeeOtherCourses CourseId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses" ALTER COLUMN "CourseId" SET DEFAULT nextval('public."EmployeeOtherCourses_CourseId_seq"'::regclass);


--
-- TOC entry 5292 (class 2604 OID 84788)
-- Name: EmployeePrefixMaster PrefixId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster" ALTER COLUMN "PrefixId" SET DEFAULT nextval('public."EmployeePrefixMaster_PrefixId_seq"'::regclass);


--
-- TOC entry 5303 (class 2604 OID 84829)
-- Name: EventAuditLog AuditId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventAuditLog" ALTER COLUMN "AuditId" SET DEFAULT nextval('public."EventAuditLog_AuditId_seq"'::regclass);


--
-- TOC entry 5305 (class 2604 OID 84839)
-- Name: EventFeedbacks FeedbackId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks" ALTER COLUMN "FeedbackId" SET DEFAULT nextval('public."EventFeedbacks_FeedbackId_seq"'::regclass);


--
-- TOC entry 5308 (class 2604 OID 84850)
-- Name: EventGreeting GreetingId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventGreeting" ALTER COLUMN "GreetingId" SET DEFAULT nextval('public."EventGreeting_GreetingId_seq"'::regclass);


--
-- TOC entry 5311 (class 2604 OID 84861)
-- Name: EventTemplate TemplateId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate" ALTER COLUMN "TemplateId" SET DEFAULT nextval('public."EventTemplate_TemplateId_seq"'::regclass);


--
-- TOC entry 5318 (class 2604 OID 84892)
-- Name: GoalKRA KRAId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA" ALTER COLUMN "KRAId" SET DEFAULT nextval('public."GoalKRA_KRAId_seq"'::regclass);


--
-- TOC entry 5320 (class 2604 OID 84902)
-- Name: GoalKRAOverallComment OverallCommentId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment" ALTER COLUMN "OverallCommentId" SET DEFAULT nextval('public."GoalKRAOverallComment_OverallCommentId_seq"'::regclass);


--
-- TOC entry 5323 (class 2604 OID 84913)
-- Name: GoalKRAReview ReviewId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview" ALTER COLUMN "ReviewId" SET DEFAULT nextval('public."GoalKRAReview_ReviewId_seq"'::regclass);


--
-- TOC entry 5327 (class 2604 OID 84925)
-- Name: GoalKRAReviewComment CommentId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReviewComment" ALTER COLUMN "CommentId" SET DEFAULT nextval('public."GoalKRAReviewComment_CommentId_seq"'::regclass);


--
-- TOC entry 5330 (class 2604 OID 84936)
-- Name: HRAllocation AllocationId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation" ALTER COLUMN "AllocationId" SET DEFAULT nextval('public."HRAllocation_AllocationId_seq"'::regclass);


--
-- TOC entry 5336 (class 2604 OID 84954)
-- Name: HrmsAppMetadata id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HrmsAppMetadata" ALTER COLUMN id SET DEFAULT nextval('public."HrmsAppMetadata_id_seq"'::regclass);


--
-- TOC entry 5339 (class 2604 OID 84963)
-- Name: IdCardTypeMaster IdCardId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdCardTypeMaster" ALTER COLUMN "IdCardId" SET DEFAULT nextval('public."IdCardTypeMaster_IdCardId_seq"'::regclass);


--
-- TOC entry 5342 (class 2604 OID 84972)
-- Name: IdentificationDetails IdentificationId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdentificationDetails" ALTER COLUMN "IdentificationId" SET DEFAULT nextval('public."IdentificationDetails_IdentificationId_seq"'::regclass);


--
-- TOC entry 5345 (class 2604 OID 84983)
-- Name: IntervalsTokens Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IntervalsTokens" ALTER COLUMN "Id" SET DEFAULT nextval('public."IntervalsTokens_Id_seq"'::regclass);


--
-- TOC entry 5348 (class 2604 OID 84994)
-- Name: Interview InterviewId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview" ALTER COLUMN "InterviewId" SET DEFAULT nextval('public."Interview_InterviewId_seq"'::regclass);


--
-- TOC entry 5395 (class 2604 OID 85161)
-- Name: MenuTransaction MenuTransactionId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction" ALTER COLUMN "MenuTransactionId" SET DEFAULT nextval('public."MenuTransaction_MenuTransactionId_seq"'::regclass);


--
-- TOC entry 5402 (class 2604 OID 85182)
-- Name: MrfPrefixMaster PrefixId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MrfPrefixMaster" ALTER COLUMN "PrefixId" SET DEFAULT nextval('public."MrfPrefixMaster_PrefixId_seq"'::regclass);


--
-- TOC entry 5532 (class 2604 OID 96305)
-- Name: NineBoxMatrixMaster NineBoxId; Type: DEFAULT; Schema: public;
--

ALTER TABLE ONLY public."NineBoxMatrixMaster" ALTER COLUMN "NineBoxId" SET DEFAULT nextval('public."NineBoxMatrixMaster_NineBoxId_seq"'::regclass);


--
-- TOC entry 5409 (class 2604 OID 85203)
-- Name: Notifications NotificationId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Notifications" ALTER COLUMN "NotificationId" SET DEFAULT nextval('public."Notifications_NotificationId_seq"'::regclass);


--
-- TOC entry 5418 (class 2604 OID 85236)
-- Name: PanelMembers Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PanelMembers" ALTER COLUMN "Id" SET DEFAULT nextval('public."PanelMembers_Id_seq"'::regclass);


--
-- TOC entry 5421 (class 2604 OID 85253)
-- Name: PasswordResetTokens Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PasswordResetTokens" ALTER COLUMN "Id" SET DEFAULT nextval('public."PasswordResetTokens_Id_seq"'::regclass);


--
-- TOC entry 5426 (class 2604 OID 85264)
-- Name: PermissionModules ModuleId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PermissionModules" ALTER COLUMN "ModuleId" SET DEFAULT nextval('public."PermissionModules_ModuleId_seq"'::regclass);


--
-- TOC entry 5429 (class 2604 OID 85273)
-- Name: Permissions PermissionId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions" ALTER COLUMN "PermissionId" SET DEFAULT nextval('public."Permissions_PermissionId_seq"'::regclass);


--
-- TOC entry 5449 (class 2604 OID 85357)
-- Name: PreofferTemplate PreofferId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferTemplate" ALTER COLUMN "PreofferId" SET DEFAULT nextval('public."PreofferTemplate_PreofferId_seq"'::regclass);


--
-- TOC entry 5450 (class 2604 OID 85366)
-- Name: PreviousEmployment Id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment" ALTER COLUMN "Id" SET DEFAULT nextval('public."PreviousEmployment_Id_seq"'::regclass);


--
-- TOC entry 5454 (class 2604 OID 85378)
-- Name: PunchModeMaster PunchModeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchModeMaster" ALTER COLUMN "PunchModeId" SET DEFAULT nextval('public."PunchModeMaster_PunchModeId_seq"'::regclass);


--
-- TOC entry 5457 (class 2604 OID 85389)
-- Name: PunchTypeMaster PunchTypeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchTypeMaster" ALTER COLUMN "PunchTypeId" SET DEFAULT nextval('public."PunchTypeMaster_PunchTypeId_seq"'::regclass);


--
-- TOC entry 5460 (class 2604 OID 85400)
-- Name: QuarterMaster QId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterMaster" ALTER COLUMN "QId" SET DEFAULT nextval('public."QuarterMaster_QId_seq"'::regclass);


--
-- TOC entry 5463 (class 2604 OID 85409)
-- Name: QuarterlyGoals GoalId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyGoals" ALTER COLUMN "GoalId" SET DEFAULT nextval('public."QuarterlyGoals_GoalId_seq"'::regclass);


--
-- TOC entry 5538 (class 2604 OID 96362)
-- Name: QuarterlyReviewOutcome OutcomeId; Type: DEFAULT; Schema: public; 
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome" ALTER COLUMN "OutcomeId" SET DEFAULT nextval('public."QuarterlyReviewOutcome_OutcomeId_seq"'::regclass);


--
-- TOC entry 5535 (class 2604 OID 96330)
-- Name: QuarterlyReviewPotentialInput PotentialId; Type: DEFAULT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput" ALTER COLUMN "PotentialId" SET DEFAULT nextval('public."QuarterlyReviewPotentialInput_PotentialId_seq"'::regclass);


--
-- TOC entry 5466 (class 2604 OID 85418)
-- Name: QuarterlyReviews ReviewId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyReviews" ALTER COLUMN "ReviewId" SET DEFAULT nextval('public."QuarterlyReviews_ReviewId_seq"'::regclass);


--
-- TOC entry 5471 (class 2604 OID 85435)
-- Name: RegularizationTypeMaster RegularizationTypeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RegularizationTypeMaster" ALTER COLUMN "RegularizationTypeId" SET DEFAULT nextval('public."RegularizationTypeMaster_RegularizationTypeId_seq"'::regclass);


--
-- TOC entry 5477 (class 2604 OID 85463)
-- Name: RolePermissions RolePermissionId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions" ALTER COLUMN "RolePermissionId" SET DEFAULT nextval('public."RolePermissions_RolePermissionId_seq"'::regclass);


--
-- TOC entry 5485 (class 2604 OID 85493)
-- Name: ShiftChangeRequest RequestId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest" ALTER COLUMN "RequestId" SET DEFAULT nextval('public."ShiftChangeRequest_RequestId_seq"'::regclass);


--
-- TOC entry 5488 (class 2604 OID 85504)
-- Name: ShiftType ShiftTypeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftType" ALTER COLUMN "ShiftTypeId" SET DEFAULT nextval('public."ShiftType_ShiftTypeId_seq"'::regclass);


--
-- TOC entry 5497 (class 2604 OID 85537)
-- Name: TempUsers TempUserId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers" ALTER COLUMN "TempUserId" SET DEFAULT nextval('public."TempUsers_TempUserId_seq"'::regclass);


--
-- TOC entry 5504 (class 2604 OID 85554)
-- Name: TemplateMaster TemplateId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateMaster" ALTER COLUMN "TemplateId" SET DEFAULT nextval('public."TemplateMaster_TemplateId_seq"'::regclass);


--
-- TOC entry 5507 (class 2604 OID 85565)
-- Name: TemplateTypeMaster TemplateTypeId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateTypeMaster" ALTER COLUMN "TemplateTypeId" SET DEFAULT nextval('public."TemplateTypeMaster_TemplateTypeId_seq"'::regclass);


--
-- TOC entry 5510 (class 2604 OID 85574)
-- Name: UserDevices UserDeviceId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."UserDevices" ALTER COLUMN "UserDeviceId" SET DEFAULT nextval('public."UserDevices_UserDeviceId_seq"'::regclass);


--
-- TOC entry 5529 (class 2604 OID 85633)
-- Name: WorkforceSignOffComment SignOffId; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WorkforceSignOffComment" ALTER COLUMN "SignOffId" SET DEFAULT nextval('public."WorkforceSignOffComment_SignOffId_seq"'::regclass);


--
-- TOC entry 5553 (class 2606 OID 84329)
-- Name: AchievementTypes AchievementTypes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AchievementTypes"
    ADD CONSTRAINT "AchievementTypes_pkey" PRIMARY KEY ("AchievementTypeId");


--
-- TOC entry 5555 (class 2606 OID 84337)
-- Name: ApproveCheckList ApproveCheckList_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ApproveCheckList"
    ADD CONSTRAINT "ApproveCheckList_pkey" PRIMARY KEY ("ApproveCheckListId");


--
-- TOC entry 5558 (class 2606 OID 84345)
-- Name: AssignShift AssignShift_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT "AssignShift_pkey" PRIMARY KEY ("AssignShiftId");


--
-- TOC entry 5560 (class 2606 OID 84354)
-- Name: AttendanceDevices AttendanceDevices_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceDevices"
    ADD CONSTRAINT "AttendanceDevices_pkey" PRIMARY KEY ("DeviceId");


--
-- TOC entry 5562 (class 2606 OID 84365)
-- Name: AttendanceLocations AttendanceLocations_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceLocations"
    ADD CONSTRAINT "AttendanceLocations_pkey" PRIMARY KEY ("LocationId");


--
-- TOC entry 5566 (class 2606 OID 84390)
-- Name: AttendancePolicies AttendancePolicies_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePolicies"
    ADD CONSTRAINT "AttendancePolicies_pkey" PRIMARY KEY ("PolicyId");


--
-- TOC entry 5568 (class 2606 OID 84404)
-- Name: AttendancePunches AttendancePunches_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "AttendancePunches_pkey" PRIMARY KEY ("PunchId");


--
-- TOC entry 5571 (class 2606 OID 84415)
-- Name: AttendanceRegularization AttendanceRegularization_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "AttendanceRegularization_pkey" PRIMARY KEY ("RegularizationId");


--
-- TOC entry 5576 (class 2606 OID 84426)
-- Name: AttendanceStatusMaster AttendanceStatusMaster_StatusCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceStatusMaster"
    ADD CONSTRAINT "AttendanceStatusMaster_StatusCode_key" UNIQUE ("StatusCode");


--
-- TOC entry 5578 (class 2606 OID 84424)
-- Name: AttendanceStatusMaster AttendanceStatusMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceStatusMaster"
    ADD CONSTRAINT "AttendanceStatusMaster_pkey" PRIMARY KEY ("StatusId");


--
-- TOC entry 5582 (class 2606 OID 84435)
-- Name: AuditLog AuditLog_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuditLog"
    ADD CONSTRAINT "AuditLog_pkey" PRIMARY KEY ("AuditId");


--
-- TOC entry 5584 (class 2606 OID 84445)
-- Name: AuthToken AuthToken_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuthToken"
    ADD CONSTRAINT "AuthToken_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5592 (class 2606 OID 84463)
-- Name: BranchAddress BranchAddress_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT "BranchAddress_pkey" PRIMARY KEY ("BranchAddressId");


--
-- TOC entry 5589 (class 2606 OID 84455)
-- Name: Branch Branch_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Branch"
    ADD CONSTRAINT "Branch_pkey" PRIMARY KEY ("BranchId");


--
-- TOC entry 5599 (class 2606 OID 84474)
-- Name: CandidateExperience CandidateExperience_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateExperience"
    ADD CONSTRAINT "CandidateExperience_pkey" PRIMARY KEY ("ExperienceId");


--
-- TOC entry 5601 (class 2606 OID 84485)
-- Name: CandidateOfferStatus CandidateOfferStatus_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateOfferStatus"
    ADD CONSTRAINT "CandidateOfferStatus_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5603 (class 2606 OID 84496)
-- Name: CandidateScreening CandidateScreening_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT "CandidateScreening_pkey" PRIMARY KEY ("CandidateId");


--
-- TOC entry 5608 (class 2606 OID 84504)
-- Name: CategoryMaster CategoryMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CategoryMaster"
    ADD CONSTRAINT "CategoryMaster_pkey" PRIMARY KEY ("CategoryId");


--
-- TOC entry 5610 (class 2606 OID 84513)
-- Name: CertificateReimbursement CertificateReimbursement_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT "CertificateReimbursement_pkey" PRIMARY KEY ("CertificateReimbursementId");


--
-- TOC entry 5612 (class 2606 OID 84523)
-- Name: CertificationCourse CertificationCourse_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificationCourse"
    ADD CONSTRAINT "CertificationCourse_pkey" PRIMARY KEY ("CourseId");


--
-- TOC entry 5616 (class 2606 OID 84531)
-- Name: CheckList CheckList_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CheckList"
    ADD CONSTRAINT "CheckList_pkey" PRIMARY KEY ("CheckListId");


--
-- TOC entry 5618 (class 2606 OID 84539)
-- Name: City City_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."City"
    ADD CONSTRAINT "City_pkey" PRIMARY KEY ("CityId");


--
-- TOC entry 5620 (class 2606 OID 84550)
-- Name: CompOffMaster CompOffMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster"
    ADD CONSTRAINT "CompOffMaster_pkey" PRIMARY KEY ("CompOffId");


--
-- TOC entry 5624 (class 2606 OID 84558)
-- Name: Company Company_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Company"
    ADD CONSTRAINT "Company_pkey" PRIMARY KEY ("CompanyId");


--
-- TOC entry 5626 (class 2606 OID 84568)
-- Name: ContactAddress ContactAddress_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT "ContactAddress_pkey" PRIMARY KEY ("AddressId");


--
-- TOC entry 5628 (class 2606 OID 84578)
-- Name: CoreSkills CoreSkills_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CoreSkills"
    ADD CONSTRAINT "CoreSkills_pkey" PRIMARY KEY ("SkillId");


--
-- TOC entry 5632 (class 2606 OID 84595)
-- Name: Country Country_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Country"
    ADD CONSTRAINT "Country_pkey" PRIMARY KEY ("CountryId");


--
-- TOC entry 5634 (class 2606 OID 84604)
-- Name: DailyAttendance DailyAttendance_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "DailyAttendance_pkey" PRIMARY KEY ("AttendanceId");


--
-- TOC entry 5639 (class 2606 OID 84615)
-- Name: DataReimbursement DataReimbursement_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT "DataReimbursement_pkey" PRIMARY KEY ("DataReimbursementId");


--
-- TOC entry 5641 (class 2606 OID 84623)
-- Name: Department Department_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Department"
    ADD CONSTRAINT "Department_pkey" PRIMARY KEY ("DepartmentId");


--
-- TOC entry 5643 (class 2606 OID 84631)
-- Name: Designation Designation_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Designation"
    ADD CONSTRAINT "Designation_pkey" PRIMARY KEY ("DesignationId");


--
-- TOC entry 5645 (class 2606 OID 84642)
-- Name: DeviceTypeMaster DeviceTypeMaster_DeviceTypeCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceTypeMaster"
    ADD CONSTRAINT "DeviceTypeMaster_DeviceTypeCode_key" UNIQUE ("DeviceTypeCode");


--
-- TOC entry 5647 (class 2606 OID 84640)
-- Name: DeviceTypeMaster DeviceTypeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceTypeMaster"
    ADD CONSTRAINT "DeviceTypeMaster_pkey" PRIMARY KEY ("DeviceTypeId");


--
-- TOC entry 5651 (class 2606 OID 84651)
-- Name: DeviceUserMap DeviceUserMap_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceUserMap"
    ADD CONSTRAINT "DeviceUserMap_pkey" PRIMARY KEY ("DeviceUserMapId");


--
-- TOC entry 5657 (class 2606 OID 84671)
-- Name: DocumentTypeMaster DocumentTypeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentTypeMaster"
    ADD CONSTRAINT "DocumentTypeMaster_pkey" PRIMARY KEY ("DocumentTypeMasterId");


--
-- TOC entry 5655 (class 2606 OID 84662)
-- Name: DocumentType DocumentType_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentType"
    ADD CONSTRAINT "DocumentType_pkey" PRIMARY KEY ("DocumentTypeId");


--
-- TOC entry 5659 (class 2606 OID 84679)
-- Name: DrivingData DrivingData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DrivingData"
    ADD CONSTRAINT "DrivingData_pkey" PRIMARY KEY ("DLId");


--
-- TOC entry 5662 (class 2606 OID 84690)
-- Name: EmailConfiguration EmailConfiguration_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration"
    ADD CONSTRAINT "EmailConfiguration_pkey" PRIMARY KEY ("EmailConfigId");


--
-- TOC entry 5664 (class 2606 OID 84700)
-- Name: EmployeeAchievements EmployeeAchievements_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT "EmployeeAchievements_pkey" PRIMARY KEY ("AchievementId");


--
-- TOC entry 5666 (class 2606 OID 84711)
-- Name: EmployeeAttendancePolicies EmployeeAttendancePolicies_UserId_EffectiveFrom_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAttendancePolicies"
    ADD CONSTRAINT "EmployeeAttendancePolicies_UserId_EffectiveFrom_key" UNIQUE ("UserId", "EffectiveFrom");


--
-- TOC entry 5668 (class 2606 OID 84709)
-- Name: EmployeeAttendancePolicies EmployeeAttendancePolicies_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAttendancePolicies"
    ADD CONSTRAINT "EmployeeAttendancePolicies_pkey" PRIMARY KEY ("MappingId");


--
-- TOC entry 5670 (class 2606 OID 84721)
-- Name: EmployeeBand EmployeeBand_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT "EmployeeBand_pkey" PRIMARY KEY ("BandId");


--
-- TOC entry 5674 (class 2606 OID 84733)
-- Name: EmployeeBankInfo EmployeeBankInfo_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBankInfo"
    ADD CONSTRAINT "EmployeeBankInfo_pkey" PRIMARY KEY ("BankInfoId");


--
-- TOC entry 5676 (class 2606 OID 84744)
-- Name: EmployeeFamily EmployeeFamily_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeFamily"
    ADD CONSTRAINT "EmployeeFamily_pkey" PRIMARY KEY ("FamilyId");


--
-- TOC entry 5678 (class 2606 OID 84752)
-- Name: EmployeeGrades EmployeeGrades_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT "EmployeeGrades_pkey" PRIMARY KEY ("GradeId");


--
-- TOC entry 5682 (class 2606 OID 84762)
-- Name: EmployeeNoticePeriod EmployeeNoticePeriod_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeNoticePeriod"
    ADD CONSTRAINT "EmployeeNoticePeriod_pkey" PRIMARY KEY ("EmpNoticeId");


--
-- TOC entry 5684 (class 2606 OID 84773)
-- Name: EmployeeOffboards EmployeeOffboards_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOffboards"
    ADD CONSTRAINT "EmployeeOffboards_pkey" PRIMARY KEY ("OffboardId");


--
-- TOC entry 5686 (class 2606 OID 84783)
-- Name: EmployeeOtherCourses EmployeeOtherCourses_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses"
    ADD CONSTRAINT "EmployeeOtherCourses_pkey" PRIMARY KEY ("CourseId");


--
-- TOC entry 5688 (class 2606 OID 84795)
-- Name: EmployeePrefixMaster EmployeePrefixMaster_Prefix_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT "EmployeePrefixMaster_Prefix_key" UNIQUE ("Prefix");


--
-- TOC entry 5690 (class 2606 OID 84793)
-- Name: EmployeePrefixMaster EmployeePrefixMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT "EmployeePrefixMaster_pkey" PRIMARY KEY ("PrefixId");


--
-- TOC entry 5692 (class 2606 OID 84806)
-- Name: EmployeeQualification EmployeeQualification_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeQualification"
    ADD CONSTRAINT "EmployeeQualification_pkey" PRIMARY KEY ("QualificationId");


--
-- TOC entry 5694 (class 2606 OID 84816)
-- Name: EmployeeReference EmployeeReference_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeReference"
    ADD CONSTRAINT "EmployeeReference_pkey" PRIMARY KEY ("ReferenceId");


--
-- TOC entry 5698 (class 2606 OID 84824)
-- Name: EmployeeTypes EmployeeTypes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeTypes"
    ADD CONSTRAINT "EmployeeTypes_pkey" PRIMARY KEY ("EmpTypeId");


--
-- TOC entry 5700 (class 2606 OID 84834)
-- Name: EventAuditLog EventAuditLog_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventAuditLog"
    ADD CONSTRAINT "EventAuditLog_pkey" PRIMARY KEY ("AuditId");


--
-- TOC entry 5702 (class 2606 OID 84845)
-- Name: EventFeedbacks EventFeedbacks_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks"
    ADD CONSTRAINT "EventFeedbacks_pkey" PRIMARY KEY ("FeedbackId");


--
-- TOC entry 5704 (class 2606 OID 84856)
-- Name: EventGreeting EventGreeting_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventGreeting"
    ADD CONSTRAINT "EventGreeting_pkey" PRIMARY KEY ("GreetingId");


--
-- TOC entry 5706 (class 2606 OID 84867)
-- Name: EventTemplate EventTemplate_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT "EventTemplate_pkey" PRIMARY KEY ("TemplateId");


--
-- TOC entry 5712 (class 2606 OID 84887)
-- Name: EventsOption EventsOption_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventsOption"
    ADD CONSTRAINT "EventsOption_pkey" PRIMARY KEY ("EventsOptionId");


--
-- TOC entry 5710 (class 2606 OID 84878)
-- Name: Events Events_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Events"
    ADD CONSTRAINT "Events_pkey" PRIMARY KEY ("EventId");


--
-- TOC entry 5716 (class 2606 OID 84908)
-- Name: GoalKRAOverallComment GoalKRAOverallComment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment"
    ADD CONSTRAINT "GoalKRAOverallComment_pkey" PRIMARY KEY ("OverallCommentId");


--
-- TOC entry 5724 (class 2606 OID 84931)
-- Name: GoalKRAReviewComment GoalKRAReviewComment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReviewComment"
    ADD CONSTRAINT "GoalKRAReviewComment_pkey" PRIMARY KEY ("CommentId");


--
-- TOC entry 5719 (class 2606 OID 84920)
-- Name: GoalKRAReview GoalKRAReview_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT "GoalKRAReview_pkey" PRIMARY KEY ("ReviewId");


--
-- TOC entry 5714 (class 2606 OID 84897)
-- Name: GoalKRA GoalKRA_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT "GoalKRA_pkey" PRIMARY KEY ("KRAId");


--
-- TOC entry 5728 (class 2606 OID 84941)
-- Name: HRAllocation HRAllocation_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT "HRAllocation_pkey" PRIMARY KEY ("AllocationId");


--
-- TOC entry 5730 (class 2606 OID 84949)
-- Name: Holidays Holidays_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Holidays"
    ADD CONSTRAINT "Holidays_pkey" PRIMARY KEY ("HolidayId");


--
-- TOC entry 5734 (class 2606 OID 84958)
-- Name: HrmsAppMetadata HrMsAppMetadata_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HrmsAppMetadata"
    ADD CONSTRAINT "HrMsAppMetadata_pkey" PRIMARY KEY (id);


--
-- TOC entry 5736 (class 2606 OID 84967)
-- Name: IdCardTypeMaster IdCardType_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdCardTypeMaster"
    ADD CONSTRAINT "IdCardType_pkey" PRIMARY KEY ("IdCardId");


--
-- TOC entry 5738 (class 2606 OID 84978)
-- Name: IdentificationDetails IdentificationDetails_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdentificationDetails"
    ADD CONSTRAINT "IdentificationDetails_pkey" PRIMARY KEY ("IdentificationId");


--
-- TOC entry 5740 (class 2606 OID 84989)
-- Name: IntervalsTokens IntervalsTokens_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IntervalsTokens"
    ADD CONSTRAINT "IntervalsTokens_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5742 (class 2606 OID 85000)
-- Name: Interview Interview_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT "Interview_pkey" PRIMARY KEY ("InterviewId");


--
-- TOC entry 5941 (class 2606 OID 104973)
-- Name: KnowledgeBaseConfig KnowledgeBaseConfig_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseConfig"
    ADD CONSTRAINT "KnowledgeBaseConfig_pkey" PRIMARY KEY ("KBConfigId");


--
-- TOC entry 5947 (class 2606 OID 105007)
-- Name: KnowledgeBaseData KnowledgeBaseData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseData"
    ADD CONSTRAINT "KnowledgeBaseData_pkey" PRIMARY KEY ("KBDataId");


--
-- TOC entry 5937 (class 2606 OID 104948)
-- Name: KnowledgeBaseMaster KnowledgeBaseMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseMaster"
    ADD CONSTRAINT "KnowledgeBaseMaster_pkey" PRIMARY KEY ("KBId");


--
-- TOC entry 5748 (class 2606 OID 85024)
-- Name: LanguageData LanguageData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT "LanguageData_pkey" PRIMARY KEY ("LanguageDataId");


--
-- TOC entry 5746 (class 2606 OID 85016)
-- Name: Language Language_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Language"
    ADD CONSTRAINT "Language_pkey" PRIMARY KEY ("LanguageId");


--
-- TOC entry 5752 (class 2606 OID 85033)
-- Name: LeaveEntitlement LeaveEntitlement_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveEntitlement"
    ADD CONSTRAINT "LeaveEntitlement_pkey" PRIMARY KEY ("LeaveEntitlementId");


--
-- TOC entry 5756 (class 2606 OID 85050)
-- Name: LeavePolicyMaritalStatuses LeavePolicyMaritalStatuses_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicyMaritalStatuses"
    ADD CONSTRAINT "LeavePolicyMaritalStatuses_pkey" PRIMARY KEY ("LeavePolicyId", "MaritalStatusId");


--
-- TOC entry 5754 (class 2606 OID 85045)
-- Name: LeavePolicy LeavePolicy_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicy"
    ADD CONSTRAINT "LeavePolicy_pkey" PRIMARY KEY ("LeavePolicyId");


--
-- TOC entry 5758 (class 2606 OID 85063)
-- Name: LeaveTransactions LeaveTransactions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTransactions"
    ADD CONSTRAINT "LeaveTransactions_pkey" PRIMARY KEY ("LeaveTransactionId");


--
-- TOC entry 5760 (class 2606 OID 85071)
-- Name: LeaveTypes LeaveTypes_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTypes"
    ADD CONSTRAINT "LeaveTypes_pkey" PRIMARY KEY ("LeaveTypeId");


--
-- TOC entry 5762 (class 2606 OID 85080)
-- Name: LocalConveyance LocalConveyance_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT "LocalConveyance_pkey" PRIMARY KEY ("LocalConveyanceId");


--
-- TOC entry 5764 (class 2606 OID 85093)
-- Name: MRFMaster MRFMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT "MRFMaster_pkey" PRIMARY KEY ("MRFId");


--
-- TOC entry 5766 (class 2606 OID 85104)
-- Name: MRFStatusHistory MRFStatusHistory_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT "MRFStatusHistory_pkey" PRIMARY KEY ("HistoryId");


--
-- TOC entry 5768 (class 2606 OID 85112)
-- Name: MaritalData MaritalData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalData"
    ADD CONSTRAINT "MaritalData_pkey" PRIMARY KEY ("MaritalInfoId");


--
-- TOC entry 5772 (class 2606 OID 85120)
-- Name: MaritalStatusMaster MaritalStatusMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalStatusMaster"
    ADD CONSTRAINT "MaritalStatusMaster_pkey" PRIMARY KEY ("MaritalStatusId");


--
-- TOC entry 5774 (class 2606 OID 85128)
-- Name: MasterMeta MasterMeta_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MasterMeta"
    ADD CONSTRAINT "MasterMeta_pkey" PRIMARY KEY ("MasterId");


--
-- TOC entry 5776 (class 2606 OID 85138)
-- Name: MedicalData MedicalData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MedicalData"
    ADD CONSTRAINT "MedicalData_pkey" PRIMARY KEY ("MedicalId");


--
-- TOC entry 5779 (class 2606 OID 85148)
-- Name: Membership Membership_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Membership"
    ADD CONSTRAINT "Membership_pkey" PRIMARY KEY ("MembershipId");


--
-- TOC entry 5784 (class 2606 OID 85165)
-- Name: MenuTransaction MenuTransaction_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction"
    ADD CONSTRAINT "MenuTransaction_pkey" PRIMARY KEY ("MenuTransactionId");


--
-- TOC entry 5781 (class 2606 OID 85156)
-- Name: Menu Menu_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Menu"
    ADD CONSTRAINT "Menu_pkey" PRIMARY KEY ("MenuId");


--
-- TOC entry 5787 (class 2606 OID 85177)
-- Name: MobileBillReimbursement MobileBillReimbursement_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT "MobileBillReimbursement_pkey" PRIMARY KEY ("MobileBillReimbursementId");


--
-- TOC entry 5789 (class 2606 OID 85187)
-- Name: MrfPrefixMaster MrfPrefixMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MrfPrefixMaster"
    ADD CONSTRAINT "MrfPrefixMaster_pkey" PRIMARY KEY ("PrefixId");


--
-- TOC entry 5927 (class 2606 OID 96313)
-- Name: NineBoxMatrixMaster NineBoxMatrixMaster_pkey; Type: CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."NineBoxMatrixMaster"
    ADD CONSTRAINT "NineBoxMatrixMaster_pkey" PRIMARY KEY ("NineBoxId");


--
-- TOC entry 5792 (class 2606 OID 85198)
-- Name: NotificationConfiguration NotificationConfiguration_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."NotificationConfiguration"
    ADD CONSTRAINT "NotificationConfiguration_pkey" PRIMARY KEY ("NotificationConfigId");


--
-- TOC entry 5794 (class 2606 OID 85210)
-- Name: Notifications Notifications_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Notifications"
    ADD CONSTRAINT "Notifications_pkey" PRIMARY KEY ("NotificationId");


--
-- TOC entry 5796 (class 2606 OID 85220)
-- Name: OffboardApprovals OffboardApprovals_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."OffboardApprovals"
    ADD CONSTRAINT "OffboardApprovals_pkey" PRIMARY KEY ("ApprovalId");


--
-- TOC entry 5798 (class 2606 OID 85231)
-- Name: OffboardTasks OffboardTasks_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."OffboardTasks"
    ADD CONSTRAINT "OffboardTasks_pkey" PRIMARY KEY ("TaskId");


--
-- TOC entry 5630 (class 2606 OID 84587)
-- Name: CostCenter PK_CostCenter; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CostCenter"
    ADD CONSTRAINT "PK_CostCenter" PRIMARY KEY ("CostCenterId");


--
-- TOC entry 5800 (class 2606 OID 85240)
-- Name: PanelMembers PanelMembers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PanelMembers"
    ADD CONSTRAINT "PanelMembers_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5802 (class 2606 OID 85248)
-- Name: PassportData PassportData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PassportData"
    ADD CONSTRAINT "PassportData_pkey" PRIMARY KEY ("PassportId");


--
-- TOC entry 5805 (class 2606 OID 85259)
-- Name: PasswordResetTokens PasswordResetTokens_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PasswordResetTokens"
    ADD CONSTRAINT "PasswordResetTokens_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5807 (class 2606 OID 85268)
-- Name: PermissionModules PermissionModules_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PermissionModules"
    ADD CONSTRAINT "PermissionModules_pkey" PRIMARY KEY ("ModuleId");


--
-- TOC entry 5810 (class 2606 OID 85281)
-- Name: Permissions Permissions_PermissionName_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "Permissions_PermissionName_key" UNIQUE ("PermissionName");


--
-- TOC entry 5812 (class 2606 OID 85279)
-- Name: Permissions Permissions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "Permissions_pkey" PRIMARY KEY ("PermissionId");


--
-- TOC entry 5814 (class 2606 OID 85291)
-- Name: PersonalData PersonalData_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PersonalData"
    ADD CONSTRAINT "PersonalData_pkey" PRIMARY KEY ("PersonalId");


--
-- TOC entry 5817 (class 2606 OID 85302)
-- Name: PostofferApproval PostofferApproval_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_pkey" PRIMARY KEY ("PostofferApprovalId");


--
-- TOC entry 5819 (class 2606 OID 85313)
-- Name: PostofferEmployeeDocuments PostofferEmployeeDocuments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT "PostofferEmployeeDocuments_pkey" PRIMARY KEY ("PostofferEmpDocId");


--
-- TOC entry 5821 (class 2606 OID 85324)
-- Name: PreofferApproval PreofferApproval_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_pkey" PRIMARY KEY ("PreofferApprovalId");


--
-- TOC entry 5825 (class 2606 OID 85333)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_pkey" PRIMARY KEY ("PreofferCompanyDocId");


--
-- TOC entry 5829 (class 2606 OID 85341)
-- Name: PreofferEmployeeDetail PreofferEmployeeDetail_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDetail"
    ADD CONSTRAINT "PreofferEmployeeDetail_pkey" PRIMARY KEY ("PreofferEmpDetailId");


--
-- TOC entry 5833 (class 2606 OID 85352)
-- Name: PreofferEmployeeDocuments PreofferEmployeeDocuments_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT "PreofferEmployeeDocuments_pkey" PRIMARY KEY ("PreofferEmpDocId");


--
-- TOC entry 5840 (class 2606 OID 85361)
-- Name: PreofferTemplate PreofferTemplate_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferTemplate"
    ADD CONSTRAINT "PreofferTemplate_pkey" PRIMARY KEY ("PreofferId");


--
-- TOC entry 5842 (class 2606 OID 85373)
-- Name: PreviousEmployment PreviousEmployment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT "PreviousEmployment_pkey" PRIMARY KEY ("Id");


--
-- TOC entry 5846 (class 2606 OID 85384)
-- Name: PunchModeMaster PunchModeMaster_PunchModeCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchModeMaster"
    ADD CONSTRAINT "PunchModeMaster_PunchModeCode_key" UNIQUE ("PunchModeCode");


--
-- TOC entry 5848 (class 2606 OID 85382)
-- Name: PunchModeMaster PunchModeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchModeMaster"
    ADD CONSTRAINT "PunchModeMaster_pkey" PRIMARY KEY ("PunchModeId");


--
-- TOC entry 5852 (class 2606 OID 85395)
-- Name: PunchTypeMaster PunchTypeMaster_PunchTypeCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchTypeMaster"
    ADD CONSTRAINT "PunchTypeMaster_PunchTypeCode_key" UNIQUE ("PunchTypeCode");


--
-- TOC entry 5854 (class 2606 OID 85393)
-- Name: PunchTypeMaster PunchTypeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchTypeMaster"
    ADD CONSTRAINT "PunchTypeMaster_pkey" PRIMARY KEY ("PunchTypeId");


--
-- TOC entry 5856 (class 2606 OID 85404)
-- Name: QuarterMaster QuarterMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterMaster"
    ADD CONSTRAINT "QuarterMaster_pkey" PRIMARY KEY ("QId");


--
-- TOC entry 5858 (class 2606 OID 85413)
-- Name: QuarterlyGoals QuarterlyGoals_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyGoals"
    ADD CONSTRAINT "QuarterlyGoals_pkey" PRIMARY KEY ("GoalId");


--
-- TOC entry 5934 (class 2606 OID 96367)
-- Name: QuarterlyReviewOutcome QuarterlyReviewOutcome_pkey; Type: CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT "QuarterlyReviewOutcome_pkey" PRIMARY KEY ("OutcomeId");


--
-- TOC entry 5931 (class 2606 OID 96335)
-- Name: QuarterlyReviewPotentialInput QuarterlyReviewPotentialInput_pkey; Type: CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput"
    ADD CONSTRAINT "QuarterlyReviewPotentialInput_pkey" PRIMARY KEY ("PotentialId");


--
-- TOC entry 5860 (class 2606 OID 85422)
-- Name: QuarterlyReviews QuarterlyReviews_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyReviews"
    ADD CONSTRAINT "QuarterlyReviews_pkey" PRIMARY KEY ("ReviewId");


--
-- TOC entry 5862 (class 2606 OID 85430)
-- Name: RatingDefinitions RatingDefinitions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RatingDefinitions"
    ADD CONSTRAINT "RatingDefinitions_pkey" PRIMARY KEY ("RatingId");


--
-- TOC entry 5867 (class 2606 OID 85441)
-- Name: RegularizationTypeMaster RegularizationTypeMaster_RegularizationTypeCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RegularizationTypeMaster"
    ADD CONSTRAINT "RegularizationTypeMaster_RegularizationTypeCode_key" UNIQUE ("RegularizationTypeCode");


--
-- TOC entry 5869 (class 2606 OID 85439)
-- Name: RegularizationTypeMaster RegularizationTypeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RegularizationTypeMaster"
    ADD CONSTRAINT "RegularizationTypeMaster_pkey" PRIMARY KEY ("RegularizationTypeId");


--
-- TOC entry 5871 (class 2606 OID 85450)
-- Name: RelocationAllowances RelocationAllowances_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT "RelocationAllowances_pkey" PRIMARY KEY ("RelocationAllowancesId");


--
-- TOC entry 5875 (class 2606 OID 85469)
-- Name: RolePermissions RolePermissions_RoleId_PermissionId_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "RolePermissions_RoleId_PermissionId_key" UNIQUE ("RoleId", "PermissionId");


--
-- TOC entry 5877 (class 2606 OID 85467)
-- Name: RolePermissions RolePermissions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "RolePermissions_pkey" PRIMARY KEY ("RolePermissionId");


--
-- TOC entry 5873 (class 2606 OID 85458)
-- Name: Role Role_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_pkey" PRIMARY KEY ("RoleId");


--
-- TOC entry 5881 (class 2606 OID 85488)
-- Name: ShiftAllowances ShiftAllowances_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT "ShiftAllowances_pkey" PRIMARY KEY ("ShiftAllowancesId");


--
-- TOC entry 5883 (class 2606 OID 85499)
-- Name: ShiftChangeRequest ShiftChangeRequest_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_pkey" PRIMARY KEY ("RequestId");


--
-- TOC entry 5885 (class 2606 OID 85508)
-- Name: ShiftType ShiftType_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftType"
    ADD CONSTRAINT "ShiftType_pkey" PRIMARY KEY ("ShiftTypeId");


--
-- TOC entry 5879 (class 2606 OID 85479)
-- Name: Shift Shifts_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Shift"
    ADD CONSTRAINT "Shifts_pkey" PRIMARY KEY ("ShiftId");


--
-- TOC entry 5887 (class 2606 OID 85516)
-- Name: State State_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."State"
    ADD CONSTRAINT "State_pkey" PRIMARY KEY ("StateId");


--
-- TOC entry 5889 (class 2606 OID 85524)
-- Name: Status Status_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Status"
    ADD CONSTRAINT "Status_pkey" PRIMARY KEY ("StatusId");


--
-- TOC entry 5891 (class 2606 OID 85532)
-- Name: Teams Teams_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Teams"
    ADD CONSTRAINT "Teams_pkey" PRIMARY KEY ("TeamId");


--
-- TOC entry 5893 (class 2606 OID 85549)
-- Name: TempUsers TempUsers_EmployeeCode_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT "TempUsers_EmployeeCode_key" UNIQUE ("EmployeeCode");


--
-- TOC entry 5895 (class 2606 OID 85547)
-- Name: TempUsers TempUsers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT "TempUsers_pkey" PRIMARY KEY ("TempUserId");


--
-- TOC entry 5899 (class 2606 OID 85560)
-- Name: TemplateMaster TemplateMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateMaster"
    ADD CONSTRAINT "TemplateMaster_pkey" PRIMARY KEY ("TemplateId");


--
-- TOC entry 5901 (class 2606 OID 85569)
-- Name: TemplateTypeMaster TemplateTypeMaster_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateTypeMaster"
    ADD CONSTRAINT "TemplateTypeMaster_pkey" PRIMARY KEY ("TemplateTypeId");


--
-- TOC entry 5653 (class 2606 OID 84653)
-- Name: DeviceUserMap UQ_Device_UserCode; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceUserMap"
    ADD CONSTRAINT "UQ_Device_UserCode" UNIQUE ("DeviceId", "DeviceUserCode");


--
-- TOC entry 5637 (class 2606 OID 84606)
-- Name: DailyAttendance UQ_User_Date; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "UQ_User_Date" UNIQUE ("UserId", "AttendanceDate");


--
-- TOC entry 5903 (class 2606 OID 85580)
-- Name: UserDevices UserDevices_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."UserDevices"
    ADD CONSTRAINT "UserDevices_pkey" PRIMARY KEY ("UserDeviceId");


--
-- TOC entry 5905 (class 2606 OID 85594)
-- Name: Users Users_Email_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_Email_key" UNIQUE ("Email");


--
-- TOC entry 5907 (class 2606 OID 85592)
-- Name: Users Users_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_pkey" PRIMARY KEY ("UserId");


--
-- TOC entry 5916 (class 2606 OID 85603)
-- Name: WfhBalance WfhBalance_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhBalance"
    ADD CONSTRAINT "WfhBalance_pkey" PRIMARY KEY ("WfhBalanceId");


--
-- TOC entry 5920 (class 2606 OID 85615)
-- Name: WfhPolicy WfhPolicy_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhPolicy"
    ADD CONSTRAINT "WfhPolicy_pkey" PRIMARY KEY ("WfhPolicyId");


--
-- TOC entry 5922 (class 2606 OID 85628)
-- Name: WfhTransactions WfhTransactions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhTransactions"
    ADD CONSTRAINT "WfhTransactions_pkey" PRIMARY KEY ("WfhTransactionId");


--
-- TOC entry 5924 (class 2606 OID 85639)
-- Name: WorkforceSignOffComment WorkforceSignOffComment_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WorkforceSignOffComment"
    ADD CONSTRAINT "WorkforceSignOffComment_pkey" PRIMARY KEY ("SignOffId");


--
-- TOC entry 5744 (class 2606 OID 85008)
-- Name: InterviewMode interviewmode_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."InterviewMode"
    ADD CONSTRAINT interviewmode_pkey PRIMARY KEY ("InterviewModeId");


--
-- TOC entry 5587 (class 2606 OID 84447)
-- Name: AuthToken uq_authtoken_user_token; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuthToken"
    ADD CONSTRAINT uq_authtoken_user_token UNIQUE ("UserId", "TokenHash");


--
-- TOC entry 5672 (class 2606 OID 84723)
-- Name: EmployeeBand uq_employeebands_code; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT uq_employeebands_code UNIQUE ("BandCode");


--
-- TOC entry 5680 (class 2606 OID 84754)
-- Name: EmployeeGrades uq_employeegrades_code; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT uq_employeegrades_code UNIQUE ("GradeCode");


--
-- TOC entry 5708 (class 2606 OID 84869)
-- Name: EventTemplate uq_eventtemplate; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT uq_eventtemplate UNIQUE ("EventsOptionId", "CompanyId", "TemplateName");


--
-- TOC entry 5929 (class 2606 OID 96315)
-- Name: NineBoxMatrixMaster uq_perf_potential; Type: CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."NineBoxMatrixMaster"
    ADD CONSTRAINT uq_perf_potential UNIQUE ("PerformanceLevel", "PotentialLevel");


--
-- TOC entry 5918 (class 2606 OID 85605)
-- Name: WfhBalance uq_wfhbalance_emp_year_month; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhBalance"
    ADD CONSTRAINT uq_wfhbalance_emp_year_month UNIQUE ("EmpId", "Year", "Month");


--
-- TOC entry 5563 (class 1259 OID 85701)
-- Name: IX_AttendanceLocations_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_AttendanceLocations_CreatedBy" ON public."AttendanceLocations" USING btree ("CreatedBy");


--
-- TOC entry 5564 (class 1259 OID 85707)
-- Name: IX_AttendanceLocations_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_AttendanceLocations_EditedBy" ON public."AttendanceLocations" USING btree ("EditedBy");


--
-- TOC entry 5569 (class 1259 OID 85723)
-- Name: IX_AttendancePunches_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_AttendancePunches_CreatedBy" ON public."AttendancePunches" USING btree ("CreatedBy");


--
-- TOC entry 5579 (class 1259 OID 85782)
-- Name: IX_AttendanceStatusMaster_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_AttendanceStatusMaster_CreatedBy" ON public."AttendanceStatusMaster" USING btree ("CreatedBy");


--
-- TOC entry 5580 (class 1259 OID 85788)
-- Name: IX_AttendanceStatusMaster_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_AttendanceStatusMaster_EditedBy" ON public."AttendanceStatusMaster" USING btree ("EditedBy");


--
-- TOC entry 5635 (class 1259 OID 86168)
-- Name: IX_DailyAttendance_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_DailyAttendance_CreatedBy" ON public."DailyAttendance" USING btree ("CreatedBy");


--
-- TOC entry 5648 (class 1259 OID 86264)
-- Name: IX_DeviceTypeMaster_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_DeviceTypeMaster_CreatedBy" ON public."DeviceTypeMaster" USING btree ("CreatedBy");


--
-- TOC entry 5649 (class 1259 OID 86270)
-- Name: IX_DeviceTypeMaster_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_DeviceTypeMaster_EditedBy" ON public."DeviceTypeMaster" USING btree ("EditedBy");


--
-- TOC entry 5790 (class 1259 OID 87259)
-- Name: IX_NotificationConfiguration_Company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_NotificationConfiguration_Company" ON public."NotificationConfiguration" USING btree ("CompanyId");


--
-- TOC entry 5808 (class 1259 OID 87331)
-- Name: IX_Permissions_ModuleId; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_Permissions_ModuleId" ON public."Permissions" USING btree ("ModuleId");


--
-- TOC entry 5843 (class 1259 OID 87549)
-- Name: IX_PunchModeMaster_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_PunchModeMaster_CreatedBy" ON public."PunchModeMaster" USING btree ("CreatedBy");


--
-- TOC entry 5844 (class 1259 OID 87555)
-- Name: IX_PunchModeMaster_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_PunchModeMaster_EditedBy" ON public."PunchModeMaster" USING btree ("EditedBy");


--
-- TOC entry 5849 (class 1259 OID 87561)
-- Name: IX_PunchTypeMaster_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_PunchTypeMaster_CreatedBy" ON public."PunchTypeMaster" USING btree ("CreatedBy");


--
-- TOC entry 5850 (class 1259 OID 87567)
-- Name: IX_PunchTypeMaster_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_PunchTypeMaster_EditedBy" ON public."PunchTypeMaster" USING btree ("EditedBy");


--
-- TOC entry 5572 (class 1259 OID 85754)
-- Name: IX_Reg_Attendance; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_Reg_Attendance" ON public."AttendanceRegularization" USING btree ("AttendanceId");


--
-- TOC entry 5573 (class 1259 OID 85760)
-- Name: IX_Reg_Reviewer; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_Reg_Reviewer" ON public."AttendanceRegularization" USING btree ("ReviewerUserId");


--
-- TOC entry 5574 (class 1259 OID 85776)
-- Name: IX_Reg_User; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_Reg_User" ON public."AttendanceRegularization" USING btree ("UserId");


--
-- TOC entry 5864 (class 1259 OID 87629)
-- Name: IX_RegularizationTypeMaster_CreatedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_RegularizationTypeMaster_CreatedBy" ON public."RegularizationTypeMaster" USING btree ("CreatedBy");


--
-- TOC entry 5865 (class 1259 OID 87635)
-- Name: IX_RegularizationTypeMaster_EditedBy; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX "IX_RegularizationTypeMaster_EditedBy" ON public."RegularizationTypeMaster" USING btree ("EditedBy");


--
-- TOC entry 5556 (class 1259 OID 85655)
-- Name: fki_fk_approvechecklist_checklist; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_approvechecklist_checklist ON public."ApproveCheckList" USING btree ("CheckListId");


--
-- TOC entry 5604 (class 1259 OID 85891)
-- Name: fki_fk_candidate_city; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_candidate_city ON public."CandidateScreening" USING btree ("CityId");


--
-- TOC entry 5605 (class 1259 OID 85897)
-- Name: fki_fk_candidate_country; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_candidate_country ON public."CandidateScreening" USING btree ("CountryId");


--
-- TOC entry 5606 (class 1259 OID 85913)
-- Name: fki_fk_candidate_state; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_candidate_state ON public."CandidateScreening" USING btree ("StateId");


--
-- TOC entry 5942 (class 1259 OID 104994)
-- Name: fki_fk_kbconfig_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbconfig_company ON public."KnowledgeBaseConfig" USING btree ("CompanyId");


--
-- TOC entry 5943 (class 1259 OID 104995)
-- Name: fki_fk_kbconfig_createdby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbconfig_createdby ON public."KnowledgeBaseConfig" USING btree ("CreatedBy");


--
-- TOC entry 5944 (class 1259 OID 104996)
-- Name: fki_fk_kbconfig_editedby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbconfig_editedby ON public."KnowledgeBaseConfig" USING btree ("EditedBy");


--
-- TOC entry 5948 (class 1259 OID 105023)
-- Name: fki_fk_kbdata_createdby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbdata_createdby ON public."KnowledgeBaseData" USING btree ("CreatedBy");


--
-- TOC entry 5949 (class 1259 OID 105024)
-- Name: fki_fk_kbdata_editedby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbdata_editedby ON public."KnowledgeBaseData" USING btree ("EditedBy");


--
-- TOC entry 5938 (class 1259 OID 104964)
-- Name: fki_fk_kbmaster_createdby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbmaster_createdby ON public."KnowledgeBaseMaster" USING btree ("CreatedBy");


--
-- TOC entry 5939 (class 1259 OID 104965)
-- Name: fki_fk_kbmaster_editedby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_kbmaster_editedby ON public."KnowledgeBaseMaster" USING btree ("EditedBy");


--
-- TOC entry 5769 (class 1259 OID 87114)
-- Name: fki_fk_marital_marital_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_marital_marital_status ON public."MaritalData" USING btree ("MaritalStatusId");


--
-- TOC entry 5834 (class 1259 OID 87491)
-- Name: fki_fk_preoffer_employee_document_createby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_preoffer_employee_document_createby ON public."PreofferEmployeeDocuments" USING btree ("CreatedBy");


--
-- TOC entry 5835 (class 1259 OID 87497)
-- Name: fki_fk_preoffer_employee_documents_editby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_preoffer_employee_documents_editby ON public."PreofferEmployeeDocuments" USING btree ("EditedBy");


--
-- TOC entry 5830 (class 1259 OID 87462)
-- Name: fki_fk_preofferemployeedetail_employeegrade; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_preofferemployeedetail_employeegrade ON public."PreofferEmployeeDetail" USING btree ("GradeId");


--
-- TOC entry 5831 (class 1259 OID 87468)
-- Name: fki_fk_preofferemployeedetail_tempuser; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_preofferemployeedetail_tempuser ON public."PreofferEmployeeDetail" USING btree ("TempUserId");


--
-- TOC entry 5896 (class 1259 OID 87896)
-- Name: fki_fk_tempuser_createdby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_tempuser_createdby ON public."TempUsers" USING btree ("CreatedBy");


--
-- TOC entry 5897 (class 1259 OID 87912)
-- Name: fki_fk_tempuser_role; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_fk_tempuser_role ON public."TempUsers" USING btree ("RoleId");


--
-- TOC entry 5585 (class 1259 OID 85794)
-- Name: idx_authtoken_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_authtoken_user ON public."AuthToken" USING btree ("UserId");


--
-- TOC entry 5590 (class 1259 OID 85805)
-- Name: idx_branch_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branch_company ON public."Branch" USING btree ("CompanyId");


--
-- TOC entry 5593 (class 1259 OID 85821)
-- Name: idx_branchaddress_branch; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branchaddress_branch ON public."BranchAddress" USING btree ("BranchId");


--
-- TOC entry 5594 (class 1259 OID 85827)
-- Name: idx_branchaddress_city; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branchaddress_city ON public."BranchAddress" USING btree ("CityId");


--
-- TOC entry 5595 (class 1259 OID 85833)
-- Name: idx_branchaddress_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branchaddress_company ON public."BranchAddress" USING btree ("CompanyId");


--
-- TOC entry 5596 (class 1259 OID 85839)
-- Name: idx_branchaddress_country; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branchaddress_country ON public."BranchAddress" USING btree ("CountryId");


--
-- TOC entry 5597 (class 1259 OID 85855)
-- Name: idx_branchaddress_state; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_branchaddress_state ON public."BranchAddress" USING btree ("StateId");


--
-- TOC entry 5613 (class 1259 OID 86019)
-- Name: idx_cfc_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_cfc_status ON public."CertificationCourse" USING btree ("StatusId");


--
-- TOC entry 5614 (class 1259 OID 86025)
-- Name: idx_cfc_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_cfc_user ON public."CertificationCourse" USING btree ("UserId");


--
-- TOC entry 5826 (class 1259 OID 87435)
-- Name: idx_company_docs_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_company_docs_company ON public."PreofferCompanyDocuments" USING btree ("CompanyId");


--
-- TOC entry 5827 (class 1259 OID 87446)
-- Name: idx_company_docs_doctype; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_company_docs_doctype ON public."PreofferCompanyDocuments" USING btree ("DocumentTypeId");


--
-- TOC entry 5621 (class 1259 OID 86056)
-- Name: idx_compoff_statusid; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_compoff_statusid ON public."CompOffMaster" USING btree ("StatusId");


--
-- TOC entry 5622 (class 1259 OID 86062)
-- Name: idx_compoff_userid; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_compoff_userid ON public."CompOffMaster" USING btree ("UserId");


--
-- TOC entry 5660 (class 1259 OID 86321)
-- Name: idx_driving_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_driving_user ON public."DrivingData" USING btree ("UserId");


--
-- TOC entry 5836 (class 1259 OID 87480)
-- Name: idx_emp_docs_companydoc; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_emp_docs_companydoc ON public."PreofferEmployeeDocuments" USING btree ("PreofferCompanyDocId");


--
-- TOC entry 5837 (class 1259 OID 87503)
-- Name: idx_emp_docs_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_emp_docs_user ON public."PreofferEmployeeDocuments" USING btree ("UserId");


--
-- TOC entry 5695 (class 1259 OID 86547)
-- Name: idx_empref_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_empref_status ON public."EmployeeReference" USING btree ("StatusId");


--
-- TOC entry 5696 (class 1259 OID 86553)
-- Name: idx_empref_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_empref_user ON public."EmployeeReference" USING btree ("UserId");


--
-- TOC entry 5731 (class 1259 OID 86755)
-- Name: idx_holidays_branch; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_holidays_branch ON public."Holidays" USING btree ("BranchId");


--
-- TOC entry 5732 (class 1259 OID 86761)
-- Name: idx_holidays_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_holidays_company ON public."Holidays" USING btree ("CompanyId");


--
-- TOC entry 5945 (class 1259 OID 104997)
-- Name: idx_kbconfig_company; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_kbconfig_company ON public."KnowledgeBaseConfig" USING btree ("CompanyId");


--
-- TOC entry 5950 (class 1259 OID 105025)
-- Name: idx_kbdata_kbconfig; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_kbdata_kbconfig ON public."KnowledgeBaseData" USING btree ("KBConfigId");


--
-- TOC entry 5749 (class 1259 OID 86872)
-- Name: idx_langdata_language; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_langdata_language ON public."LanguageData" USING btree ("LanguageId");


--
-- TOC entry 5750 (class 1259 OID 86878)
-- Name: idx_langdata_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_langdata_user ON public."LanguageData" USING btree ("UserId");


--
-- TOC entry 5770 (class 1259 OID 87120)
-- Name: idx_marital_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_marital_user ON public."MaritalData" USING btree ("UserId");


--
-- TOC entry 5777 (class 1259 OID 87136)
-- Name: idx_medical_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_medical_user ON public."MedicalData" USING btree ("UserId");


--
-- TOC entry 5782 (class 1259 OID 87162)
-- Name: idx_menu_parent; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_menu_parent ON public."Menu" USING btree ("MenuParentId");


--
-- TOC entry 5785 (class 1259 OID 87183)
-- Name: idx_menutr_role; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_menutr_role ON public."MenuTransaction" USING btree ("RoleId");


--
-- TOC entry 5717 (class 1259 OID 86664)
-- Name: idx_overall_quarterly; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_overall_quarterly ON public."GoalKRAOverallComment" USING btree ("QuarterlyReviewId");


--
-- TOC entry 5803 (class 1259 OID 87300)
-- Name: idx_passport_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_passport_user ON public."PassportData" USING btree ("UserId");


--
-- TOC entry 5815 (class 1259 OID 87347)
-- Name: idx_personal_user; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_personal_user ON public."PersonalData" USING btree ("UserId");


--
-- TOC entry 5822 (class 1259 OID 87424)
-- Name: idx_preoffer_approval_empdoc; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_preoffer_approval_empdoc ON public."PreofferApproval" USING btree ("PreofferEmpDocId");


--
-- TOC entry 5823 (class 1259 OID 87408)
-- Name: idx_preoffer_approval_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_preoffer_approval_status ON public."PreofferApproval" USING btree ("StatusId");


--
-- TOC entry 5838 (class 1259 OID 87474)
-- Name: idx_preoffer_empdocs_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_preoffer_empdocs_status ON public."PreofferEmployeeDocuments" USING btree ("DocStatusId");


--
-- TOC entry 5863 (class 1259 OID 87618)
-- Name: idx_ratingdefinitions_createdby; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_ratingdefinitions_createdby ON public."RatingDefinitions" USING btree ("CreatedBy");


--
-- TOC entry 5720 (class 1259 OID 86680)
-- Name: idx_review_kra; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_review_kra ON public."GoalKRAReview" USING btree ("KRAId");


--
-- TOC entry 5721 (class 1259 OID 86686)
-- Name: idx_review_quarterly; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_review_quarterly ON public."GoalKRAReview" USING btree ("QuarterlyReviewId");


--
-- TOC entry 5722 (class 1259 OID 86697)
-- Name: idx_review_status; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_review_status ON public."GoalKRAReview" USING btree ("StatusId");


--
-- TOC entry 5725 (class 1259 OID 86708)
-- Name: idx_reviewcomment_parent; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_reviewcomment_parent ON public."GoalKRAReviewComment" USING btree ("ParentCommentId");


--
-- TOC entry 5726 (class 1259 OID 86714)
-- Name: idx_reviewcomment_review; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_reviewcomment_review ON public."GoalKRAReviewComment" USING btree ("ReviewId");


--
-- TOC entry 5925 (class 1259 OID 88065)
-- Name: idx_signoff_quarterly; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_signoff_quarterly ON public."WorkforceSignOffComment" USING btree ("QuarterlyReviewId");


--
-- TOC entry 5908 (class 1259 OID 87958)
-- Name: idx_users_branch; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_branch ON public."Users" USING btree ("BranchId");


--
-- TOC entry 5909 (class 1259 OID 87969)
-- Name: idx_users_department; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_department ON public."Users" USING btree ("DepartmentId");


--
-- TOC entry 5910 (class 1259 OID 87975)
-- Name: idx_users_designation; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_designation ON public."Users" USING btree ("DesignationId");


--
-- TOC entry 5911 (class 1259 OID 87996)
-- Name: idx_users_reporting; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_reporting ON public."Users" USING btree ("ReportingTo");


--
-- TOC entry 5912 (class 1259 OID 88002)
-- Name: idx_users_role; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_role ON public."Users" USING btree ("RoleId");


--
-- TOC entry 5913 (class 1259 OID 88008)
-- Name: idx_users_shift; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_shift ON public."Users" USING btree ("ShiftId");


--
-- TOC entry 5914 (class 1259 OID 88014)
-- Name: idx_users_team; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX idx_users_team ON public."Users" USING btree ("TeamId");


--
-- TOC entry 5935 (class 1259 OID 96497)
-- Name: uq_active_outcome; Type: INDEX; Schema: public;
--

CREATE UNIQUE INDEX uq_active_outcome ON public."QuarterlyReviewOutcome" USING btree ("QuarterlyReviewId", "UserId") WHERE ("IsActive" = true);


--
-- TOC entry 5932 (class 1259 OID 96500)
-- Name: uq_active_potential; Type: INDEX; Schema: public;
--

CREATE UNIQUE INDEX uq_active_potential ON public."QuarterlyReviewPotentialInput" USING btree ("QuarterlyReviewId", "UserId") WHERE ("IsActive" = true);


--
-- TOC entry 6078 (class 2606 OID 86301)
-- Name: DocumentTypeMaster DocumentTypeMaster_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentTypeMaster"
    ADD CONSTRAINT "DocumentTypeMaster_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6079 (class 2606 OID 86306)
-- Name: DocumentTypeMaster DocumentTypeMaster_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentTypeMaster"
    ADD CONSTRAINT "DocumentTypeMaster_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6080 (class 2606 OID 86311)
-- Name: DocumentTypeMaster DocumentTypeMaster_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentTypeMaster"
    ADD CONSTRAINT "DocumentTypeMaster_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6074 (class 2606 OID 86281)
-- Name: DocumentType DocumentType_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentType"
    ADD CONSTRAINT "DocumentType_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6075 (class 2606 OID 86286)
-- Name: DocumentType DocumentType_DocumentTypeMasterId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentType"
    ADD CONSTRAINT "DocumentType_DocumentTypeMasterId_fkey" FOREIGN KEY ("DocumentTypeMasterId") REFERENCES public."DocumentTypeMaster"("DocumentTypeMasterId") ON DELETE RESTRICT;


--
-- TOC entry 6076 (class 2606 OID 86291)
-- Name: DocumentType DocumentType_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentType"
    ADD CONSTRAINT "DocumentType_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6077 (class 2606 OID 86296)
-- Name: DocumentType DocumentType_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DocumentType"
    ADD CONSTRAINT "DocumentType_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5961 (class 2606 OID 85691)
-- Name: AttendanceDevices FK_AttDev_DeviceType; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceDevices"
    ADD CONSTRAINT "FK_AttDev_DeviceType" FOREIGN KEY ("DeviceTypeId") REFERENCES public."DeviceTypeMaster"("DeviceTypeId") ON DELETE RESTRICT;


--
-- TOC entry 5962 (class 2606 OID 85696)
-- Name: AttendanceLocations FK_AttendanceLocations_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceLocations"
    ADD CONSTRAINT "FK_AttendanceLocations_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 5963 (class 2606 OID 85702)
-- Name: AttendanceLocations FK_AttendanceLocations_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceLocations"
    ADD CONSTRAINT "FK_AttendanceLocations_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 5964 (class 2606 OID 85708)
-- Name: AttendancePolicies FK_AttendancePolicy_Branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePolicies"
    ADD CONSTRAINT "FK_AttendancePolicy_Branch" FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 5965 (class 2606 OID 85713)
-- Name: AttendancePolicies FK_AttendancePolicy_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePolicies"
    ADD CONSTRAINT "FK_AttendancePolicy_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 5966 (class 2606 OID 85718)
-- Name: AttendancePunches FK_AttendancePunches_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_AttendancePunches_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 5977 (class 2606 OID 85777)
-- Name: AttendanceStatusMaster FK_AttendanceStatusMaster_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceStatusMaster"
    ADD CONSTRAINT "FK_AttendanceStatusMaster_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 5978 (class 2606 OID 85783)
-- Name: AttendanceStatusMaster FK_AttendanceStatusMaster_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceStatusMaster"
    ADD CONSTRAINT "FK_AttendanceStatusMaster_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 6047 (class 2606 OID 86143)
-- Name: CostCenter FK_CostCenter_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CostCenter"
    ADD CONSTRAINT "FK_CostCenter_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6050 (class 2606 OID 86158)
-- Name: DailyAttendance FK_DailyAttendance_EditedBy_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "FK_DailyAttendance_EditedBy_User" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6051 (class 2606 OID 86163)
-- Name: DailyAttendance FK_DailyAttendance_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "FK_DailyAttendance_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6052 (class 2606 OID 86169)
-- Name: DailyAttendance FK_Daily_Status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "FK_Daily_Status" FOREIGN KEY ("AttendanceStatusId") REFERENCES public."AttendanceStatusMaster"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 6053 (class 2606 OID 86174)
-- Name: DailyAttendance FK_Daily_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DailyAttendance"
    ADD CONSTRAINT "FK_Daily_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6072 (class 2606 OID 86271)
-- Name: DeviceUserMap FK_DevMap_Device; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceUserMap"
    ADD CONSTRAINT "FK_DevMap_Device" FOREIGN KEY ("DeviceId") REFERENCES public."AttendanceDevices"("DeviceId") ON DELETE CASCADE;


--
-- TOC entry 6073 (class 2606 OID 86276)
-- Name: DeviceUserMap FK_DevMap_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceUserMap"
    ADD CONSTRAINT "FK_DevMap_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6070 (class 2606 OID 86259)
-- Name: DeviceTypeMaster FK_DeviceTypeMaster_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceTypeMaster"
    ADD CONSTRAINT "FK_DeviceTypeMaster_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6071 (class 2606 OID 86265)
-- Name: DeviceTypeMaster FK_DeviceTypeMaster_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DeviceTypeMaster"
    ADD CONSTRAINT "FK_DeviceTypeMaster_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 6093 (class 2606 OID 86377)
-- Name: EmployeeAttendancePolicies FK_EmpPolicy_Policy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAttendancePolicies"
    ADD CONSTRAINT "FK_EmpPolicy_Policy" FOREIGN KEY ("PolicyId") REFERENCES public."AttendancePolicies"("PolicyId");


--
-- TOC entry 6094 (class 2606 OID 86382)
-- Name: EmployeeAttendancePolicies FK_EmpPolicy_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAttendancePolicies"
    ADD CONSTRAINT "FK_EmpPolicy_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6112 (class 2606 OID 86472)
-- Name: EmployeeOtherCourses FK_EmployeeOtherCourses_Users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses"
    ADD CONSTRAINT "FK_EmployeeOtherCourses_Users_UserId" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON UPDATE CASCADE;


--
-- TOC entry 6172 (class 2606 OID 86782)
-- Name: IdentificationDetails FK_IdentificationDetails_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdentificationDetails"
    ADD CONSTRAINT "FK_IdentificationDetails_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6173 (class 2606 OID 86787)
-- Name: IdentificationDetails FK_IdentificationDetails_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdentificationDetails"
    ADD CONSTRAINT "FK_IdentificationDetails_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6174 (class 2606 OID 86792)
-- Name: IdentificationDetails FK_IdentificationDetails_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdentificationDetails"
    ADD CONSTRAINT "FK_IdentificationDetails_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6219 (class 2606 OID 87019)
-- Name: MRFMaster FK_MRFMaster_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT "FK_MRFMaster_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6265 (class 2606 OID 87254)
-- Name: NotificationConfiguration FK_NotificationConfiguration_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."NotificationConfiguration"
    ADD CONSTRAINT "FK_NotificationConfiguration_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6266 (class 2606 OID 87260)
-- Name: NotificationConfiguration FK_NotificationConfiguration_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."NotificationConfiguration"
    ADD CONSTRAINT "FK_NotificationConfiguration_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6267 (class 2606 OID 87265)
-- Name: NotificationConfiguration FK_NotificationConfiguration_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."NotificationConfiguration"
    ADD CONSTRAINT "FK_NotificationConfiguration_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 6274 (class 2606 OID 87301)
-- Name: PasswordResetTokens FK_PasswordResetTokens_Branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PasswordResetTokens"
    ADD CONSTRAINT "FK_PasswordResetTokens_Branch" FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6275 (class 2606 OID 87306)
-- Name: PasswordResetTokens FK_PasswordResetTokens_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PasswordResetTokens"
    ADD CONSTRAINT "FK_PasswordResetTokens_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6277 (class 2606 OID 87316)
-- Name: Permissions FK_Permissions_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "FK_Permissions_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6278 (class 2606 OID 87321)
-- Name: Permissions FK_Permissions_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "FK_Permissions_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6279 (class 2606 OID 87326)
-- Name: Permissions FK_Permissions_PermissionModules; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "FK_Permissions_PermissionModules" FOREIGN KEY ("ModuleId") REFERENCES public."PermissionModules"("ModuleId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6312 (class 2606 OID 87504)
-- Name: PreofferTemplate FK_PreofferTemplate_Branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferTemplate"
    ADD CONSTRAINT "FK_PreofferTemplate_Branch" FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6313 (class 2606 OID 87509)
-- Name: PreofferTemplate FK_PreofferTemplate_Company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferTemplate"
    ADD CONSTRAINT "FK_PreofferTemplate_Company" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6320 (class 2606 OID 87544)
-- Name: PunchModeMaster FK_PunchModeMaster_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchModeMaster"
    ADD CONSTRAINT "FK_PunchModeMaster_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6321 (class 2606 OID 87550)
-- Name: PunchModeMaster FK_PunchModeMaster_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchModeMaster"
    ADD CONSTRAINT "FK_PunchModeMaster_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 6322 (class 2606 OID 87556)
-- Name: PunchTypeMaster FK_PunchTypeMaster_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchTypeMaster"
    ADD CONSTRAINT "FK_PunchTypeMaster_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6323 (class 2606 OID 87562)
-- Name: PunchTypeMaster FK_PunchTypeMaster_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PunchTypeMaster"
    ADD CONSTRAINT "FK_PunchTypeMaster_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 5967 (class 2606 OID 85724)
-- Name: AttendancePunches FK_Punch_Device; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_Punch_Device" FOREIGN KEY ("DeviceId") REFERENCES public."AttendanceDevices"("DeviceId") ON DELETE SET NULL;


--
-- TOC entry 5968 (class 2606 OID 85729)
-- Name: AttendancePunches FK_Punch_Location; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_Punch_Location" FOREIGN KEY ("LocationId") REFERENCES public."AttendanceLocations"("LocationId") ON DELETE SET NULL;


--
-- TOC entry 5969 (class 2606 OID 85734)
-- Name: AttendancePunches FK_Punch_Mode; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_Punch_Mode" FOREIGN KEY ("PunchModeId") REFERENCES public."PunchModeMaster"("PunchModeId") ON DELETE RESTRICT;


--
-- TOC entry 5970 (class 2606 OID 85739)
-- Name: AttendancePunches FK_Punch_Type; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_Punch_Type" FOREIGN KEY ("PunchTypeId") REFERENCES public."PunchTypeMaster"("PunchTypeId") ON DELETE RESTRICT;


--
-- TOC entry 5971 (class 2606 OID 85744)
-- Name: AttendancePunches FK_Punch_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendancePunches"
    ADD CONSTRAINT "FK_Punch_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 5972 (class 2606 OID 85749)
-- Name: AttendanceRegularization FK_Reg_Attendance; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "FK_Reg_Attendance" FOREIGN KEY ("AttendanceId") REFERENCES public."DailyAttendance"("AttendanceId") ON DELETE CASCADE;


--
-- TOC entry 5973 (class 2606 OID 85755)
-- Name: AttendanceRegularization FK_Reg_Reviewer; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "FK_Reg_Reviewer" FOREIGN KEY ("ReviewerUserId") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 5974 (class 2606 OID 85761)
-- Name: AttendanceRegularization FK_Reg_Status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "FK_Reg_Status" FOREIGN KEY ("StatusId") REFERENCES public."AttendanceStatusMaster"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 5975 (class 2606 OID 85766)
-- Name: AttendanceRegularization FK_Reg_Type; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "FK_Reg_Type" FOREIGN KEY ("RegularizationTypeId") REFERENCES public."RegularizationTypeMaster"("RegularizationTypeId") ON DELETE RESTRICT;


--
-- TOC entry 5976 (class 2606 OID 85771)
-- Name: AttendanceRegularization FK_Reg_User; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AttendanceRegularization"
    ADD CONSTRAINT "FK_Reg_User" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6335 (class 2606 OID 87624)
-- Name: RegularizationTypeMaster FK_RegularizationTypeMaster_Users_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RegularizationTypeMaster"
    ADD CONSTRAINT "FK_RegularizationTypeMaster_Users_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE RESTRICT;


--
-- TOC entry 6336 (class 2606 OID 87630)
-- Name: RegularizationTypeMaster FK_RegularizationTypeMaster_Users_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RegularizationTypeMaster"
    ADD CONSTRAINT "FK_RegularizationTypeMaster_Users_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE RESTRICT ON DELETE SET NULL;


--
-- TOC entry 6350 (class 2606 OID 87701)
-- Name: RolePermissions FK_RolePermissions_CreatedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_CreatedBy" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6351 (class 2606 OID 87706)
-- Name: RolePermissions FK_RolePermissions_EditedBy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_EditedBy" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6352 (class 2606 OID 87711)
-- Name: RolePermissions FK_RolePermissions_Permission; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_Permission" FOREIGN KEY ("PermissionId") REFERENCES public."Permissions"("PermissionId") ON DELETE CASCADE;


--
-- TOC entry 6353 (class 2606 OID 87716)
-- Name: RolePermissions FK_RolePermissions_Role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_Role" FOREIGN KEY ("RoleId") REFERENCES public."Role"("RoleId") ON DELETE CASCADE;


--
-- TOC entry 6220 (class 2606 OID 87024)
-- Name: MRFMaster MRFMaster_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT "MRFMaster_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6221 (class 2606 OID 87029)
-- Name: MRFMaster MRFMaster_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT "MRFMaster_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6222 (class 2606 OID 87034)
-- Name: MRFMaster MRFMaster_RequestedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT "MRFMaster_RequestedBy_fkey" FOREIGN KEY ("RequestedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6230 (class 2606 OID 87074)
-- Name: MRFStatusHistory MRFStatusHistory_ApprovedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT "MRFStatusHistory_ApprovedBy_fkey" FOREIGN KEY ("ApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6231 (class 2606 OID 87079)
-- Name: MRFStatusHistory MRFStatusHistory_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT "MRFStatusHistory_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6232 (class 2606 OID 87084)
-- Name: MRFStatusHistory MRFStatusHistory_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT "MRFStatusHistory_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6233 (class 2606 OID 87089)
-- Name: MRFStatusHistory MRFStatusHistory_StatusId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT "MRFStatusHistory_StatusId_fkey" FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6268 (class 2606 OID 87270)
-- Name: Notifications Notifications_DeviceTypeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Notifications"
    ADD CONSTRAINT "Notifications_DeviceTypeId_fkey" FOREIGN KEY ("DeviceTypeId") REFERENCES public."DeviceTypeMaster"("DeviceTypeId");


--
-- TOC entry 6276 (class 2606 OID 87311)
-- Name: PasswordResetTokens PasswordResetTokens_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PasswordResetTokens"
    ADD CONSTRAINT "PasswordResetTokens_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6283 (class 2606 OID 87348)
-- Name: PostofferApproval PostofferApproval_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6284 (class 2606 OID 87353)
-- Name: PostofferApproval PostofferApproval_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6285 (class 2606 OID 87358)
-- Name: PostofferApproval PostofferApproval_PostofferEmpDocId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_PostofferEmpDocId_fkey" FOREIGN KEY ("PostofferEmpDocId") REFERENCES public."PostofferEmployeeDocuments"("PostofferEmpDocId") ON DELETE CASCADE;


--
-- TOC entry 6286 (class 2606 OID 87363)
-- Name: PostofferApproval PostofferApproval_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6287 (class 2606 OID 87368)
-- Name: PostofferApproval PostofferApproval_StatusId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferApproval"
    ADD CONSTRAINT "PostofferApproval_StatusId_fkey" FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6288 (class 2606 OID 87373)
-- Name: PostofferEmployeeDocuments PostofferEmployeeDocuments_DocStatusId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT "PostofferEmployeeDocuments_DocStatusId_fkey" FOREIGN KEY ("DocStatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6289 (class 2606 OID 87378)
-- Name: PostofferEmployeeDocuments PostofferEmployeeDocuments_PostofferCompanyDocId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT "PostofferEmployeeDocuments_PostofferCompanyDocId_fkey" FOREIGN KEY ("PreofferCompanyDocId") REFERENCES public."PreofferCompanyDocuments"("PreofferCompanyDocId") ON DELETE CASCADE;


--
-- TOC entry 6290 (class 2606 OID 87383)
-- Name: PostofferEmployeeDocuments PostofferEmployeeDocuments_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT "PostofferEmployeeDocuments_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6294 (class 2606 OID 87403)
-- Name: PreofferApproval PreofferApproval_ApprovalStatusId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_ApprovalStatusId_fkey" FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6295 (class 2606 OID 87409)
-- Name: PreofferApproval PreofferApproval_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6296 (class 2606 OID 87414)
-- Name: PreofferApproval PreofferApproval_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6297 (class 2606 OID 87419)
-- Name: PreofferApproval PreofferApproval_PreofferEmpDocId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_PreofferEmpDocId_fkey" FOREIGN KEY ("PreofferEmpDocId") REFERENCES public."PreofferEmployeeDocuments"("PreofferEmpDocId") ON DELETE CASCADE;


--
-- TOC entry 6298 (class 2606 OID 87425)
-- Name: PreofferApproval PreofferApproval_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferApproval"
    ADD CONSTRAINT "PreofferApproval_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6299 (class 2606 OID 87430)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_CompanyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_CompanyId_fkey" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6300 (class 2606 OID 87436)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6301 (class 2606 OID 87441)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_DocumentTypeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_DocumentTypeId_fkey" FOREIGN KEY ("DocumentTypeId") REFERENCES public."DocumentType"("DocumentTypeId") ON DELETE RESTRICT;


--
-- TOC entry 6302 (class 2606 OID 87447)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_EditedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_EditedBy_fkey" FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6303 (class 2606 OID 87452)
-- Name: PreofferCompanyDocuments PreofferCompanyDocuments_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferCompanyDocuments"
    ADD CONSTRAINT "PreofferCompanyDocuments_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6306 (class 2606 OID 87469)
-- Name: PreofferEmployeeDocuments PreofferEmployeeDocuments_DocStatusId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT "PreofferEmployeeDocuments_DocStatusId_fkey" FOREIGN KEY ("DocStatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6307 (class 2606 OID 87475)
-- Name: PreofferEmployeeDocuments PreofferEmployeeDocuments_PreofferCompanyDocId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT "PreofferEmployeeDocuments_PreofferCompanyDocId_fkey" FOREIGN KEY ("PreofferCompanyDocId") REFERENCES public."PreofferCompanyDocuments"("PreofferCompanyDocId") ON DELETE CASCADE;


--
-- TOC entry 6308 (class 2606 OID 87481)
-- Name: PreofferEmployeeDocuments PreofferEmployeeDocuments_ReasonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT "PreofferEmployeeDocuments_ReasonId_fkey" FOREIGN KEY ("ReasonId") REFERENCES public."AuditLog"("AuditId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6370 (class 2606 OID 87801)
-- Name: ShiftChangeRequest ShiftChangeRequest_BranchId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_BranchId_fkey" FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6371 (class 2606 OID 87806)
-- Name: ShiftChangeRequest ShiftChangeRequest_CompanyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_CompanyId_fkey" FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6372 (class 2606 OID 87811)
-- Name: ShiftChangeRequest ShiftChangeRequest_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6373 (class 2606 OID 87816)
-- Name: ShiftChangeRequest ShiftChangeRequest_CurrentShiftId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_CurrentShiftId_fkey" FOREIGN KEY ("CurrentShiftId") REFERENCES public."Shift"("ShiftId");


--
-- TOC entry 6374 (class 2606 OID 87821)
-- Name: ShiftChangeRequest ShiftChangeRequest_RequestedShiftId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_RequestedShiftId_fkey" FOREIGN KEY ("RequestedShiftId") REFERENCES public."Shift"("ShiftId");


--
-- TOC entry 6375 (class 2606 OID 87826)
-- Name: ShiftChangeRequest ShiftChangeRequest_UpdatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_UpdatedBy_fkey" FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6376 (class 2606 OID 87831)
-- Name: ShiftChangeRequest ShiftChangeRequest_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftChangeRequest"
    ADD CONSTRAINT "ShiftChangeRequest_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6398 (class 2606 OID 87943)
-- Name: UserDevices UserDevices_DeviceTypeId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."UserDevices"
    ADD CONSTRAINT "UserDevices_DeviceTypeId_fkey" FOREIGN KEY ("DeviceTypeId") REFERENCES public."DeviceTypeMaster"("DeviceTypeId");


--
-- TOC entry 6160 (class 2606 OID 86720)
-- Name: HRAllocation fk_allocatedto_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_allocatedto_user FOREIGN KEY ("AllocatedTo") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 5953 (class 2606 OID 85650)
-- Name: ApproveCheckList fk_approvechecklist_checklist; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ApproveCheckList"
    ADD CONSTRAINT fk_approvechecklist_checklist FOREIGN KEY ("CheckListId") REFERENCES public."CheckList"("CheckListId") ON UPDATE CASCADE NOT VALID;


--
-- TOC entry 5954 (class 2606 OID 85656)
-- Name: ApproveCheckList fk_approvechecklist_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ApproveCheckList"
    ADD CONSTRAINT fk_approvechecklist_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE RESTRICT;


--
-- TOC entry 5955 (class 2606 OID 85661)
-- Name: AssignShift fk_assignshift_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 5956 (class 2606 OID 85666)
-- Name: AssignShift fk_assignshift_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 5957 (class 2606 OID 85671)
-- Name: AssignShift fk_assignshift_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 5958 (class 2606 OID 85676)
-- Name: AssignShift fk_assignshift_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 5959 (class 2606 OID 85681)
-- Name: AssignShift fk_assignshift_shift; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_shift FOREIGN KEY ("ShiftId") REFERENCES public."Shift"("ShiftId");


--
-- TOC entry 5960 (class 2606 OID 85686)
-- Name: AssignShift fk_assignshift_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AssignShift"
    ADD CONSTRAINT fk_assignshift_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 5979 (class 2606 OID 85789)
-- Name: AuthToken fk_authtoken_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuthToken"
    ADD CONSTRAINT fk_authtoken_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 5980 (class 2606 OID 85795)
-- Name: AuthToken fk_authtokens_tempuser; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AuthToken"
    ADD CONSTRAINT fk_authtokens_tempuser FOREIGN KEY ("TempUserId") REFERENCES public."TempUsers"("TempUserId");


--
-- TOC entry 5992 (class 2606 OID 85861)
-- Name: CandidateOfferStatus fk_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateOfferStatus"
    ADD CONSTRAINT fk_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6175 (class 2606 OID 86797)
-- Name: IntervalsTokens fk_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IntervalsTokens"
    ADD CONSTRAINT fk_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE CASCADE;


--
-- TOC entry 5981 (class 2606 OID 85800)
-- Name: Branch fk_branch_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Branch"
    ADD CONSTRAINT fk_branch_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 5982 (class 2606 OID 85806)
-- Name: Branch fk_branch_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Branch"
    ADD CONSTRAINT fk_branch_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5983 (class 2606 OID 85811)
-- Name: Branch fk_branch_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Branch"
    ADD CONSTRAINT fk_branch_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5984 (class 2606 OID 85816)
-- Name: BranchAddress fk_branchaddress_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 5985 (class 2606 OID 85822)
-- Name: BranchAddress fk_branchaddress_city; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_city FOREIGN KEY ("CityId") REFERENCES public."City"("CityId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5986 (class 2606 OID 85828)
-- Name: BranchAddress fk_branchaddress_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 5987 (class 2606 OID 85834)
-- Name: BranchAddress fk_branchaddress_country; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_country FOREIGN KEY ("CountryId") REFERENCES public."Country"("CountryId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5988 (class 2606 OID 85840)
-- Name: BranchAddress fk_branchaddress_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5989 (class 2606 OID 85845)
-- Name: BranchAddress fk_branchaddress_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5990 (class 2606 OID 85850)
-- Name: BranchAddress fk_branchaddress_state; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."BranchAddress"
    ADD CONSTRAINT fk_branchaddress_state FOREIGN KEY ("StateId") REFERENCES public."State"("StateId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5991 (class 2606 OID 85856)
-- Name: CandidateExperience fk_candidate; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateExperience"
    ADD CONSTRAINT fk_candidate FOREIGN KEY ("CandidateId") REFERENCES public."CandidateScreening"("CandidateId");


--
-- TOC entry 5993 (class 2606 OID 85866)
-- Name: CandidateOfferStatus fk_candidate; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateOfferStatus"
    ADD CONSTRAINT fk_candidate FOREIGN KEY ("CandidateId") REFERENCES public."CandidateScreening"("CandidateId");


--
-- TOC entry 5995 (class 2606 OID 85876)
-- Name: CandidateScreening fk_candidate_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_approvedby FOREIGN KEY ("ApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 5996 (class 2606 OID 85881)
-- Name: CandidateScreening fk_candidate_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE SET NULL;


--
-- TOC entry 5997 (class 2606 OID 85886)
-- Name: CandidateScreening fk_candidate_city; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_city FOREIGN KEY ("CityId") REFERENCES public."City"("CityId");


--
-- TOC entry 5998 (class 2606 OID 85892)
-- Name: CandidateScreening fk_candidate_country; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_country FOREIGN KEY ("CountryId") REFERENCES public."Country"("CountryId");


--
-- TOC entry 5999 (class 2606 OID 85898)
-- Name: CandidateScreening fk_candidate_department; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_department FOREIGN KEY ("DepartmentId") REFERENCES public."Department"("DepartmentId");


--
-- TOC entry 6000 (class 2606 OID 85903)
-- Name: CandidateScreening fk_candidate_overstatus; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_overstatus FOREIGN KEY ("OverallStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6001 (class 2606 OID 85908)
-- Name: CandidateScreening fk_candidate_state; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_state FOREIGN KEY ("StateId") REFERENCES public."State"("StateId");


--
-- TOC entry 6002 (class 2606 OID 85914)
-- Name: CandidateScreening fk_candidate_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidate_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6177 (class 2606 OID 86807)
-- Name: Interview fk_candidatescreening; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_candidatescreening FOREIGN KEY ("CandidateScreeningId") REFERENCES public."CandidateScreening"("CandidateId") ON DELETE CASCADE;


--
-- TOC entry 6003 (class 2606 OID 85919)
-- Name: CandidateScreening fk_candidatescreening_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_candidatescreening_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6020 (class 2606 OID 86004)
-- Name: CertificationCourse fk_cfc_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificationCourse"
    ADD CONSTRAINT fk_cfc_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6021 (class 2606 OID 86009)
-- Name: CertificationCourse fk_cfc_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificationCourse"
    ADD CONSTRAINT fk_cfc_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6022 (class 2606 OID 86014)
-- Name: CertificationCourse fk_cfc_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificationCourse"
    ADD CONSTRAINT fk_cfc_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON DELETE SET NULL;


--
-- TOC entry 6023 (class 2606 OID 86020)
-- Name: CertificationCourse fk_cfc_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificationCourse"
    ADD CONSTRAINT fk_cfc_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6024 (class 2606 OID 86026)
-- Name: City fk_city_state; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."City"
    ADD CONSTRAINT fk_city_state FOREIGN KEY ("StateId") REFERENCES public."State"("StateId") ON UPDATE CASCADE;


--
-- TOC entry 5994 (class 2606 OID 85871)
-- Name: CandidateOfferStatus fk_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateOfferStatus"
    ADD CONSTRAINT fk_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6176 (class 2606 OID 86802)
-- Name: IntervalsTokens fk_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IntervalsTokens"
    ADD CONSTRAINT fk_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6031 (class 2606 OID 86063)
-- Name: Company fk_company_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Company"
    ADD CONSTRAINT fk_company_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6032 (class 2606 OID 86068)
-- Name: Company fk_company_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Company"
    ADD CONSTRAINT fk_company_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6027 (class 2606 OID 86041)
-- Name: CompOffMaster fk_compoff_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster"
    ADD CONSTRAINT fk_compoff_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE CASCADE;


--
-- TOC entry 6028 (class 2606 OID 86046)
-- Name: CompOffMaster fk_compoff_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster"
    ADD CONSTRAINT fk_compoff_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6029 (class 2606 OID 86051)
-- Name: CompOffMaster fk_compoff_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster"
    ADD CONSTRAINT fk_compoff_status FOREIGN KEY ("StatusId") REFERENCES public."AttendanceStatusMaster"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 6030 (class 2606 OID 86057)
-- Name: CompOffMaster fk_compoff_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CompOffMaster"
    ADD CONSTRAINT fk_compoff_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6033 (class 2606 OID 86073)
-- Name: ContactAddress fk_contactaddress_city; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_city FOREIGN KEY ("CityId") REFERENCES public."City"("CityId") NOT VALID;


--
-- TOC entry 6034 (class 2606 OID 86078)
-- Name: ContactAddress fk_contactaddress_country; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_country FOREIGN KEY ("CountryId") REFERENCES public."Country"("CountryId") NOT VALID;


--
-- TOC entry 6035 (class 2606 OID 86083)
-- Name: ContactAddress fk_contactaddress_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6036 (class 2606 OID 86088)
-- Name: ContactAddress fk_contactaddress_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6037 (class 2606 OID 86093)
-- Name: ContactAddress fk_contactaddress_permanentcity; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_permanentcity FOREIGN KEY ("PermanentCityId") REFERENCES public."City"("CityId") ON UPDATE CASCADE ON DELETE CASCADE NOT VALID;


--
-- TOC entry 6038 (class 2606 OID 86098)
-- Name: ContactAddress fk_contactaddress_permanentcountry; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_permanentcountry FOREIGN KEY ("PermanentCountryId") REFERENCES public."Country"("CountryId") ON UPDATE CASCADE ON DELETE CASCADE NOT VALID;


--
-- TOC entry 6039 (class 2606 OID 86103)
-- Name: ContactAddress fk_contactaddress_permanentstate; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_permanentstate FOREIGN KEY ("PermanentStateId") REFERENCES public."State"("StateId") NOT VALID;


--
-- TOC entry 6040 (class 2606 OID 86108)
-- Name: ContactAddress fk_contactaddress_state; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_state FOREIGN KEY ("StateId") REFERENCES public."State"("StateId") NOT VALID;


--
-- TOC entry 6041 (class 2606 OID 86113)
-- Name: ContactAddress fk_contactaddress_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_contactaddress_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6043 (class 2606 OID 86123)
-- Name: CoreSkills fk_core_skills_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CoreSkills"
    ADD CONSTRAINT fk_core_skills_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6044 (class 2606 OID 86128)
-- Name: CoreSkills fk_core_skills_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CoreSkills"
    ADD CONSTRAINT fk_core_skills_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6045 (class 2606 OID 86133)
-- Name: CoreSkills fk_core_skills_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CoreSkills"
    ADD CONSTRAINT fk_core_skills_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6046 (class 2606 OID 86138)
-- Name: CoreSkills fk_core_skills_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CoreSkills"
    ADD CONSTRAINT fk_core_skills_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6008 (class 2606 OID 85944)
-- Name: CategoryMaster fk_created_by; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CategoryMaster"
    ADD CONSTRAINT fk_created_by FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6099 (class 2606 OID 86407)
-- Name: EmployeeBankInfo fk_created_by; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBankInfo"
    ADD CONSTRAINT fk_created_by FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6004 (class 2606 OID 85924)
-- Name: CandidateScreening fk_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6113 (class 2606 OID 86477)
-- Name: EmployeeOtherCourses fk_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses"
    ADD CONSTRAINT fk_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6178 (class 2606 OID 86812)
-- Name: Interview fk_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6377 (class 2606 OID 87836)
-- Name: ShiftType fk_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftType"
    ADD CONSTRAINT fk_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6161 (class 2606 OID 86725)
-- Name: HRAllocation fk_createdby_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_createdby_user FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6081 (class 2606 OID 86316)
-- Name: DrivingData fk_driving_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DrivingData"
    ADD CONSTRAINT fk_driving_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6082 (class 2606 OID 86322)
-- Name: DrivingData fk_drivingdata_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DrivingData"
    ADD CONSTRAINT fk_drivingdata_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6083 (class 2606 OID 86327)
-- Name: DrivingData fk_drivingdata_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DrivingData"
    ADD CONSTRAINT fk_drivingdata_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6100 (class 2606 OID 86412)
-- Name: EmployeeBankInfo fk_edited_by; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBankInfo"
    ADD CONSTRAINT fk_edited_by FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6005 (class 2606 OID 85929)
-- Name: CandidateScreening fk_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6114 (class 2606 OID 86482)
-- Name: EmployeeOtherCourses fk_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses"
    ADD CONSTRAINT fk_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6179 (class 2606 OID 86817)
-- Name: Interview fk_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6378 (class 2606 OID 87841)
-- Name: ShiftType fk_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftType"
    ADD CONSTRAINT fk_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6162 (class 2606 OID 86730)
-- Name: HRAllocation fk_editedby_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_editedby_user FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6084 (class 2606 OID 86332)
-- Name: EmailConfiguration fk_emailconfig_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration"
    ADD CONSTRAINT fk_emailconfig_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6085 (class 2606 OID 86337)
-- Name: EmailConfiguration fk_emailconfig_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration"
    ADD CONSTRAINT fk_emailconfig_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6086 (class 2606 OID 86342)
-- Name: EmailConfiguration fk_emailconfig_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration"
    ADD CONSTRAINT fk_emailconfig_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6087 (class 2606 OID 86347)
-- Name: EmailConfiguration fk_emailconfig_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmailConfiguration"
    ADD CONSTRAINT fk_emailconfig_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6116 (class 2606 OID 86492)
-- Name: EmployeePrefixMaster fk_employee_prefix_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT fk_employee_prefix_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6117 (class 2606 OID 86497)
-- Name: EmployeePrefixMaster fk_employee_prefix_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT fk_employee_prefix_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6118 (class 2606 OID 86502)
-- Name: EmployeePrefixMaster fk_employee_prefix_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT fk_employee_prefix_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6119 (class 2606 OID 86507)
-- Name: EmployeePrefixMaster fk_employee_prefix_emptype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeePrefixMaster"
    ADD CONSTRAINT fk_employee_prefix_emptype FOREIGN KEY ("EmpTypeId") REFERENCES public."EmployeeTypes"("EmpTypeId") ON DELETE RESTRICT;


--
-- TOC entry 6088 (class 2606 OID 86352)
-- Name: EmployeeAchievements fk_employeeachievements_achievementtype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT fk_employeeachievements_achievementtype FOREIGN KEY ("AchievementTypeId") REFERENCES public."AchievementTypes"("AchievementTypeId");


--
-- TOC entry 6089 (class 2606 OID 86357)
-- Name: EmployeeAchievements fk_employeeachievements_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT fk_employeeachievements_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6090 (class 2606 OID 86362)
-- Name: EmployeeAchievements fk_employeeachievements_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT fk_employeeachievements_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6091 (class 2606 OID 86367)
-- Name: EmployeeAchievements fk_employeeachievements_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT fk_employeeachievements_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6092 (class 2606 OID 86372)
-- Name: EmployeeAchievements fk_employeeachievements_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeAchievements"
    ADD CONSTRAINT fk_employeeachievements_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6095 (class 2606 OID 86387)
-- Name: EmployeeBand fk_employeebands_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT fk_employeebands_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE SET NULL;


--
-- TOC entry 6096 (class 2606 OID 86392)
-- Name: EmployeeBand fk_employeebands_companyid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT fk_employeebands_companyid FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6097 (class 2606 OID 86397)
-- Name: EmployeeBand fk_employeebands_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT fk_employeebands_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6098 (class 2606 OID 86402)
-- Name: EmployeeBand fk_employeebands_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBand"
    ADD CONSTRAINT fk_employeebands_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6103 (class 2606 OID 86427)
-- Name: EmployeeFamily fk_employeefamily_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeFamily"
    ADD CONSTRAINT fk_employeefamily_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6104 (class 2606 OID 86432)
-- Name: EmployeeFamily fk_employeefamily_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeFamily"
    ADD CONSTRAINT fk_employeefamily_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6105 (class 2606 OID 86437)
-- Name: EmployeeFamily fk_employeefamily_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeFamily"
    ADD CONSTRAINT fk_employeefamily_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6115 (class 2606 OID 86487)
-- Name: EmployeeOtherCourses fk_employeefamily_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeOtherCourses"
    ADD CONSTRAINT fk_employeefamily_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6120 (class 2606 OID 86512)
-- Name: EmployeeQualification fk_employeefamily_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeQualification"
    ADD CONSTRAINT fk_employeefamily_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6314 (class 2606 OID 87514)
-- Name: PreviousEmployment fk_employeefamily_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_employeefamily_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6106 (class 2606 OID 86442)
-- Name: EmployeeFamily fk_employeefamily_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeFamily"
    ADD CONSTRAINT fk_employeefamily_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6107 (class 2606 OID 86447)
-- Name: EmployeeGrades fk_employeegrades_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT fk_employeegrades_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE SET NULL;


--
-- TOC entry 6108 (class 2606 OID 86452)
-- Name: EmployeeGrades fk_employeegrades_band; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT fk_employeegrades_band FOREIGN KEY ("BandId") REFERENCES public."EmployeeBand"("BandId") ON DELETE RESTRICT;


--
-- TOC entry 6109 (class 2606 OID 86457)
-- Name: EmployeeGrades fk_employeegrades_companyid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT fk_employeegrades_companyid FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6110 (class 2606 OID 86462)
-- Name: EmployeeGrades fk_employeegrades_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT fk_employeegrades_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6111 (class 2606 OID 86467)
-- Name: EmployeeGrades fk_employeegrades_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeGrades"
    ADD CONSTRAINT fk_employeegrades_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6121 (class 2606 OID 86517)
-- Name: EmployeeQualification fk_employeequalification_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeQualification"
    ADD CONSTRAINT fk_employeequalification_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6122 (class 2606 OID 86522)
-- Name: EmployeeQualification fk_employeequalification_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeQualification"
    ADD CONSTRAINT fk_employeequalification_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6123 (class 2606 OID 86527)
-- Name: EmployeeQualification fk_employeequalification_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeQualification"
    ADD CONSTRAINT fk_employeequalification_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6128 (class 2606 OID 86554)
-- Name: EmployeeTypes fk_employeetypes_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeTypes"
    ADD CONSTRAINT fk_employeetypes_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6124 (class 2606 OID 86532)
-- Name: EmployeeReference fk_empref_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeReference"
    ADD CONSTRAINT fk_empref_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6125 (class 2606 OID 86537)
-- Name: EmployeeReference fk_empref_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeReference"
    ADD CONSTRAINT fk_empref_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6126 (class 2606 OID 86542)
-- Name: EmployeeReference fk_empref_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeReference"
    ADD CONSTRAINT fk_empref_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 6127 (class 2606 OID 86548)
-- Name: EmployeeReference fk_empref_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeReference"
    ADD CONSTRAINT fk_empref_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6140 (class 2606 OID 86614)
-- Name: Events fk_events_userid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Events"
    ADD CONSTRAINT fk_events_userid FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6141 (class 2606 OID 86619)
-- Name: EventsOption fk_eventsoption_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventsOption"
    ADD CONSTRAINT fk_eventsoption_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6142 (class 2606 OID 86624)
-- Name: EventsOption fk_eventsoption_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventsOption"
    ADD CONSTRAINT fk_eventsoption_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6136 (class 2606 OID 86594)
-- Name: EventTemplate fk_eventtemplate_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT fk_eventtemplate_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6137 (class 2606 OID 86599)
-- Name: EventTemplate fk_eventtemplate_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT fk_eventtemplate_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6138 (class 2606 OID 86604)
-- Name: EventTemplate fk_eventtemplate_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT fk_eventtemplate_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6139 (class 2606 OID 86609)
-- Name: EventTemplate fk_eventtemplate_eventsoption; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventTemplate"
    ADD CONSTRAINT fk_eventtemplate_eventsoption FOREIGN KEY ("EventsOptionId") REFERENCES public."EventsOption"("EventsOptionId") ON DELETE CASCADE;


--
-- TOC entry 6180 (class 2606 OID 86822)
-- Name: Interview fk_feedbackby_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_feedbackby_user FOREIGN KEY ("FeedbackBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6129 (class 2606 OID 86559)
-- Name: EventFeedbacks fk_feedbacks_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks"
    ADD CONSTRAINT fk_feedbacks_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE CASCADE;


--
-- TOC entry 6130 (class 2606 OID 86564)
-- Name: EventFeedbacks fk_feedbacks_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks"
    ADD CONSTRAINT fk_feedbacks_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6131 (class 2606 OID 86569)
-- Name: EventFeedbacks fk_feedbacks_event; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks"
    ADD CONSTRAINT fk_feedbacks_event FOREIGN KEY ("EventId") REFERENCES public."Events"("EventId") ON DELETE CASCADE;


--
-- TOC entry 6132 (class 2606 OID 86574)
-- Name: EventFeedbacks fk_feedbacks_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventFeedbacks"
    ADD CONSTRAINT fk_feedbacks_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6010 (class 2606 OID 85954)
-- Name: CertificateReimbursement fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6054 (class 2606 OID 86179)
-- Name: DataReimbursement fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6209 (class 2606 OID 86969)
-- Name: LocalConveyance fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6253 (class 2606 OID 87194)
-- Name: MobileBillReimbursement fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6337 (class 2606 OID 87636)
-- Name: RelocationAllowances fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6358 (class 2606 OID 87741)
-- Name: ShiftAllowances fk_finance_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_finance_approvedby FOREIGN KEY ("FinanceApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6254 (class 2606 OID 87199)
-- Name: MobileBillReimbursement fk_finance_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_finance_statusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6143 (class 2606 OID 86629)
-- Name: GoalKRA fk_goalkra_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT fk_goalkra_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6144 (class 2606 OID 86634)
-- Name: GoalKRA fk_goalkra_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT fk_goalkra_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6145 (class 2606 OID 86639)
-- Name: GoalKRA fk_goalkra_goal; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT fk_goalkra_goal FOREIGN KEY ("GoalId") REFERENCES public."QuarterlyGoals"("GoalId") ON DELETE CASCADE;


--
-- TOC entry 6146 (class 2606 OID 86644)
-- Name: GoalKRA fk_goalkra_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT fk_goalkra_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 6147 (class 2606 OID 86649)
-- Name: GoalKRA fk_goalkra_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRA"
    ADD CONSTRAINT fk_goalkra_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6133 (class 2606 OID 86579)
-- Name: EventGreeting fk_greeting_recipient; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventGreeting"
    ADD CONSTRAINT fk_greeting_recipient FOREIGN KEY ("RecipientUserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6134 (class 2606 OID 86584)
-- Name: EventGreeting fk_greeting_sender; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventGreeting"
    ADD CONSTRAINT fk_greeting_sender FOREIGN KEY ("SenderUserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6135 (class 2606 OID 86589)
-- Name: EventGreeting fk_greeting_template; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EventGreeting"
    ADD CONSTRAINT fk_greeting_template FOREIGN KEY ("TemplateId") REFERENCES public."EventTemplate"("TemplateId");


--
-- TOC entry 6166 (class 2606 OID 86750)
-- Name: Holidays fk_holidays_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Holidays"
    ADD CONSTRAINT fk_holidays_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6167 (class 2606 OID 86756)
-- Name: Holidays fk_holidays_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Holidays"
    ADD CONSTRAINT fk_holidays_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6168 (class 2606 OID 86762)
-- Name: Holidays fk_holidays_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Holidays"
    ADD CONSTRAINT fk_holidays_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6169 (class 2606 OID 86767)
-- Name: Holidays fk_holidays_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Holidays"
    ADD CONSTRAINT fk_holidays_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6011 (class 2606 OID 85959)
-- Name: CertificateReimbursement fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6055 (class 2606 OID 86184)
-- Name: DataReimbursement fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6210 (class 2606 OID 86974)
-- Name: LocalConveyance fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6255 (class 2606 OID 87204)
-- Name: MobileBillReimbursement fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6338 (class 2606 OID 87641)
-- Name: RelocationAllowances fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6359 (class 2606 OID 87746)
-- Name: ShiftAllowances fk_hr_manager_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_hr_manager_approvedby FOREIGN KEY ("HRManagerApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6163 (class 2606 OID 86735)
-- Name: HRAllocation fk_hrallocation_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_hrallocation_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6164 (class 2606 OID 86740)
-- Name: HRAllocation fk_hrallocation_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_hrallocation_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6256 (class 2606 OID 87209)
-- Name: MobileBillReimbursement fk_hrmanager_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_hrmanager_statusid FOREIGN KEY ("HRManagerStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6170 (class 2606 OID 86772)
-- Name: IdCardTypeMaster fk_idcardtype_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdCardTypeMaster"
    ADD CONSTRAINT fk_idcardtype_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6171 (class 2606 OID 86777)
-- Name: IdCardTypeMaster fk_idcardtype_updatedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."IdCardTypeMaster"
    ADD CONSTRAINT fk_idcardtype_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6181 (class 2606 OID 86827)
-- Name: Interview fk_interview_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_interview_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6182 (class 2606 OID 86832)
-- Name: Interview fk_interview_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_interview_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6183 (class 2606 OID 86837)
-- Name: Interview fk_interview_interviewmode; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_interview_interviewmode FOREIGN KEY ("InterviewModeId") REFERENCES public."InterviewMode"("InterviewModeId");


--
-- TOC entry 6184 (class 2606 OID 86842)
-- Name: Interview fk_interview_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_interview_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON DELETE SET NULL;


--
-- TOC entry 6423 (class 2606 OID 104974)
-- Name: KnowledgeBaseConfig fk_kbconfig_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseConfig"
    ADD CONSTRAINT fk_kbconfig_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6424 (class 2606 OID 104979)
-- Name: KnowledgeBaseConfig fk_kbconfig_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseConfig"
    ADD CONSTRAINT fk_kbconfig_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6425 (class 2606 OID 104984)
-- Name: KnowledgeBaseConfig fk_kbconfig_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseConfig"
    ADD CONSTRAINT fk_kbconfig_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6426 (class 2606 OID 104989)
-- Name: KnowledgeBaseConfig fk_kbconfig_kb; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseConfig"
    ADD CONSTRAINT fk_kbconfig_kb FOREIGN KEY ("KBId") REFERENCES public."KnowledgeBaseMaster"("KBId") ON DELETE CASCADE;


--
-- TOC entry 6427 (class 2606 OID 105008)
-- Name: KnowledgeBaseData fk_kbdata_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseData"
    ADD CONSTRAINT fk_kbdata_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6428 (class 2606 OID 105013)
-- Name: KnowledgeBaseData fk_kbdata_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseData"
    ADD CONSTRAINT fk_kbdata_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6429 (class 2606 OID 105018)
-- Name: KnowledgeBaseData fk_kbdata_kbconfig; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseData"
    ADD CONSTRAINT fk_kbdata_kbconfig FOREIGN KEY ("KBConfigId") REFERENCES public."KnowledgeBaseConfig"("KBConfigId") ON DELETE CASCADE;


--
-- TOC entry 6420 (class 2606 OID 104949)
-- Name: KnowledgeBaseMaster fk_kbmaster_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseMaster"
    ADD CONSTRAINT fk_kbmaster_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6421 (class 2606 OID 104954)
-- Name: KnowledgeBaseMaster fk_kbmaster_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseMaster"
    ADD CONSTRAINT fk_kbmaster_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6422 (class 2606 OID 104959)
-- Name: KnowledgeBaseMaster fk_kbmaster_parent; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."KnowledgeBaseMaster"
    ADD CONSTRAINT fk_kbmaster_parent FOREIGN KEY ("ParentId") REFERENCES public."KnowledgeBaseMaster"("KBId") ON DELETE SET NULL;


--
-- TOC entry 6189 (class 2606 OID 86867)
-- Name: LanguageData fk_langdata_language; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT fk_langdata_language FOREIGN KEY ("LanguageId") REFERENCES public."Language"("LanguageId") ON DELETE RESTRICT;


--
-- TOC entry 6190 (class 2606 OID 86873)
-- Name: LanguageData fk_langdata_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT fk_langdata_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6191 (class 2606 OID 86879)
-- Name: LanguageData fk_languagedata_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT fk_languagedata_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6192 (class 2606 OID 86884)
-- Name: LanguageData fk_languagedata_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT fk_languagedata_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6193 (class 2606 OID 86889)
-- Name: LanguageData fk_languagedata_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LanguageData"
    ADD CONSTRAINT fk_languagedata_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6194 (class 2606 OID 86894)
-- Name: LeaveEntitlement fk_leaveentitlement_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveEntitlement"
    ADD CONSTRAINT fk_leaveentitlement_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6195 (class 2606 OID 86899)
-- Name: LeaveEntitlement fk_leaveentitlement_emptype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveEntitlement"
    ADD CONSTRAINT fk_leaveentitlement_emptype FOREIGN KEY ("EmpTypeId") REFERENCES public."EmployeeTypes"("EmpTypeId") ON DELETE CASCADE;


--
-- TOC entry 6196 (class 2606 OID 86904)
-- Name: LeaveEntitlement fk_leaveentitlement_leavetype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveEntitlement"
    ADD CONSTRAINT fk_leaveentitlement_leavetype FOREIGN KEY ("LeaveTypeId") REFERENCES public."LeaveTypes"("LeaveTypeId") ON DELETE CASCADE;


--
-- TOC entry 6197 (class 2606 OID 86909)
-- Name: LeaveEntitlement fk_leaveentitlement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveEntitlement"
    ADD CONSTRAINT fk_leaveentitlement_user FOREIGN KEY ("EmpId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6198 (class 2606 OID 86914)
-- Name: LeavePolicy fk_leavepolicy_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicy"
    ADD CONSTRAINT fk_leavepolicy_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6199 (class 2606 OID 86919)
-- Name: LeavePolicy fk_leavepolicy_emptype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicy"
    ADD CONSTRAINT fk_leavepolicy_emptype FOREIGN KEY ("EmpTypeId") REFERENCES public."EmployeeTypes"("EmpTypeId") ON DELETE CASCADE;


--
-- TOC entry 6200 (class 2606 OID 86924)
-- Name: LeavePolicy fk_leavepolicy_grade; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicy"
    ADD CONSTRAINT fk_leavepolicy_grade FOREIGN KEY ("GradeId") REFERENCES public."EmployeeGrades"("GradeId") ON DELETE RESTRICT;


--
-- TOC entry 6201 (class 2606 OID 86929)
-- Name: LeavePolicy fk_leavepolicy_leavetype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicy"
    ADD CONSTRAINT fk_leavepolicy_leavetype FOREIGN KEY ("LeaveTypeId") REFERENCES public."LeaveTypes"("LeaveTypeId") ON DELETE CASCADE;


--
-- TOC entry 6204 (class 2606 OID 86944)
-- Name: LeaveTransactions fk_leavetransactions_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTransactions"
    ADD CONSTRAINT fk_leavetransactions_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6404 (class 2606 OID 88045)
-- Name: WfhTransactions fk_leavetransactions_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhTransactions"
    ADD CONSTRAINT fk_leavetransactions_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6205 (class 2606 OID 86949)
-- Name: LeaveTransactions fk_leavetransactions_leavetype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTransactions"
    ADD CONSTRAINT fk_leavetransactions_leavetype FOREIGN KEY ("LeaveTypeId") REFERENCES public."LeaveTypes"("LeaveTypeId") ON DELETE CASCADE;


--
-- TOC entry 6206 (class 2606 OID 86954)
-- Name: LeaveTransactions fk_leavetransactions_statuschangedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTransactions"
    ADD CONSTRAINT fk_leavetransactions_statuschangedby FOREIGN KEY ("StatusChangedBy") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6207 (class 2606 OID 86959)
-- Name: LeaveTransactions fk_leavetransactions_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTransactions"
    ADD CONSTRAINT fk_leavetransactions_user FOREIGN KEY ("EmpId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6208 (class 2606 OID 86964)
-- Name: LeaveTypes fk_leavetypes_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeaveTypes"
    ADD CONSTRAINT fk_leavetypes_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6202 (class 2606 OID 86934)
-- Name: LeavePolicyMaritalStatuses fk_lpms_leavepolicy; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicyMaritalStatuses"
    ADD CONSTRAINT fk_lpms_leavepolicy FOREIGN KEY ("LeavePolicyId") REFERENCES public."LeavePolicy"("LeavePolicyId") ON DELETE CASCADE;


--
-- TOC entry 6203 (class 2606 OID 86939)
-- Name: LeavePolicyMaritalStatuses fk_lpms_maritalstatus; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LeavePolicyMaritalStatuses"
    ADD CONSTRAINT fk_lpms_maritalstatus FOREIGN KEY ("MaritalStatusId") REFERENCES public."MaritalStatusMaster"("MaritalStatusId") ON DELETE CASCADE;


--
-- TOC entry 6235 (class 2606 OID 87099)
-- Name: MaritalData fk_marital_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalData"
    ADD CONSTRAINT fk_marital_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6236 (class 2606 OID 87104)
-- Name: MaritalData fk_marital_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalData"
    ADD CONSTRAINT fk_marital_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6237 (class 2606 OID 87109)
-- Name: MaritalData fk_marital_maritalstatus; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalData"
    ADD CONSTRAINT fk_marital_maritalstatus FOREIGN KEY ("MaritalStatusId") REFERENCES public."MaritalStatusMaster"("MaritalStatusId") ON DELETE SET NULL;


--
-- TOC entry 6238 (class 2606 OID 87115)
-- Name: MaritalData fk_marital_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MaritalData"
    ADD CONSTRAINT fk_marital_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6239 (class 2606 OID 87121)
-- Name: MedicalData fk_medical_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MedicalData"
    ADD CONSTRAINT fk_medical_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6240 (class 2606 OID 87126)
-- Name: MedicalData fk_medical_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MedicalData"
    ADD CONSTRAINT fk_medical_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6241 (class 2606 OID 87131)
-- Name: MedicalData fk_medical_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MedicalData"
    ADD CONSTRAINT fk_medical_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6242 (class 2606 OID 87137)
-- Name: Membership fk_membership_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Membership"
    ADD CONSTRAINT fk_membership_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6243 (class 2606 OID 87142)
-- Name: Membership fk_membership_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Membership"
    ADD CONSTRAINT fk_membership_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6244 (class 2606 OID 87147)
-- Name: Membership fk_membership_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Membership"
    ADD CONSTRAINT fk_membership_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6245 (class 2606 OID 87152)
-- Name: Membership fk_membership_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Membership"
    ADD CONSTRAINT fk_membership_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6249 (class 2606 OID 87173)
-- Name: MenuTransaction fk_menu; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction"
    ADD CONSTRAINT fk_menu FOREIGN KEY ("MenuId") REFERENCES public."Menu"("MenuId") ON DELETE CASCADE;


--
-- TOC entry 6246 (class 2606 OID 87157)
-- Name: Menu fk_menu_parent; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Menu"
    ADD CONSTRAINT fk_menu_parent FOREIGN KEY ("MenuParentId") REFERENCES public."Menu"("MenuId") ON DELETE SET NULL;


--
-- TOC entry 6250 (class 2606 OID 87178)
-- Name: MenuTransaction fk_menutr_role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction"
    ADD CONSTRAINT fk_menutr_role FOREIGN KEY ("RoleId") REFERENCES public."Role"("RoleId") ON DELETE SET NULL;


--
-- TOC entry 6006 (class 2606 OID 85934)
-- Name: CandidateScreening fk_mrf; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_mrf FOREIGN KEY ("MRFId") REFERENCES public."MRFMaster"("MRFId");


--
-- TOC entry 6165 (class 2606 OID 86745)
-- Name: HRAllocation fk_mrf; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."HRAllocation"
    ADD CONSTRAINT fk_mrf FOREIGN KEY ("MRFId") REFERENCES public."MRFMaster"("MRFId") ON DELETE CASCADE;


--
-- TOC entry 6223 (class 2606 OID 87039)
-- Name: MRFMaster fk_mrf_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE SET NULL;


--
-- TOC entry 6224 (class 2606 OID 87044)
-- Name: MRFMaster fk_mrf_designation; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_designation FOREIGN KEY ("DesignationId") REFERENCES public."Designation"("DesignationId");


--
-- TOC entry 6225 (class 2606 OID 87049)
-- Name: MRFMaster fk_mrf_employmenttype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_employmenttype FOREIGN KEY ("EmploymentTypeId") REFERENCES public."EmployeeTypes"("EmpTypeId");


--
-- TOC entry 6226 (class 2606 OID 87054)
-- Name: MRFMaster fk_mrf_existingemployee; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_existingemployee FOREIGN KEY ("ExistingEmployeeId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6227 (class 2606 OID 87059)
-- Name: MRFMaster fk_mrf_reportingmanager; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_reportingmanager FOREIGN KEY ("ReportingManagerId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6228 (class 2606 OID 87064)
-- Name: MRFMaster fk_mrf_role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_role FOREIGN KEY ("RoleId") REFERENCES public."Role"("RoleId");


--
-- TOC entry 6229 (class 2606 OID 87069)
-- Name: MRFMaster fk_mrf_team; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFMaster"
    ADD CONSTRAINT fk_mrf_team FOREIGN KEY ("TeamId") REFERENCES public."Teams"("TeamId");


--
-- TOC entry 6234 (class 2606 OID 87094)
-- Name: MRFStatusHistory fk_mrfstatushistory_mrf; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MRFStatusHistory"
    ADD CONSTRAINT fk_mrfstatushistory_mrf FOREIGN KEY ("MRFId") REFERENCES public."MRFMaster"("MRFId") ON DELETE CASCADE;


--
-- TOC entry 6409 (class 2606 OID 96316)
-- Name: NineBoxMatrixMaster fk_ninebox_createdby; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."NineBoxMatrixMaster"
    ADD CONSTRAINT fk_ninebox_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6410 (class 2606 OID 96321)
-- Name: NineBoxMatrixMaster fk_ninebox_updatedby; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."NineBoxMatrixMaster"
    ADD CONSTRAINT fk_ninebox_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6415 (class 2606 OID 96378)
-- Name: QuarterlyReviewOutcome fk_outcome_createdby; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT fk_outcome_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6416 (class 2606 OID 96383)
-- Name: QuarterlyReviewOutcome fk_outcome_ninebox; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT fk_outcome_ninebox FOREIGN KEY ("NineBoxId") REFERENCES public."NineBoxMatrixMaster"("NineBoxId");


--
-- TOC entry 6417 (class 2606 OID 96368)
-- Name: QuarterlyReviewOutcome fk_outcome_review; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT fk_outcome_review FOREIGN KEY ("QuarterlyReviewId") REFERENCES public."QuarterlyReviews"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6418 (class 2606 OID 96388)
-- Name: QuarterlyReviewOutcome fk_outcome_updatedby; Type: FK CONSTRAINT; Schema: public; 
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT fk_outcome_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6419 (class 2606 OID 96373)
-- Name: QuarterlyReviewOutcome fk_outcome_user; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewOutcome"
    ADD CONSTRAINT fk_outcome_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6148 (class 2606 OID 86654)
-- Name: GoalKRAOverallComment fk_overall_parent; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment"
    ADD CONSTRAINT fk_overall_parent FOREIGN KEY ("ParentCommentId") REFERENCES public."GoalKRAOverallComment"("OverallCommentId") ON DELETE CASCADE;


--
-- TOC entry 6149 (class 2606 OID 86659)
-- Name: GoalKRAOverallComment fk_overall_quarterlyreview; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment"
    ADD CONSTRAINT fk_overall_quarterlyreview FOREIGN KEY ("QuarterlyReviewId") REFERENCES public."QuarterlyReviews"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6150 (class 2606 OID 86665)
-- Name: GoalKRAOverallComment fk_overall_reviewee; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment"
    ADD CONSTRAINT fk_overall_reviewee FOREIGN KEY ("RevieweeId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6151 (class 2606 OID 86670)
-- Name: GoalKRAOverallComment fk_overall_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAOverallComment"
    ADD CONSTRAINT fk_overall_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6269 (class 2606 OID 87275)
-- Name: PanelMembers fk_panelmembers_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PanelMembers"
    ADD CONSTRAINT fk_panelmembers_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId") ON DELETE CASCADE;


--
-- TOC entry 6270 (class 2606 OID 87280)
-- Name: PanelMembers fk_panelmembers_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PanelMembers"
    ADD CONSTRAINT fk_panelmembers_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6271 (class 2606 OID 87285)
-- Name: PassportData fk_passport_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PassportData"
    ADD CONSTRAINT fk_passport_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6272 (class 2606 OID 87290)
-- Name: PassportData fk_passport_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PassportData"
    ADD CONSTRAINT fk_passport_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6273 (class 2606 OID 87295)
-- Name: PassportData fk_passport_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PassportData"
    ADD CONSTRAINT fk_passport_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6280 (class 2606 OID 87332)
-- Name: PersonalData fk_personal_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PersonalData"
    ADD CONSTRAINT fk_personal_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6281 (class 2606 OID 87337)
-- Name: PersonalData fk_personal_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PersonalData"
    ADD CONSTRAINT fk_personal_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6282 (class 2606 OID 87342)
-- Name: PersonalData fk_personal_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PersonalData"
    ADD CONSTRAINT fk_personal_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6291 (class 2606 OID 87388)
-- Name: PostofferEmployeeDocuments fk_postoffer_employee_document_createby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT fk_postoffer_employee_document_createby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6292 (class 2606 OID 87393)
-- Name: PostofferEmployeeDocuments fk_postoffer_employee_documents_editby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT fk_postoffer_employee_documents_editby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6293 (class 2606 OID 87398)
-- Name: PostofferEmployeeDocuments fk_postoffer_employee_documents_userid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PostofferEmployeeDocuments"
    ADD CONSTRAINT fk_postoffer_employee_documents_userid FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6411 (class 2606 OID 96348)
-- Name: QuarterlyReviewPotentialInput fk_potential_manager; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput"
    ADD CONSTRAINT fk_potential_manager FOREIGN KEY ("ManagerId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6412 (class 2606 OID 96338)
-- Name: QuarterlyReviewPotentialInput fk_potential_review; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput"
    ADD CONSTRAINT fk_potential_review FOREIGN KEY ("QuarterlyReviewId") REFERENCES public."QuarterlyReviews"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6413 (class 2606 OID 96353)
-- Name: QuarterlyReviewPotentialInput fk_potential_updatedby; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput"
    ADD CONSTRAINT fk_potential_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6414 (class 2606 OID 96343)
-- Name: QuarterlyReviewPotentialInput fk_potential_user; Type: FK CONSTRAINT; Schema: public;
--

ALTER TABLE ONLY public."QuarterlyReviewPotentialInput"
    ADD CONSTRAINT fk_potential_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6309 (class 2606 OID 87486)
-- Name: PreofferEmployeeDocuments fk_preoffer_employee_document_createby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT fk_preoffer_employee_document_createby FOREIGN KEY ("CreatedBy") REFERENCES public."TempUsers"("TempUserId");


--
-- TOC entry 6310 (class 2606 OID 87492)
-- Name: PreofferEmployeeDocuments fk_preoffer_employee_documents_editby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT fk_preoffer_employee_documents_editby FOREIGN KEY ("EditedBy") REFERENCES public."TempUsers"("TempUserId") NOT VALID;


--
-- TOC entry 6311 (class 2606 OID 87498)
-- Name: PreofferEmployeeDocuments fk_preoffer_employee_documents_userid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDocuments"
    ADD CONSTRAINT fk_preoffer_employee_documents_userid FOREIGN KEY ("UserId") REFERENCES public."TempUsers"("TempUserId");


--
-- TOC entry 6304 (class 2606 OID 87457)
-- Name: PreofferEmployeeDetail fk_preofferemployeedetail_employeegrade; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDetail"
    ADD CONSTRAINT fk_preofferemployeedetail_employeegrade FOREIGN KEY ("GradeId") REFERENCES public."EmployeeGrades"("GradeId");


--
-- TOC entry 6305 (class 2606 OID 87463)
-- Name: PreofferEmployeeDetail fk_preofferemployeedetail_tempuser; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreofferEmployeeDetail"
    ADD CONSTRAINT fk_preofferemployeedetail_tempuser FOREIGN KEY ("TempUserId") REFERENCES public."TempUsers"("TempUserId");


--
-- TOC entry 6315 (class 2606 OID 87519)
-- Name: PreviousEmployment fk_prevemp_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_prevemp_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6316 (class 2606 OID 87524)
-- Name: PreviousEmployment fk_prevemp_designation; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_prevemp_designation FOREIGN KEY ("DesignationId") REFERENCES public."Designation"("DesignationId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6317 (class 2606 OID 87529)
-- Name: PreviousEmployment fk_prevemp_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_prevemp_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6318 (class 2606 OID 87534)
-- Name: PreviousEmployment fk_prevemp_role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_prevemp_role FOREIGN KEY ("RoleId") REFERENCES public."Role"("RoleId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6319 (class 2606 OID 87539)
-- Name: PreviousEmployment fk_prevemp_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."PreviousEmployment"
    ADD CONSTRAINT fk_prevemp_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6185 (class 2606 OID 86847)
-- Name: Interview fk_primary_interviewer; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_primary_interviewer FOREIGN KEY ("PrimaryInterviewer") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6327 (class 2606 OID 87583)
-- Name: QuarterlyGoals fk_quarterlygoals_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyGoals"
    ADD CONSTRAINT fk_quarterlygoals_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6328 (class 2606 OID 87588)
-- Name: QuarterlyGoals fk_quarterlygoals_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyGoals"
    ADD CONSTRAINT fk_quarterlygoals_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6329 (class 2606 OID 87593)
-- Name: QuarterlyGoals fk_quarterlygoals_quarter; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyGoals"
    ADD CONSTRAINT fk_quarterlygoals_quarter FOREIGN KEY ("QId") REFERENCES public."QuarterMaster"("QId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6330 (class 2606 OID 87598)
-- Name: QuarterlyReviews fk_quarterlyreviews_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyReviews"
    ADD CONSTRAINT fk_quarterlyreviews_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6331 (class 2606 OID 87603)
-- Name: QuarterlyReviews fk_quarterlyreviews_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyReviews"
    ADD CONSTRAINT fk_quarterlyreviews_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6332 (class 2606 OID 87608)
-- Name: QuarterlyReviews fk_quarterlyreviews_quartermaster; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterlyReviews"
    ADD CONSTRAINT fk_quarterlyreviews_quartermaster FOREIGN KEY ("QId") REFERENCES public."QuarterMaster"("QId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6324 (class 2606 OID 87568)
-- Name: QuarterMaster fk_quartermaster_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterMaster"
    ADD CONSTRAINT fk_quartermaster_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON UPDATE CASCADE ON DELETE CASCADE;


--
-- TOC entry 6325 (class 2606 OID 87573)
-- Name: QuarterMaster fk_quartermaster_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterMaster"
    ADD CONSTRAINT fk_quartermaster_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6326 (class 2606 OID 87578)
-- Name: QuarterMaster fk_quartermaster_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."QuarterMaster"
    ADD CONSTRAINT fk_quartermaster_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6333 (class 2606 OID 87613)
-- Name: RatingDefinitions fk_ratingdefinitions_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RatingDefinitions"
    ADD CONSTRAINT fk_ratingdefinitions_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6334 (class 2606 OID 87619)
-- Name: RatingDefinitions fk_ratingdefinitions_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RatingDefinitions"
    ADD CONSTRAINT fk_ratingdefinitions_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6007 (class 2606 OID 85939)
-- Name: CandidateScreening fk_referral; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CandidateScreening"
    ADD CONSTRAINT fk_referral FOREIGN KEY ("ReferralEmployeeId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6012 (class 2606 OID 85964)
-- Name: CertificateReimbursement fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6056 (class 2606 OID 86189)
-- Name: DataReimbursement fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6211 (class 2606 OID 86979)
-- Name: LocalConveyance fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6257 (class 2606 OID 87214)
-- Name: MobileBillReimbursement fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6339 (class 2606 OID 87646)
-- Name: RelocationAllowances fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6360 (class 2606 OID 87751)
-- Name: ShiftAllowances fk_reimbursement_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6013 (class 2606 OID 85969)
-- Name: CertificateReimbursement fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6057 (class 2606 OID 86194)
-- Name: DataReimbursement fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6212 (class 2606 OID 86984)
-- Name: LocalConveyance fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6258 (class 2606 OID 87219)
-- Name: MobileBillReimbursement fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6340 (class 2606 OID 87651)
-- Name: RelocationAllowances fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6361 (class 2606 OID 87756)
-- Name: ShiftAllowances fk_reimbursement_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6014 (class 2606 OID 85974)
-- Name: CertificateReimbursement fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6058 (class 2606 OID 86199)
-- Name: DataReimbursement fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6213 (class 2606 OID 86989)
-- Name: LocalConveyance fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6259 (class 2606 OID 87224)
-- Name: MobileBillReimbursement fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6341 (class 2606 OID 87656)
-- Name: RelocationAllowances fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6362 (class 2606 OID 87761)
-- Name: ShiftAllowances fk_reimbursement_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6015 (class 2606 OID 85979)
-- Name: CertificateReimbursement fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6059 (class 2606 OID 86204)
-- Name: DataReimbursement fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6214 (class 2606 OID 86994)
-- Name: LocalConveyance fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6260 (class 2606 OID 87229)
-- Name: MobileBillReimbursement fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6342 (class 2606 OID 87661)
-- Name: RelocationAllowances fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6363 (class 2606 OID 87766)
-- Name: ShiftAllowances fk_reimbursement_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6016 (class 2606 OID 85984)
-- Name: CertificateReimbursement fk_reimbursement_financestatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_financestatusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6060 (class 2606 OID 86209)
-- Name: DataReimbursement fk_reimbursement_financestatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_financestatusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6215 (class 2606 OID 86999)
-- Name: LocalConveyance fk_reimbursement_financestatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_financestatusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6343 (class 2606 OID 87666)
-- Name: RelocationAllowances fk_reimbursement_financestatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_financestatusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6364 (class 2606 OID 87771)
-- Name: ShiftAllowances fk_reimbursement_financestatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_financestatusid FOREIGN KEY ("FinanceStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6344 (class 2606 OID 87671)
-- Name: RelocationAllowances fk_reimbursement_hrmanagerstatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_hrmanagerstatusid FOREIGN KEY ("HRManagerStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6365 (class 2606 OID 87776)
-- Name: ShiftAllowances fk_reimbursement_hrmanagerstatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_hrmanagerstatusid FOREIGN KEY ("HRManagerStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6345 (class 2606 OID 87676)
-- Name: RelocationAllowances fk_reimbursement_reportingheadstatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_reportingheadstatusid FOREIGN KEY ("ReportingHeadStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6366 (class 2606 OID 87781)
-- Name: ShiftAllowances fk_reimbursement_reportingheadstatusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_reportingheadstatusid FOREIGN KEY ("ReportingHeadStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6261 (class 2606 OID 87234)
-- Name: MobileBillReimbursement fk_reimbursement_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6017 (class 2606 OID 85989)
-- Name: CertificateReimbursement fk_reimbursement_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_statusid FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6061 (class 2606 OID 86214)
-- Name: DataReimbursement fk_reimbursement_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_statusid FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6216 (class 2606 OID 87004)
-- Name: LocalConveyance fk_reimbursement_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_statusid FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6346 (class 2606 OID 87681)
-- Name: RelocationAllowances fk_reimbursement_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_statusid FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6367 (class 2606 OID 87786)
-- Name: ShiftAllowances fk_reimbursement_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_statusid FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6018 (class 2606 OID 85994)
-- Name: CertificateReimbursement fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6062 (class 2606 OID 86219)
-- Name: DataReimbursement fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6217 (class 2606 OID 87009)
-- Name: LocalConveyance fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6262 (class 2606 OID 87239)
-- Name: MobileBillReimbursement fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6347 (class 2606 OID 87686)
-- Name: RelocationAllowances fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6368 (class 2606 OID 87791)
-- Name: ShiftAllowances fk_reimbursement_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reimbursement_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId");


--
-- TOC entry 6019 (class 2606 OID 85999)
-- Name: CertificateReimbursement fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CertificateReimbursement"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6063 (class 2606 OID 86224)
-- Name: DataReimbursement fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."DataReimbursement"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6218 (class 2606 OID 87014)
-- Name: LocalConveyance fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."LocalConveyance"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6263 (class 2606 OID 87244)
-- Name: MobileBillReimbursement fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6348 (class 2606 OID 87691)
-- Name: RelocationAllowances fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."RelocationAllowances"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6369 (class 2606 OID 87796)
-- Name: ShiftAllowances fk_reporting_head_approvedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ShiftAllowances"
    ADD CONSTRAINT fk_reporting_head_approvedby FOREIGN KEY ("ReportingHeadApprovedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6264 (class 2606 OID 87249)
-- Name: MobileBillReimbursement fk_reportinghead_statusid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MobileBillReimbursement"
    ADD CONSTRAINT fk_reportinghead_statusid FOREIGN KEY ("ReportingHeadStatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6152 (class 2606 OID 86675)
-- Name: GoalKRAReview fk_review_kra; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT fk_review_kra FOREIGN KEY ("KRAId") REFERENCES public."GoalKRA"("KRAId") ON DELETE CASCADE;


--
-- TOC entry 6153 (class 2606 OID 86681)
-- Name: GoalKRAReview fk_review_quarterly; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT fk_review_quarterly FOREIGN KEY ("QuarterlyReviewId") REFERENCES public."QuarterlyReviews"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6154 (class 2606 OID 86687)
-- Name: GoalKRAReview fk_review_rating; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT fk_review_rating FOREIGN KEY ("RatingId") REFERENCES public."RatingDefinitions"("RatingId") ON DELETE RESTRICT;


--
-- TOC entry 6155 (class 2606 OID 86692)
-- Name: GoalKRAReview fk_review_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT fk_review_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON DELETE RESTRICT;


--
-- TOC entry 6156 (class 2606 OID 86698)
-- Name: GoalKRAReview fk_review_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReview"
    ADD CONSTRAINT fk_review_user FOREIGN KEY ("ReviewerId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6157 (class 2606 OID 86703)
-- Name: GoalKRAReviewComment fk_reviewcomment_parent; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReviewComment"
    ADD CONSTRAINT fk_reviewcomment_parent FOREIGN KEY ("ParentCommentId") REFERENCES public."GoalKRAReviewComment"("CommentId") ON DELETE CASCADE;


--
-- TOC entry 6158 (class 2606 OID 86709)
-- Name: GoalKRAReviewComment fk_reviewcomment_review; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReviewComment"
    ADD CONSTRAINT fk_reviewcomment_review FOREIGN KEY ("ReviewId") REFERENCES public."GoalKRAReview"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6159 (class 2606 OID 86715)
-- Name: GoalKRAReviewComment fk_reviewcomment_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."GoalKRAReviewComment"
    ADD CONSTRAINT fk_reviewcomment_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6064 (class 2606 OID 86229)
-- Name: Department fk_role_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Department"
    ADD CONSTRAINT fk_role_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE RESTRICT;


--
-- TOC entry 6067 (class 2606 OID 86244)
-- Name: Designation fk_role_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Designation"
    ADD CONSTRAINT fk_role_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE RESTRICT;


--
-- TOC entry 6349 (class 2606 OID 87696)
-- Name: Role fk_role_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT fk_role_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE RESTRICT;


--
-- TOC entry 6382 (class 2606 OID 87861)
-- Name: Teams fk_role_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Teams"
    ADD CONSTRAINT fk_role_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE RESTRICT;


--
-- TOC entry 5951 (class 2606 OID 85640)
-- Name: AchievementTypes fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AchievementTypes"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6025 (class 2606 OID 86031)
-- Name: City fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."City"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6048 (class 2606 OID 86148)
-- Name: Country fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Country"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6065 (class 2606 OID 86234)
-- Name: Department fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Department"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6068 (class 2606 OID 86249)
-- Name: Designation fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Designation"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6187 (class 2606 OID 86857)
-- Name: Language fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Language"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6247 (class 2606 OID 87163)
-- Name: Menu fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Menu"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6251 (class 2606 OID 87184)
-- Name: MenuTransaction fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6379 (class 2606 OID 87846)
-- Name: State fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."State"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6383 (class 2606 OID 87866)
-- Name: Teams fk_role_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Teams"
    ADD CONSTRAINT fk_role_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 5952 (class 2606 OID 85645)
-- Name: AchievementTypes fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."AchievementTypes"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6026 (class 2606 OID 86036)
-- Name: City fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."City"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6049 (class 2606 OID 86153)
-- Name: Country fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Country"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6066 (class 2606 OID 86239)
-- Name: Department fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Department"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6069 (class 2606 OID 86254)
-- Name: Designation fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Designation"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6188 (class 2606 OID 86862)
-- Name: Language fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Language"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6248 (class 2606 OID 87168)
-- Name: Menu fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Menu"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6252 (class 2606 OID 87189)
-- Name: MenuTransaction fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."MenuTransaction"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6380 (class 2606 OID 87851)
-- Name: State fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."State"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6384 (class 2606 OID 87871)
-- Name: Teams fk_role_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Teams"
    ADD CONSTRAINT fk_role_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6186 (class 2606 OID 86852)
-- Name: Interview fk_secondary_interviewer; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Interview"
    ADD CONSTRAINT fk_secondary_interviewer FOREIGN KEY ("SecondaryInterviewer") REFERENCES public."Users"("UserId") ON DELETE RESTRICT;


--
-- TOC entry 6354 (class 2606 OID 87721)
-- Name: Shift fk_shift_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Shift"
    ADD CONSTRAINT fk_shift_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6355 (class 2606 OID 87726)
-- Name: Shift fk_shift_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Shift"
    ADD CONSTRAINT fk_shift_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6356 (class 2606 OID 87731)
-- Name: Shift fk_shift_editedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Shift"
    ADD CONSTRAINT fk_shift_editedby FOREIGN KEY ("EditedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6357 (class 2606 OID 87736)
-- Name: Shift fk_shift_shifttype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Shift"
    ADD CONSTRAINT fk_shift_shifttype FOREIGN KEY ("ShiftTypeId") REFERENCES public."ShiftType"("ShiftTypeId") ON DELETE RESTRICT;


--
-- TOC entry 6407 (class 2606 OID 88060)
-- Name: WorkforceSignOffComment fk_signoff_quarter; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WorkforceSignOffComment"
    ADD CONSTRAINT fk_signoff_quarter FOREIGN KEY ("QuarterlyReviewId") REFERENCES public."QuarterlyReviews"("ReviewId") ON DELETE CASCADE;


--
-- TOC entry 6408 (class 2606 OID 88066)
-- Name: WorkforceSignOffComment fk_signoff_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WorkforceSignOffComment"
    ADD CONSTRAINT fk_signoff_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6381 (class 2606 OID 87856)
-- Name: State fk_state_country; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."State"
    ADD CONSTRAINT fk_state_country FOREIGN KEY ("CountryId") REFERENCES public."Country"("CountryId") ON UPDATE CASCADE;


--
-- TOC entry 6042 (class 2606 OID 86118)
-- Name: ContactAddress fk_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."ContactAddress"
    ADD CONSTRAINT fk_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId");


--
-- TOC entry 6101 (class 2606 OID 86417)
-- Name: EmployeeBankInfo fk_status; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBankInfo"
    ADD CONSTRAINT fk_status FOREIGN KEY ("StatusId") REFERENCES public."Status"("StatusId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6385 (class 2606 OID 87876)
-- Name: Teams fk_team_department; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Teams"
    ADD CONSTRAINT fk_team_department FOREIGN KEY ("DepartmentId") REFERENCES public."Department"("DepartmentId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6393 (class 2606 OID 87918)
-- Name: TemplateMaster fk_template_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateMaster"
    ADD CONSTRAINT fk_template_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6394 (class 2606 OID 87923)
-- Name: TemplateMaster fk_template_updatedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateMaster"
    ADD CONSTRAINT fk_template_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6395 (class 2606 OID 87928)
-- Name: TemplateMaster fk_templatetype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateMaster"
    ADD CONSTRAINT fk_templatetype FOREIGN KEY ("TemplateTypeId") REFERENCES public."TemplateTypeMaster"("TemplateTypeId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6396 (class 2606 OID 87933)
-- Name: TemplateTypeMaster fk_templatetype_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateTypeMaster"
    ADD CONSTRAINT fk_templatetype_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6397 (class 2606 OID 87938)
-- Name: TemplateTypeMaster fk_templatetype_updatedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TemplateTypeMaster"
    ADD CONSTRAINT fk_templatetype_updatedby FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE SET NULL;


--
-- TOC entry 6386 (class 2606 OID 87881)
-- Name: TempUsers fk_tempuser_branch; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_branch FOREIGN KEY ("BranchId") REFERENCES public."Branch"("BranchId");


--
-- TOC entry 6387 (class 2606 OID 87886)
-- Name: TempUsers fk_tempuser_company; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_company FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId");


--
-- TOC entry 6388 (class 2606 OID 87891)
-- Name: TempUsers fk_tempuser_createdby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_createdby FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("UserId");


--
-- TOC entry 6389 (class 2606 OID 87897)
-- Name: TempUsers fk_tempuser_department; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_department FOREIGN KEY ("DepartmentId") REFERENCES public."Department"("DepartmentId");


--
-- TOC entry 6390 (class 2606 OID 87902)
-- Name: TempUsers fk_tempuser_emptype; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_emptype FOREIGN KEY ("EmpTypeId") REFERENCES public."EmployeeTypes"("EmpTypeId");


--
-- TOC entry 6391 (class 2606 OID 87907)
-- Name: TempUsers fk_tempuser_role; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempuser_role FOREIGN KEY ("RoleId") REFERENCES public."Role"("RoleId");


--
-- TOC entry 6392 (class 2606 OID 87913)
-- Name: TempUsers fk_tempusers_candidateid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TempUsers"
    ADD CONSTRAINT fk_tempusers_candidateid FOREIGN KEY ("CandidateId") REFERENCES public."CandidateScreening"("CandidateId");


--
-- TOC entry 6009 (class 2606 OID 85949)
-- Name: CategoryMaster fk_updated_by; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."CategoryMaster"
    ADD CONSTRAINT fk_updated_by FOREIGN KEY ("UpdatedBy") REFERENCES public."Users"("UserId") ON DELETE SET NULL;


--
-- TOC entry 6102 (class 2606 OID 86422)
-- Name: EmployeeBankInfo fk_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."EmployeeBankInfo"
    ADD CONSTRAINT fk_user FOREIGN KEY ("UserId") REFERENCES public."Users"("UserId") ON UPDATE CASCADE ON DELETE RESTRICT;


--
-- TOC entry 6399 (class 2606 OID 88020)
-- Name: WfhBalance fk_wfhbalance_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhBalance"
    ADD CONSTRAINT fk_wfhbalance_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6400 (class 2606 OID 88025)
-- Name: WfhBalance fk_wfhbalance_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhBalance"
    ADD CONSTRAINT fk_wfhbalance_user FOREIGN KEY ("EmpId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6401 (class 2606 OID 88030)
-- Name: WfhPolicy fk_wfhpolicy_audit; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhPolicy"
    ADD CONSTRAINT fk_wfhpolicy_audit FOREIGN KEY ("AuditId") REFERENCES public."AuditLog"("AuditId") ON DELETE CASCADE;


--
-- TOC entry 6402 (class 2606 OID 88035)
-- Name: WfhPolicy fk_wfhpolicy_companyid; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhPolicy"
    ADD CONSTRAINT fk_wfhpolicy_companyid FOREIGN KEY ("CompanyId") REFERENCES public."Company"("CompanyId") ON DELETE CASCADE;


--
-- TOC entry 6403 (class 2606 OID 88040)
-- Name: WfhPolicy fk_wfhpolicy_grade; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhPolicy"
    ADD CONSTRAINT fk_wfhpolicy_grade FOREIGN KEY ("GradeId") REFERENCES public."EmployeeGrades"("GradeId") ON DELETE RESTRICT;


--
-- TOC entry 6405 (class 2606 OID 88050)
-- Name: WfhTransactions fk_wfhtransactions_statuschangedby; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhTransactions"
    ADD CONSTRAINT fk_wfhtransactions_statuschangedby FOREIGN KEY ("StatusChangedBy") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


--
-- TOC entry 6406 (class 2606 OID 88055)
-- Name: WfhTransactions fk_wfhtransactions_user; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."WfhTransactions"
    ADD CONSTRAINT fk_wfhtransactions_user FOREIGN KEY ("EmpId") REFERENCES public."Users"("UserId") ON DELETE CASCADE;


---------------------------------------------
-- NEW CHANGES CAN BE ADDED BELOW THIS LINE
---------------------------------------------
ALTER TABLE "LeaveTransactions" ALTER COLUMN 
"EmployeeContactNumber" TYPE VARCHAR(20);


ALTER TABLE public."EmployeeOffboards"
    ADD CONSTRAINT fk_employeeoffboards_exitType
    FOREIGN KEY ("ExitTypeId") REFERENCES "OffboardExitType"("ExitTypeId");
	
	
ALTER TABLE public."EmployeeOffboards"
    ADD CONSTRAINT fk_employeeoffboards_exitReason
    FOREIGN KEY ("ExitReasonId") REFERENCES "OffboardExitReason"("ExitReasonId");

------------------------------------------------------------
-- EXTENSIONS
------------------------------------------------------------
CREATE EXTENSION IF NOT EXISTS pgcrypto;

------------------------------------------------------------
-- BIOMETRIC CONNECTION MASTER
------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "BiometricConnectionMaster"
(
    "Id" SERIAL PRIMARY KEY,
    "CompanyId" UUID NOT NULL,
    "BranchId" SMALLINT NULL,
    "DeviceTypeId" INTEGER NOT NULL,
    "EncryptedConnectionString" BYTEA NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INTEGER NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
    "UpdatedBy" INTEGER NULL,
    "UpdatedAt" TIMESTAMPTZ NULL,
    CONSTRAINT "UQ_BioConn_CompanyBranchDeviceType"
        UNIQUE ("CompanyId", "BranchId", "DeviceTypeId")
);

------------------------------------------------------------
-- BIOMETRIC PUNCH TABLE CONFIG
------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "BiometricPunchTableConfig"
(
    "Id" SERIAL PRIMARY KEY,
    "BiometricConnectionId" INTEGER NOT NULL
        REFERENCES "BiometricConnectionMaster"("Id")
        ON DELETE CASCADE,
    "TablePattern" TEXT NOT NULL,
    "UserColumnName" TEXT NOT NULL,
    "DateTimeColumnName" TEXT NOT NULL,
    "DirectionColumnName" TEXT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedBy" INTEGER NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
    "UpdatedBy" INTEGER NULL,
    "UpdatedAt" TIMESTAMPTZ NULL
);

------------------------------------------------------------
-- COMPANY CONFIG
------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "CompanyConfig"
(
    "CompanyId" UUID PRIMARY KEY,
    "AttendanceSource" SMALLINT NOT NULL DEFAULT 3,
    "LogoUrl" TEXT NULL,
    "BannerUrl" TEXT NULL,
    "BackdropUrl" TEXT NULL,
    "FaviconUrl" TEXT NULL,
    "PrimaryColor" VARCHAR(20) NULL,
    "SecondaryColor" VARCHAR(20) NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    "CreatedBy" INT NOT NULL,
    "UpdatedAt" TIMESTAMPTZ NULL,
    "UpdatedBy" INT NULL
);

------------------------------------------------------------
-- ATTENDANCE POLICY ENHANCEMENTS
------------------------------------------------------------
ALTER TABLE "AttendancePolicies"
ADD COLUMN IF NOT EXISTS "IsLocationRestricted" BOOLEAN NOT NULL DEFAULT TRUE;

ALTER TABLE "AttendancePolicies"
ADD COLUMN IF NOT EXISTS "IsAutoPresent" BOOLEAN NOT NULL DEFAULT FALSE;

CREATE INDEX IF NOT EXISTS "IX_AttendancePolicies_IsLocationRestricted"
ON "AttendancePolicies" ("CompanyId", "BranchId", "IsLocationRestricted");

------------------------------------------------------------
-- DAILY ATTENDANCE ENHANCEMENTS
------------------------------------------------------------
ALTER TABLE "DailyAttendance"
ADD COLUMN IF NOT EXISTS "IsAutoMarked" BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE "DailyAttendance"
ADD COLUMN IF NOT EXISTS "FirstHalfStatusId" INT NULL,
ADD COLUMN IF NOT EXISTS "SecondHalfStatusId" INT NULL,
ADD COLUMN IF NOT EXISTS "AttendanceStatusCode" VARCHAR(10) NOT NULL DEFAULT '';

------------------------------------------------------------
-- ATTENDANCE STATUS MASTER ENHANCEMENTS
------------------------------------------------------------
ALTER TABLE "AttendanceStatusMaster"
ADD COLUMN IF NOT EXISTS "ShortCode" VARCHAR(10);

ALTER TABLE "AttendanceStatusMaster"
ADD COLUMN IF NOT EXISTS "IsPresent" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsAbsent" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsLeave" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsWeekOff" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsHoliday" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsWFH" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "IsLossOfPay" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN IF NOT EXISTS "CountsAsPaid" BOOLEAN NOT NULL DEFAULT TRUE;

------------------------------------------------------------
-- CONSTRAINTS & INDEXES
------------------------------------------------------------
ALTER TABLE "AttendanceStatusMaster"
ALTER COLUMN "ShortCode" SET NOT NULL;

ALTER TABLE "AttendanceStatusMaster"
ADD CONSTRAINT IF NOT EXISTS uq_attendance_status_shortcode
UNIQUE ("ShortCode");

ALTER TABLE "DailyAttendance"
ADD CONSTRAINT fk_dailyattendance_firsthalf_status
FOREIGN KEY ("FirstHalfStatusId")
REFERENCES "AttendanceStatusMaster"("StatusId");

ALTER TABLE "DailyAttendance"
ADD CONSTRAINT fk_dailyattendance_secondhalf_status
FOREIGN KEY ("SecondHalfStatusId")
REFERENCES "AttendanceStatusMaster"("StatusId");

CREATE INDEX IF NOT EXISTS idx_dailyattendance_firsthalf_status
ON "DailyAttendance" ("FirstHalfStatusId");

CREATE INDEX IF NOT EXISTS idx_dailyattendance_secondhalf_status
ON "DailyAttendance" ("SecondHalfStatusId");

ALTER TABLE "DailyAttendance"
ADD COLUMN "IsManuallyOverridden" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN "IsFreezed" BOOLEAN NOT NULL DEFAULT FALSE,
ADD COLUMN "ManualOverrideRemarks" VARCHAR(500);

ALTER TABLE "AttendanceStatusMaster"
ADD COLUMN "IsHalfDayApplicable" BOOLEAN NOT NULL DEFAULT FALSE;

-- =============================================
-- GoalKRAOverallComment Enhancement
-- =============================================

ALTER TABLE public."GoalKRAOverallComment"
ADD COLUMN "StatusId" integer;


ALTER TABLE public."GoalKRAOverallComment"
ALTER COLUMN "StatusId" SET NOT NULL;


ALTER TABLE public."GoalKRAOverallComment"
ADD CONSTRAINT fk_overallcomment_status
FOREIGN KEY ("StatusId")
REFERENCES public."Status" ("StatusId")
ON UPDATE NO ACTION
ON DELETE RESTRICT;

-- OFFBOARDING PHASE 2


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
    "DisplayOrder" INT NOT NULL DEFAULT 1,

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