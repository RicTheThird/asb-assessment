using recruit_dotnetframework.Contracts;

namespace recruit_dotnetframework.Abstractions
{
    public interface ICardService
    {
        CardValidationResult Validate(CardRequest request);

        CardTokenResponse Save(CardRequest request);
    }
}