namespace FriendlyServerlessApi.Validation
{
    public class ValidationResult
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public PorukaID? MessageId { get; set; }

        public static ValidationResult Fail(PorukaID messageId, string message) //(string message)
            => new ValidationResult { IsSuccess = false, MessageId = messageId, Message = message };

        public static ValidationResult Success()
            => new ValidationResult { IsSuccess = true };
    }
}
