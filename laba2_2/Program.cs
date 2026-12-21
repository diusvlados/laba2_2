
using System;

namespace MyTimeLab
{
    class Program
    {
        static Random rnd = new Random();

        // Кольоровий текст
        static void PrintColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        // Заголовок
        static void Header(string text)
        {
            PrintColor(text, ConsoleColor.Cyan);
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                PrintColor("Введіть ціле число!",
                    ConsoleColor.Red);
            }
        }
        static MyTime CreateTime(int h, int m, int s)
        {
            while (true)
            {
                try
                {
                    MyTime time = new MyTime(h, m, s);

                    PrintColor("Час успішно створено: " + time,  ConsoleColor.Green);

                    return time;
                }
                catch (InvalidHourException ex)
                {
                    PrintColor(ex.Message, ConsoleColor.Red);

                    h = (h % 24 + 24) % 24;

                    PrintColor("Автоматично виправлено години: " + h, ConsoleColor.Yellow);
                }
                catch (InvalidMinuteException ex)
                {
                    PrintColor(ex.Message, ConsoleColor.Red);

                    m = ReadInt("Введіть хвилини повторно: ");
                }
                catch (InvalidSecondException ex)
                {
                    PrintColor(ex.Message, ConsoleColor.Red);

                    s = ReadInt("Введіть секунди повторно: ");
                }
            }
        }
        static MyTime ReadManual(string label)
        {
            Header(label);

            int h = ReadInt("Години:  ");
            int m = ReadInt("Хвилини: ");
            int s = ReadInt("Секунди: ");

            return CreateTime(h, m, s);
        }

        static MyTime ReadRandom(string label)
        {
            Header(label);

            int h = rnd.Next(-24, 48);
            int m = rnd.Next(0, 60);
            int s = rnd.Next(0, 60);

            Console.WriteLine($"Згенеровано: {h}:{m}:{s}");

            return CreateTime(h, m, s);
        }

        // Інформація про час
        static void ShowAll(MyTime t)
        {
            PrintColor("Поточний час: " + t, ConsoleColor.Green);

            Console.WriteLine("Секунд від опівночі: " + t.SecSinceMidnight);

            Console.WriteLine("+1 секунда:" + t.AddOneSecond());
            Console.WriteLine("+1 хвилина:" + t.AddOneMinute());
            Console.WriteLine("+1 година:" + t.AddOneHour());

            Console.WriteLine("За розкладом: " + t.WhatLesson());

            int sec = ReadInt("Скільки секунд додати: ");

            MyTime modified = t.AddSeconds(sec);

            PrintColor("Новий час: " + modified,ConsoleColor.Green);

            Console.WriteLine("За розкладом: "+ modified.WhatLesson());
        }

        // Порівняння двох об'єктів
        static void ShowDifference(MyTime t1, MyTime t2)
        {
            Header("РІЗНИЦЯ МІЖ ЧАСАМИ");

            int diff = t1.Difference(t2);

            Console.WriteLine("Перший час:" + t1);
            Console.WriteLine("Другий час:" + t2);
            Console.WriteLine("Різниця:" + diff + "сек");

            if (diff > 0)
                Console.WriteLine("Перший час пізніше за другий");
            else if (diff < 0)
                Console.WriteLine("Перший час раніше за другий");
            else
                Console.WriteLine("Часи однакові");
        }

        //  виняток EmptyTimeException
        static void TestEmptyTime() 
        {
            Header("Власний виняток");

            try
            {
                MyTime copy = new MyTime(null);
            }
            catch (TimeException ex)
            {
                PrintColor("Перехоплено: "+ ex.GetType().Name, ConsoleColor.Yellow);

                PrintColor(ex.Message, ConsoleColor.Red);
            }
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Header("ЛАБОРАТОРНА 6 | MYTIME");

                Console.WriteLine("1 - Ручне введення часу");
                Console.WriteLine("2 - Випадкове введення часу");
                Console.WriteLine("3 - Перевірка порожнього об'єкта");
                Console.WriteLine("0 - Завершити програму");

                Console.Write("\nВаш вибір: ");
                string choice = Console.ReadLine();

                try
                {
                    MyTime t1, t2;

                    switch (choice)
                    {
                        case "1":
                            t1 = ReadManual("час 1");
                            t2 = ReadManual("час 2");
                            break;

                        case "2":
                            t1 = ReadRandom("час 1");
                            t2 = ReadRandom("час 2");
                            break;

                        case "3":
                            TestEmptyTime();
                            continue;

                        case "0":
                            running = false;
                            continue;

                        default:
                            PrintColor("Невідома команда!",
                                ConsoleColor.Red);
                            continue;
                    }

                    Header("ІНФА ПРО ПЕРШИЙ ЧАС");
                    ShowAll(t1);

                    Header("ІНФА ПРО ДРУГИЙ ЧАС");
                    ShowAll(t2);

                    ShowDifference(t1, t2);
                }
                catch (TimeException ex)
                {
                    PrintColor("Помилка: " + ex.Message,
                        ConsoleColor.Red);
                }
            }

            PrintColor("Роботі програми кінець",
                ConsoleColor.Green);
        }
    }
}
