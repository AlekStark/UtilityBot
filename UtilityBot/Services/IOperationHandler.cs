
namespace UtilityBot.Services;
/// <summary>
/// Интерфейс для операций (Длинна текста, Сумма значений)
/// </summary>
public interface IOperationHandler
{
    string MessangeLength(string messange);
    string MessangeSum(string messange);
}
