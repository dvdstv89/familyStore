namespace Shared.Exceptions
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public List<string> Errors { get; }

        public ApiException(int statusCode, string message, List<string> errors, string? reasonPhrase = null)
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors;
        }

        public ApiException(int statusCode, string message)
            : this(statusCode, message, new List<string>())
        {
        }
    }
}
