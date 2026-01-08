-- Enable error handling
DO $$
BEGIN
    -- Set client encoding and timezone
    SET client_encoding = 'UTF8';
    SET timezone = 'UTC';
    
    RAISE NOTICE 'Starting HRMS Data Seeding Script 02';
    RAISE NOTICE 'Timestamp: %', NOW();
END $$;

-- Start transaction
BEGIN;

----------------------------------------------------------
-- EMAIL & NOTIFICATION CONFIG MASTERS
----------------------------------------------------------


--
-- Data for Name: EmailConfiguration; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."EmailConfiguration" VALUES (1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Authentication', 'ForgotPassword', 'Password Reset Request - HRMS Portal', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset=''UTF-8''><style>body{font-family:Arial,sans-serif;background-color:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#ffffff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,0.1)}h2{color:#003459}.btn{display:inline-block;margin:20px 0;padding:12px 24px;background-color:#ff7f38;color:#ffffff!important;text-decoration:none;border-radius:5px;font-weight:bold}p{color:#333333;line-height:1.6}.footer{margin-top:30px;font-size:12px;color:#888888;text-align:center}</style></head><body><div class=''container''><h2>Password Reset Request</h2><p>Hello <strong>{{UserName}}</strong>,</p><p>We received a request to reset your HRMS account password. Please click the button below to proceed:</p><p><a href=''{{ResetUrl}}'' class=''btn''>Reset My Password</a></p><p>This link will expire in <strong>{{ExpiryHours}} hour(s)</strong>. If you did not request a password reset, you can safely ignore this email.</p><div class=''footer''>&copy; {{CurrentYear}} Kryptos HRMS. All rights reserved.</div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (2, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'DailyRegularizationReminder', 'My Regularization Reminder', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><title>Regularization/Leave Reminder</title></head><body style="font-family:''Segoe UI'',Arial,sans-serif;background-color:#f5f5f5;margin:0;padding:0"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f5f5f5;padding:20px"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background-color:#ffffff;border-radius:6px;overflow:hidden;box-shadow:0 2px 5px rgba(0,0,0,0.1)"><tr><td style="background-color:#f5f5f5;padding:15px 25px;font-size:16px;color:#333">Hello, <b>{{UserName}}</b></td></tr><tr><td style="background-color:#f7941d;color:#ffffff;text-align:center;padding:10px 0;font-size:16px;font-weight:600">Regularization/Leave Reminder</td></tr><tr><td style="padding:25px"><p style="font-size:14px;color:#333;line-height:1.6">As per the attendance records, there are days for which you have not regularized your attendance. So, kindly apply regularization for attendance process or submit your leave application if applicable.</p><table width="100%" border="1" cellpadding="6" cellspacing="0" style="border-collapse:collapse;border:1px solid #ccc;margin-top:10px"><thead style="background-color:#f5f5f5;font-weight:bold;text-align:center"><tr><th style="border:1px solid #ccc">Roster Date</th><th style="border:1px solid #ccc">Check In</th><th style="border:1px solid #ccc">Check Out</th><th style="border:1px solid #ccc">Reason for Regularization</th></tr></thead><tbody>{{RegularizationRows}}</tbody></table><p style="font-size:14px;color:#333;line-height:1.6;margin-top:20px">Please login to <a href="{{PortalUrl}}" style="color:#004A9F;text-decoration:none;font-weight:600">{{PortalUrl}}</a> to view the details.</p><p style="margin-top:30px;font-size:14px;color:#333">Regards,<br/><b>Team Kryptos</b></p></td></tr><tr><td style="background-color:#f5f5f5;text-align:center;font-size:12px;color:#888;padding:10px">&copy; {{CurrentYear}} Kryptos HRMS. All rights reserved.</td></tr></table></td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (3, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Events', 'Greetings', 'Events Greeting sent - HRMS Portal', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset=''UTF-8''><style>body{font-family:Arial,sans-serif;background-color:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#ffffff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,0.1)}h2{color:#da4a91;text-align:center}p{color:#333;line-height:1.6;font-size:15px}.greeting-img{width:100%;border-radius:8px;margin:15px 0}.footer{margin-top:30px;font-size:12px;color:#888;text-align:center}</style></head><body><div class=''container''><h2>{{GreetingTitle}} 🎉</h2><p>Hello <strong>{{RecipientName}}</strong>,</p><p>{{SenderName}} has sent you a warm greeting!</p><img src=''{{GreetingImageUrl}}'' alt=''Greeting Image'' class=''greeting-img''/><p>Wishing you a wonderful day filled with positivity and joy.</p><p>Best Regards,<br><strong>{{SenderName}}</strong><br>{{SenderDesignation}}</p><div class=''footer''>Sent via HRMS Greetings Module | &copy; {{CurrentYear}} Kryptos HRMS</div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (4, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'RegularizationReview', 'My Regularization {{Status}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><title>Regularization {{Status}}</title></head><body style="font-family:''Segoe UI'',Arial,sans-serif;background:#f5f5f5;margin:0;padding:0"><table width="100%" cellpadding="0" cellspacing="0" style="padding:20px"><tr><td align="center"><table width="600" style="background:#fff;border-radius:6px;box-shadow:0 2px 5px rgba(0,0,0,0.1)"><tr><td style="background-color:{{Color}};color:#fff;text-align:center;padding:12px;font-weight:600">Regularization {{Status}}</td></tr><tr><td style="padding:25px"><p>Hello <b>{{EmployeeName}}</b>,</p><p>Your regularization request for <b>{{AttendanceDate}}</b> has been <b>{{Status}}</b> by <b>{{ManagerName}}</b>.</p><p>Please login to <a href="{{PortalUrl}}" style="color:#004A9F;text-decoration:none;font-weight:600">{{PortalUrl}}</a> to view the details.</p><p>Regards,<br/><b>Team Kryptos</b></p></td></tr></table></td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (5, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'MRF', 'MRFApproval', 'MRF Approval  Request - HRMS Portal', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset="UTF-8"><style>body{font-family:Arial,sans-serif;background-color:#f4f6f8;margin:0;padding:20px}.container{max-width:600px;margin:0 auto;background:#ffffff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,0.1)}h2{color:#003459;margin-bottom:10px}h3{color:#003459}p,li{color:#333333;line-height:1.6;font-size:14px}.section{margin-top:20px}.footer{margin-top:30px;font-size:12px;color:#888888;text-align:center}</style></head><body><div class="container"><h2>MRF Approval Notification</h2><p>Hello,</p><p>A new MRF request has been submitted and is awaiting your review.</p><div class="section"><h3>MRF Details</h3><p><b>MRF Number:</b> {{MrfNumber}}</p><p><b>Position:</b> {{PositionName}}</p><p><b>No. of Positions:</b> {{NoOfPositions}}</p></div><div class="footer"><p>This is an automated message. Please do not reply directly.</p></div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (6, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'CandidateInterviewSchedule', 'Interview Schedule - HRMS Support', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang=''en''>
<head>
<meta charset=''UTF-8''>
<style>
    body {{ font-family: ''Segoe UI'', Arial, sans-serif; background-color: #f8f9fa; margin: 0; padding: 0; color: #333; }}
    .email-container {{ max-width: 600px; background-color: #ffffff; margin: 30px auto; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.1); overflow: hidden; }}
    .header {{ background-color: #0052cc; color: #fff; text-align: center; padding: 20px 10px; }}
    .header h2 {{ margin: 0; font-size: 22px; font-weight: 600; }}
    .content {{ padding: 25px 30px; line-height: 1.6; }}
    .content p {{ font-size: 15px; margin-bottom: 15px; }}
    .details {{ background-color: #f1f4f8; padding: 15px; border-radius: 8px; margin-top: 10px; }}
    .footer {{ background-color: #f8f9fa; text-align: center; font-size: 13px; color: #666; padding: 15px 10px; border-top: 1px solid #eee; }}
</style>
</head>
<body>
    <div class=''email-container''>
        <div class=''header''><h2>Interview Invitation</h2></div>
        <div class=''content''>
            <p>Dear <b>{CandidateName}</b>,</p>
            <p>Congratulations! You have been shortlisted for the next round of interviews at <b>{CompanyName}</b>.</p>
            <div class=''details''>
                <p><b>Round:</b> {InterviewRound}</p>
                <p><b>Mode:</b> {InterviewMode}</p>
                <p><b>Date:</b> {Date}</p>
                
            </div>
            <p>We’re excited to meet you and learn more about your background and experience.</p>
            <p>Wishing you the very best of luck!</p>
        </div>
        <div class=''footer''>
            <p>Warm regards,<br/><b>{CompanyName} Recruitment Team</b></p>
            <p style=''font-size:12px;''>This is an automated email. Please do not reply.</p>
        </div>
    </div>
</body>
</html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (7, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'QuarterlyReview', 'ManagerApproval', 'Quarterly Review {{Action}} - {{EmployeeName}} - {{ReviewTitle}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en" style="font-family:Arial,sans-serif;"><head><meta charset="UTF-8"/><title>Quarterly Review Status Update</title></head><body style="background-color:#f6f7f9;margin:0;padding:25px;"><table align="center" width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:8px;box-shadow:0 4px 12px rgba(0,0,0,.1);padding:20px;"><tr><td style="text-align:center;padding:20px;"><h2 style="color:#333;margin-bottom:5px;">Quarterly Review Update</h2><p style="color:#555;font-size:14px;margin-top:0;">Your manager has taken action on your quarterly review.</p></td></tr><tr><td style="padding:20px;"><p style="font-size:15px;color:#333;">Hello <strong>{{EmployeeName}}</strong>,</p><p style="font-size:14px;color:#444;line-height:1.6;">Your Quarterly Review titled <strong>''{{ReviewTitle}}''</strong> has been <span style="font-weight:bold;color:#0078D4;">{{Action}}</span> by your manager <strong>{{ManagerName}}</strong>.</p><br/><table width="100%" cellpadding="10" cellspacing="0" style="background:#fafafa;border-left:4px solid #0078D4;border-radius:6px;"><tr><td><p style="font-size:14px;color:#666;margin:0;"><strong>Action Taken:</strong> {{ActionFormatted}}<br/><strong>Manager:</strong> {{ManagerName}}<br/><strong>Date:</strong> {{ActionDate}}</p></td></tr></table><br/><p style="font-size:14px;color:#444;line-height:1.6;">You can now sign in to the portal to view the detailed review, manager remarks and next steps.</p><br/><a href="{{PortalUrl}}" style="background:#0078D4;padding:12px 20px;color:#fff;text-decoration:none;border-radius:5px;font-size:14px;">View Quarterly Review</a><br/><br/><p style="font-size:13px;color:#999;">This is an automated email. Please do not reply.</p></td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (8, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'CandidateInterviewRescheduled', 'Your Interview Has Been Rescheduled - {InterviewRound} Round - HRMS Support', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html>
<head>
<meta charset="UTF-8" />
<style>
    body { font-family: ''Segoe UI'', Arial; background: #f4f6f9; color: #333; }
    .card { max-width: 650px; margin: 30px auto; background: #fff; padding: 25px;
            border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .header { background: #17a2b8; padding: 15px; color: #fff; border-radius: 8px; text-align: center; }
    .details { background: #e2f7fb; padding: 15px; border-radius: 8px; margin: 20px 0; }
    .details p { margin: 6px 0; }
    a.link { color: #0052cc; font-weight: bold; }
    .footer { text-align: center; font-size: 12px; margin-top: 20px; color: #888; }
</style>
</head>

<body>
    <div class="card">
        <div class="header">
            <h2>Interview Rescheduled</h2>
        </div>

        <p>Dear <b>{CandidateName}</b>,</p>

        <p>Your upcoming interview has been <b>rescheduled</b>. Please find the updated details below.</p>

        <div class="details">
            <p><b>Round:</b> {InterviewRound}</p>
            <p><b>Mode:</b> {InterviewMode}</p>
            <p><b>New Date:</b> {Date}</p>
            <p><b>Time:</b> {FromTime} - {ToTime}</p>
            
            <p><b>Meeting Link:</b> <a class="link" href="{MeetingLink}" target="_blank">{MeetingLink}</a></p>
        
            <p><b>Reason for Rescheduling:</b> {ReasonToEdit}</p>
        </div>

        <p>
            We appreciate your understanding and look forward to meeting you at the revised schedule.
        </p>

        <p>Regards,<br><b>{CompanyName} Recruitment Team</b></p>

        <div class="footer">This is an automated email. Please do not reply.</div>
    </div>
</body>
</html>
', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (9, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'CompOffRequest', 'New Comp-Off Request from {{EmployeeName}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><title>Comp-Off Request Notification</title></head><body style="font-family:''Segoe UI'',Arial;background:#f5f5f5;padding:20px;"><table width="600" align="center" style="background:#fff;border-radius:6px;box-shadow:0 2px 6px rgba(0,0,0,.1);"><tr><td style="padding:15px 25px;background:#f5f5f5;font-size:16px;color:#333;">Hello <b>{{ReviewerName}}</b>,</td></tr><tr><td style="padding:10px;background:#004A9F;color:#fff;font-size:16px;font-weight:600;text-align:center;">New Comp-Off Request Submitted</td></tr><tr><td style="padding:25px;font-size:14px;color:#333;line-height:1.6;"><p><b>{{EmployeeName}}</b> has submitted a new <b>Comp-Off</b> request.</p><table width="100%" border="1" cellspacing="0" cellpadding="6" style="border-collapse:collapse;border:1px solid #ccc;margin-top:10px;"><thead style="background:#f5f5f5;font-weight:bold;text-align:center;"><tr><th>Comp-Off Date</th><th>Status</th><th>Remarks</th></tr></thead><tbody><tr><td style="text-align:center;">{{CompOffDate}}</td><td style="text-align:center;">PENDING</td><td>New Comp-Off request submitted</td></tr></tbody></table><p style="margin-top:20px;">Please log in to the HRMS portal to review the request.</p><p style="margin-top:30px;">Regards,<br><b>Team Kryptos</b></p></td></tr><tr><td style="text-align:center;background:#f5f5f5;padding:10px;font-size:12px;color:#888;">© {{CurrentYear}} Kryptos HRMS. All rights reserved.</td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (10, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'CompOffReview', 'Your Comp-Off Request has been {{Status}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><title>Comp-Off Status Update</title></head><body style="font-family:''Segoe UI'',Arial;background:#f5f5f5;margin:0;padding:0;"><table width="600" align="center" style="background:#fff;border-radius:6px;box-shadow:0 2px 6px rgba(0,0,0,.1);"><tr><td style="padding:15px 25px;background:#f5f5f5;font-size:16px;color:#333;">Hello <b>{{EmployeeName}}</b>,</td></tr><tr><td style="background:#004A9F;color:#fff;text-align:center;padding:10px 0;font-size:16px;font-weight:600;">Comp-Off Request {{Status}}</td></tr><tr><td style="padding:25px;"><p>Your Comp-Off request has been <b>{{Status}}</b> by <b>{{ReviewerName}}</b>.</p><table width="100%" border="1" cellpadding="6" cellspacing="0" style="border-collapse:collapse;border:1px solid #ccc;margin-top:10px;"><thead><tr><th>Comp-Off Date</th><th>Status</th><th>Reason</th></tr></thead><tbody><tr><td style="text-align:center;">{{CompOffDate}}</td><td style="text-align:center;">{{Status}}</td><td>{{Reason}}</td></tr></tbody></table><p style="margin-top:20px;">Please log in to the HRMS portal to view/update details.</p><p>Regards,<br><b>Team Kryptos</b></p></td></tr><tr><td style="text-align:center;background:#f5f5f5;padding:10px;font-size:12px;color:#888;">© {{CurrentYear}} Kryptos HRMS. All rights reserved.</td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (11, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'AssignShift', 'ShiftManagement', 'Assign Shift For Employees', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset="UTF-8"/><style>body{font-family:Arial,sans-serif;background:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#fff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,.1)}h2{color:#003459}table{width:100%;border-collapse:collapse;margin-top:20px}th,td{padding:8px;border:1px solid #ddd;text-align:left}th{background:#003459;color:#fff}.footer{text-align:center;font-size:12px;color:#888;margin-top:30px}</style></head><body><div class="container"><h2>Shift Assignment Notification</h2><p>Hello <strong>{{UserName}}</strong>,</p><p>You have been assigned a new shift. Details below:</p>{{ShiftTable}}<p>Please contact your manager for queries.</p><div class="footer">© 2025 HRMS. All rights reserved.</div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (12, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'TempUser', 'TempUserCreation', 'Temporary User Creation - HRMS Portal', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset="UTF-8"/><style>body{font-family:Arial,sans-serif;background:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#fff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,.1)}h2{color:#003459}.btn{display:inline-block;margin:20px 0;padding:12px 24px;background:#ff7f38;color:#fff;text-decoration:none;border-radius:5px;font-weight:bold}.details-box{background:#f7f9fb;padding:15px;border-radius:8px;margin-top:20px;border:1px solid #e1e5ea}.details-box p{margin:6px 0}.footer{text-align:center;font-size:12px;color:#888;margin-top:30px}</style></head><body><div class="container"><h2>Welcome to Kryptos HRMS</h2><p>Hello <strong>{{UserName}}</strong>,</p><p>Your temporary user account has been created. Below are login details:</p><div class="details-box"><p><strong>Employee Code:</strong> {{EmployeeCode}}</p><p><strong>Username:</strong> {{LoginUserName}}</p><p><strong>Password:</strong> {{Password}}</p></div><p><a href="{{LoginUrl}}" class="btn">Login to Portal</a></p><p>Please change your password after first login.</p><div class="footer">© {{CurrentYear}} Kryptos HRMS. All rights reserved.</div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (13, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'RegularizationPeriodReminder', 'Attendance Regularization Reminder - {{FromMonth}} {{FromYear}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><title>Regularization Period Reminder</title></head><body style="font-family:''Segoe UI'',Arial;background:#f5f5f5;margin:0;padding:0;"><table width="600" align="center" style="background:#fff;border-radius:6px;box-shadow:0 2px 5px rgba(0,0,0,.1);"><tr><td style="background:#f7941d;color:#fff;text-align:center;padding:14px 20px;font-size:18px;font-weight:600;">Attendance Regularization Reminder</td></tr><tr><td style="padding:22px;color:#333;font-size:14px;line-height:1.6;"><p>Dear Team,</p><p>This is a reminder to regularize your attendance for <strong>{{FromDate}} to {{ToDate}}</strong>.</p><p><strong>Please ensure these updates:</strong></p><ul><li>Missed punch-ins</li><li>Late arrivals / early departures</li><li>Pending leave requests</li></ul><p>Timely updates ensure correct payroll processing.</p><hr style="border:none;border-top:1px solid #eee;margin:16px 0;"/><p style="font-size:12px;color:#777;">Portal: <a href="{{PortalUrl}}" style="color:#004A9F;text-decoration:none;">{{PortalUrl}}</a></p></td></tr><tr><td style="background:#f5f5f5;text-align:center;font-size:12px;color:#888;padding:10px;">© 2025 Kryptos HRMS. All rights reserved.</td></tr></table></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (14, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'AssignShift', 'ShiftManagement', 'Assign Shift For Employees', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset=''UTF-8''><style>body{font-family:Arial,sans-serif;background-color:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#ffffff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,0.1)}h2{color:#003459}table{width:100%;border-collapse:collapse;margin-top:20px}th,td{padding:8px;border:1px solid #ddd;text-align:left}th{background-color:#003459;color:white}.footer{margin-top:30px;font-size:12px;color:#888888;text-align:center}</style></head><body><div class=''container''><h2>Shift Assignment Notification</h2><p>Hello <strong>{{UserName}}</strong>,</p><p>You have been assigned a new shift with the following details:</p>{{ShiftTable}}<p>Please contact your manager if you have any questions regarding this shift.</p><div class=''footer''>&copy; 2025 HRMS. All rights reserved.</div></div></body></html>', false, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (15, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'RequestShift', 'RequestShiftManagement', 'Shift Request - HRMS Portal', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8" />
<title>Shift Change Request Notification</title>
</head>
<body style="font-family:''Segoe UI'', Arial, sans-serif; background:#f5f5f5; margin:0; padding:0;">
<table width="100%" cellpadding="0" cellspacing="0" style="padding:20px;">
    <tr>
        <td align="center">
            <table width="600" cellpadding="0" cellspacing="0" 
                   style="background:#fff; border-radius:6px; box-shadow:0 2px 5px rgba(0,0,0,0.1);">
                
                <!-- HEADER -->
                <tr>
                    <td style="background:#003459; color:#fff; text-align:center; padding:12px; font-weight:600;">
                        Shift Change Request Notification
                    </td>
                </tr>

                <!-- BODY -->
                <tr>
                    <td style="padding:25px; color:#333; line-height:1.6;">
                        
                        <p>Hello <b>{{ManagerName}}</b>,</p>

                        <p>An employee has submitted a request to change their shift. Please find the details below:</p>

                        <p><b>Employee Name:</b> {{EmployeeName}}</p>

                        <ul style="padding-left:18px; margin:0;">
                            <li><b>Current Shift Date:</b> {{CurrentShiftDate}}</li>
                            <li><b>Current Shift Time:</b> {{CurrentShiftTime}}</li>
                            <li><b>Requested Shift Date:</b> {{RequestedShiftDate}}</li>
                            <li><b>Requested Shift Time:</b> {{RequestedShiftTime}}</li>
                        </ul>

                        <p>Please review and take action using the links below:</p>

                        <p>
                            <b>Approve:</b> 
                            <a href="{{ApproveUrl}}" 
                               style="color:#004A9F; text-decoration:none; font-weight:600;" 
                               target="_blank">
                               Click here to approve
                            </a>
                        </p>

                        <p>
                            <b>Reject:</b> 
                            <a href="{{RejectUrl}}" 
                               style="color:#D00000; text-decoration:none; font-weight:600;" 
                               target="_blank">
                               Click here to reject
                            </a>
                        </p>

                        <p style="margin-top:25px;">
                            Regards,<br/>
                            <b>Team Kryptos</b>
                        </p>
                    </td>
                </tr>

                <!-- FOOTER -->
                <tr>
                    <td style="text-align:center; font-size:12px; color:#888; padding:15px;">
                        © {{CurrentYear}} Kryptos HRMS. All rights reserved.
                    </td>
                </tr>

            </table>
        </td>
    </tr>
</table>
</body>
</html>
', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (16, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'ApplyRegularization', 'New Regularization Request', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8"/>
<title>Regularization Request Submitted</title>
</head>
<body style="font-family:''Segoe UI'',Arial,sans-serif;background:#f5f5f5;margin:0;padding:0">
<table width="100%" cellpadding="0" cellspacing="0" style="padding:20px">
    <tr>
        <td align="center">
            <table width="600" style="background:#fff;border-radius:6px;box-shadow:0 2px 5px rgba(0,0,0,0.1)">
                
                <!-- HEADER -->
                <tr>
                    <td style="background:#f7941d;color:#fff;text-align:center;padding:12px;font-weight:600">
                        New Regularization Request
                    </td>
                </tr>

                <!-- BODY -->
                <tr>
                    <td style="padding:25px">
                        <p>Hello <b>{{ManagerName}}</b>,</p>

                        <p>
                            <b>{{EmployeeName}}</b> has submitted a regularization request for 
                            <b>{{AttendanceDate}}</b>.
                        </p>

                        <p>
                            Please review the request in the HRMS portal: 
                            <a href="{{PortalUrl}}" 
                               style="color:#004A9F;text-decoration:none;font-weight:600" 
                               target="_blank">
                               HRMS Portal
                            </a>
                        </p>

                        <p>
                            Regards,<br/>
                            <b>Team Kryptos</b>
                        </p>
                    </td>
                </tr>

            </table>
        </td>
    </tr>
</table>
</body>
</html>
', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (17, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'WFHManagement', 'WFHRequestReview', 'Work from Home Request Pending Review', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, 'A work from home request has been submitted by {{EmployeeName}} for {{FromDate}} to {{ToDate}}.', true, 1, '2025-11-18 16:08:06.93752+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (18, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'WFHManagement', 'WFHResponse', 'Work from home Request {{WFHStatus}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, 'Your work from home request from {{FromDate}} to {{ToDate}} has been {{WFHStatus}}.', true, 1, '2025-11-18 16:08:55.80645+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (19, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'UserCreation', 'You have successfully Onboarded.', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html><html><head><meta charset=''UTF-8''><style>body{font-family:Arial,sans-serif;background-color:#f4f6f8;margin:0;padding:0}.container{max-width:600px;margin:20px auto;background:#ffffff;border-radius:8px;padding:30px;box-shadow:0 2px 6px rgba(0,0,0,0.1)}h2{color:#003459}.btn{display:inline-block;margin:20px 0;padding:12px 24px;background-color:#ff7f38;color:#ffffff!important;text-decoration:none;border-radius:5px;font-weight:bold}p{color:#333333;line-height:1.6}.info-box{background-color:#f4f6f8;border-left:4px solid #ff7f38;padding:15px;margin:20px 0;border-radius:5px}.info-box p{margin:5px 0;color:#333;font-size:15px}.footer{margin-top:30px;font-size:12px;color:#888888;text-align:center}</style></head><body><div class=''container''><h2>Welcome to Kryptos HRMS!</h2><p>Hello <strong>{userName}</strong>,</p><p>Your HRMS account has been successfully created. Please find your login credentials below:</p><div class=''info-box''><p><strong>Employee Code:</strong> {employeeCode}</p><p><strong>Email:</strong> {email}</p><p><strong>Temporary Password:</strong> {tempPassword}</p></div><p>Click the button below to log in and start using the HRMS portal. For security reasons, please change your password after your first login.</p><p><a href=''{loginUrl}'' class=''btn''>Login to HRMS</a></p><div class=''footer''>&copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.</div></div></body></html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (20, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'InterviewReschedule', 'Interview Scheduled - {CandidateName} (Round {InterviewRound}) - HRMS Support', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html>
<head>
<meta charset="UTF-8" />
<style>
    body { font-family: ''Segoe UI'', Arial; background: #f4f6f9; color: #333; }
    .card { max-width: 650px; margin: 30px auto; background: #fff; padding: 25px; 
            border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .header { background: #0052cc; padding: 15px; color: #fff; border-radius: 8px; text-align: center; }
    .details { background: #f1f4f8; padding: 15px; border-radius: 8px; margin: 20px 0; }
    .details p { margin: 6px 0; }
    a.link { color: #0052cc; font-weight: bold; }
    .footer { text-align: center; font-size: 12px; margin-top: 20px; color: #888; }
</style>
</head>

<body>
    <div class="card">
        <div class="header">
            <h2>Interview Scheduled</h2>
        </div>

        <p>Hello <b>{InterviewerName}</b>,</p>

        <p>
            You have been assigned as an interviewer for the following candidate:
            <b>{CandidateName}</b>.
        </p>

        <div class="details">
            <p><b>Round:</b> {InterviewRound}</p>
            <p><b>Mode:</b> {InterviewMode}</p>
            <p><b>Date:</b> {Date}</p>
            <p><b>Time:</b> {FromTime} - {ToTime}</p>
            <p><b>Meeting Link:</b> <a class="link" href="{MeetingLink}" target="_blank">{MeetingLink}</a></p>
        </div>

        <p>Please review the candidate’s profile and ensure your availability.</p>

        <p>Regards,<br><b>{CompanyName} Recruitment Team</b></p>

        <div class="footer">This is an automated email. Please do not reply.</div>
    </div>
</body>
</html>
', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (21, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'InterviewSchedule', 'Interview Schedule - HRMS Support', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang=''en''>
<head>
<meta charset=''UTF-8''>
<meta name=''viewport'' content=''width=device-width, initial-scale=1.0'' />
<style>
    body {{
        font-family: ''Segoe UI'', Tahoma, sans-serif;
        background-color: #f4f6f9;
        margin: 0;
        padding: 0;
        color: #333;
    }}
    .email-wrapper {{
        max-width: 650px;
        margin: 30px auto;
        background: #ffffff;
        border-radius: 8px;
        box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        overflow: hidden;
    }}
    .header {{
        background-color: #0052cc;
        color: #ffffff;
        padding: 18px 20px;
        text-align: center;
    }}
    .header h2 {{
        margin: 0;
        font-size: 22px;
        font-weight: 600;
    }}
    .content {{
        padding: 25px 30px;
        line-height: 1.6;
        font-size: 15px;
    }}
    .details-box {{
        background: #f1f4f8;
        padding: 18px 20px;
        border-radius: 6px;
        margin-top: 15px;
        margin-bottom: 20px;
    }}
    .details-box p {{
        margin: 6px 0;
        font-size: 14px;
    }}
    .footer {{
        background: #fafafa;
        text-align: center;
        padding: 15px 12px;
        font-size: 12px;
        color: #666;
        border-top: 1px solid #eee;
    }}
    .candidate-name {{
        font-size: 16px;
        font-weight: 600;
    }}
</style>
</head>

<body>
    <div class=''email-wrapper''>
        <div class=''header''>
            <h2>Interview Scheduled</h2>
        </div>

        <div class=''content''>
            <p>Hello <b>{InterviewerName}</b>,</p>

            <p>
                A new interview has been scheduled for candidate 
                <b class=''candidate-name''>{CandidateName}</b>.
            </p>

            <div class=''details-box''>
                <p><b>Round:</b> {InterviewRound}</p>
                <p><b>Interview Mode:</b> {InterviewMode}</p>
                <p><b>Date:</b> {Date}</p>
                <p><b>Time:</b> {FromTime} - {ToTime}</p>
                <p><b>Meeting Location:</b> In-person at office</p>
                <p><b>Meeting Link:</b> <a href=''{MeetingLink}'' target=''_blank''>Meeting Link</a></p>
            </div>

            <p>
                Please ensure your availability and review the candidate details before the scheduled interview.
            </p>

            <p>Regards,<br/><b>HRMS Recruitment Team</b></p>
        </div>

        <div class=''footer''>
            <p>This is an automated email. Please do not reply.</p>
        </div>
    </div>
</body>
</html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (22, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'InterviewScheduleReplaced', 'Interview Assignment Update - {CandidateName} (Round {InterviewRound}) - HRMS Support', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html>
<head>
<meta charset="UTF-8" />
<style>
    body { font-family: ''Segoe UI'', Arial; background: #fafafa; color: #333; }
    .card { max-width: 650px; margin: 30px auto; background: #fff; padding: 25px; 
            border-radius: 10px; box-shadow: 0 2px 6px rgba(0,0,0,0.06); }
    .header { background: #d9534f; padding: 15px; color: #fff; border-radius: 8px; text-align: center; }
    .details { background: #f8d7da; padding: 15px; border-radius: 8px; margin: 20px 0; }
    .details p { margin: 6px 0; }
    .footer { text-align: center; font-size: 12px; margin-top: 20px; color: #888; }
</style>
</head>

<body>
    <div class="card">
        <div class="header">
            <h2>Interviewer Reassignment Notification</h2>
        </div>

        <p>Hello <b>{InterviewerName}</b>,</p>

        <p>
            You have been <b>replaced</b> as the interviewer for the following candidate:
            <b>{CandidateName}</b>.
        </p>

        <div class="details">
            <p><b>Round:</b> {InterviewRound}</p>
            <p><b>Date:</b> {Date}</p>
            <p><b>Reason for Replacement:</b> {ReasonToEdit}</p>
        </div>

        <p>Thank you for your support and cooperation.</p>

        <p>Regards,<br><b>{CompanyName} Recruitment Team</b></p>

        <div class="footer">This is an automated email. Please do not reply.</div>
    </div>
</body>
</html>', true, 1, '2025-12-08 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (23, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'InterviewFeedback', 'Interview Feedback for the candidate {CandidateName} by {ManagerName}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0" />
<style>
    body {
        font-family: ''Segoe UI'', Tahoma, sans-serif;
        background-color: #f4f6f9;
        margin: 0;
        padding: 0;
        color: #333;
    }
    .email-wrapper {
        max-width: 650px;
        margin: 30px auto;
        background: #ffffff;
        border-radius: 8px;
        box-shadow: 0 2px 8px rgba(0,0,0,0.08);
        overflow: hidden;
    }
    .header {
        background-color: #0052cc;
        color: #ffffff;
        padding: 18px 20px;
        text-align: center;
    }
    .header h2 {
        margin: 0;
        font-size: 22px;
        font-weight: 600;
    }
    .content {
        padding: 25px 30px;
        line-height: 1.6;
        font-size: 15px;
    }
    .details-box {
        background: #f1f4f8;
        padding: 18px 20px;
        border-radius: 6px;
        margin-top: 15px;
        margin-bottom: 20px;
    }
    .details-box p {
        margin: 6px 0;
        font-size: 14px;
    }
    .footer {
        background: #fafafa;
        text-align: center;
        padding: 15px 12px;
        font-size: 12px;
        color: #666;
        border-top: 1px solid #eee;
    }
    .candidate-name {
        font-size: 16px;
        font-weight: 600;
    }
</style>
</head>

<body>
    <div class="email-wrapper">
        <div class="header">
            <h2>Interview Feedback Submitted</h2>
        </div>

        <div class="content">
            <p>Hello <b>{HRName}</b>,</p>

            <p>
                The interviewer has submitted feedback for the candidate 
                <b class="candidate-name">{CandidateName}</b>.
            </p>

            <div class="details-box">
                <p><b>Interview Round:</b> {InterviewRound}</p>
                <p><b>Interviewer:</b> {InterviewerName}</p>
                <p><b>Status:</b> {Status}</p>
                <p><b>Feedback Provided At:</b> {FeedbackDateTime}</p>
            </div>

            <p><b>Feedback Summary:</b></p>
            <div class="details-box">
                <p>{Feedback}</p>
            </div>

            <p>
                Please review the feedback and proceed with the next steps 
                in the recruitment process.
            </p>

            <p>Regards,<br/><b>HRMS Recruitment System</b></p>
        </div>

        <div class="footer">
            <p>This is an automated email. Please do not reply.</p>
        </div>
    </div>
</body>
</html>
', true, 1, '2025-12-23 23:14:19.20816+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (24, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'LeaveManagement', 'LeaveRequestReview', 'Review {{LeaveTypeShortCode}} Request from {{EmployeeName}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8"/>
<title>Review {{LeaveTypeShortCode}} Request</title>
</head>
<body style="font-family:''Segoe UI'',Arial,sans-serif;background:#f5f5f5;margin:0;padding:0">
<table width="100%" cellpadding="0" cellspacing="0" style="padding:20px">
    <tr>
        <td align="center">
            <table width="600" style="background:#fff;border-radius:6px;box-shadow:0 2px 5px rgba(0,0,0,0.1)">
                
                <!-- HEADER -->
                <tr>
                    <td style="background:#f7941d;color:#fff;text-align:center;padding:12px;font-weight:600">
                        Review {{LeaveTypeShortCode}} Leave Request
                    </td>
                </tr>

                <!-- BODY -->
                <tr>
                    <td style="padding:25px">
                        <p>Hello <b>{{ManagerName}}</b>,</p>

                        <p>
                            A <b>{{LeaveTypeName}}</b> leave request has been submitted by
                            <b>{{EmployeeName}}</b> for the period
                            <b>{{FromDate}}</b> to <b>{{ToDate}}</b>.
                        </p>

                        <p>
                            Please review the request in the HRMS portal:
                            <a href="{{PortalUrl}}" 
                               style="color:#004A9F;text-decoration:none;font-weight:600" 
                               target="_blank">
                               HRMS Portal
                            </a>
                        </p>

                        <p>
                            Regards,<br/>
                            <b>Team Kryptos</b>
                        </p>
                    </td>
                </tr>

            </table>
        </td>
    </tr>
</table>
</body>
</html>', true, 1, '2025-11-18 16:03:52.104156+05:30', NULL, NULL, 'HRMS Support');
INSERT INTO public."EmailConfiguration" VALUES (25, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'LeaveManagement', 'LeaveResponse', 'Your {{LeaveTypeShortCode}} Request - {{LeaveStatus}}', 'muralitharan.s@kryptosinfosys.com', NULL, NULL, NULL, '<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8"/>
<title> {{LeaveTypeName}} Request - {{LeaveStatus}}</title>
</head>
<body style="font-family:''Segoe UI'',Arial,sans-serif;background:#f5f5f5;margin:0;padding:0">
<table width="100%" cellpadding="0" cellspacing="0" style="padding:20px">
    <tr>
        <td align="center">
            <table width="600" style="background:#fff;border-radius:6px;box-shadow:0 2px 5px rgba(0,0,0,0.1)">
                
                <!-- HEADER -->
                <tr>
                    <td style="background:#f7941d;color:#fff;text-align:center;padding:12px;font-weight:600">
                        {{LeaveTypeName}} Request - {{LeaveStatus}}
                    </td>
                </tr>

                <!-- BODY -->
                <tr>
                    <td style="padding:25px">
                        <p>Hello <b>{{EmployeeName}}</b>,</p>
                            Your <b>{{LeaveTypeName}}</b> request from <b>{{FromDate}}</b> to <b>{{ToDate}}</b> has been <b>{{LeaveStatus}}</b>.
                        </p>

                        <p>
                            Please login to <a href="{{PortalUrl}}" 
                               style="color:#004A9F;text-decoration:none;font-weight:600" 
                               target="_blank">
                               HRMS Portal
                            </a>
                             to view the details.
                        </p>

                        <p>
                            Regards,<br/>
                            <b>Team Kryptos</b>
                        </p>
                    </td>
                </tr>

            </table>
        </td>
    </tr>
</table>
</body>
</html>', true, 1, '2025-11-18 16:06:41.595154+05:30', NULL, NULL, 'HRMS Support');


--
-- TOC entry 6750 (class 0 OID 85189)
-- Dependencies: 390
-- Data for Name: NotificationConfiguration; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (1, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'LanguageSkills', 'You received notification for language skill approval', 'You have received the language skill notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (2, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'LanguageSkills', 'You received notification for language skill approval', 'You have received the language skill notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (3, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'Membership', 'You received notification for membership approval', 'You have received the membership notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (4, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'Membership', 'You received notification for membership approval', 'You have received the membership notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (5, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'MembershipHRApprove', 'You received membership status change notification', 'You have received the membership notification from the HR.', 'VIEW_PROFILE', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (6, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'MembershipHRApprove', 'You received membership status change notification', 'You have received the membership notification from the HR.', 'VIEW_PROFILE', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (7, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'LanguageSkillsHRApprove', 'You received language skill status change notification', 'You have received the language skill notification from the HR.', 'VIEW_PROFILE', true, 1, CURRENT_TIMESTAMP, NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (8, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'LanguageSkillsHRApprove', 'You received language skill status change notification', 'You have received the language skill notification from the HR.', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (9, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeFamily', 'You received notification for Approval', 'You have received the EmployeeFamily Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (10, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'FamilyDetailsHrApproval', 'You received notification for Approval', 'You have received the EmployeeFamily Notification from the HR.', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (11, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeOtherCourse', 'You received notification for Approval', 'You have received the EmployeeOther Course Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (12, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeOtherCourseApproval', 'You received notification for Approval', 'You have received the EmployeeOther course Notification from the HR.', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (13, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeQualification', 'You received notification for Approval', 'You have received the Employee Qualification Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (14, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeQualificationApproval', 'You received notification for Approval', 'You have received the Employee Qualification Notification from the HR.', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (15, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'PreviousEmployment', 'You received notification for Approval', 'You have received the Previous Employement Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (16, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'PreviousEmploymentApproval', 'You received notification for Approval', 'You have received the Previous Employement Notification from the HR.', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (17, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'CanidateScreening', 'CanidateApprove', 'You have received Approval Notification', 'Your Candidate has been approved by the Manager', 'RECRUITMENT_CANDIDATE_SCREENING', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (18, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'CertificationCourse', 'Certification Course Approval notification.', 'You have received the CertificationCourse Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (19, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', NULL, 'WFHManagement', 'WFHRequestReview', 'Work From Home Request Pending Review', 'A work from home request has been submitted by {{EmployeeName}} for {{FromDate}} to {{ToDate}}.', 'APPROVE_WFH_REQUEST', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (20, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', NULL, 'WFHManagement', 'WFHResponse', 'Work from home Request {{WFHStatus}}', 'Your work from home request from {{FromDate}} to {{ToDate}} has been {{WFHStatus}}.', 'LEAVE_WORK_FROM_HOME', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (21, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', NULL, 'LeaveManagement', 'LeaveRequestReview', 'Leave Request Pending Review', 'A {{LeaveTypeName}} leave request has been submitted by {{EmployeeName}} for {{FromDate}} to {{ToDate}}.', 'LEAVE_DETAILS_VIEW', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (22, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Events', 'Greetings', 'You received Greetings notification', 'You have received the Events Notification', 'HOME_WHATS_NEW', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (23, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'CertificationCourseHrApprove', 'Certification Course status change notification.', 'You have received the CertificationCourse Notification', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (24, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagerment', 'CoreSkillHrApprove', ' Core Skill status change notification.', 'You have received the CoreSkills Notification', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (25, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'CoreSkill', 'Core Skill Approval notification.', 'You have received the CoreSkill Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (26, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeAchievement', 'Employee Achievement Approval notification.', 'You have received the EmployeeAchievement Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (27, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeAchievementHrApprove', 'Employee Achievement status change notification.', 'You have received the EmployeeAchievement Notification', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (28, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeBankInfo', 'Employee BankInfo Approval notification.', 'You have received the EmployeeBankInfo Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (29, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'MRF', 'MRFApproval', 'You have received MRF Approval Notification', 'You have received MRF Approval Request.', 'APPROVE_MRF', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (30, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', NULL, 'LeaveManagement', 'LeaveResponse', 'Leave Request {{LeaveStatus}}', 'Your {{LeaveTypeName}} leave request from {{FromDate}} to {{ToDate}} has been {{LeaveStatus}}.', 'LEAVE_APPLICATION_VIEW', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (31, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeBankInfoHrApprove', 'Employee BankInfo status change notification.', 'You have received the EmployeeBankInfo Notification', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (32, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeReference', 'Employee Reference Approval notification.', 'You have received the EmployeeReference Notification from the User.', 'WORKFORCE_PENDING_APPROVALS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (33, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'UserManagement', 'EmployeeReferenceHrApprove', 'Employee Reference status change notification.', 'You have received the EmployeeReference Notification', 'VIEW_PROFILE', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (34, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'CompOffReview', 'Your Comp-Off Request has been Updated', 'Your Comp-Off request status has been updated by your reporting manager.', 'VIEW_COMP_OFF', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (35, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'CompOffRequest', 'New Comp-Off Request Submitted', '{{EmployeeName}} has submitted a Comp-Off request for {{CompOffDate}}.', 'APPROVE_COMP_OFF', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (36, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'RegularizationReview', 'Regularization {{Status}}', 'Your regularization for {{AttendanceDate}} has been {{Status}}.', 'REGULARIZATION_VIEW', true, 1, '2025-12-10 14:20:59.813057+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (37, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Attendance', 'ApplyRegularization', 'Regularization Request Pending Review', 'A regularization request has been submitted by {{EmployeeName}} for {{AttendanceDate}}.', 'APPROVE_REGULARIZATION_REQUEST', true, 1, '2025-12-10 14:20:59.813057+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (38, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'MRF', 'MRFHRApproval', 'You have received MRF Approval Notification', 'CEO has been approved and waiting for your MRF Approval', 'RECRUITMENT_ASSIGN_MRF', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (39, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Talent Acquistion', 'HRAllocation', 'MRF has been Assigned.', 'MRF has been assigned Kindly add the candidates.', 'RECRUITMENT_MRF_ASSIGNMENTS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (40, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'MRF', 'HRAllocations', 'You have been assigned to create candidate for MRF', 'You have been assigned to create candidate for MRF', 'RECRUITMENT_MRF_ASSIGNMENTS', true, 1, '2025-12-08 23:01:43.948064+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (41, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'CandidateScreening', 'CandidateCreate', 'You have created new candidate', 'A candidate has been created by the manager', 'CANDIDATE_SCREENING', true, 1, '2025-12-07 15:55:11.071405+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (42, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'InterviewSchedule', 'You received interview schedule notification', 'You received interview schedule notification', 'SCHEDULED_INTERVIEW', true, 1, '2025-11-03 15:55:11.071405+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (43, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'Interview', 'RecruitmentCandidate', 'You received selected candidate notification', 'You have received a notification regarding the approval of a candidate for recruitment.', 'RECRUITMENT_CANDIDATE_SCREENING', true, 1, '2025-11-03 15:55:11.071405+05:30', NULL, NULL);
INSERT INTO public."NotificationConfiguration" OVERRIDING SYSTEM VALUE VALUES (44, 'b875bb95-e2c6-4415-bdd0-da6d8b659123', 1, 'RequestShift', 'RequestShiftManagement', 'You have Request Notification received for the Shift Change ', 'You have Request Notification received for the Shift Change', 'APPROVE_ROSTER_REQUEST', true, 1, '2025-12-08 23:01:43.948064+05:30', 1, '2025-12-23 10:54:34.060913+05:30');


----------------------------------------------------------
-- END OF EMAIL & NOTIFICATION CONFIG MASTERS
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
        RAISE WARNING '02 DATA SEEDING FAILED';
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
    RAISE NOTICE '02 DATA SEEDING SUCCESSFUL';
    RAISE NOTICE '========================================';
    RAISE NOTICE 'Transaction committed successfully';
    RAISE NOTICE 'All changes have been applied to the database';
    RAISE NOTICE 'Completion Timestamp: %', NOW();
    RAISE NOTICE '========================================';
END $$;
