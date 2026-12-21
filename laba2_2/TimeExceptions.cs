
using System;

namespace MyTimeLab
{
    class TimeException : Exception
    {
        public TimeException(string message) : base(message)
        {
        }
    }

    class InvalidHourException : TimeException
    {
        public InvalidHourException(): base("Години повинні бути в межах 0-23.")
        {
        }
    }

    class InvalidMinuteException : TimeException
    {
        public InvalidMinuteException() : base("Хвилини повинні бути в межах 0-59.")
        {
        }
    }

    class InvalidSecondException : TimeException
    {
        public InvalidSecondException(): base("Секунди повинні бути в межах 0-59.")
        {
        }
    }

    class EmptyTimeException : TimeException
    {
        public EmptyTimeException(): base("Об'єкт часу відсутній.")
        {
        }
    }
}
