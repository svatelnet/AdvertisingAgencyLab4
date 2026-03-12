using System;
using NUnit.Framework;
using AdvertisingAgency.Tools;

namespace AdvertisingAgency.Tests
{
    [TestFixture]
    public class CampaignCalculatorTests
    {
        private CampaignCalculator calculator;

        [SetUp]
        public void SetUp()
        {
            calculator = new CampaignCalculator();
        }

        [Test]
        public void CalculateCost_WithoutDiscount_ReturnsFullCost()
        {
            decimal result = calculator.CalculateCost(10, 1000m, 0m);
            Assert.That(result, Is.EqualTo(10000m));
        }

        [Test]
        public void CalculateCost_WithDiscount_ReturnsDiscountedCost()
        {
            decimal result = calculator.CalculateCost(10, 1000m, 10m);
            Assert.That(result, Is.EqualTo(9000m));
        }

        [Test]
        public void CalculateCost_InvalidDays_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => calculator.CalculateCost(0, 1000m, 0m));
        }

        [Test]
        public void CalculateCost_InvalidDailyRate_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => calculator.CalculateCost(10, 0m, 0m));
        }

        [Test]
        public void CalculateCost_InvalidDiscount_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => calculator.CalculateCost(10, 1000m, 150m));
        }

        [Test]
        public void IsCampaignExpired_WhenCurrentDateIsLaterThanEndDate_ReturnsTrue()
        {
            bool result = calculator.IsCampaignExpired(
                new DateTime(2026, 3, 10),
                new DateTime(2026, 3, 12));

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsCampaignExpired_WhenCurrentDateEqualsEndDate_ReturnsFalse()
        {
            bool result = calculator.IsCampaignExpired(
                new DateTime(2026, 3, 12),
                new DateTime(2026, 3, 12));

            Assert.That(result, Is.False);
        }

        [Test]
        public void GenerateCampaignCode_ReturnsNormalizedCode()
        {
            string result = calculator.GenerateCampaignCode(
                "ООО Альфа",
                "Баннер",
                new DateTime(2026, 3, 12, 10, 30, 45));

            Assert.That(result, Is.EqualTo("ООО-БАН-20260312103045"));
        }

        [Test]
        public void GenerateCampaignCode_EmptyClientName_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.GenerateCampaignCode(
                    "",
                    "Баннер",
                    new DateTime(2026, 3, 12, 10, 30, 45)));
        }

        [Test]
        public void GenerateCampaignCode_EmptyCategory_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.GenerateCampaignCode(
                    "ООО Альфа",
                    "",
                    new DateTime(2026, 3, 12, 10, 30, 45)));
        }
    }
}