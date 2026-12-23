using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    public class StepRecordDto : INotifyPropertyChanged
    {
        private int _id;
        private string _date;
        private int _steps;
        private double _distance;
        private double _calories;

        public int Id
        {
            get => _id;
            set
            {
                if (_id == value)
                    return;

                _id = value;
                OnPropertyChanged();
            }
        }

        public string Date
        {
            get => _date;
            set
            {
                if (_date == value)
                    return;

                _date = value;
                OnPropertyChanged();
            }
        }

        public int Steps
        {
            get => _steps;
            set
            {
                if (_steps == value)
                    return;

                _steps = value;
                OnPropertyChanged();
            }
        }

        public double Distance
        {
            get => _distance;
            set
            {
                if (_distance == value)
                    return;

                _distance = value;
                OnPropertyChanged();
            }
        }

        public double Calories
        {
            get => _calories;
            set
            {
                if (_calories == value)
                    return;

                _calories = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
