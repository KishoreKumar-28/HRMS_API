-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting HRMS Data Seeding Script 01';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;


----------------------------------------------------------
-- HRMS CONFIG MASTERS
----------------------------------------------------------

--
-- TOC entry 6602 (class 0 OID 84457)
-- Dependencies: 242
-- Data for Name: BranchAddress; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."BranchAddress" OVERRIDING SYSTEM VALUE VALUES (1, 'Velachery', 1, 23, 76, 60042, 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, 1,  CURRENT_TIMESTAMP, NULL, NULL);


-- TOC entry 6675 (class 0 OID 84818)
-- Dependencies: 315
-- Data for Name: EmployeeTypes; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (1, 'Intern', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (2, 'Contractor', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (3, 'Part Time', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (4, 'Full Time', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (5, 'Temp Users', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (6, 'Trainee', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."EmployeeTypes" OVERRIDING SYSTEM VALUE VALUES (7, 'Consultant', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');



--
-- TOC entry 6669 (class 0 OID 84785)
-- Dependencies: 309
-- Data for Name: EmployeePrefixMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EmployeePrefixMaster" VALUES (1, 'KI', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 4, 5, true, 1, 1,  CURRENT_TIMESTAMP, NULL, 0);
INSERT INTO public."EmployeePrefixMaster" VALUES (2, 'KIT', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 6, 5, true, 1, 1,  CURRENT_TIMESTAMP,  NULL, 0);


--
-- TOC entry 5392 (class 0 OID 83889)
-- Dependencies: 471
-- Data for Name: EmployeeBand; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EmployeeBand" OVERRIDING SYSTEM VALUE VALUES (1, 'Band A', 'A', 'This is the band A', NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."EmployeeBand" OVERRIDING SYSTEM VALUE VALUES (2, 'Band B', 'B', 'This is the band B', NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."EmployeeBand" OVERRIDING SYSTEM VALUE VALUES (3, 'Band C', 'C', 'This is the band C', NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);

--
-- TOC entry 5390 (class 0 OID 75352)
-- Dependencies: 443
-- Data for Name: EmployeeGrades; Type: TABLE DATA; Schema: public; Owner: postgres
--
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (1, 'A1', 'Junior Analyst Trainee', 'Junior Analyst Trainee', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (2, 'A2', 'Junior Analyst', 'Junior Analyst', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (3, 'A3', 'Analyst', 'Analyst', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (4, 'A4', 'Senior Analyst', 'Senior Analyst', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (5, 'B1', 'Associate', 'Associate', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (6, 'B2', 'Senior Associate', 'Senior Associate', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (7, 'B3', 'Manager', 'Manager', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (8, 'C1', 'Senior Manager', 'Senior Manager', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (9, 'C2', 'Director', 'Director', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);
INSERT INTO public."EmployeeGrades" OVERRIDING SYSTEM VALUE VALUES (10, 'C3', 'Executive', 'Executive', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, NULL);



--
-- TOC entry 6816 (class 0 OID 85518)
-- Dependencies: 456
-- Data for Name: Status; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (1, 'Pending',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (2, 'Approved',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (3, 'Rejected',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (4, 'Initiate',  CURRENT_TIMESTAMP, NULL, 4, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (5, 'Selected',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (6, 'OnHold',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (7, 'Pending with Manager',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (8, 'Completed',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (9, 'Rejected by Manager',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (10, 'Pending Dept Head',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (11, 'Pending HR',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (12, 'Pending Finance',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (13, 'Closed',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (14, 'Rejected',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (15, 'Provided',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (16, 'Disputed by Employee',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (17, 'Released',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (18, 'Accepted',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (19, 'Pending with Employee',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (20, 'Pending HR Manager',  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."Status" OVERRIDING SYSTEM VALUE VALUES (21, 'Expired',  CURRENT_TIMESTAMP, NULL, NULL, NULL, true);


--
-- TOC entry 6734 (class 0 OID 85114)
-- Dependencies: 374
-- Data for Name: MaritalStatusMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."MaritalStatusMaster" OVERRIDING SYSTEM VALUE VALUES (1, 'Single', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."MaritalStatusMaster" OVERRIDING SYSTEM VALUE VALUES (2, 'Married', true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."MaritalStatusMaster" OVERRIDING SYSTEM VALUE VALUES (3, 'Widowed', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."MaritalStatusMaster" OVERRIDING SYSTEM VALUE VALUES (4, 'Spinster', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);


--
-- TOC entry 6687 (class 0 OID 84880)
-- Dependencies: 327
-- Data for Name: EventsOption; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EventsOption" OVERRIDING SYSTEM VALUE VALUES (1, 'Birthdays', 0,  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."EventsOption" OVERRIDING SYSTEM VALUE VALUES (2, 'New Joinee', 0,  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."EventsOption" OVERRIDING SYSTEM VALUE VALUES (3, 'Wedding Anniversary', 0,  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."EventsOption" OVERRIDING SYSTEM VALUE VALUES (4, 'On leave today', 0,  CURRENT_TIMESTAMP, NULL, 1, NULL, true);
INSERT INTO public."EventsOption" OVERRIDING SYSTEM VALUE VALUES (5, 'Joining Anniversary', 0, CURRENT_TIMESTAMP, NULL, 1, NULL, true);

--
-- TOC entry 6683 (class 0 OID 84858)
-- Dependencies: 323
-- Data for Name: EventTemplate; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EventTemplate" VALUES (1, 1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 'Birthdays',  CURRENT_TIMESTAMP, NULL, 1, NULL, true, 'https://kryptosinfosyshrms.blob.core.windows.net/hrms/Kryptos/Kryptos Infosys/KI2075/eventtemplates/wish card.jpg', NULL);
INSERT INTO public."EventTemplate" VALUES (2, 2, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 'New Joinee',  CURRENT_TIMESTAMP, NULL, 1, NULL, true, 'https://t4.ftcdn.net/jpg/04/82/41/11/360_F_482411142_GAkqjw21UYxcyhxIwvJTbqhWqf4fmbSd.jpg', NULL);
INSERT INTO public."EventTemplate" VALUES (3, 3, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 'Wedding Anniversary',  CURRENT_TIMESTAMP, NULL, 1, NULL, true, 'https://kryptosinfosyshrms.blob.core.windows.net/hrms/Kryptos/Kryptos Infosys/KI2075/eventtemplates/anniversary_wish.jpg', NULL);
INSERT INTO public."EventTemplate" VALUES (4, 5, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 'Joining Anniversary',  CURRENT_TIMESTAMP, NULL, 1, NULL, true, 'https://www.quoteswishesmsg.com/wp-content/uploads/2021/08/work-anniversary-messages-min.jpg', NULL);


--
-- TOC entry 6699 (class 0 OID 84943)
-- Dependencies: 339
-- Data for Name: Holidays; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (1, 2025, 'Regional Holiday', 'Christmas', '2025-12-25', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, 80);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (2, 2026, 'Regional Holiday', 'New Year''s Day', '2026-01-01', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (3, 2026, 'Regional Holiday', 'Pongal', '2026-01-15', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (4, 2026, 'Regional Holiday', 'Thiruvalluvar Day', '2026-01-16', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (5, 2026, 'Regional Holiday', 'Republic Day', '2026-01-26', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (6, 2026, 'Regional Holiday', 'Good Friday', '2026-04-03', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (7, 2026, 'Regional Holiday', 'Tamil New Year''s Day', '2026-04-14', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (8, 2026, 'Regional Holiday', 'May Day', '2026-05-01', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (9, 2026, 'Regional Holiday', 'Independence Day', '2026-08-15', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (10, 2026, 'Regional Holiday', 'Krishna Jayanthi', '2026-09-04', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (11, 2026, 'Regional Holiday', 'Ganesh Chaturthi', '2026-09-14', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (12, 2026, 'Regional Holiday', 'Mahatma Gandhi''s Birthday', '2026-10-02', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (13, 2026, 'Regional Holiday', 'Ayudha Pooja', '2026-10-19', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (14, 2026, 'Regional Holiday', 'Deepavali', '2026-11-09', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (15, 2026, 'Regional Holiday', 'Christmas Day', '2026-12-25', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (16, 2026, 'Optional Holiday', 'Telugu New Year''s Day', '2026-03-19', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (17, 2026, 'Optional Holiday', 'Bakrid', '2026-05-28', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."Holidays" OVERRIDING SYSTEM VALUE VALUES (18, 2026, 'Optional Holiday', 'Onam', '2026-08-26', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL);




----------------------------------------------------------
-- END OF HRMS CONFIG MASTERS
----------------------------------------------------------

----------------------------------------------------------
-- LEAVE MASTERS CONFIG
----------------------------------------------------------

--
-- Data for Name: LeaveTypes; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (1, 'Casual Leave', 'CL', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (2, 'Sick Leave', 'SL', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (3, 'Marriage Leave', 'MAL', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (4, 'Loss Of Pay Leave', 'LOP', false, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (5, 'Compensatory Off', 'COMP', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (6, 'Paternity Leave', 'PL', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (7, 'Maternity Leave', 'ML', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');
INSERT INTO public."LeaveTypes" OVERRIDING SYSTEM VALUE VALUES (8, 'Bereavement Leave', 'BL', true, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123');

----------------------------------------------------------
-- END OF LEAVE MASTERS CONFIG
----------------------------------------------------------

------------------------------------
-- ATTENDANCE MASTERS
------------------------------------

-- IMPORTANT SCRIPT TO MARK ATTENDANCE LOCATION CONFIG

INSERT INTO public."AttendanceLocations" VALUES (1, 'Kryptos Infosys Location', 12.974829, 80.222055, 250, true, true, 1, CURRENT_TIMESTAMP, NULL, NULL);

--  AttendanceStatusMaster
INSERT INTO public."AttendanceStatusMaster" VALUES (1, 'PRESENT', 'Present', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (2, 'ABSENT', 'Absent', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (3, 'HALF_DAY', 'Half Day', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (4, 'HOLIDAY', 'Holiday', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (5, 'WEEK_OFF', 'Week Off', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (6, 'WFH', 'Work From Home', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (7, 'OD', 'Outdoor Duty', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (8, 'PENDING', 'Pending', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (9, 'APPROVED', 'Approved', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (10, 'REJECTED', 'Rejected', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (11, 'FIRST_HALF', 'First Half', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (12, 'SECOND_HALF', 'Second Half', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."AttendanceStatusMaster" VALUES (13, 'WEEK_END', 'Week End', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);


--
-- TOC entry 6798 (class 0 OID 85432)
-- Dependencies: 438
-- Data for Name: RegularizationTypeMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."RegularizationTypeMaster" VALUES (1, 'MISS_PUNCH', 'Missing Punch', true, 1,  CURRENT_TIMESTAMP, NULL,  NULL);
INSERT INTO public."RegularizationTypeMaster" VALUES (2, 'LATE_ARRIVAL', 'Late Arrival', true, 1,  CURRENT_TIMESTAMP, NULL,  NULL);
INSERT INTO public."RegularizationTypeMaster" VALUES (3, 'EARLY_LEAVE', 'Early Leave', true, 1,  CURRENT_TIMESTAMP, NULL,  NULL);
INSERT INTO public."RegularizationTypeMaster" VALUES (4, 'OD', 'Outdoor Duty', true, 1,  CURRENT_TIMESTAMP, NULL,  NULL);
INSERT INTO public."RegularizationTypeMaster" VALUES (5, 'WFH', 'Work From Home', true, 1,  CURRENT_TIMESTAMP, NULL,  NULL);



--
-- TOC entry 6786 (class 0 OID 85375)
-- Dependencies: 426
-- Data for Name: PunchModeMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."PunchModeMaster" VALUES (1, 'WEB_PORTAL', 'Web Portal', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchModeMaster" VALUES (2, 'MOBILE_APP', 'Mobile App', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchModeMaster" VALUES (3, 'MANUAL_ENTRY', 'Manual Entry', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchModeMaster" VALUES (4, 'DEVICE_IMPORTS', 'Device Imports', true, 1,  CURRENT_TIMESTAMP, 1,  CURRENT_TIMESTAMP);


--
-- TOC entry 6788 (class 0 OID 85386)
-- Dependencies: 428
-- Data for Name: PunchTypeMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."PunchTypeMaster" VALUES (1, 'CHECK_IN', 'Check In', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchTypeMaster" VALUES (2, 'BREAK_OUT', 'Break Out', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchTypeMaster" VALUES (3, 'BREAK_IN', 'Break In', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."PunchTypeMaster" VALUES (4, 'CHECK_OUT', 'Check Out', true, 1,  CURRENT_TIMESTAMP, NULL, NULL);


------------------------------------
-- END OF ATTENDANCE MASTERS
------------------------------------



------------------------------------
-- TALENT ACQUISITION MASTERS
------------------------------------

--
-- Data for Name: CheckList; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (1, 'Achievements', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (2, 'Academy Qualification', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (3, 'Bank Information', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (4, 'Certification Courses', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (5, 'Core Skills', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (6, 'FamilyInfo', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (7, 'Language Skills', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (8, 'Membership', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (9, 'OtherCourses', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (10, 'ReferenceCheck', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."CheckList" OVERRIDING SYSTEM VALUE VALUES (11, 'Previous Employment', true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL);


-- TOC entry 6580 (class 0 OID 84331)
-- Dependencies: 220
-- Data for Name: ApproveCheckList; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (1, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 2);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (2, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 3);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (3, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 4);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (4, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 5);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (5, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 6);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (6, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 7);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (7, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 8);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (8, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 9);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (9, true, 1, NULL,  CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 10);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (10, true, 1, NULL, CURRENT_TIMESTAMP, NULL,NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 11);
INSERT INTO public."ApproveCheckList" OVERRIDING SYSTEM VALUE VALUES (11, true, 1, NULL, CURRENT_TIMESTAMP, NULL, NULL, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1);



--
-- TOC entry 6748 (class 0 OID 85179)
-- Dependencies: 388
-- Data for Name: MrfPrefixMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."MrfPrefixMaster" VALUES (1, 'MRF', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 30, true, 1, 9, CURRENT_TIMESTAMP, NULL);



--
-- TOC entry 6627 (class 0 OID 84580)
-- Dependencies: 267
-- Data for Name: CostCenter; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."CostCenter" VALUES (1, 'Finance Operations', 'b875bb95-e2c6-4415-bdd0-da6d8b659123', true, 1, CURRENT_TIMESTAMP, NULL, NULL, NULL, 'FIN-001');

--
-- TOC entry 6645 (class 0 OID 84664)
-- Dependencies: 285
-- Data for Name: DocumentTypeMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."DocumentTypeMaster" OVERRIDING SYSTEM VALUE VALUES (1, 'Educational details', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL, 'Pre-offer');
INSERT INTO public."DocumentTypeMaster" OVERRIDING SYSTEM VALUE VALUES (2, 'Pre offer documents', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL, 'Pre-offer');
INSERT INTO public."DocumentTypeMaster" OVERRIDING SYSTEM VALUE VALUES (3, 'Post offer documents', 1, CURRENT_TIMESTAMP, NULL,NULL, true, NULL, 'Post-offer');

--
-- TOC entry 6643 (class 0 OID 84655)
-- Dependencies: 283
-- Data for Name: DocumentType; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (1, 1, '10th Mark Sheet', 1,  CURRENT_TIMESTAMP , NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (2, 1, '12th Mark Sheet', 1,  CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (3, 1, 'UG Mark Sheet/Consolidated Mark Sheets', 1,  CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (4, 1, 'PG Mark Sheet/Consolidated Mark Sheets', 1,  CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (5, 1, 'PG Provisional/Degree Certificate', 1,  CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (6, 2, 'Relieving Letter', 1,  CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (7, 2, 'Pay Slip', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (8, 2, 'Pan Card', 1,CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (9, 2, 'Aadhar Card', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (10, 3, 'ID Card Details', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL);
INSERT INTO public."DocumentType" OVERRIDING SYSTEM VALUE VALUES (11, 3, 'PF Nomination Form', 1, CURRENT_TIMESTAMP, NULL, NULL, true, NULL);


--
-- TOC entry 6824 (class 0 OID 85562)
-- Dependencies: 464
-- Data for Name: TemplateTypeMaster; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."TemplateTypeMaster" VALUES (1, 'Appointment', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."TemplateTypeMaster" VALUES (2, 'Offer', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."TemplateTypeMaster" VALUES (3, 'Trainee', true, 1, CURRENT_TIMESTAMP, NULL, NULL);

----------------------------------------------------------
-- END OF TALENT ACQUISITION MASTERS
----------------------------------------------------------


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
    RAISE NOTICE '01 Data seeding completed successfully';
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
        RAISE WARNING '01 DATA SEEDING FAILED ';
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
    RAISE NOTICE '01 DATA SEEDING SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;
