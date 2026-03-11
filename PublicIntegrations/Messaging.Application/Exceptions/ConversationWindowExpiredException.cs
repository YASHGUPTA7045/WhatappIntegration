namespace Messaging.Application.Exceptions;

public class ConversationWindowExpiredException : Exception
{
    public ConversationWindowExpiredException() 
        : base("Customer care window expired. Please send a template message.")
    {
    }

    public ConversationWindowExpiredException(string message) 
        : base(message)
    {
    }

    public ConversationWindowExpiredException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
