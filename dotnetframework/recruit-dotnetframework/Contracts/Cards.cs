using System.ComponentModel.DataAnnotations;

namespace recruit_dotnetframework.Contracts
{
    public class CardRequest
    {
        [Required] public string Number { get; set; }
        [Required] public string Expiry { get; set; }
        [Required] public string Cvc { get; set; }
    }

    public class CardValidationResult
    {
        public bool IsValidNumber { get; set; }
        public bool IsValidExpiry { get; set; }
        public bool IsValidCvc { get; set; }
        public string Brand { get; set; }
    }

    public class CardTokenResponse
    {
        public string TokenId { get; set; }
        public string Brand { get; set; }
    }
}