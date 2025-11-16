using System;

namespace recruit_dotnetframework.Domain
{
    public enum CardBrand
    { Unknown, Visa, MasterCard, Amex }

    public sealed class CardToken
    {
        public string Id { get; }
        public string Last4 { get; }
        public CardBrand Brand { get; }
        public string Expiry { get; }
        public DateTimeOffset CreatedAt { get; }

        public CardToken(string id, string last4, CardBrand brand, string expiry)
        {
            Id = id;
            Last4 = last4;
            Brand = brand;
            Expiry = expiry;
            CreatedAt = DateTimeOffset.UtcNow;
        }
    }
}