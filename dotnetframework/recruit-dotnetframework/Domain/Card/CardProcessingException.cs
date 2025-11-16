using System;

namespace recruit_dotnetframework.Domain
{
    public class CardProcessingException : Exception
    {
        public CardProcessingException()
            : base("Unable to process card details.")
        {
        }

        public CardProcessingException(string message)
            : base(message)
        {
        }
    }
}