using System.Text.RegularExpressions;

namespace UtilityBot.Services;
/// <summary>
/// Интерфейс для операций (Длинна текста, Сумма значений)
/// </summary>
public class Operation : IOperationHandler
{
    /// <summary>
    /// Длинна строки
    /// </summary>
    /// <param name="messange"></param>
    /// <returns></returns>
    public string MessangeLength(string messange)
    {
        Console.WriteLine("Получаем длинну текста");
        return messange.Length.ToString();
    }

    /// <summary>
    /// Сумма числе введеных через пробел
    /// Предварительно проверяем на наличие символов (доступны цифры и пробел)
    /// </summary>
    /// <param name="messange"></param>
    /// <returns></returns>
    public string MessangeSum(string messange)
    {
        bool isValid = Regex.IsMatch(messange, @"^[0-9\s]+$");
        if (isValid)
        {
            Console.WriteLine($"Суммируем значения {messange}");
            int sum = messange.Split(' ') // Разделение по пробелу
                   .Select(int.Parse) // Преобразование строк в числа
                   .Sum(); // Сложение элементов
            return sum.ToString();
        }
        else
        {
            Console.WriteLine($"Некорректные данные {messange}");
            return "Строка содержит некорректные символы. Доступны только цифры и пробел";
        }
    }
}
