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
    }
}
