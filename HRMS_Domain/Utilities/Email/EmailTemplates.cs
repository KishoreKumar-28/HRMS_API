using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Email
{
    public static class EmailTemplates
    {
        public static string BuildReimbursementApprovalEmail(string managerName, string employeeName, string reimbursementAmount, string reimbursementReason, string approvalUrl)
        {
            return $@"
    <!DOCTYPE html>
    <html>
    <head>
      <meta charset='UTF-8'>
      <style>
        body {{
          font-family: Arial, sans-serif;
          background-color: #f4f6f8;
          margin: 0;
          padding: 0;
        }}
        .container {{
          max-width: 600px;
          margin: 20px auto;
          background: #ffffff;
          border-radius: 8px;
          padding: 30px;
          box-shadow: 0 2px 6px rgba(0,0,0,0.1);
        }}
        h2 {{
          color: #003459;
        }}
        .btn {{
          display: inline-block;
          margin: 20px 0;
          padding: 12px 24px;
          background-color: #ff7f38;
          color: #ffffff !important;
          text-decoration: none;
          border-radius: 5px;
          font-weight: bold;
        }}
        p {{
          color: #333333;
          line-height: 1.6;
        }}
        .footer {{
          margin-top: 30px;
          font-size: 12px;
          color: #888888;
          text-align: center;
        }}
      </style>
    </head>
    <body>
      <div class='container'>
        <h2>Reimbursement Approval Request</h2>
        <p>Hello <strong>{managerName}</strong>,</p>
        <p>Employee <strong>{employeeName}</strong> has submitted a reimbursement request with the following details:</p>
        <p><strong>Amount:</strong> ${reimbursementAmount}<br/>
           <strong>Reason:</strong> {reimbursementReason}</p>
        <p>Please review and take action:</p>
        <p><a href='{approvalUrl}' class='btn'>Review & Approve/Reject</a></p>
        <div class='footer'>
          &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
        </div>
      </div>
    </body>
    </html>";
        }
        
        public static string BuildKraDecisionEmail(
    string employeeName,
    string managerName,
    string goalTitle,
    string decision,
    string remarks)
        {
            string color = decision.Equals("approved", StringComparison.OrdinalIgnoreCase)
                ? "#28a745"  // Green
                : "#dc3545"; // Red

            string decisionUpper = decision.Equals("approved", StringComparison.OrdinalIgnoreCase)
                ? "APPROVED"
                : "REJECTED";

            return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <style>
    body {{
      font-family: 'Segoe UI', Arial, sans-serif;
      background-color: #f8f9fa;
      margin: 0;
      padding: 0;
    }}
    .container {{
      max-width: 600px;
      margin: 30px auto;
      background: #ffffff;
      border-radius: 10px;
      padding: 25px 30px;
      box-shadow: 0 4px 10px rgba(0,0,0,0.1);
    }}
    h2 {{
      color: {color};
      font-size: 22px;
      margin-bottom: 10px;
    }}
    p {{
      color: #333333;
      font-size: 15px;
      line-height: 1.6;
    }}
    strong {{
      color: #000;
    }}
    .remarks {{
      background-color: #f4f4f4;
      padding: 10px;
      border-left: 4px solid {color};
      margin-top: 10px;
      border-radius: 4px;
      color: #444;
    }}
    .footer {{
      margin-top: 30px;
      font-size: 12px;
      color: #888888;
      text-align: center;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <h2>Goal {decisionUpper}</h2>
    <p>Hi <strong>{employeeName}</strong>,</p>
    <p>Your submitted goal titled <strong>{goalTitle}</strong> has been 
       <strong style='color:{color};'>{decision}</strong> by your reporting manager 
       <strong>{managerName}</strong>.</p>

    <div class='remarks'>
      <strong>Remarks:</strong> {(!string.IsNullOrWhiteSpace(remarks) ? remarks : "No additional remarks.")}
    </div>

    <p style='margin-top:20px;'>Please log in to the HRMS portal to review your goal details.</p>
    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }


        public static string BuildAppointmentLetterEmail(
    string candidateName,
    string jobTitle,
    string joiningDate,
    string appointmentStatus,
    string issuedDate,
    string hrName,
    int tempUserId,
    string portalUrl)
        {
            // Status color coding
            string statusColor = appointmentStatus.ToLower() switch
            {
                "issued" => "#2e7d32",       // Green
                "accepted" => "#1e88e5",     // Blue
                "rejected" or "withdrawn" => "#d32f2f", // Red
                _ => "#003459"               // Default blue
            };

            return $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <style>
    body {{
      font-family: Arial, sans-serif;
      background-color: #f4f6f8;
      margin: 0;
      padding: 0;
    }}
    .container {{
      max-width: 600px;
      margin: 20px auto;
      background: #ffffff;
      border-radius: 8px;
      padding: 30px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
    }}
    h2 {{
      color: #003459;
      margin-bottom: 10px;
    }}
    .status-box {{
      background-color: #f4f6f8;
      border-left: 5px solid {statusColor};
      padding: 15px;
      margin: 20px 0;
      border-radius: 5px;
    }}
    .status-box p {{
      margin: 6px 0;
      font-size: 15px;
      color: #333;
    }}
    .status-label {{
      font-weight: bold;
      color: {statusColor};
    }}
    .btn {{
      display: inline-block;
      margin: 15px 10px 0 0;
      padding: 12px 24px;
      background-color: #003459;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 5px;
      font-weight: bold;
    }}
    p {{
      color: #333333;
      line-height: 1.6;
    }}
    .footer {{
      margin-top: 30px;
      font-size: 12px;
      color: #888888;
      text-align: center;
    }}
    .accept-btn {{
      background-color: #28a745;
    }}
    .reject-btn {{
      background-color: #d32f2f;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <h2>Appointment Letter Notification</h2>

    <p>Hello <strong>{candidateName}</strong>,</p>
    <p>Your appointment letter has been generated. Kindly review the details below:</p>

    <div class='status-box'>
      <p><strong>Candidate Name:</strong> {candidateName}</p>
      <p><strong>Job Title:</strong> {jobTitle}</p>
      <p><strong>Joining Date:</strong> {joiningDate}</p>
      <p><strong>Appointment Status:</strong> <span class='status-label'>{appointmentStatus}</span></p>
      <p><strong>Issued Date:</strong> {issuedDate}</p>
      <p><strong>Issued By:</strong> {hrName}</p>
    </div>

    <p>Please download and review your appointment letter using the link below. You may also visit the HRMS portal for additional documentation and onboarding steps.</p>

    <a href='{portalUrl}appointment-approval?uid={tempUserId}&status=accept' class='accept-btn'>Accept Appointment</a>
    <a href='{portalUrl}appointment-approval?uid={tempUserId}&status=reject' class='reject-btn'>Reject Appointment</a>

    <a href='{portalUrl}' class='btn'>Open HRMS Portal</a>

    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }

    }
}
