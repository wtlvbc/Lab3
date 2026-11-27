using System;

/// <summary>
/// основной класс
/// </summary>
public class MagicSquareGame
{
 private const int SIZE = 3;
    private const int EMPTY = 0;
    private const int MAGIC_SUM = 15;

    private int[,] field;
    private bool[] used;

    /// <summary>
    /// создает поле
    /// </summary>
    public MagicSquareGame()
    {
        field = new int[SIZE, SIZE];
        used = new bool[10];
    }

    /// <summary>
    /// запуск
    /// </summary>
    public void Start()
    {
        while (true)
        {
            PrintField();

            GetMove(out int number, out int row, out int col);

            if (!ProcessMove(number, row, col))
            {
                Console.WriteLine("Невозможно сделать этот ход!");
                continue;
            }

            PrintField();

            if (CheckGameEnd())
                break;
        }
    }

    /// <summary>
    /// Выводит игровое поле в консоль.
    /// </summary>
    private void PrintField()
    {
        Console.WriteLine();

        for (int i = 0; i < SIZE; i++)
        {
            for (int j = 0; j < SIZE; j++)
            {
                if (field[i, j] == EMPTY)
                    Console.Write(". ");
                else
                    Console.Write(field[i, j] + " ");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
    }
/// <summary>
/// координаты
/// </summary>
/// <param name="number">заданиое пользователем число</param>
/// <param name="row">строчка</param>
/// <param name="col">столбец</param>
    private void GetMove(out int number, out int row, out int col)
    {
        number = ReadNumber("Введите число от 1 до 9: ", 1, 9);
        row = ReadNumber("Введите строку от 1 до 3: ", 1, 3) - 1;
        col = ReadNumber("Введите столбец от 1 до 3: ", 1, 3) - 1;
    }

/// <summary>
/// проверка
/// </summary>
/// <param name="message">введеное число до трайпарса</param>
/// <param name="min">минимум</param>
/// <param name="max">максиум</param>
/// <returns></returns>
    private int ReadNumber(string message, int min, int max)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value)
                && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Некорректный ввод!");
        }
    }

/// <summary>
/// еще одна проверка
/// </summary>
/// <param name="number">проверка юзаных числе</param>
/// <param name="row">строчка</param>
/// <param name="col">столбец</param>
/// <returns></returns>
    private bool ProcessMove(int number, int row, int col)
    {
        if (used[number])
        {
            Console.WriteLine("Это число уже использовано!");
            return false;
        }

        if (field[row, col] != EMPTY)
        {
            Console.WriteLine("Эта клетка уже занята!");
            return false;
        }

        field[row, col] = number;
        used[number] = true;

        return true;
    }
/// <summary>
/// третья проверка и логика
/// </summary>
/// <returns>сумму диагоналей</returns>
    private bool IsMagicSquare()
    {
        for (int i = 0; i < SIZE; i++)
        {
            int rowSum = 0;
            int colSum = 0;

            for (int j = 0; j < SIZE; j++)
            {
                rowSum += field[i, j];
                colSum += field[j, i];
            }

            if (rowSum != MAGIC_SUM || colSum != MAGIC_SUM)
                return false;
        }

        int diagonal1 = field[0, 0] + field[1, 1] + field[2, 2];
        int diagonal2 = field[0, 2] + field[1, 1] + field[2, 0];

        return diagonal1 == MAGIC_SUM && diagonal2 == MAGIC_SUM;
    }

    /// <summary>
    /// проверка конца игры
    /// </summary>
    private bool CheckGameEnd()
    {
        for (int i = 0; i < SIZE; i++)
        {
            for (int j = 0; j < SIZE; j++)
            {
                if (field[i, j] == EMPTY)
                    return false;
            }
        }

        if (IsMagicSquare())
            Console.WriteLine("Победа! Магический квадрат собран!");
        else
            Console.WriteLine("Игра окончена. Магический квадрат не собран.");

        return true;
    }
}
