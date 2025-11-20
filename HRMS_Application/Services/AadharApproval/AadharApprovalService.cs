using HRMS_Application.Interfaces.AadharApproval;
using HRMS_Domain.Models.DTOs.API;
using HRMS_Domain.Models.DTOs.API.GenerateOTP;
using HRMS_Domain.Models.DTOs.API.OTPVerify;
using HRMS_Domain.Utilities.API;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AadharApproval;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.AadharApproval
{
    public class AadharApprovalService: IAadharApprovalService
    {
        private readonly IConfiguration _configuration;
        private readonly ApiClientHelper _apiClientHelper;
        private readonly CurrentUserAccessor _currentUserAccessor;
        private readonly IAadharApproval _aadharApproval;
        public AadharApprovalService(IConfiguration configuration,ApiClientHelper apiClientHelper,CurrentUserAccessor currentUserAccessor,IAadharApproval aadharApproval) 
        {
            _configuration=configuration;
            _apiClientHelper = apiClientHelper;
            _currentUserAccessor = currentUserAccessor;
            _aadharApproval = aadharApproval;
        }

        public async Task<ApiResponse<AuthenticateResponse>> AuthenticateAsync(CancellationToken ct)
        {
            string baseUrl = _configuration.GetValue<string>("AadharAPI:BaseUrl") ?? throw new ArgumentNullException("AadharApproval BaseUrl is not configured.");
            string url = baseUrl+"authenticate";
            string apiKey = _configuration.GetValue<string>("AadharAPI:APIKey") ?? throw new ArgumentNullException("AadharApproval APIKey is not configured.");
            string apiSecret = _configuration.GetValue<string>("AadharAPI:APISecret") ?? throw new ArgumentNullException("AadharApproval APISecret is not configured.");
            string apiVersion = _configuration.GetValue<string>("AadharAPI:APIVersion") ?? throw new ArgumentNullException("AadharApproval APIVersion is not configured.");
            var headers = new Dictionary<string, string>
            {
                { "x-api-key", apiKey },
                { "x-api-secret", apiSecret },
                { "x-api-version", apiVersion }
            };

            var response = await _apiClientHelper.SendRequestAsync<AuthenticateResponse>(
                url,
                HttpMethod.Post,
                null,
                headers,
                ct
            );
            return response;
        }

        public async Task<ApiResponse<OTPResponse>> GenerateOTP(string aadharNumber,CancellationToken ct)
        {
            Guid companyId = _currentUserAccessor.CompanyId();
            bool isValid = aadharNumber.Length == 12 && aadharNumber.All(char.IsDigit);
            if(!isValid)
                throw new ArgumentException("Invalid Aadhar Number. It must be a 12-digit numeric string.");
            var existingRecord = await _aadharApproval.CheckAadharExists(aadharNumber, companyId,ct);
            if(existingRecord != null)
            {
                throw new InvalidOperationException("Aadhar Number already exists in the system.");
            }
            string baseUrl = _configuration.GetValue<string>("AadharAPI:BaseUrl") ?? throw new ArgumentNullException("AadharApproval BaseUrl is not configured.");
            string url = baseUrl + "authenticate";
            string apiKey = _configuration.GetValue<string>("AadharAPI:APIKey") ?? throw new ArgumentNullException("AadharApproval APIKey is not configured.");
            string apiSecret = _configuration.GetValue<string>("AadharAPI:APISecret") ?? throw new ArgumentNullException("AadharApproval APISecret is not configured.");
            string apiVersion = _configuration.GetValue<string>("AadharAPI:APIVersion") ?? throw new ArgumentNullException("AadharApproval APIVersion is not configured.");
            var headers = new Dictionary<string, string>
            {
                { "x-api-key", apiKey },
                { "x-api-secret", apiSecret },
                { "x-api-version", apiVersion }
            };

            var response = await _apiClientHelper.SendRequestAsync<AuthenticateResponse>(
                url,
                HttpMethod.Post,
                null,
                headers,
                ct
            );
          
                string apiEntity = _configuration.GetValue<string>("AadharAPI:OTPEntity") ?? throw new ArgumentNullException("AadharApproval OTPEntity is not configured.");
              
                var requestBody = new AadhaarOtpRequest
                {
                    Entity = apiEntity,
                    AadhaarNumber = aadharNumber,
                    Consent = "y",
                    Reason = "KYC"
                };
               
                string otpUrl = baseUrl + "kyc/aadhaar/okyc/otp";
                var otpHeaders = new Dictionary<string, string>
            {
                { "x-api-key", apiKey },
                { "x-api-version", apiVersion },
                { "Authorization", response.Data.access_token }
            };
            //var result = await _apiClientHelper.SendRequestAsync<OTPResponse>(
            //    otpUrl,
            //    HttpMethod.Post,
            //    requestBody,
            //    otpHeaders,
            //    ct
            //);

            ApiResponse<OTPResponse> result = null;
            const int maxAttempts = 5;
            const int delayBetweenAttemptsMs = 500; // adjust or remove as needed

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                ct.ThrowIfCancellationRequested();

                result = await _apiClientHelper.SendRequestAsync<OTPResponse>(
                    otpUrl,
                    HttpMethod.Post,
                    requestBody,
                    otpHeaders,
                    ct
                );

                // If result or data is null, we treat it as unsuccessful and retry
                if (result?.Data != null && result.Data.data.reference_id > 0)
                {
                    // success — return immediately
                    return result;
                }

                // If this was the last attempt, break and return the latest result
                if (attempt == maxAttempts)
                    return result;

                // Optional: small delay before retrying (honoring cancellation)
                try
                {
                    await Task.Delay(delayBetweenAttemptsMs, ct);
                }
                catch (OperationCanceledException)
                {
                    // Cancellation requested while waiting; propagate
                    throw;
                }
            }


            return result;
            
        }

        public async Task<ApiResponse<OTPVerifyResponse>> VerifyOTP(string referenceId,string otp, CancellationToken ct)
        {
            
            string baseUrl = _configuration.GetValue<string>("AadharAPI:BaseUrl") ?? throw new ArgumentNullException("AadharApproval BaseUrl is not configured.");
            string url = baseUrl + "authenticate";
            string apiKey = _configuration.GetValue<string>("AadharAPI:APIKey") ?? throw new ArgumentNullException("AadharApproval APIKey is not configured.");
            string apiSecret = _configuration.GetValue<string>("AadharAPI:APISecret") ?? throw new ArgumentNullException("AadharApproval APISecret is not configured.");
            string apiVersion = _configuration.GetValue<string>("AadharAPI:APIVersion") ?? throw new ArgumentNullException("AadharApproval APIVersion is not configured.");
            var headers = new Dictionary<string, string>
            {
                { "x-api-key", apiKey },
                { "x-api-secret", apiSecret },
                { "x-api-version", apiVersion }
            };

            var response = await _apiClientHelper.SendRequestAsync<AuthenticateResponse>(
                url,
                HttpMethod.Post,
                null,
                headers,
                ct
            );

            string apiEntity = _configuration.GetValue<string>("AadharAPI:KYCEntity") ?? throw new ArgumentNullException("AadharApproval OTPEntity is not configured.");

            var requestBody = new AadhaarOtpVerifyRequest
            {
                Entity = apiEntity,
                ReferenceId= referenceId,
                OTP = otp
            };

            string otpUrl = baseUrl + "kyc/aadhaar/okyc/otp/verify";
            var otpHeaders = new Dictionary<string, string>
            {
                { "x-api-key", apiKey },
                { "x-api-version", apiVersion },
                { "Authorization", response.Data.access_token }
            };
            var result = await _apiClientHelper.SendRequestAsync<OTPVerifyResponse>(
                otpUrl,
                HttpMethod.Post,
                requestBody,
                otpHeaders,
                ct
            );
            return result;

        }
    }
}
