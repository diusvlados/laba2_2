
using System;

namespace MyTimeLab
{
    internal class MyTime
    {
        private int secs;

        public MyTime()
        {
            secs = 0;
        }

        // Конструктор з параметрами
        public MyTime(int hour, int min, int sec)
        {
            if (hour < 0 || hour > 23)
                throw new InvalidHourException();

            if (min < 0 || min > 59)
                throw new InvalidMinuteException();

            if (sec < 0 || sec > 59)
                throw new InvalidSecondException();

            secs = hour * 3600 + min * 60 + sec;
        }

        // Копіюючий конструктор
        public MyTime(MyTime other)
        {
            if (other == null)
                throw new EmptyTimeException();

            secs = other.secs;
        }

        private MyTime(long totalSeconds)
        {
            secs = Zmina(totalSeconds);
        }

        public int Hour { get { return secs / 3600; } }
        public int Min { get { return secs / 60 % 60; } }
        public int Sec { get { return secs % 60; } }

        public int SecSinceMidnight
        {
            get { return secs; }
        }

        public override string ToString()
        {
            return $"{Hour:D2}:{Min:D2}:{Sec:D2}";
        }

        public MyTime AddSeconds(int s)
        {
            return new MyTime(secs + (long)s);
        }

        public MyTime AddOneSecond()
        {
            return AddSeconds(1);
        }

        public MyTime AddOneMinute()
        {
            return AddSeconds(60);
        }

        public MyTime AddOneHour()
        {
            return AddSeconds(3600);
        }

        public int Difference(MyTime other)
        {
            if (other == null)
                throw new EmptyTimeException();

            return secs - other.secs;
        }

        public string WhatLesson()
        {
            MyTime[] start =
            {
                new MyTime(8, 0, 0),
                new MyTime(9, 40, 0),
                new MyTime(11, 20, 0),
                new MyTime(13, 0, 0),
                new MyTime(14, 40, 0),
                new MyTime(16, 20, 0)
            };

            MyTime[] end =
            {
                new MyTime(9, 20, 0),
                new MyTime(11, 0, 0),
                new MyTime(12, 40, 0),
                new MyTime(14, 20, 0),
                new MyTime(16, 0, 0),
                new MyTime(17, 40, 0)
            };

            string[] names =
            {
                "1-ша", "2-га", "3-тя",
                "4-та", "5-та", "6-та"
            };

            for (int i = 0; i < 6; i++)
            {
                if (secs < start[i].secs)
                {
                    if (i == 0)
                        return "Пари ще не почалися";

                    return $"Перерва між {i}-ю та {i + 1}-ю парами";
                }

                if (secs <= end[i].secs)
                    return names[i] + " пара";
            }

            return "Пари вже закінчилися";
        }

        // Нормалізація часу в межах доби
        private static int Zmina(long totalSeconds)
        {
            long secPerDay = 24 * 60 * 60;
            long rest = totalSeconds % secPerDay;

            if (rest < 0)
                rest += secPerDay;

            return (int)rest;
        }
    }
}
