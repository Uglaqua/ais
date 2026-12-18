using System;
using System.Collections.Generic;
using Shared;

namespace AppModel
{
    public interface IModel
    {
        event EventHandler<List<StepRecordDto>> RecordsChanged;

        void AddRecord(StepRecordDto record);
        void UpdateRecord(StepRecordDto record);
        void RemoveRecord(int id);
        bool SearchRecord(int id);
        List<StepRecordDto> GetAll();
        List<StepRecordDto> TopSteps();
        double AverageSteps();
        double TotalDistance();
    }
}
