using System;
using System.Collections.Generic;
using System.Globalization;
using AppModel;
using Shared;

namespace Presenter
{
    public class StepPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;

        public StepPresenter(IView view, IModel model)
        {
            _view = view;
            _model = model;

            _view.AddRecordRequested += AddRecord;
            _view.ShowRecordsRequested += ShowRecords;
            _view.UpdateRecordRequested += UpdateRecord;
            _view.DeleteRecordRequested += DeleteRecord;
            _view.TopStepsRequested += TopSteps;
            _view.AverageStepsRequested += AverageSteps;
            _view.TotalDistanceRequested += TotalDistance;
            _model.RecordsChanged += Model_RecordsChanged;
        }

        private void Model_RecordsChanged(object sender, List<StepRecordDto> records)
        {
            _view.DisplayRecords(records);
            _view.ClearInputs();
        }

        private void ShowRecords(object sender, EventArgs e)
        {
            _view.DisplayRecords(_model.GetAll());
        }

        private void AddRecord(object sender, EventArgs e)
        {
            if (!ReadId(out int id))
                return;

            if (_model.SearchRecord(id))
            {
                _view.ShowMessage("Запись с таким номером уже существует.");
                return;
            }

            if (!ReadRecord(id, out StepRecordDto record))
                return;

            _model.AddRecord(record);
            _view.ShowMessage("Запись добавлена.");
        }

        private void UpdateRecord(object sender, EventArgs e)
        {
            if (!ReadExistingId(out int id))
                return;

            if (!ReadRecord(id, out StepRecordDto record))
                return;

            _model.UpdateRecord(record);
            _view.ShowMessage("Запись изменена.");
        }

        private void DeleteRecord(object sender, EventArgs e)
        {
            if (!ReadExistingId(out int id))
                return;

            _model.RemoveRecord(id);
            _view.ShowMessage("Запись удалена.");
        }

        private bool ReadId(out int id)
        {
            if (!int.TryParse(_view.IdText, out id) || id <= 0)
            {
                _view.ShowMessage("Введите целый номер записи больше нуля.");
                return false;
            }
            return true;
        }

        private bool ReadExistingId(out int id)
        {
            if (!ReadId(out id))
                return false;

            if (!_model.SearchRecord(id))
            {
                _view.ShowMessage("Запись с таким номером не найдена.");
                return false;
            }
            return true;
        }

        private bool ReadRecord(int id, out StepRecordDto record)
        {
            record = null;
            if (!DateTime.TryParseExact(_view.DateText, "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                _view.ShowMessage("Введите дату в формате ДД.ММ.ГГГГ, например 12.03.2026.");
                return false;
            }

            if (!int.TryParse(_view.StepsText, out int steps) || steps < 0)
            {
                _view.ShowMessage("Введите целое число шагов от нуля.");
                return false;
            }

            if (!ReadNumber(_view.DistanceText, out double distance))
            {
                _view.ShowMessage("Введите расстояние в километрах от нуля.");
                return false;
            }

            if (!ReadNumber(_view.CaloriesText, out double calories))
            {
                _view.ShowMessage("Введите количество калорий от нуля.");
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

        private void TopSteps(object sender, EventArgs e)
        {
            List<StepRecordDto> records = _model.TopSteps();
            if (records.Count == 0)
                _view.ShowMessage("Записей пока нет.");
            else
                _view.ShowTopSteps(records);
        }

        private void AverageSteps(object sender, EventArgs e)
        {
            if (_model.GetAll().Count == 0)
                _view.ShowMessage("Записей пока нет.");
            else
                _view.ShowAverageSteps(_model.AverageSteps());
        }

        private void TotalDistance(object sender, EventArgs e)
        {
            if (_model.GetAll().Count == 0)
                _view.ShowMessage("Записей пока нет.");
            else
                _view.ShowTotalDistance(_model.TotalDistance());
        }
    }
}
