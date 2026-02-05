namespace HRMS_Domain.Utilities.CustomException
{
    public class EmailSendFailedException : Exception
    {
        public int? StatusCode { get; }
        public string? ResponseBody { get; }

        public EmailSendFailedException(string message, int? statusCode = null, string? responseBody = null)
            : base(message)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }
    }
}
