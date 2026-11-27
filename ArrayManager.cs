using System;
using System.Security.Cryptography.X509Certificates;



public class ArrayManager
{
    private int count;
    private int[] array;

    /// <summary>
    /// Возвращает количество элементов массива
    /// </summary>
    public int Count
    {
        get { return count; }
    }

    /// <summary>
    /// Возвращает масив
    /// </summary>
    public int[] Array
    {
        get { return array; }
    }

    /// <summary>
    /// Создает массив из 10 элементов
    /// </summary>
    public ArrayManager()
    {
        count = 10;
        array = new int[count];
        RandomArray();
    }

    /// <summary>
    /// Создает массив заданного размера.
    /// </summary>
    /// <param name="count">Количество элементов массива</param>
    public ArrayManager(uint count)
    {
        // if (count <= 0)
        //     throw new ArgumentOutOfRangeException(
        //         nameof(count), "Размер массива должен быть больше нуля.");

        this.count = (int)count;
        array = new int[count];
        RandomArray();
    }

    /// <summary>
    /// Заполняет массив случайными числами от 1 до 100
    /// </summary>
    public void RandomArray()
    {
        Random rnd = new Random();

        for (int i = 0; i < count; i++)
        {
            array[i] = rnd.Next(1, 101);
        }
    }

    /// <summary>
    /// сортировка массива методом вставок
    /// </summary>
    public void Vstavki()
    {
        for (int i = 1; i < count; i++)
        {
            int k = array[i];
            int j = i - 1;

            while (j >= 0 && array[j] > k)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = k;
        }
    }

    /// <summary>
    /// сортировка массив методом Шелла
    /// </summary>
    public void Shell()
    {
        for (int gap = count / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < count; i++)
            {
                int k = array[i];
                int j = i;

                while (j >= gap && array[j - gap] > k)
                {
                    array[j] = array[j - gap];
                    j -= gap;
                }

                array[j] = k;
            }
        }
    }
/// <summary>
/// вывод массива
/// </summary>
/// <param name="a">массивчик</param>
    public void OutputArray(int[] a)
    {
        foreach (int i in a)
        {
            Console.WriteLine("{0} ", i);
        }
    }

    /// <summary>
    /// Создает копию массива.
    /// </summary>
    /// <returns>Копия массива.</returns>
    public int[] GetArrayCopy()
    {
        return (int[])array.Clone();
    }

}
