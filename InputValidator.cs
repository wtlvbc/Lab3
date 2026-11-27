
using System;

/// <summary>
/// статический класс для проверки пользовательского ввода
/// </summary>
public static class InputValidator
{
    /// <summary>
    /// считывание числа
    /// </summary>
    /// <param name="message">число до трайпарса</param>
    /// <param name="min">мнимум</param>
    /// <param name="max">максимум</param>
    /// <returns>Корректное целое число.</returns>
    public static uint ReadNumber(string message, int min, int max)
    {
        uint value;

        while (true)
        {
            Console.WriteLine(message);

            if (uint.TryParse(Console.ReadLine(), out value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Ошибка ввода! Попробуйте снова.");
        }
    }

    /// <summary>
    /// считывает число
    /// </summary>
    /// <param name="message">число до преобразование</param>
    /// <returns>введеное число</returns>
    public static double ReadDouble(string message)
    {
        double value;

        while (true)
        {
            Console.WriteLine(message);

            if (double.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }

            Console.WriteLine("Ошибка ввода! Попробуйте снова.");
        }
    }

    /// <summary>
    /// Проверка выхода
    /// </summary>
    /// <param name="message">ответ да или нет</param>
    /// <returns>True, если пользователь ответил "д".</returns>
    public static bool ReadExitAnswer(string message)
    {
        while (true)
        {
            Console.WriteLine(message);

            string answer = Console.ReadLine().ToLower();

            if (answer == "д")
                return true;

            if (answer == "н")
                return false;

            Console.WriteLine("Ошибка! Введите д или н.");
        }
    }
}
