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

            Console.WriteLine("Шаг 5. switch и тернарный оператор:");

            int dayNumber = 3;
            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
                case 7:
                    Console.WriteLine("Воскресенье");
                    break;
                default:
                    Console.WriteLine("Такого дня нет");
                    break;
            }

            int parityNumber = 7;
            string parity = parityNumber % 2 == 0 ? "чётное" : "нечётное";
            Console.WriteLine($"{parityNumber} — {parity}");
            Console.WriteLine();

            Console.WriteLine("Задача Б. Оценка словами:");

            Console.Write("Введите оценку (2-5): ");
            int mark = int.Parse(Console.ReadLine() ?? "");

            switch (mark)
            {
                case 5:
                    Console.WriteLine("Отлично");
                    break;
                case 4:
                    Console.WriteLine("Хорошо");
                    break;
                case 3:
                    Console.WriteLine("Удовлетворительно");
                    break;
                case 2:
                    Console.WriteLine("Неудовлетворительно");
                    break;
                default:
                    Console.WriteLine("Неверная оценка");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Задача Г. Високосный год:");

            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine() ?? "");

            bool isLeap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

            if (isLeap)
            {
                Console.WriteLine($"{year} — високосный год");
            }
            else
            {
                Console.WriteLine($"{year} — не високосный год");
            }
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Определение знака числа:");

            Console.Write("Введите целое число: ");
            int number = int.Parse(Console.ReadLine() ?? "");

            if (number > 0)
            {
                Console.WriteLine("Положительное");
            }
            else if (number < 0)
            {
                Console.WriteLine("Отрицательное");
            }
            else
            {
                Console.WriteLine("Ноль");
            }
            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Проверка возраста для доступа:");

            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine() ?? "");

            if (age >= 18)
            {
                Console.WriteLine("Доступ разрешён");
            }
            else
            {
                Console.WriteLine("Доступ запрещён");
            }
            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Время года по номеру месяца:");

            Console.Write("Введите номер месяца (1-12): ");
            int month = int.Parse(Console.ReadLine() ?? "");

            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    Console.WriteLine("Зима");
                    break;
                case 3:
                case 4:
                case 5:
                    Console.WriteLine("Весна");
                    break;
                case 6:
                case 7:
                case 8:
                    Console.WriteLine("Лето");
                    break;
                case 9:
                case 10:
                case 11:
                    Console.WriteLine("Осень");
                    break;
                default:
                    Console.WriteLine("Неверный месяц");
                    break;
            }
            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Чётное и положительное:");

            Console.Write("Введите целое число: ");
            int number = int.Parse(Console.ReadLine() ?? "");

            bool isEven = number % 2 == 0;
            bool isPositive = number > 0;

            if (isEven && isPositive)
            {
                Console.WriteLine("Чётное положительное");
            }
            else if (isEven && !isPositive)
            {
                Console.WriteLine("Чётное не положительное");
            }
            else if (!isEven && isPositive)
            {
                Console.WriteLine("Нечётное положительное");
            }
            else
            {
                Console.WriteLine("Нечётное не положительное");
            }
            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Скидка в магазине:");

            Console.Write("Сумма покупки: ");
            double purchase = ReadDouble();

            if (purchase > 1000)
            {
                Console.WriteLine($"Скидка 10%, к оплате: {purchase * 0.9:F2} руб.");
            }
            else if (purchase > 500)
            {
                Console.WriteLine($"Скидка 5%, к оплате: {purchase * 0.95:F2} руб.");
            }
            else
            {
                Console.WriteLine($"Скидка не положена, к оплате: {purchase:F2} руб.");
            }
            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Оценка по баллам:");

            Console.Write("Введите количество баллов (0-100): ");
            int points = int.Parse(Console.ReadLine() ?? "");

            if (points < 0 || points > 100)
            {
                Console.WriteLine("Неверное значение");
            }
            else if (points >= 90)
            {
                Console.WriteLine("Отлично");
            }
            else if (points >= 75)
            {
                Console.WriteLine("Хорошо");
            }
            else if (points >= 60)
            {
                Console.WriteLine("Удовлетворительно");
            }
            else
            {
                Console.WriteLine("Неудовлетворительно");
            }
            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Существование и тип треугольника:");

            Console.Write("Сторона a: ");
            double a = ReadDouble();
            Console.Write("Сторона b: ");
            double b = ReadDouble();
            Console.Write("Сторона c: ");
            double c = ReadDouble();

            if (a + b > c && a + c > b && b + c > a)
            {
                if (a == b && b == c)
                {
                    Console.WriteLine("Треугольник равносторонний");
                }
                else if (a == b || a == c || b == c)
                {
                    Console.WriteLine("Треугольник равнобедренный");
                }
                else
                {
                    Console.WriteLine("Треугольник разносторонний");
                }
            }
            else
            {
                Console.WriteLine("Треугольник не существует");
            }
            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Високосный год и дни в феврале:");

            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine() ?? "");

            bool isLeap = (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

            if (isLeap)
            {
                Console.WriteLine("Год високосный, в феврале 29 дней");
            }
            else
            {
                Console.WriteLine("Год не високосный, в феврале 28 дней");
            }
            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Камень, ножницы, бумага:");

            Console.Write("Первый игрок (К - камень, Н - ножницы, Б - бумага): ");
            string first = (Console.ReadLine() ?? "").Trim().ToUpper();

            Console.Write("Второй игрок (К - камень, Н - ножницы, Б - бумага): ");
            string second = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (first != "К" && first != "Н" && first != "Б" || second != "К" && second != "Н" && second != "Б")
            {
                Console.WriteLine("Ошибка ввода");
            }
            else if (first == second)
            {
                Console.WriteLine("Ничья");
            }
            else if (first == "К" && second == "Н" || first == "Н" && second == "Б" || first == "Б" && second == "К")
            {
                Console.WriteLine("Победил первый игрок");
            }
            else
            {
                Console.WriteLine("Победил второй игрок");
            }
            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Стоимость билета на поезд:");

            Console.Write("Возраст пассажира: ");
            int passengerAge = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Тип места (плацкарт, купе, СВ): ");
            string seatType = (Console.ReadLine() ?? "").Trim().ToLower();

            double price;
            switch (seatType)
            {
                case "плацкарт":
                    price = 1000;
                    break;
                case "купе":
                    price = 2000;
                    break;
                case "св":
                    price = 3000;
                    break;
                default:
                    Console.WriteLine("Неверный тип места");
                    Console.WriteLine();
                    return;
            }

            double discount = 0;
            if (passengerAge < 10)
            {
                discount = 0.5;
            }
            else if (passengerAge >= 18 && passengerAge <= 25)
            {
                discount = 0.3;
            }
            else if (passengerAge >= 60)
            {
                discount = 0.4;
            }

            Console.WriteLine($"Скидка: {discount * 100:F0}%, к оплате: {price * (1 - discount):F2} руб.");
            Console.WriteLine();
        }

        static double ReadDouble()
        {
            string text = Console.ReadLine() ?? "";
            return double.Parse(text.Replace('.', ','));
        }
    }
}
