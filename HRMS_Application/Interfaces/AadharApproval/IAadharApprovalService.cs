using HRMS_Domain.Models.DTOs.API;
using HRMS_Domain.Models.DTOs.API.GenerateOTP;
using HRMS_Domain.Models.DTOs.API.OTPVerify;
using HRMS_Domain.Utilities.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AadharApproval
{
    public interface IAadharApprovalService
    {
        Task<ApiResponse<AuthenticateResponse>> AuthenticateAsync(CancellationToken ct);
        Task<ApiResponse<OTPResponse>> GenerateOTP(string aadharNumber, CancellationToken ct);
        Task<ApiResponse<OTPVerifyResponse>> VerifyOTP(string referenceId, string otp, CancellationToken ct);
    }
}
