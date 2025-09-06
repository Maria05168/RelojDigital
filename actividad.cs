using System;
using System.Collections.Generic;

namespace Taller01
{
    // Clase Time
    public class Time : IComparable<Time>
    {
        // ===========================
        // 🔹 CAMPOS PRIVADOS
        // ===========================
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        // ===========================
        // 🔹 PROPIEDADES
        // ===========================
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value))
                    throw new ArgumentException($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value))
                    throw new ArgumentException($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value))
                    throw new ArgumentException($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value))
                    throw new ArgumentException($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        // ===========================
        // 🔹 CONSTRUCTORES (Sobrecargas)
        // ===========================
        public Time() { Hour = 0; Minute = 0; Second = 0; Millisecond = 0; }

        public Time(int hour) { Hour = hour; Minute = 0; Second = 0; Millisecond = 0; }

        public Time(int hour, int minute) { Hour = hour; Minute = minute; Second = 0; Millisecond = 0; }

        public Time(int hour, int minute, int second)
        {
            Hour = hour; Minute = minute; Second = second; Millisecond = 0;
        }

        public Time(int hour, int minute, int second, int millisecond)
        {
            Hour = hour; Minute = minute; Second = second; Millisecond = millisecond;
        }

        // ===========================
        // 🔹 MÉTODOS DE VALIDACIÓN
        // ===========================
        // ===== Validaciones (solo booleanos, sin lanzar)
        private bool ValidHour(int h) => h >= 0 && h <= 23;
        private bool ValidMinute(int m) => m >= 0 && m <= 59;
        private bool ValidSecond(int s) => s >= 0 && s <= 59;
        private bool ValidMillisecond(int ms) => ms >= 0 && ms <= 999;

        // ===========================
        // 🔹 MÉTODOS DE CONVERSIÓN
        // ===========================
        public long ToMilliseconds()
        {
            // Si hay cualquier componente inválido, retornar 0 (especificación).
            if (!ValidHour(_hour) || !ValidMinute(_minute) || !ValidSecond(_second) || !ValidMillisecond(_millisecond))
                return 0L;

            // Cálculo: (((H * 60) + M) * 60 + S) * 1000 + ms
            long hoursInMs = (long)_hour * 60L * 60L * 1000L;          // H * 3,600,000
            long minutesInMs = (long)_minute * 60L * 1000L;           // M * 60,000
            long secondsInMs = (long)_second * 1000L;                 // S * 1,000
            long totalMs = hoursInMs + minutesInMs + secondsInMs + _millisecond;
            return totalMs;
        }
        public long ToSeconds()
        {
            // Si hay cualquier componente inválido, retornar 0.
            if (!ValidHour(_hour) || !ValidMinute(_minute) || !ValidSecond(_second))
                return 0L;

            long hoursInSec = (long)_hour * 3600L;   // H * 3600
            long minutesInSec = (long)_minute * 60L; // M * 60
            long totalSec = hoursInSec + minutesInSec + _second;
            return totalSec;
        }
        public long ToMinutes()
        {
            // Si hay cualquier componente inválido (hora/minuto), retornar 0.
            if (!ValidHour(_hour) || !ValidMinute(_minute))
                return 0L;

            long totalMin = (long)_hour * 60L + _minute;
            return totalMin;
        }

        // ===========================
        // 🔹 MÉTODOS DE OPERACIÓN
        // ===========================
        public Time Add(Time other)
        {
            const int MillisecondsInDay = 24 * 60 * 60 * 1000;
            long ms1 = this.ToMilliseconds();
            long ms2 = other.ToMilliseconds();

            long sum = ms1 + ms2;
            sum = sum % MillisecondsInDay;

            int hour = (int)(sum / (60 * 60 * 1000));
            int minute = (int)((sum / (60 * 1000)) % 60);
            int second = (int)((sum / 1000) % 60);
            int millisecond = (int)(sum % 1000);

            return new Time(hour, minute, second, millisecond);
        }

        public bool IsOtherDay(Time other)
        {
            const int MillisecondsInDay = 24 * 60 * 60 * 1000;
            long ms1 = this.ToMilliseconds();
            long ms2 = other.ToMilliseconds();
            return (ms1 + ms2) >= MillisecondsInDay;
        }

        // ===========================
        // 🔹 REPRESENTACIÓN
        // ===========================
        public override string ToString()
        {
            // Validar en orden (fail-fast) y lanzar excepción con mensaje EXACTO si alguno es inválido.
            if (!ValidHour(_hour))
                throw new ArgumentException($"The hour: {_hour}, is not valid.");
            if (!ValidMinute(_minute))
                throw new ArgumentException($"The minute: {_minute}, is not valid.");
            if (!ValidSecond(_second))
                throw new ArgumentException($"The second: {_second}, is not valid.");
            if (!ValidMillisecond(_millisecond))
                throw new ArgumentException($"The millisecond: {_millisecond}, is not valid.");

            // Convertir a formato 12h
            int displayHour = (_hour % 12) == 0 ? 12 : (_hour % 12);
            string ampm = _hour < 12 ? "AM" : "PM";

            // Formateo con ceros a la izquierda y milisegundos a 3 dígitos
            return $"{displayHour:00}:{_minute:00}:{_second:00}.{_millisecond:000} {ampm}";
        }

        // ===========================
        // 🔹 OPERACIÓN RESTA
        // ===========================
        public Time Subtract(Time other)
        {
            const int MillisecondsInDay = 24 * 60 * 60 * 1000;
            long ms1 = this.ToMilliseconds();
            long ms2 = other.ToMilliseconds();

            long diff = ms1 - ms2;
            if (diff < 0)
                diff += MillisecondsInDay;

            int hour = (int)(diff / (60 * 60 * 1000));
            int minute = (int)((diff / (60 * 1000)) % 60);
            int second = (int)((diff / (1000)) % 60);
            int millisecond = (int)(diff % 1000);

            return new Time(hour, minute, second, millisecond);
        }

        // ===========================
        // 🔹 COMPARACIONES
        // ===========================
        public int CompareTo(Time other)
        {
            if (other == null) return 1;
            long ms1 = this.ToMilliseconds();
            long ms2 = other.ToMilliseconds();
            if (ms1 < ms2) return -1;
            if (ms1 > ms2) return 1;
            return 0;
        }

        public static bool operator <(Time t1, Time t2)
        {
            return t1.ToMilliseconds() < t2.ToMilliseconds();
        }

        public static bool operator >(Time t1, Time t2)
        {
            return t1.ToMilliseconds() > t2.ToMilliseconds();
        }

        public static bool operator ==(Time t1, Time t2)
        {
            if (ReferenceEquals(t1, t2)) return true;
            if (ReferenceEquals(t1, null) || ReferenceEquals(t2, null)) return false;
            return t1.ToMilliseconds() == t2.ToMilliseconds();
        }

        public static bool operator !=(Time t1, Time t2)
        {
            return !(t1 == t2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Time other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return ToMilliseconds().GetHashCode();
        }

        // ===========================
        // 🔹 DIFERENCIA ABSOLUTA
        // ===========================
        public Time Difference(Time other)
        {
            long ms1 = this.ToMilliseconds();
            long ms2 = other.ToMilliseconds();
            long diff = ms1 - ms2;
            if (diff < 0) diff = -diff;

            int hour = (int)(diff / (60 * 60 * 1000));
            int minute = (int)((diff / (60 * 1000)) % 60);
            int second = (int)((diff / (1000)) % 60);
            int millisecond = (int)(diff % 1000);

            return new Time(hour, minute, second, millisecond);
        }

        // ===========================
        // 🔹 PARSEO DESDE STRING
        // ===========================
        public static Time Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("entrada inválida.");

            var parts = input.Trim().Split(' ');
            if (parts.Length != 2)
                throw new ArgumentException("formato inválido.");

            var timePart = parts[0];
            var ampm = parts[1].ToUpper();

            if (ampm != "AM" && ampm != "PM")
                throw new ArgumentException("formato inválido.");

            var timeFields = timePart.Split(':');
            if (timeFields.Length != 3)
                throw new ArgumentException("formato inválido.");

            int hour, minute, second, millisecond;
            if (!int.TryParse(timeFields[0], out hour))
                throw new ArgumentException("formato inválido.");
            if (!int.TryParse(timeFields[1], out minute))
                throw new ArgumentException("formato inválido.");

            var secMs = timeFields[2].Split('.');
            if (secMs.Length != 2)
                throw new ArgumentException("formato inválido.");
            if (!int.TryParse(secMs[0], out second))
                throw new ArgumentException("formato inválido.");
            if (!int.TryParse(secMs[1], out millisecond))
                throw new ArgumentException("formato inválido.");

            // Validación de rangos y formato 12h
            if (hour < 1 || hour > 12)
                throw new ArgumentException($"The hour: {hour}, is not valid.");
            if (minute < 0 || minute > 59)
                throw new ArgumentException($"The minute: {minute}, is not valid.");
            if (second < 0 || second > 59)
                throw new ArgumentException($"The second: {second}, is not valid.");
            if (millisecond < 0 || millisecond > 999)
                throw new ArgumentException($"The millisecond: {millisecond}, is not valid.");

            // Convertir a 24h
            int hour24 = hour % 12;
            if (ampm == "PM") hour24 += 12;
            if (ampm == "AM" && hour == 12) hour24 = 0;

            return new Time(hour24, minute, second, millisecond);
        }

        // ===========================
        // 🔹 PROGRAMA PRINCIPAL
        // ===========================
        class Program
        {
            static void Main(string[] args)
            {
                try
                {
                    // Creación de objetos según el ejercicio
                    var t1 = new Time();
                    var t2 = new Time(14);
                    var t3 = new Time(9, 34);
                    var t4 = new Time(19, 45, 56);
                    var t5 = new Time(23, 3, 45, 678);

                    var times = new List<Time> { t1, t2, t3, t4, t5 };

                    // Iteramos sobre cada tiempo y mostramos resultados
                    foreach (Time time in times)
                    {
                        Console.WriteLine($"Time: {time}");
                        Console.WriteLine($"\tMilliseconds : {time.ToMilliseconds(),15:N0}");
                        Console.WriteLine($"\tSeconds      : {time.ToSeconds(),15:N0}");
                        Console.WriteLine($"\tMinutes      : {time.ToMinutes(),15:N0}");
                        Console.WriteLine($"\tAdd          : {time.Add(t3),15}");
                        Console.WriteLine($"\tIs Other day : {time.IsOtherDay(t3)}");
                        Console.WriteLine();
                    }

                    // Ejemplo con error (fase 7 validaciones)
                    var t6 = new Time(45, -7, 90, -87);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        
    }}
