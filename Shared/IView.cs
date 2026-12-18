using System;
using System.Collections.Generic;

namespace Shared
{
    public interface IView
    {
        event EventHandler AddRecordRequested;
        event EventHandler ShowRecordsRequested;
        event EventHandler UpdateRecordRequested;
        event EventHandler DeleteRecordRequested;
        event EventHandler TopStepsRequested;
        event EventHandler AverageStepsRequested;
        event EventHandler TotalDistanceRequested;

        string IdText { get; }
        string DateText { get; }
        string StepsText { get; }
        string DistanceText { get; }
        string CaloriesText { get; }

        void DisplayRecords(List<StepRecordDto> records);
        void ShowTopSteps(List<StepRecordDto> records);
        void ShowAverageSteps(double average);
        void ShowTotalDistance(double distance);
        void ShowMessage(string message);
        void ClearInputs();
    }
}
