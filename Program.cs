using System;
using System.Diagnostics;
class Program
{
    static void Main()
    {
        bool RunProg = true;
        while (RunProg)
        {
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об Авторе");
            Console.WriteLine("3. Массивы");
            Console.WriteLine("4. Игра");
            Console.WriteLine("5. Выход");
            Console.WriteLine("Выбери число:");

            int Num;
            bool MC = false;
            while (!MC)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out Num))
                {
                    if (Num >= 1 && Num <= 5)
                    {
                        MC = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите число от 1 до 4!");
                        Console.WriteLine("Введите число:");
                    }
                }
                switch (Num)
                {
                    case 1:
                        GuessingGame.GuessAns();
                        break;
                    case 2:
                        Info info = new Info();
                        Console.WriteLine(info.Name);
                        Console.WriteLine("возраст:" + info.Age);
                        Console.WriteLine(info.Gruppa);
                        break;
                    case 5:
                        Console.WriteLine("Вы действительно хотите выйти из программы(д/н):");
                        Exit exit = new Exit();
                        exit.Leave(Console.ReadLine());
                        if (exit.getBool)
                        {
                            RunProg = false;
                        }
                        break;
                    case 3:
                   
                        {

                            ArrayManager array1 = new ArrayManager();

                            Console.WriteLine("Массив по умолчанию:");
                            OutputArray(array1.Array);

                            uint leng = InputValidator.ReadNumber(
                            "Введите длину массива: ", 1, 10);

                            ArrayManager a = new ArrayManager(leng);
                            ArrayManager b = new ArrayManager(leng);

                            System.Array.Copy(a.Array, b.Array, leng);

                            Console.WriteLine("Исходный массив:");
                            OutputArray(a.Array);

                            Stopwatch sw = new Stopwatch();

                            sw.Start();
                            a.Vstavki();
                            sw.Stop();

                            Console.WriteLine("Сортировка вставками:");
                            OutputArray(a.Array);
                            Console.WriteLine("Время: " + sw.ElapsedMilliseconds + " мс");

                            sw.Restart();
                            b.Shell();
                            sw.Stop();

                            Console.WriteLine("Сортировка Шелла:");
                            OutputArray(b.Array);
                            Console.WriteLine("Время: " + sw.ElapsedMilliseconds + " мс");

                            break;
                        }


                    case 4:
                    {
                    MagicSquareGame game = new MagicSquareGame();

                    game.Start();

                        break;
                        }
                
                }
            }
        }
    }



    static void OutputArray(int[] a)
    {
        foreach (int i in a)
        {
            Console.WriteLine("{0} ", i);
        }
    }
}
