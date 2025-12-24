using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Validation
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public static class CardValidator
    {
        public static void Validate(
            string cardNumber,
            string cvv,
            int expiryMonth,
            int expiryYear)
        {
            cardNumber = cardNumber.Replace(" ", "");

            if (!IsValidLuhn(cardNumber))
                throw new ValidationException("Invalid card number.");

            var cardType = GetCardType(cardNumber);

            if (!IsValidCvv(cardType, cvv))
                throw new ValidationException("Invalid CVV for card type.");

            var expiryDate = new DateTime(
                2000 + expiryYear,
                expiryMonth,
                DateTime.DaysInMonth(2000 + expiryYear, expiryMonth)
            );

            if (expiryDate < DateTime.UtcNow)
                throw new ValidationException("Card has expired.");
        }

        private static bool IsValidLuhn(string number)
        {
            int sum = 0;
            bool alt = false;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                int n = number[i] - '0';
                if (alt)
                {
                    n *= 2;
                    if (n > 9) n -= 9;
                }
                sum += n;
                alt = !alt;
            }
            return sum % 10 == 0;
        }

        private static string GetCardType(string number)
        {
            if (number.StartsWith("4")) return "Visa";
            if (number.StartsWith("5")) return "MasterCard";
            if (number.StartsWith("34") || number.StartsWith("37")) return "Amex";
            if (number.StartsWith("6")) return "Discover";
            return "Unknown";
        }

        private static bool IsValidCvv(string cardType, string cvv)
        {
            return cardType == "Amex" ? cvv.Length == 4 : cvv.Length == 3;
        }
    }

}
