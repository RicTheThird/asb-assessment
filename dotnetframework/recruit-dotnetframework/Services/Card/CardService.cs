using recruit_dotnetframework.Abstractions;
using recruit_dotnetframework.Contracts;
using recruit_dotnetframework.Domain;
using recruit_dotnetframework.Extensions;
using recruit_dotnetframework.Repository.Card;

namespace recruit_dotnetframework.Services
{
    public sealed class CardService : ICardService
    {
        private readonly ICardRepository _cardRepository;

        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public CardTokenResponse Save(CardRequest request)
        {
            var brand = request.DetectBrand();

            if (!request.IsValidNumber())
                throw new CardProcessingException("Invalid card number.");

            if (!request.IsValidExpiry())
                throw new CardProcessingException("Invalid expiry date.");

            if (!request.IsValidCvc(brand))
                throw new CardProcessingException("Invalid CVC.");

            var token = request.CreateToken();
            _cardRepository.Save(token);

            return new CardTokenResponse
            {
                TokenId = token.Id,
                Brand = token.Brand.ToString(),
            };
        }

        public CardValidationResult Validate(CardRequest request)
        {
            var brand = request.DetectBrand();
            bool numOk = request.IsValidNumber();
            bool expOk = request.IsValidExpiry();
            bool cvcOk = request.IsValidCvc(brand);

            return new CardValidationResult
            {
                IsValidNumber = numOk,
                IsValidExpiry = expOk,
                IsValidCvc = cvcOk,
                Brand = brand.ToString()
            };
        }
    }
}