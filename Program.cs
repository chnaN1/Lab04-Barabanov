using System;
using System.Linq;

namespace Lab04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Оператор if:");

            int age = 20;
            if (age >= 21)
            {
                Console.WriteLine("Доступ разрешён");
            }
            Console.WriteLine("Проверка завершена");
            Console.WriteLine();

            Console.WriteLine("Шаг 2. if-else:");

            int personAge = 15;
            if (personAge >= 18)
            {
                Console.WriteLine("Взрослый");
            }
            else
            {
                Console.WriteLine("Ребёнок");
                Console.WriteLine($"До совершеннолетия осталось {18 - personAge} лет");
            }
            Console.WriteLine();
        }
    }
}
