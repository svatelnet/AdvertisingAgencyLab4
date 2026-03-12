using System;
using System.Linq;

namespace AdvertisingAgency.Tools
{
    public class CampaignCalculator
    {
        public decimal CalculateCost(int days, decimal dailyRate, decimal discountPercent)
        {
            if (days <= 0)
                throw new ArgumentException("Количество дней должно быть больше нуля.");

            if (dailyRate <= 0)
                throw new ArgumentException("Суточная ставка должна быть больше нуля.");

            if (discountPercent < 0 || discountPercent > 100)
                throw new ArgumentException("Скидка должна быть в диапазоне от 0 до 100.");

            decimal total = days * dailyRate;
            decimal discount = total * discountPercent / 100m;
            return total - discount;
        }

        public bool IsCampaignExpired(DateTime endDate, DateTime currentDate)
        {
            return currentDate.Date > endDate.Date;
        }

        public string GenerateCampaignCode(string clientName, string category, DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(clientName))
                throw new ArgumentException("Имя клиента не должно быть пустым.");

            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Категория рекламы не должна быть пустой.");

            string client = NormalizeFragment(clientName);
            string cat = NormalizeFragment(category);

            return $"{client}-{cat}-{createdAt:yyyyMMddHHmmss}";
        }

        private string NormalizeFragment(string value)
        {
            string result = new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
            result = result.Length >= 3 ? result.Substring(0, 3) : result.PadRight(3, 'X');
            return result;
        }
    }
}