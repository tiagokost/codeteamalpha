namespace Codeteam.Domain.Services.Base
{
    public class ValidationMessage
    {
        public ValidationMessage(string message)
        {
            this.Message = message;
        }

        public string Message { get; set; }

        public static implicit operator string(ValidationMessage validationMessage) => validationMessage.Message;
        public static implicit operator ValidationMessage(string message) => new ValidationMessage(message);

        public override bool Equals(object obj)
        {
            var type = obj != null ? obj.GetType() : null;
            if (type == null) return false;
            if (type == typeof(string))
                return (this.Message.Equals(obj.ToString()));
            if (type == typeof(ValidationMessage))
                return (this.Message == ((ValidationMessage)obj).Message);
            return false;

        }

        public override int GetHashCode()
        {
            return System.HashCode.Combine(Message);
        }
    }
}
