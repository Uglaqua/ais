using System;
using System.Collections.Generic;
using BusinessLogical;
using Model;
using Shared;

namespace AppModel
{
    public class StepModel : IModel
    {
        private readonly IStepCrudService _crudService;
        private readonly IStepBusinessService _businessService;

        public event EventHandler<List<StepRecordDto>> RecordsChanged;

        public StepModel(IStepCrudService crudService, IStepBusinessService businessService)
        {
            _crudService = crudService;
            _businessService = businessService;
        }

        public void AddRecord(StepRecordDto record)
        {
            _crudService.AddRecord(record.Id, record.Date, record.Steps, record.Distance, record.Calories);
            OnRecordsChanged();
        }

        public void UpdateRecord(StepRecordDto record)
        {
            _crudService.UpdateRecord(record.Id, record.Date, record.Steps, record.Distance, record.Calories);
            OnRecordsChanged();
        }

        public void RemoveRecord(int id)
        {
            _crudService.RemoveRecord(id);
            OnRecordsChanged();
        }

        private void OnRecordsChanged()
        {
            RecordsChanged?.Invoke(this, GetAll());
        }

        public bool SearchRecord(int id)
        {
            return _crudService.SearchRecord(id);
        }

        public List<StepRecordDto> GetAll()
        {
            return ConvertToDto(_businessService.GetAll());
        }

        public List<StepRecordDto> TopSteps()
        {
            return ConvertToDto(_businessService.TopSteps());
        }

        public double AverageSteps()
        {
            return _businessService.AverageSteps();
        }

        public double TotalDistance()
        {
            return _businessService.TotalDistance();
        }

        private List<StepRecordDto> ConvertToDto(List<StepRecord> records)
        {
            var result = new List<StepRecordDto>();
            foreach (StepRecord record in records)
            {
                result.Add(new StepRecordDto
                {
                    Id = record.Id,
                    Date = record.Date,
                    Steps = record.Steps,
                    Distance = record.Distance,
                    Calories = record.Calories
                });
            }
            return result;
        }
    }
}
