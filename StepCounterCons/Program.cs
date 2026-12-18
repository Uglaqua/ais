using BusinessLogical;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Ninject;

namespace StepCounterCons
{
    class Program
    {
        static IStepBusinessService _businessService;

        static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            _businessService = kernel.Get<IStepBusinessService>();
            IStepCrudService crudService = kernel.Get<IStepCrudService>();

            while (true)
            {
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
            void ContinueMenu()
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter...");
                Console.ReadLine();
            }
            /// <summary>
            /// вывод всех записей о шагах
            /// </summary>
             void ViewRecords()
            {
                Console.Clear();

                List<StepRecord> records = _businessService.GetAll();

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
             void AddRecordMenu()
            {
                Console.Clear();

                Console.Write("Введите номер записи: ");

                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Номер должен быть числом.");
                    ContinueMenu();
                    return;
                }

                if (crudService.SearchRecord(id))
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

                crudService.AddRecord(id, date, steps, distance, calories);

                Console.WriteLine("Запись добавлена.");

                ContinueMenu();
            }
            /// <summary>
            /// изменение существующей записи 
            /// </summary>
             void UpdateRecordMenu()
            {
                Console.Clear();

                List<StepRecord> records = _businessService.GetAll();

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

                if (!crudService.SearchRecord(id))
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

                crudService.UpdateRecord(id, date, steps, distance, calories);

                Console.WriteLine("Запись изменена.");

                ContinueMenu();
            }
            /// <summary>
            /// удаление записи
            /// </summary>
             void DeleteRecordMenu()
            {
                Console.Clear();

                List<StepRecord> records = _businessService.GetAll();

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

                if (!crudService.SearchRecord(id))
                {
                    Console.WriteLine("Запись не найдена.");
                    ContinueMenu();
                    return;
                }

                crudService.RemoveRecord(id);

                Console.WriteLine("Запись удалена.");

                ContinueMenu();
            }
            /// <summary>
            /// вывод  отсортированные по кол-ву шагов
            /// </summary>
             void TopStepsMenu()
            {
                Console.Clear();

                List<StepRecord> records = _businessService.TopSteps();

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
             void AverageStepsMenu()
            {
                Console.Clear();

                double average = _businessService.AverageSteps();

                Console.WriteLine($"Среднее количество шагов: {average:F2}");

                ContinueMenu();
            }
            /// <summary>
            /// Подсчитывает общую пройденную дистанцию за все записи.
            /// </summary>
             void TotalDistanceMenu()
            {
                Console.Clear();

                if (_businessService.GetAll().Count == 0)
                {
                    Console.WriteLine("Записи еще не добавлены.");
                    ContinueMenu();
                    return;
                }

                double total = _businessService.TotalDistance();

                Console.WriteLine("Общая дистанция: " + total.ToString("F2") + " км");

                ContinueMenu();
            }
        }
    }
}