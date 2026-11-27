using System;
using System.Dynamic;

public class Exit
{
    /// <summary>
    /// булевое поле для выхода
    /// </summary>
    private bool ExitBool = false;
    /// <summary>
    /// получение доступа к приватному булевому значению
    /// </summary>
    
    public bool getBool
    {
        get { return ExitBool;}
    }
    /// <summary>
    /// метод для обработки ввода и вывода булевого значения
    /// </summary>
    /// <param name="a">ответ пользователя</param>
    public void Leave(string a)
    {
        if (a == "д")
        {
            ExitBool = true;
        }
        else if(a == "н")
        {
            ExitBool = false;
        }
        else
        {
            Console.WriteLine("Ошибка ввода!");
        }
    }

}
