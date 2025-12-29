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
-- ACCESS, PERMISSION & MENU CONFIG MASTERS
----------------------------------------------------------

--
-- TOC entry 6742 (class 0 OID 85150)
-- Dependencies: 382
-- Data for Name: Menu; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (1, 'dashboard', '/dashboard', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (2, 'home', '/home/overview', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (3, 'leave-tracker', '/leave-tracker/my-leave/summary', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (4, 'my-team', '/my-team/architecture-view', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (5, 'profile', '/profile/my-profile-view', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (6, 'talent-acquisition', '/talent-acquisition', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (7, 'user-management', '/ums', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (8, 'attendance', '/attendance/attendance-management', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (9, 'time-sheet', '/attendance/personal-attendance-report', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (10, 'goals', '/goals', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (11, 'lms', '/lms/course', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (12, 'masters', '/masters/organizational-management', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (13, 'related-data', '/related-data/reimbursement', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (14, 'policies', '/policies', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (15, 'announcements', '/announcements', NULL, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (16, 'home-overview', '/home/overview', 2, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (17, 'home-whats-new', '/home/whats-new', 2, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (18, 'notifications', '/home/notifications', 2, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (19, 'my-leave-leave-tracker', '/leave-tracker/my-leave/summary', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (20, 'my-team-leave-tracker', '/leave-tracker/my-team', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (21, 'leave-summary', '/leave-tracker/my-leave/summary', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (22, 'leave-application', '/leave-tracker/my-leave/application', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (23, 'regularize-attendance', '/leave-tracker/my-leave/attendance', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (24, 'work-from-home', '/leave-tracker/my-leave/work-from-home', 3, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (25, 'my-team-arch-view', '/my-team/architecture-view', 4, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (26, 'my-team-list-view', '/my-team/list-view', 4, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (27, 'my-profile-view', '/profile/my-profile-view', 5, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (28, 'my-team-profile-view', '/profile/my-team-profile-view', 5, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (29, 'recruitment', '/talent-acquisition/recruitment/resource-planning', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (30, 'onboarding', '/talent-acquisition/onboarding', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (31, 'resource-planning', '/talent-acquisition/recruitment/resource-planning', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (32, 'sourcing', '/talent-acquisition/recruitment/sourcing', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (33, 'evaluation', '/talent-acquisition/recruitment/evaluation', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (34, 'pre-joining', '/talent-acquisition/recruitment/pre-joining', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (35, 'appointment', '/talent-acquisition/recruitment/appointment', 6, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (36, 'organizational-management', '/masters/organizational-management', 12, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (37, 'access-management', '/masters/access-management', 12, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (38, 'permissions-management', '/masters/permissions-management', 12, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (39, 'reimbursement', '/related-data/reimbursement', 13, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');
INSERT INTO public."Menu" OVERRIDING SYSTEM VALUE VALUES (40, 'travel-request-claim', '/related-data/travel-request-claim', 13, 1, NULL, true, NULL, '2025-12-08 22:59:05.902599+05:30', '2025-12-08 22:59:05.902599+05:30');


--
-- TOC entry 6764 (class 0 OID 85261)
-- Dependencies: 404
-- Data for Name: PermissionModules; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."PermissionModules" VALUES (1, 'Attendance', 'Permissions related to attendance Check-in and Check-out, regularisation, attendance masters can be mapped to this mod', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (2, 'UserManagement', 'Manages user accounts, profiles and user-related operations across the HRMS. Covers onboarding/offboarding, profile data (personal, contact, bank, passport, marital, medical), user search/listing.', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (3, 'Masters', 'Manage the Permissions for Masters', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (4, 'Talent Acquistion', 'Permissions for Manage and View the MRF and Candidate sourcing and evolution', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (5, 'Shift Management', 'Permissions for manage the shifts', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (6, 'LeaveManagement', 'Represents permissions related to leave management.', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (7, 'WFHManagement', 'Represents permissions related to work-from-home (WFH) management.', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (8, 'Dashboard', 'Represents permissions related to HR and Executive dashboard.', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (9, 'GlobalMasters', 'GlobalMaster handling', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (10, 'Template Management', 'Permission module to manage template type and template master', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (11, 'Holiday', 'Permission related to Create, Update, Delete the Holiday', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (12, 'CostCenter', 'Permission related to Create, Update, Delete', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (13, 'Permission Management', 'Module to manage permissions', true, 1, '2025-12-08 22:59:30.552696+05:30', NULL, '2025-12-08 22:59:30.552696+05:30');
INSERT INTO public."PermissionModules" VALUES (14, 'EventTemplate', 'Permission to Post the Template by admin and HR Manager', true, 1, '2025-12-22 17:40:55.243686+05:30', NULL, NULL);


--
-- TOC entry 6766 (class 0 OID 85270)
-- Dependencies: 406
-- Data for Name: Permissions; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Permissions" VALUES (1, 'attendance.regularization.view.team', 'View regularization requests for direct reports (Manager)', true, 1, '2025-09-23 18:15:03.379826+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (2, 'attendance.regularization.review.team', 'Review regularization requests for direct reports (Manager)', true, 1, '2025-09-23 18:15:03.379826+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (3, 'attendance.scheduler', 'Permission to trigger the Attendance schedulers manually', true, 1, '2025-12-08 13:11:11.770403+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (4, 'attendance.masters.view', 'View attendance master data (status, punch types, etc.)', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (5, 'attendance.masters.manage', 'Create/update/delete attendance master data', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (6, 'attendance.policies.view', 'View attendance policies', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (7, 'attendance.policies.manage', 'Create/update/delete attendance policies', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (8, 'attendance.regularization.view', 'View all regularization requests', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (9, 'attendance.regularization.view.own', 'View own regularization requests', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (10, 'attendance.regularization.apply', 'Apply for regularization', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (11, 'attendance.regularization.review', 'Review/approve/reject regularization requests', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (12, 'attendance.employee-policy.view', 'View employee attendance policy assignments', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (13, 'attendance.employee-policy.manage', 'Manage employee attendance policy assignments', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (14, 'usermanagement.users.hr.manage', 'Create/update/delete/Get UserManage data', true, 1, '2025-09-23 16:44:17.647826+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (15, 'usermanagement.users.view.own', 'Create/update/delete/Get viewown data', true, 1, '2025-09-23 17:07:09.102676+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (16, 'global.masters.manage', 'creating permissions for masters by superadmin', true, 1, '2025-09-29 12:42:08.056649+05:30', NULL, NULL, 3);
INSERT INTO public."Permissions" VALUES (17, 'talent.mrf.manage', 'approval of mrf in talent qcquisiton', true, 1, '2025-10-03 11:43:14.235822+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (18, 'talent.mrf.view', 'View of mrf in talent qcquisiton', true, 1, '2025-10-03 11:43:52.250475+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (19, 'talent.allocation.manage', 'This manages the Hr accoation by HRVP', true, 1, '2025-10-03 17:30:43.436648+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (20, 'talent.allocation.view', 'This view the Hr accoation by HRVP', true, 1, '2025-10-03 17:31:23.309028+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (21, 'talent.hr.view', 'This view the Hr accoation by HR', true, 1, '2025-10-03 17:32:09.972678+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (22, 'candidate.manage', 'Managing the candidate by HR', true, 1, '2025-10-07 10:23:04.227208+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (23, 'candidate.view', 'Viewing the candidate by HR', true, 1, '2025-10-07 10:24:51.703941+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (24, 'candidate.hr.manage', 'manage the candidate for approval', true, 1, '2025-10-22 12:09:59.842708+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (25, 'candidate.hr.view', 'manage the candidate for approval', true, 1, '2025-10-22 12:15:34.408+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (26, 'shift.viewteam', 'view teams members for managers', true, 1, '2025-11-21 15:17:10.65993+05:30', NULL, NULL, 5);
INSERT INTO public."Permissions" VALUES (27, 'permissions.manage', 'To manage Permissions and Role permissions mapping', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 13);
INSERT INTO public."Permissions" VALUES (28, 'leave.manage.entitlement', 'Permission to manage leave allocations.', true, 1, '2025-10-17 17:08:22.980026+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (29, 'leave.action.self', 'Permission for users to take action on their own leave requests.', true, 1, '2025-10-17 17:10:56.731194+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (30, 'leave.action.approver', 'Permission for approvers to take action on leave requests.', true, 1, '2025-10-17 17:52:00.319776+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (31, 'leave.manage.policies', 'Permission to manage leave policies for the entire company.', true, 1, '2025-10-21 15:00:46.323322+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (32, 'leave.view.self', 'Permission to view own leave records.', true, 1, '2025-10-21 15:01:16.65412+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (33, 'leave.view.team', 'Permission to view leave records of the team.', true, 1, '2025-10-21 15:01:48.511875+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (34, 'leave.view.company', 'Permission to view leave records of the entire company.', true, 1, '2025-10-21 15:02:19.030836+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (35, 'wfh.manage.application', 'Permission to manage WFH applications for all users.', true, 1, '2025-10-24 17:28:23.868948+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (36, 'wfh.action.approver', 'Permission for approvers to take action on WFH requests submitted by others.', true, 1, '2025-10-24 17:28:54.169138+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (37, 'wfh.action.self', 'Permission for users to take action on their own WFH requests.', true, 1, '2025-10-24 17:29:24.255575+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (38, 'wfh.view.self', 'Permission to view own WFH records.', true, 1, '2025-10-24 17:29:58.275208+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (39, 'wfh.view.team', 'Permission to view WFH records of the user''s team.', true, 1, '2025-10-24 17:30:17.124834+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (40, 'wfh.view.company', 'Permission to view WFH records of the entire company.', true, 1, '2025-10-24 17:30:42.273516+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (41, 'wfh.manage.policies', 'Permission to manage WFH policies for the entire company.', true, 1, '2025-11-10 13:39:51.563037+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (42, 'wfh.view.policies', 'Permission to view WFH policies.', true, 1, '2025-11-10 13:40:47.26344+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (43, 'dashboard.view.hr', 'Permission to view the HR dashboard.', true, 1, '2025-11-18 13:34:54.416097+05:30', NULL, NULL, 8);
INSERT INTO public."Permissions" VALUES (44, 'dashboard.view.executive', 'Permission to view the executive dashboard.', true, 1, '2025-11-18 13:36:12.828048+05:30', NULL, NULL, 8);
INSERT INTO public."Permissions" VALUES (45, 'global.masters.manage.employeetypes', 'Gets or sets the identifier or configuration value for managing employee type masters.', true, 1, '2025-12-05 17:59:16.857896+05:30', NULL, NULL, 9);
INSERT INTO public."Permissions" VALUES (46, 'global.masters.manage.employeegrades', 'Gets or sets the identifier or configuration value for managing employee grade masters', true, 1, '2025-12-05 17:42:17.639546+05:30', NULL, NULL, 9);
INSERT INTO public."Permissions" VALUES (47, 'global.masters.manage.employeebands', 'Gets or sets the identifier or configuration value for managing employee band masters.', true, 1, '2025-12-05 18:11:43.913591+05:30', NULL, NULL, 9);
INSERT INTO public."Permissions" VALUES (48, 'global.masters.manage.leavetypes', 'Gets or sets the identifier or configuration value for managing leave type masters.', true, 1, '2025-11-21 16:18:37.645812+05:30', NULL, NULL, 9);
INSERT INTO public."Permissions" VALUES (49, 'template.types.view', 'Allows the user to view template types', true, 1, '2025-11-24 19:50:15.566252+05:30', NULL, NULL, 10);
INSERT INTO public."Permissions" VALUES (50, 'template.types.manage', 'Allows the user to create, update, activate or delete template types', true, 1, '2025-11-24 19:50:39.250138+05:30', NULL, NULL, 10);
INSERT INTO public."Permissions" VALUES (51, 'template.masters.view', 'Allows the user to view template masters', true, 1, '2025-11-24 19:50:46.902871+05:30', NULL, NULL, 10);
INSERT INTO public."Permissions" VALUES (52, 'template.masters.manage', 'Allows the user to create, update, activate or delete template masters', true, 1, '2025-11-24 19:50:54.131486+05:30', NULL, NULL, 10);
INSERT INTO public."Permissions" VALUES (53, 'holiday.hr.manage', 'Permission for posting and updating the holidays', true, 1, '2025-10-07 10:51:41.496943+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (54, 'holiday.admin.manage', 'Permission for posting and updating the holidays', true, 1, '2025-10-07 10:51:54.680395+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (55, 'cost.center.manage', 'Permission for View the CostCenter', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 12);
INSERT INTO public."Permissions" VALUES (56, 'cost.center.finance', 'Permission for posting, updating and Viewing the CostCenter by Finance', true, 1, '2025-09-23 15:57:39.350903+05:30', NULL, NULL, 12);
INSERT INTO public."Permissions" VALUES (57, 'talent.mrf.ceo', 'Approval of MRF in TA module from CEO', true, 1, '2025-10-03 11:43:14.235822+05:30', NULL, NULL, 4);
INSERT INTO public."Permissions" VALUES (58, 'event.view', 'to view the events', true, 1, '2025-12-22 17:42:33.096635+05:30', NULL, NULL, 14);
INSERT INTO public."Permissions" VALUES (59, 'usermanagement.users.view.reportinghead', 'User shall view their reporting head', true, 1, '2025-12-22 17:45:07.314178+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (60, 'attendance.view.self', 'User can view their own attendance', true, 1, '2025-12-22 17:49:20.231052+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (61, 'usermanagement.users.view.team.list', 'Allows viewing the list of team members with basic details', true, 1, '2025-12-22 17:50:40.525798+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (62, 'usermanagement.users.view.team.details', 'Allows viewing detailed profile of a team member', true, 1, '2025-12-22 17:51:22.785965+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (63, 'leave.holidays.view', 'Allows viewing upcoming holidays', true, 1, '2025-12-22 18:15:04.489917+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (64, 'attendance.compoff.view.self', 'Allows viewing own compensatory off records', true, 1, '2025-12-22 18:16:38.165681+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (65, 'leave.withdraw.self', 'Allows withdrawing self leave requests', true, 1, '2025-12-22 18:20:01.357339+05:30', NULL, NULL, 6);
INSERT INTO public."Permissions" VALUES (66, 'attendance.regularization.approve.team', 'Allows User to approve/bulk approving team regularization requests', true, 1, '2025-12-22 18:21:37.123886+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (67, 'attendance.regularization.reject.team', 'Allows Users to reject/bulk reject team regularization requests', true, 1, '2025-12-22 18:23:31.940647+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (68, 'wfh.action.reject', 'Allows reject/bulk reject team WFH requests', true, 1, '2025-12-22 18:27:16.321889+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (69, 'attendance.compoff.view.team', 'Allows viewing team compensatory off requests', true, 1, '2025-12-22 18:29:23.542121+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (70, 'attendance.compoff.team.approve', 'Allows approving team compensatory off requests', true, 1, '2025-12-22 18:30:12.381617+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (71, 'attendance.compoff.team. reject', 'Allows rejecting team compensatory off requests', true, 1, '2025-12-22 18:30:50.231532+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (72, 'event.announcement.view', 'Allow user to view announcements', true, 1, '2025-12-22 18:40:09.269147+05:30', NULL, NULL, 14);
INSERT INTO public."Permissions" VALUES (73, 'usermanagement.users.view.organization.list', 'Allows viewing the list of organization members with basic details', true, 1, '2025-12-22 18:41:30.502671+05:30', NULL, NULL, 2);
INSERT INTO public."Permissions" VALUES (74, 'holiday.create', 'Permission for posting the holidays.', true, 1, '2025-12-23 15:37:40.296326+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (75, 'holiday.update', 'Permission for Updating the holidays.', true, 1, '2025-12-23 15:38:28.560594+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (76, 'holiday.get', 'Permission for getting the holidays.', true, 1, '2025-12-23 15:40:05.572855+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (77, 'holiday.delete', 'Permission for deleting the holidays.', true, 1, '2025-12-23 15:40:05.572855+05:30', NULL, NULL, 11);
INSERT INTO public."Permissions" VALUES (78, 'leave.action.reject', 'Allows rejecting and bulk rejecting team leave requests', true, 1, '2025-12-22 18:32:49.62915+05:30', 1, '2025-12-24 15:55:54.172826+05:30', 6);
INSERT INTO public."Permissions" VALUES (79, 'talent.mrf.approve', 'Allow user to approve MRFs', true, 1, '2025-12-22 18:35:47.145248+05:30', 1, '2025-12-24 16:00:13.252526+05:30', 4);
INSERT INTO public."Permissions" VALUES (80, 'talent.mrf.assign', 'Allow user to assign MRFs', true, 1, '2025-12-22 18:37:23.713259+05:30', 1, '2025-12-24 16:01:08.658931+05:30', 4);
INSERT INTO public."Permissions" VALUES (81, 'talent.mrf.delete', 'Allow user to delete MRFs', true, 1, '2025-12-22 18:35:16.683717+05:30', 1, '2025-12-24 16:02:07.583983+05:30', 4);
INSERT INTO public."Permissions" VALUES (82, 'talent.mrf.onhold', 'Allow user to onhold MRFs', true, 1, '2025-12-22 18:36:54.233399+05:30', 1, '2025-12-24 16:02:41.929227+05:30', 4);
INSERT INTO public."Permissions" VALUES (83, 'talent.mrf.reassign', 'Allow user to reassign MRFs', true, 1, '2025-12-22 18:38:30.212502+05:30', 1, '2025-12-24 16:03:47.147904+05:30', 4);
INSERT INTO public."Permissions" VALUES (84, 'talent.mrf.reject', 'Allow user to reject MRFs', true, 1, '2025-12-22 18:36:10.884839+05:30', 1, '2025-12-24 16:05:19.428159+05:30', 4);
INSERT INTO public."Permissions" VALUES (85, 'talent.mrf.view.self', 'Allows user to view mrf created by them', true, 1, '2025-12-22 18:34:18.305736+05:30', 1, '2025-12-24 16:08:23.663804+05:30', 4);
INSERT INTO public."Permissions" VALUES (86, 'wfh.withdraw.self', 'Allows the user to withdraw the applied WFH', true, 1, '2025-12-24 16:26:41.864025+05:30', NULL, NULL, 7);
INSERT INTO public."Permissions" VALUES (87, 'attendance.punches.use', 'Allows punch in/out actions', true, 1, '2025-12-26 12:55:04.051248+05:30', NULL, NULL, 1);
INSERT INTO public."Permissions" VALUES (88, 'attendance.punches.view', 'Allows viewing punch records', true, 1, '2025-12-26 12:55:43.920422+05:30', NULL, NULL, 1);



----------------------------------------------------------
-- END OF ACCESS, PERMISSION & MENU CONFIG MASTERS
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
    RAISE NOTICE '02 Data seeding completed successfully';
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
        RAISE WARNING '03 DATA SEEDING FAILED';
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
    RAISE NOTICE '03 DATA SEEDING SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;
