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
            int sum = messange.Split(' ') // Разделение по пробелу
                   .Select(int.Parse) // Преобразование строк в числа
                   .Sum(); // Сложение элементов
            return sum.ToString();
        }
        else
        {
            return "Строка содержит некорректные символы. Доступны только цифры и пробел";
        }
    }
}
