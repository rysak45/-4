using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PatientScheduleApp
{
    public class Appointment
    {
        public DateTime Date { get; set; }
        public int Hour { get; set; }
        public string PatientName { get; set; }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd} {Hour:00}:00 – {PatientName}";
        }
    }

    public class Schedule
    {
        private List<Appointment> appointments = new List<Appointment>();

        public bool AddAppointment(DateTime date, int hour, string patient)
        {
            if (hour < 0 || hour > 23) return false;
            if (string.IsNullOrWhiteSpace(patient)) return false;
            if (appointments.Any(a => a.Date == date && a.Hour == hour)) return false;
            appointments.Add(new Appointment { Date = date, Hour = hour, PatientName = patient });
            return true;
        }

        public bool RemoveAppointment(DateTime date, int hour, string patient)
        {
            var app = appointments.FirstOrDefault(a => a.Date == date && a.Hour == hour && a.PatientName == patient);
            if (app == null) return false;
            return appointments.Remove(app);
        }

        public List<Appointment> GetAppointmentsByDate(DateTime date)
        {
            return appointments.Where(a => a.Date == date).OrderBy(a => a.Hour).ToList();
        }

        public void PrintAll()
        {
            if (appointments.Count == 0)
            {
                Console.WriteLine("Расписание пусто.");
                return;
            }
            foreach (var a in appointments.OrderBy(a => a.Date).ThenBy(a => a.Hour))
                Console.WriteLine(a);
        }

        public void SaveToFile(string filename)
        {
            using (StreamWriter sw = new StreamWriter(filename))
            {
                foreach (var a in appointments)
                    sw.WriteLine($"{a.Date:yyyy-MM-dd};{a.Hour};{a.PatientName}");
            }
            Console.WriteLine($"Сохранено в {filename}");
        }

        public void LoadFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }
            var newList = new List<Appointment>();
            foreach (var line in File.ReadLines(filename))
            {
                var parts = line.Split(';');
                if (parts.Length == 3 && DateTime.TryParse(parts[0], out DateTime date) && int.TryParse(parts[1], out int hour))
                {
                    newList.Add(new Appointment { Date = date, Hour = hour, PatientName = parts[2] });
                }
            }
            appointments = newList;
            Console.WriteLine($"Загружено из {filename}, {appointments.Count} записей.");
        }
    }

    class Program
    {
        static Schedule schedule = new Schedule();
        const string dataFile = "schedule.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            schedule.LoadFromFile(dataFile);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- РАСПИСАНИЕ ПРИЁМА ПАЦИЕНТОВ ---");
                Console.WriteLine("1. Добавить запись");
                Console.WriteLine("2. Удалить запись");
                Console.WriteLine("3. Показать всё расписание");
                Console.WriteLine("4. Показать расписание на день");
                Console.WriteLine("5. Сохранить в файл");
                Console.WriteLine("6. Загрузить из файла");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": DeleteRecord(); break;
                    case "3": schedule.PrintAll(); break;
                    case "4": PrintByDate(); break;
                    case "5": schedule.SaveToFile(dataFile); break;
                    case "6": schedule.LoadFromFile(dataFile); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        static void AddRecord()
        {
            Console.Write("Дата (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Ошибка даты.");
                return;
            }
            Console.Write("Час (0-23): ");
            if (!int.TryParse(Console.ReadLine(), out int hour))
            {
                Console.WriteLine("Ошибка часа.");
                return;
            }
            Console.Write("Фамилия пациента: ");
            string name = Console.ReadLine().Trim();
            if (schedule.AddAppointment(date, hour, name))
                Console.WriteLine("Запись добавлена.");
            else
                Console.WriteLine("Ошибка: время занято или данные некорректны.");
        }

        static void DeleteRecord()
        {
            Console.Write("Дата (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Ошибка даты.");
                return;
            }
            Console.Write("Час (0-23): ");
            if (!int.TryParse(Console.ReadLine(), out int hour))
            {
                Console.WriteLine("Ошибка часа.");
                return;
            }
            Console.Write("Фамилия пациента: ");
            string name = Console.ReadLine().Trim();
            if (schedule.RemoveAppointment(date, hour, name))
                Console.WriteLine("Запись удалена.");
            else
                Console.WriteLine("Запись не найдена.");
        }

        static void PrintByDate()
        {
            Console.Write("Дата (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Ошибка даты.");
                return;
            }
            var list = schedule.GetAppointmentsByDate(date);
            if (list.Count == 0)
                Console.WriteLine("Нет записей на эту дату.");
            else
                foreach (var a in list)
                    Console.WriteLine(a);
        }
    }
}