using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Email
{
    public static class EmailTemplates
    {
        public static string BuildPasswordResetEmail(string userName, string resetUrl, int expiryHours)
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
    <h2>Password Reset Request</h2>
    <p>Hello <strong>{userName}</strong>,</p>
    <p>We received a request to reset your HRMS account password. Please click the button below to proceed:</p>
    <p><a href='{resetUrl}' class='btn'>Reset My Password</a></p>
    <p>This link will expire in <strong>{expiryHours} hour(s)</strong>. If you did not request a password reset, you can safely ignore this email.</p>
    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }

        public static string BuildLeaveApprovalRequestEmail(string managerName, string employeeName, string leaveType, string leaveDates, string approvalUrl)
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
                        <h2>Leave Approval Request</h2>
                        <p>Hello <strong>{managerName}</strong>,</p>
                        <p>Employee <strong>{employeeName}</strong> has requested leave:</p>
                        <p><strong>Type:</strong> {leaveType}<br/>
                           <strong>Dates:</strong> {leaveDates}</p>
                        <p>Please review and take action:</p>
                        <p><a href='{approvalUrl}' class='btn'>Review & Approve/Reject</a></p>
                        <div class='footer'>
                          &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
                        </div>
                      </div>
                    </body>
                    </html>";
        }

        public static string BuildLeaveApprovedEmail(string employeeName, string leaveType, string leaveDates)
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
                            <h2>Your Leave Has Been Approved</h2>
                            <p>Hello <strong>{employeeName}</strong>,</p>
                            <p>Your leave request for <strong>{leaveType}</strong> ({leaveDates}) has been <span style='color:green;font-weight:bold;'>approved</span> by your manager.</p>
                            <p>Enjoy your time off!</p>
                            <div class='footer'>
                              &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
                            </div>
                          </div>
                        </body>
                        </html>";
        }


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
        

        public static string BuildShiftAssignmentEmail(string userName, string shiftName, List<DateOnly> shiftDate)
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
    <h2>Shift Assignment Notification</h2>
    <p>Hello <strong>{userName}</strong>,</p>
    <p>You have been assigned a new shift with the following details:</p>
    <ul>
      <li><strong>Date:</strong> {shiftDate}</li>
      <li><strong>Shift:</strong> {shiftName}</li>
    </ul>
    <p>Please contact your manager if you have any questions regarding this shift.</p>
    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }
        public static string BuildUserCreationEmail(string userName, string employeeCode, string email, string tempPassword, string loginUrl)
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
    .info-box {{
      background-color: #f4f6f8;
      border-left: 4px solid #ff7f38;
      padding: 15px;
      margin: 20px 0;
      border-radius: 5px;
    }}
    .info-box p {{
      margin: 5px 0;
      color: #333;
      font-size: 15px;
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
    <h2>Welcome to Kryptos HRMS!</h2>
    <p>Hello <strong>{userName}</strong>,</p>
    <p>Your HRMS account has been successfully created. Please find your login credentials below:</p>

    <div class='info-box'>
      <p><strong>Employee Code:</strong> {employeeCode}</p>
      <p><strong>Email:</strong> {email}</p>
      <p><strong>Temporary Password:</strong> {tempPassword}</p>
    </div>

    <p>Click the button below to log in and start using the HRMS portal. For security reasons, please change your password after your first login.</p>

    <p><a href='{loginUrl}' class='btn'>Login to HRMS</a></p>

    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }

        public static string BuildKraSubmissionEmail(
    string managerName,
    string employeeName,
    string designation,
    string kraTitle,
    string description,
    decimal weightage,
    string approveUrl,
    string rejectUrl)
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
    p {{
      color: #333333;
      line-height: 1.6;
    }}
    .btn {{
      display: inline-block;
      margin: 10px 5px;
      padding: 12px 24px;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 5px;
      font-weight: bold;
    }}
    .approve {{
      background-color: #28a745;
    }}
    .reject {{
      background-color: #dc3545;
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
    <h2>New Goal KRA Submitted</h2>
    <p>Hello <strong>{managerName}</strong>,</p>
    <p><strong>{employeeName}</strong> ({designation}) has submitted a new KRA for your review:</p>
    <ul>
      <li><strong>Title:</strong> {kraTitle}</li>
      <li><strong>Description:</strong> {description}</li>
      <li><strong>Weightage:</strong> {weightage}%</li>
    </ul>
    <p>Please review and take action:</p>
    <p>
      <a href='{approveUrl}' class='btn approve'>Approve</a>
      <a href='{rejectUrl}' class='btn reject'>Reject</a>
    </p>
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

        //Talent Acquistion
        public static string BuildMrfApprovalEmail(
              string mrfNumber,
              string positionName,
              int noOfPositions,
              string currency,
              string location,
              string qualification,
              string keyRequirements,
              string jobDescription,
              DateTime? requiredBy,
              int requestedBy,
              string approveUrl,
              string rejectUrl)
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
    h3 {{
        color: #003459;
    }}
    p, li {{
        color: #333333;
        line-height: 1.6;
    }}
    a.button {{
        padding: 10px 20px;
        color: white;
        text-decoration: none;
        border-radius: 5px;
        display: inline-block;
        margin: 5px;
    }}
    a.approve {{
        background-color: #28a745;
    }}
    a.reject {{
        background-color: #dc3545;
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
    <h3>New MRF Request for Approval</h3>
    <p><b>MRF Number:</b> {mrfNumber}</p>
    <p><b>Position:</b> {positionName}</p>
    <p><b>No. of Positions:</b> {noOfPositions}</p>
  </div>
</body>
</html>";
        }

        public static string BuildEmployeeDocumentsUploadedEmail(string hrName, string employeeName, string employeeCode, string uploadedBy, string portalUrl)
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
    .info-box {{
      background-color: #f4f6f8;
      border-left: 4px solid #ff7f38;
      padding: 15px;
      margin: 20px 0;
      border-radius: 5px;
    }}
    .info-box p {{
      margin: 5px 0;
      color: #333;
      font-size: 15px;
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
    <h2>Employee Document Upload Notification</h2>
    <p>Hello <strong>{hrName}</strong>,</p>
    <p>This is to inform you that employee documents have been successfully uploaded to the HRMS portal.</p>

    <div class='info-box'>
      <p><strong>Employee Name:</strong> {employeeName}</p>
      <p><strong>Employee Code:</strong> {employeeCode}</p>
      <p><strong>Uploaded By:</strong> {uploadedBy}</p>
    </div>

    <p>You can review and verify the uploaded documents using the link below:</p>

    <p><a href='{portalUrl}' class='btn'>Open HRMS Portal</a></p>

    <p>Kindly ensure that all submitted documents are validated and marked as verified in the system.</p>

    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }

        public static string BuildEmployeeDocumentStatusEmail(
    string employeeName,
    string employeeCode,
    string status,
    string comments,
    string hrName,
    string portalUrl)
        {
            // Status color coding
            string statusColor = status.ToLower() switch
            {
                "approved" => "#2e7d32",     // Green
                "rejected" => "#d32f2f",     // Red
                "hold" or "on hold" => "#f9a825", // Yellow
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
      margin: 20px 0;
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
  </style>
</head>
<body>
  <div class='container'>
    <h2>Document Status Update</h2>

    <p>Hello <strong>{employeeName}</strong>,</p>
    <p>The status of your submitted document has been updated. Please review the details below:</p>

    <div class='status-box'>
      <p><strong>Employee Name:</strong> {employeeName}</p>
      <p><strong>Employee Code:</strong> {employeeCode}</p>
      <p><strong>Status:</strong> <span class='status-label'>{status}</span></p>
      <p><strong>Comments:</strong> {comments}</p>
      <p><strong>Reviewed By:</strong> {hrName}</p>
    </div>

    <p>You may log in to the portal to view or re-upload the document if required.</p>

    <a href='{portalUrl}' class='btn'>Open HRMS Portal</a>

    <div class='footer'>
      &copy; {DateTime.UtcNow.Year} Kryptos HRMS. All rights reserved.
    </div>
  </div>
</body>
</html>";
        }

        public static string BuildOfferLetterEmail(
    string candidateName,
    string jobTitle,
    string offerStatus,
    string issuedDate,
    string validTillDate,
    string hrName,
    int tempUserId,string portalUrl,string doj)
        {
            // Status color coding
            string statusColor = offerStatus.ToLower() switch
            {
                "released" => "#2e7d32",      // Green
                "accepted" => "#1e88e5",      // Blue
                "withdrawn" or "rejected" => "#d32f2f",  // Red
                _ => "#003459"                // Default blue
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
      display: inline-block;
      margin: 15px 10px 0 0;
      padding: 12px 24px;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 5px;
      font-weight: bold;
      background-color: #28a745;
    }}
    .reject-btn {{
      display: inline-block;
      margin: 15px 10px 0 0;
      padding: 12px 24px;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 5px;
      font-weight: bold;
      background-color: #d32f2f;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <h2>Offer Letter Notification</h2>

    <p>Hello <strong>{candidateName}</strong>,</p>
    <p>We are pleased to inform you that your offer letter has been generated. Please review the details below:</p>

    <div class='status-box'>
      <p><strong>Candidate Name:</strong> {candidateName}</p>
      <p><strong>Job Title:</strong> {jobTitle}</p>
      <p><strong>Offer Status:</strong> <span class='status-label'>{offerStatus}</span></p>
      <p><strong>Issued Date:</strong> {issuedDate}</p>
      <p><strong>Valid Till:</strong> {validTillDate}</p>
      <p><strong>Issued By:</strong> {hrName}</p>
    </div>

    <p>You may download your offer letter using the link below. Additionally, you can access the HRMS portal for further steps.</p>
    <a href='{portalUrl}offer-approval?uid={tempUserId}&status=approve&doj={doj}&positionName={jobTitle}&candidateName={candidateName}' class='accept-btn'>Accept Offer</a>
    <a href='{portalUrl}offer-approval?uid={tempUserId}&status=reject&doj={doj}&positionName={jobTitle}&candidateName={candidateName}' class='reject-btn'>Reject Offer</a>
    
    <a href='{portalUrl}' class='btn'>Open HRMS Portal</a>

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
