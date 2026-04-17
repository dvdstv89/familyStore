namespace Shared.Exceptions
{
    public class ValidationException : AppException
    {
        public List<string> Errors { get; set; }

        public ValidationException(string message, List<string>? errors = null)
            : base(message)
        {
            Errors = errors ?? new List<string>();
        }
    }
}
