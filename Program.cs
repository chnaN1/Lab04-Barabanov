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

            Console.WriteLine("Шаг 3. else if:");

            int categoryAge = 60;
            if (categoryAge < 7)
            {
                Console.WriteLine("Дошкольник");
            }
            else if (categoryAge < 18)
            {
                Console.WriteLine("Школьник");
            }
            else if (categoryAge < 60)
            {
                Console.WriteLine("Взрослый");
            }
            else
            {
                Console.WriteLine("Пенсионер");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 4. Логические операторы:");

            double height = 1.4;
            bool hasAdult = true;

            if (height >= 1.5 || hasAdult)
            {
                Console.WriteLine("На аттракцион можно");
            }
            else
            {
                Console.WriteLine("На аттракцион нельзя");
            }
            Console.WriteLine();
        }
    }
}
