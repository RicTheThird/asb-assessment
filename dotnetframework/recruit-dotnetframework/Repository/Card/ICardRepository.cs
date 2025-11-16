using recruit_dotnetframework.Contracts;
using recruit_dotnetframework.Domain;

namespace recruit_dotnetframework.Repository.Card
{
    public interface ICardRepository
    {
        void Save(CardToken cardToken);
    }
}