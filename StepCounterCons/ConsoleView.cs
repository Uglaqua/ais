using System;
using System.Collections.Generic;
using Shared;

namespace StepCounterCons
{
    public class ConsoleView : IView
    {
        public event EventHandler AddRecordRequested;
        public event EventHandler ShowRecordsRequested;
        public event EventHandler UpdateRecordRequested;
        public event EventHandler DeleteRecordRequested;
        public event EventHandler TopStepsRequested;
        public event EventHandler AverageStepsRequested;
        public event EventHandler TotalDistanceRequested;

        public string IdText { get; private set; }
        public string DateText { get; private set; }
        public string StepsText { get; private set; }
        public string DistanceText { get; private set; }
        public string CaloriesText { get; private set; }

        private bool _hasRecords;

        public void Run()
        {
            while (true)
            {
                if (!Console.IsOutputRedirected)
                    Console.Clear();

                Console.WriteLine("===== СЧЁТЧИК ШАГОВ =====");
                Console.WriteLine("1. Добавить запись");
                Console.WriteLine("2. Показать все записи");
                Console.WriteLine("3. Изменить запись");
                Console.WriteLine("4. Удалить запись");
                Console.WriteLine("5. Топ дней по шагам");
                Console.WriteLine("6. Среднее количество шагов");
                Console.WriteLine("7. Общая дистанция");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");
                string choice = Console.ReadLine();
                if (choice == null || choice == "0")
                    return;

                if (choice == "1")
                {
                    ReadFields();
                    AddRecordRequested?.Invoke(this, EventArgs.Empty);
                }
                else if (choice == "2")
                    ShowRecordsRequested?.Invoke(this, EventArgs.Empty);
                else if (choice == "3" || choice == "4")
                {
                    ShowRecordsRequested?.Invoke(this, EventArgs.Empty);
                    if (_hasRecords && choice == "3")
                    {
                        ReadFields();
                        UpdateRecordRequested?.Invoke(this, EventArgs.Empty);
                    }
                    else if (_hasRecords)
                    {
                        Console.Write("Номер записи для удаления: ");
                        IdText = Console.ReadLine();
                        DeleteRecordRequested?.Invoke(this, EventArgs.Empty);
                    }
                }
                else if (choice == "5")
                    TopStepsRequested?.Invoke(this, EventArgs.Empty);
                else if (choice == "6")
                    AverageStepsRequested?.Invoke(this, EventArgs.Empty);
                else if (choice == "7")
                    TotalDistanceRequested?.Invoke(this, EventArgs.Empty);
                else
                    ShowMessage("Выберите пункт от 0 до 7.");

                Console.WriteLine("Нажмите Enter для продолжения.");
                Console.ReadLine();
            }
        }

        private void ReadFields()
        {
            Console.Write("Номер записи: ");
            IdText = Console.ReadLine();
            Console.Write("Дата (ДД.ММ.ГГГГ): ");
            DateText = Console.ReadLine();
            Console.Write("Количество шагов: ");
            StepsText = Console.ReadLine();
            Console.Write("Расстояние (км): ");
            DistanceText = Console.ReadLine();
            Console.Write("Калории: ");
            CaloriesText = Console.ReadLine();
        }

        public void DisplayRecords(List<StepRecordDto> records)
        {
            _hasRecords = records.Count > 0;
            if (!_hasRecords)
                ShowMessage("Записей пока нет.");
            else
                PrintRecords(records);
        }

        private void PrintRecords(List<StepRecordDto> records)
        {
            Console.WriteLine("Номер | Дата | Шаги | Расстояние | Калории");
            foreach (StepRecordDto record in records)
            {
                Console.WriteLine($"{record.Id} | {record.Date} | {record.Steps} | " +
                    $"{record.Distance} км | {record.Calories}");
            }
        }

        public void ShowTopSteps(List<StepRecordDto> records)
        {
            Console.WriteLine("Топ дней по шагам");
            PrintRecords(records);
        }

        public void ShowAverageSteps(double average)
        {
            Console.WriteLine($"Среднее количество шагов: {average:F2}");
        }

        public void ShowTotalDistance(double distance)
        {
            Console.WriteLine($"Общая дистанция: {distance:F2} км");
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void ClearInputs()
        {
            IdText = DateText = StepsText = DistanceText = CaloriesText = "";
        }
    }
}
