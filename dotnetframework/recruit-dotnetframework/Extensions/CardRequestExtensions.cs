using recruit_dotnetframework.Contracts;
using recruit_dotnetframework.Domain;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace recruit_dotnetframework.Extensions
{
    public static class CardRequestExtensions
    {

        /// <summary>
        /// Tries to detect the card brand from the card number using basic BIN patterns.
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <returns></returns>
        public static CardBrand DetectBrand(this CardRequest cardRequest)
        {
            var n = Digits(cardRequest.Number);
            if (Regex.IsMatch(n, @"^4\d{12}(\d{3})?$")) return CardBrand.Visa;
            if (Regex.IsMatch(n, @"^(5[1-5]\d{14}|2(2[2-9]|[3-6]\d|7[01])\d{12})$")) return CardBrand.MasterCard;
            if (Regex.IsMatch(n, @"^3[47]\d{13}$")) return CardBrand.Amex;
            return CardBrand.Unknown;
        }

        /// <summary>
        /// Validates the card number using length checks and the standard Luhn algorithm.
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <returns></returns>
        public static bool IsValidNumber(this CardRequest cardRequest)
        {
            var d = Digits(cardRequest.Number);
            if (d.Length < 12 || d.Length > 19) return false;
            int sum = 0; bool alt = false;
            for (int i = d.Length - 1; i >= 0; i--)
            {
                int x = d[i] - '0';
                if (alt) { x *= 2; if (x > 9) x -= 9; }
                sum += x; alt = !alt;
            }
            return sum % 10 == 0;
        }

        /// <summary>
        /// Validates that expiry is in MM/YY format and not in the past.
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <returns></returns>
        public static bool IsValidExpiry(this CardRequest cardRequest)
        {
            int mm;
            int yyyy;
            try
            {
                var m = Regex.Match(cardRequest.Expiry ?? "", @"^(0[1-9]|1[0-2])\/(\d{2})$");
                if (!m.Success) return false;
                mm = int.Parse(m.Groups[1].Value);
                yyyy = 2000 + int.Parse(m.Groups[2].Value);

                var lastDay = new DateTime(yyyy, mm, DateTime.DaysInMonth(yyyy, mm));
                return lastDay >= DateTime.UtcNow.Date;
            }
            catch { return false; }
        }

        /// <summary>
        /// Checks that CVC has the right length for the brand and contains only digits.
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <param name="brand"></param>
        /// <returns></returns>
        public static bool IsValidCvc(this CardRequest cardRequest, CardBrand brand)
            => !string.IsNullOrWhiteSpace(cardRequest.Cvc) && cardRequest.Cvc.All(char.IsDigit) &&
               ((brand == CardBrand.Amex && cardRequest.Cvc.Length == 4) || (brand != CardBrand.Amex && cardRequest.Cvc.Length == 3));

        /// <summary>
        /// Returns the last 4 digits of the card number
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <returns></returns>
        public static string Last4(this CardRequest cardRequest)
        {
            var d = Digits(cardRequest.Number);
            if (string.IsNullOrEmpty(d)) return string.Empty;
            if (d.Length <= 4) return d;
            return d.Substring(d.Length - 4);
        }

        /// <summary>
        /// Creates a simple token from the card details.
        /// </summary>
        /// <param name="cardRequest"></param>
        /// <returns></returns>
        public static CardToken CreateToken(this CardRequest cardRequest)
        {
            var brand = cardRequest.DetectBrand();
            var last4 = cardRequest.Last4();

            var brandStr = brand == CardBrand.Visa ? "visa"
                         : brand == CardBrand.MasterCard ? "mc"
                         : brand == CardBrand.Amex ? "amex"
                         : "unknown";

            var id = "card_tok_" + brandStr + "_" + last4;
            return new CardToken(id, last4, brand, cardRequest.Expiry);
        }

        /// <summary>
        /// Strips everything except digits from the input string.
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        private static string Digits(string s) => new string((s ?? "").Where(char.IsDigit).ToArray());
    }
}