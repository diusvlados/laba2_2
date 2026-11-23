using System;

namespace MyTimeLab
{
    class Program
    {
        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Помилка: введіть ціле число.");
            }
        }

        // Ручне 
        static MyTime ReadManual(string label)
        {
            Console.WriteLine($"\nВведіть {label}:");
            int h = ReadInt("години : ");
            int m = ReadInt("хвилини: ");
            int s = ReadInt("секунди: ");
            MyTime t = new MyTime(h, m, s);
            Console.WriteLine($"Введено ({h}, {m}, {s}), після нормалізації: {t}");
            return t;
        }

        // Випадкове
        static MyTime ReadRandom()
        {
            Random rnd = new Random();
            int h = rnd.Next(-1000, 1000);
            int m = rnd.Next(-1000, 1000);
            int s = rnd.Next(-1000, 1000);
            MyTime t = new MyTime(h, m, s);
            Console.WriteLine($"  Згенеровано ({h}, {m}, {s}), після нормалізації: {t}");
            return t;
        }
        static void ShowAll(MyTime t)
        {
            Console.WriteLine($"\n  Час: {t}");
            Console.WriteLine($"Секунд від опівночі: {t.SecSinceMidnight}");
            Console.WriteLine($"+ 1 секунда: {t.AddOneSecond()}");
            Console.WriteLine($"+ 1 хвилина: {t.AddOneMinute()}");
            Console.WriteLine($"+ 1 година: {t.AddOneHour()}");

            int sec = ReadInt("\n  Введіть кількість секунд для додавання (може бути від'ємною): ");
            MyTime modified = t.AddSeconds(sec);
            Console.WriteLine($"Час + ({sec}) сек : {modified}");
            Console.WriteLine($"Що зараз за розкладом: {t.WhatLesson()}");
            Console.WriteLine($"Що після зміни: {modified.WhatLesson()}");
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Робота з часом (MyTime) ");
            Console.WriteLine();
            Console.WriteLine("1 — ввести вручну");
            Console.WriteLine("2 — згенерувати випадково");
            Console.Write("Ваш вибір: ");

            MyTime t1, t2;

            switch (Console.ReadLine())
            {
                case "1":
                    t1 = ReadManual("перший час");
                    t2 = ReadManual("другий час (для різниці)");
                    break;
                case "2":
                    Console.WriteLine("\nПерший час:");
                    t1 = ReadRandom();
                    Console.WriteLine("Другий час:");
                    t2 = ReadRandom();
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Використовується випадкове заповнення.");
                    Console.WriteLine("\nПерший час:");
                    t1 = ReadRandom();
                    Console.WriteLine("Другий час:");
                    t2 = ReadRandom();
                    break;
            }
            Console.WriteLine("\nПЕРШИЙ ЧАС");
            ShowAll(t1);
            Console.WriteLine("\nДРУГИЙ ЧАС");
            ShowAll(t2);

            // Різниця 
            Console.WriteLine("\nРІЗНИЦЯ МІЖ ЧАСАМИ");
            int diff = t1.Difference(t2);
            Console.WriteLine($"  t1 - t2 = {diff} сек");
            if (diff > 0) Console.WriteLine("  -> перший час ПІЗНІШЕ за другий");
            else if (diff < 0) Console.WriteLine("  -> перший час РАНІШЕ за другий");
            else Console.WriteLine("  -> часи ОДНАКОВІ");
        }
    }
}