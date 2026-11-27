
using System;

/// <summary>
/// методы угадайки
/// </summary>
public static class GuessingGame
{
    /// <summary>
    /// вычисление значения функции
    /// </summary>
    /// <param name="a">Значение переменной a.</param>
    /// <param name="b">Значение переменной b.</param>
    /// <returns>результат</returns>
    public static double Calculate(double a, double b)
    {
        return Math.Sqrt(
            (Math.Pow(Math.Sin(a), 2) + Math.Pow(Math.Cos(b), 2)) /
            (Math.Pow(Math.Sin(a), 3) - Math.Pow(Math.Cos(b), 2))
        );
    }

    /// <summary>
    /// запуск
    /// </summary>
    public static void GuessAns()
    {
        double a = 0;
        double b = 0;
        a = InputValidator.ReadDouble("Введите переменную a:");
        b = InputValidator.ReadDouble("Введите переменную b:");
        double res = Calculate(a, b);
        double rres = Math.Round(res, 2);

        int attem = 3;
        bool win = false;

        while (attem > 0 && !win)
        {
            double usa = InputValidator.ReadDouble("Угадайте ответ:");

            double rusa = Math.Round(usa, 2);

            attem--;

            if (rusa == rres)
            {
                Console.WriteLine("Победа!");
                win = true;
            }
            else
            {
                Console.WriteLine("Ошибка!");

                if (attem > 0)
                {
                    Console.WriteLine("Осталось попыток: {0}", attem);
                }
                else
                {
                    Console.WriteLine("Вы проиграли!");
                    Console.WriteLine("Правильный ответ: {0}", rres);
                }
            }
        }
    }
}
