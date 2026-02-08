using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text;
using Telegram.Bot;
using UtilityBot.Controllers;
using UtilityBot.Services;

namespace UtilityBot;

public class Program
{
    public static async Task Main()
    {
        Console.OutputEncoding = Encoding.Unicode;

        // Объект, отвечающий за постоянный жизненный цикл приложения
        var host = new HostBuilder()
            .ConfigureServices((hostContext, services) => ConfigureServices(services)) // Задаем конфигурацию
            .UseConsoleLifetime() // Позволяет поддерживать приложение активным в консоли
            .Build(); // Собираем

        Console.WriteLine("Сервис запущен");
        // Запускаем сервис
        await host.RunAsync();
        Console.WriteLine("Сервис остановлен");
    }

    static void ConfigureServices(IServiceCollection services)
    {
        // Регистрируем объект TelegramBotClient c токеном подключения
        services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient("8298933858:AAHaIIr-FWJDgCCDOiGEU1vovKYpWOJYm5M"));

        services.AddTransient<DefaultMessageController>(); //
        services.AddTransient<TextMessageController>(); // Конструктор для текста
        services.AddTransient<InlineKeyboardController>(); // Конструктор для кнопок


        services.AddSingleton<IStorage, MemoryStorage>();   // Сохранение сессии
        services.AddSingleton<IOperationHandler, Operation>(); // Конструктор для рачетов
        // Регистрируем постоянно активный сервис бота
        services.AddHostedService<Bot>();

    }
}