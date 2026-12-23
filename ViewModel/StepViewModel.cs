using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using AppModel;
using Shared;

namespace ViewModel
{
    public class StepViewModel : BaseViewModel
    {
        private readonly IModel _model;
        private StepRecordDto _selectedRecord;
        private string _message;
        private string _idText;
        private string _dateText;
        private string _stepsText;
        private string _distanceText;
        private string _caloriesText;

        public BindingList<StepRecordDto> Records { get; } = new BindingList<StepRecordDto>();

        public Action AddAction { get; }
        public Action UpdateAction { get; }
        public Action DeleteAction { get; }
        public Action ClearAction { get; }
        public Action ShowAllAction { get; }
        public Action TopAction { get; }

        public Func<int, bool> ConfirmDelete { get; set; }

        public StepViewModel(IModel model)
        {
            _model = model;
            AddAction = () => Run(AddRecord);
            UpdateAction = () => Run(UpdateRecord);
            DeleteAction = () => Run(DeleteRecord);
            ClearAction = ClearInputs;
            ShowAllAction = LoadRecords;
            TopAction = () => Run(ShowTop);

            // После сохранения StepModel присылает актуальные DTO из базы.
            _model.RecordsChanged += (_, records) => DisplayRecords(records);
            ClearInputs();
        }

        public int RecordCount => Records.Count;
        public double AverageSteps { get; private set; }
        public double TotalDistance { get; private set; }
        public bool IsEditing => SelectedRecord != null;
        public bool CanAdd => !IsEditing;
        public string EditorTitle => IsEditing ? "Изменение записи" : "Новая запись";

        public string Message
        {
            get => _message;
            private set { _message = value; OnPropertyChanged(); }
        }

        public StepRecordDto SelectedRecord
        {
            get => _selectedRecord;
            set
            {
                if (_selectedRecord == value)
                    return;

                _selectedRecord = value;
                FillInputs(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEditing));
                OnPropertyChanged(nameof(EditorTitle));
                OnPropertyChanged(nameof(CanAdd));
            }
        }

        // Черновик хранит текст до проверки. Строка таблицы меняется только после записи в БД.
        public string IdText
        {
            get => _idText;
            set { _idText = value; OnPropertyChanged(); }
        }

        public string DateText
        {
            get => _dateText;
            set { _dateText = value; OnPropertyChanged(); }
        }

        public string StepsText
        {
            get => _stepsText;
            set { _stepsText = value; OnPropertyChanged(); }
        }

        public string DistanceText
        {
            get => _distanceText;
            set { _distanceText = value; OnPropertyChanged(); }
        }

        public string CaloriesText
        {
            get => _caloriesText;
            set { _caloriesText = value; OnPropertyChanged(); }
        }

        private void FillInputs(StepRecordDto record)
        {
            IdText = record?.Id.ToString() ?? "";
            DateText = record?.Date ?? DateTime.Today.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            StepsText = record?.Steps.ToString() ?? "";
            DistanceText = record?.Distance.ToString(CultureInfo.InvariantCulture) ?? "";
            CaloriesText = record?.Calories.ToString(CultureInfo.InvariantCulture) ?? "";
            Message = record == null ? "Введите данные или выберите строку таблицы."
                                     : "Для добавления другой записи нажмите «Очистить».";
        }

        private void ClearInputs()
        {
            if (IsEditing)
                SelectedRecord = null;
            else
                FillInputs(null);
        }

        public void LoadRecords()
        {
            Run(() => DisplayRecords(_model.GetAll()));
        }

        private void ShowTop()
        {
            DisplayRecords(_model.TopSteps());
            if (Records.Count > 0)
                Message = "Записи отсортированы по убыванию числа шагов.";
        }

        private void DisplayRecords(List<StepRecordDto> records)
        {
            ClearInputs();
            Records.Clear();
            foreach (StepRecordDto record in records)
                Records.Add(record);

            OnPropertyChanged(nameof(RecordCount));
            AverageSteps = _model.AverageSteps();
            TotalDistance = _model.TotalDistance();
            OnPropertyChanged(nameof(AverageSteps));
            OnPropertyChanged(nameof(TotalDistance));
            if (Records.Count == 0)
                Message = "Записей пока нет. Заполните поля и нажмите «Добавить».";
        }

        private void AddRecord()
        {
            if (!CanAdd)
                return;

            if (!int.TryParse(IdText, out int id) || id <= 0)
            {
                Message = "Введите целый номер записи больше нуля.";
                return;
            }

            if (_model.SearchRecord(id))
            {
                Message = "Запись с таким номером уже существует.";
                return;
            }

            if (!ReadRecord(id, out StepRecordDto record))
                return;

            _model.AddRecord(record);
            Message = "Запись № " + id + " добавлена.";
        }

        private void UpdateRecord()
        {
            if (!IsEditing || !ReadRecord(SelectedRecord.Id, out StepRecordDto record))
                return;

            _model.UpdateRecord(record);
            Message = "Запись № " + record.Id + " изменена.";
        }

        private void DeleteRecord()
        {
            if (!IsEditing)
                return;

            int id = SelectedRecord.Id;
            if (ConfirmDelete?.Invoke(id) != true)
                return;

            _model.RemoveRecord(id);
            Message = "Запись № " + id + " удалена.";
        }

        private bool ReadRecord(int id, out StepRecordDto record)
        {
            record = null;
            if (!DateTime.TryParseExact(DateText, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            {
                Message = "Введите существующую дату в формате ДД.ММ.ГГГГ.";
                return false;
            }

            if (!int.TryParse(StepsText, out int steps) || steps < 0)
            {
                Message = "Число шагов должно быть целым и не меньше нуля.";
                return false;
            }

            if (!ReadNumber(DistanceText, out double distance))
            {
                Message = "Введите расстояние в километрах от нуля.";
                return false;
            }

            if (!ReadNumber(CaloriesText, out double calories))
            {
                Message = "Введите количество калорий от нуля.";
                return false;
            }

            record = new StepRecordDto
            {
                Id = id,
                Date = date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                Steps = steps,
                Distance = distance,
                Calories = calories
            };
            return true;
        }

        private bool ReadNumber(string text, out double value)
        {
            string number = (text ?? "").Trim().Replace(',', '.');
            return double.TryParse(number, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value)
                && value >= 0 && !double.IsInfinity(value);
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                Message = "Ошибка работы с данными. " + error.GetBaseException().Message;
            }
        }
    }
}
