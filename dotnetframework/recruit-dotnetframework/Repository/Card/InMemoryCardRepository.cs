using recruit_dotnetframework.Domain;
using System.Collections.Concurrent;

namespace recruit_dotnetframework.Repository.Card
{
    public class InMemoryCardRepository : ICardRepository
    {
        private static readonly ConcurrentDictionary<string, CardToken> _store
            = new ConcurrentDictionary<string, CardToken>();

        public void Save(CardToken token)
        {
            _store[token.Id] = token;
        }
    }
}