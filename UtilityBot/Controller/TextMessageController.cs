using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using UtilityBot.Services;

namespace UtilityBot.Controllers;

public class TextMessageController
{
    private readonly ITelegramBotClient _telegramClient;
    private readonly IStorage _memoryStorage;
    private readonly IOperationHandler _botOperation;

    public TextMessageController(ITelegramBotClient telegramBotClient, IOperationHandler operation,  IStorage memoryStorage)
    {
        _telegramClient = telegramBotClient;
        _memoryStorage = memoryStorage;
        _botOperation = operation;

    }
    public async Task Handle(Message message, CancellationToken ct)
    {
        switch (message.Text)
        {

            case "/start":
                // Объект, представляющий кнопки
                var buttons = new List<InlineKeyboardButton[]>();
                buttons.Add(new[]
                {
                        InlineKeyboardButton.WithCallbackData($" Длинна строки" , $"LengthText"),
                        InlineKeyboardButton.WithCallbackData($" Сумма чисел" , $"SumText")
                    });

                await _telegramClient.SendMessage(message.Chat.Id, $"<b>  Наш бот поизводит подчет.</b> {Environment.NewLine}" +
                    $"{Environment.NewLine}Можно выбрать \"Длинна строки\" сделаем пересчет длинны текста" +
                    $"{Environment.NewLine}или \"Сумма чисел\" посчитаем сууму чисел введенных через пробел.{Environment.NewLine}", cancellationToken: ct, parseMode: ParseMode.Html, replyMarkup: new InlineKeyboardMarkup(buttons));
                break;
            default:
                string userChoiceCode = _memoryStorage.GetSession(message.Chat.Id).ChoiceCode; // Здесь получим операцию из сессии пользователя
                string result;
                switch (userChoiceCode)
                {
                    case "LengthText":
                        result = _botOperation.MessangeLength(message.Text);
                        break;
                    case "SumText":
                        result = _botOperation.MessangeSum(message.Text);
                        break;
                    default:
                        result = "Не выбран тип операции. Сделать это можно в главном меню выбрав команду /start";
                        break;
                }
                await _telegramClient.SendMessage(message.Chat.Id, result, cancellationToken: ct);
                break;
        }
    }
}
