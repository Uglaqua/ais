using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace StepCounterCons
{
    class Program
    {
        static Logic logic = new Logic();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("===== СЧЕТЧИК ШАГОВ =====");
                Console.WriteLine("1. Добавить запись");
                Console.WriteLine("2. Показать все записи");
                Console.WriteLine("3. Изменить запись");
                Console.WriteLine("4. Удалить запись");
                Console.WriteLine("5. Топ дней по шагам");
                Console.WriteLine("6. Среднее количество шагов");
                Console.WriteLine("7. Общая дистанция");
                Console.WriteLine("0. Выход");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddRecordMenu();
                        break;

                    case "2":
                        ViewRecords();
                        break;

                    case "3":
                        UpdateRecordMenu();
                        break;

                    case "4":
                        DeleteRecordMenu();
                        break;

                    case "5":
                        TopStepsMenu();
                        break;

                    case "6":
                        AverageStepsMenu();
                        break;

                    case "7":
                        TotalDistanceMenu();
                        break;

                    case "0":
                        return;
                }
            }
           
        }
        /// <summary>
        /// ожидание нажатия клавиши Enter
        /// </summary>
        static void ContinueMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
        /// <summary>
        /// вывод всех записей о шагах
        /// </summary>
        static void ViewRecords()
        {
            Console.Clear();

            List<StepRecord> records = logic.GetAll();

            if (records.Count == 0)
            {
                Console.WriteLine("Записей пока нет.");
                ContinueMenu();
                return;
            }

            foreach (StepRecord record in records)
            {
                Console.WriteLine(
                    $"{record.Id} | {record.Date} | {record.Steps} шагов | {record.Distance} км | {record.Calories} калорий");
            }

            ContinueMenu();
        }
        /// <summary>
        /// добавление новой записи
        /// </summary>
        static void AddRecordMenu()
        {
            Console.Clear();

            Console.Write("Введите номер записи: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер должен быть числом.");
                ContinueMenu();
                return;
            }

            if (logic.SearchRecord(id))
            {
                Console.WriteLine("Такой номер уже существует.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите дату: ");
            string date = Console.ReadLine();

            if (!DateTime.TryParse(date, out DateTime correctDate))
            {
                Console.WriteLine("Введите корректную дату.");
                ContinueMenu();
                return;
            }



            if (string.IsNullOrWhiteSpace(date))
            {
                Console.WriteLine("Дата не может быть пустой.");
                ContinueMenu();
                return;
            }


            Console.Write("Введите количество шагов: ");

            if (!int.TryParse(Console.ReadLine(), out int steps))
            {
                Console.WriteLine("Шаги должны быть числом.");
                ContinueMenu();
                return;
            }
            if (steps < 0)
            {
                Console.WriteLine("Количество шагов не может быть отрицательным.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите расстояние (км): ");

            if (!double.TryParse(Console.ReadLine(), out double distance))
            {
                Console.WriteLine("Расстояние должно быть числом.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите количество калорий: ");

            if (!double.TryParse(Console.ReadLine(), out double calories))
            {
                Console.WriteLine("Калории должны быть числом.");
                ContinueMenu();
                return;
            }

            if (id <= 0 || distance < 0 || calories < 0)
            {
                Console.WriteLine("Номер должен быть больше 0, а расстояние и калории не могут быть отрицательными.");
                ContinueMenu();
                return;
            }

            logic.AddRecord(id, date, steps, distance, calories);

            Console.WriteLine("Запись добавлена.");

            ContinueMenu();
        }
        /// <summary>
        /// изменение существующей записи 
        /// </summary>
        static void UpdateRecordMenu()
        {
            Console.Clear();


            List<StepRecord> records = logic.GetAll();

            if (records.Count == 0)
            {
                Console.WriteLine("Записей пока нет.");
                ContinueMenu();
                return;
            }

            Console.WriteLine("Список записей:");

            foreach (StepRecord record in records)
            {
                Console.WriteLine(
                    $"{record.Id} | {record.Date} | {record.Steps} шагов | {record.Distance} км | {record.Calories} калорий");
            }

            Console.WriteLine();


            Console.Write("Введите номер записи: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер должен быть числом.");
                ContinueMenu();
                return;
            }

            if (!logic.SearchRecord(id))
            {
                Console.WriteLine("Запись не найдена.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите новую дату: ");
            string date = Console.ReadLine();


            if (!DateTime.TryParse(date, out DateTime correctDate))
            {
                Console.WriteLine("Введите корректную дату.");
                ContinueMenu();
                return;
            }


            if (string.IsNullOrWhiteSpace(date))
            {
                Console.WriteLine("Дата не может быть пустой.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите новое количество шагов: ");

            if (!int.TryParse(Console.ReadLine(), out int steps))
            {
                Console.WriteLine("Шаги должны быть числом.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите новое расстояние: ");

            if (!double.TryParse(Console.ReadLine(), out double distance))
            {
                Console.WriteLine("Расстояние должно быть числом.");
                ContinueMenu();
                return;
            }

            Console.Write("Введите новое количество калорий: ");

            if (!double.TryParse(Console.ReadLine(), out double calories))
            {
                Console.WriteLine("Калории должны быть числом.");
                ContinueMenu();
                return;
            }

            if (steps < 0 || distance < 0 || calories < 0)
            {
                Console.WriteLine("Значения не могут быть отрицательными.");
                ContinueMenu();
                return;
            }


            logic.UpdateRecord(id, date, steps, distance, calories);

            Console.WriteLine("Запись изменена.");

            ContinueMenu();
        }
        /// <summary>
        /// удаление записи
        /// </summary>
        static void DeleteRecordMenu()
        {
            Console.Clear();


            List<StepRecord> records = logic.GetAll();

            if (records.Count == 0)
            {
                Console.WriteLine("Записей пока нет.");
                ContinueMenu();
                return;
            }

            Console.WriteLine("Список записей:");

            foreach (StepRecord record in records)
            {
                Console.WriteLine(
                    $"{record.Id} | {record.Date} | {record.Steps} шагов | {record.Distance} км | {record.Calories} калорий");
            }

            Console.WriteLine();


            Console.Write("Введите номер записи: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Номер должен быть числом.");
                ContinueMenu();
                return;
            }

            if (!logic.SearchRecord(id))
            {
                Console.WriteLine("Запись не найдена.");
                ContinueMenu();
                return;
            }

            logic.RemoveRecord(id);

            Console.WriteLine("Запись удалена.");

            ContinueMenu();
        }
        /// <summary>
        /// вывод  отсортированные по кол-ву шагов
        /// </summary>
        static void TopStepsMenu()
        {
            Console.Clear();

            List<StepRecord> records = logic.TopSteps();

            if (records.Count == 0)
            {
                Console.WriteLine("Записей пока нет.");
                ContinueMenu();
                return;
            }

            foreach (StepRecord record in records)
            {
                Console.WriteLine(
                    $"{record.Id} | {record.Date} | {record.Steps} шагов | {record.Distance} км | {record.Calories} калорий");
            }

            ContinueMenu();
        }
        /// <summary>
        /// вывод среднего кол-ва
        /// </summary>
        static void AverageStepsMenu()
        {
            Console.Clear();

            double average = logic.AverageSteps();

            Console.WriteLine($"Среднее количество шагов: {average:F2}");

            ContinueMenu();
        }
        /// <summary>
        /// Подсчитывает общую пройденную дистанцию за все записи.
        /// </summary>
        static void TotalDistanceMenu()
        {
            Console.Clear();

            if (logic.GetAll().Count == 0)
            {
                Console.WriteLine("Записи еще не добавлены.");
                ContinueMenu();
                return;
            }

            double total = logic.TotalDistance();

            Console.WriteLine("Общая дистанция: " + total.ToString("F2") + " км");

            ContinueMenu();
        }

    }
}