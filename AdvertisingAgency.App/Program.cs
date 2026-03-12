using System;
using System.IO;
using System.Reflection;
using System.Text;
using AdvertisingAgency.Tools;
using log4net;
using log4net.Config;

internal class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        ConfigureLogging();
        Log.Info("Запуск приложения рекламного агентства");

        var service = new CampaignCalculator();

        try
        {
            string clientName = "ООО Альфа";
            string category = "Баннер";
            int days = 14;
            decimal dailyRate = 2500m;
            decimal discount = 10m;

            DateTime createdAt = DateTime.Now;
            DateTime endDate = DateTime.Now.AddDays(14);
            DateTime currentDate = DateTime.Now;

            Log.Info("Подготовка данных для расчета рекламной кампании");

            string code = service.GenerateCampaignCode(clientName, category, createdAt);
            Log.Info($"Сформирован код кампании: {code}");

            decimal total = service.CalculateCost(days, dailyRate, discount);
            Log.Info($"Итоговая стоимость кампании: {total} руб.");

            bool expired = service.IsCampaignExpired(endDate, currentDate);
            Log.Info($"Проверка срока действия кампании. Активна: {!expired}");

            Console.WriteLine("=== Рекламное агентство ===");
            Console.WriteLine($"Клиент: {clientName}");
            Console.WriteLine($"Категория: {category}");
            Console.WriteLine($"Код кампании: {code}");
            Console.WriteLine($"Стоимость: {total} руб.");
            Console.WriteLine($"Статус: {(!expired ? "активна" : "завершена")}");
        }
        catch (Exception ex)
        {
            Log.Error("Ошибка при обработке рекламной кампании", ex);
            Console.WriteLine(ex.Message);
        }

        Log.Info("Завершение работы приложения");
    }

    static void ConfigureLogging()
    {
        Directory.CreateDirectory("logs");
        var repository = LogManager.GetRepository(Assembly.GetEntryAssembly()!);
        XmlConfigurator.Configure(repository, new FileInfo("log4net.config"));
    }
}