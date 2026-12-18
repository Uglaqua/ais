using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form, IView
    {
        public event EventHandler AddRecordRequested;
        public event EventHandler ShowRecordsRequested;
        public event EventHandler UpdateRecordRequested;
        public event EventHandler DeleteRecordRequested;
        public event EventHandler TopStepsRequested;
        public event EventHandler AverageStepsRequested;
        public event EventHandler TotalDistanceRequested;

        public string IdText => textBoxId.Text;
        public string DateText => textBoxDate.Text;
        public string StepsText => textBoxSteps.Text;
        public string DistanceText => textBoxDistance.Text;
        public string CaloriesText => textBoxCalories.Text;

        public Form1()
        {
            InitializeComponent();
            MinimumSize = Size;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowRecordsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddRecordRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            ShowRecordsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            UpdateRecordRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            DeleteRecordRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonTop_Click(object sender, EventArgs e)
        {
            TopStepsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonAverage_Click(object sender, EventArgs e)
        {
            AverageStepsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonTotalDistance_Click(object sender, EventArgs e)
        {
            TotalDistanceRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayRecords(List<StepRecordDto> records)
        {
            dataGridView1.DataSource = records;
        }

        public void ShowTopSteps(List<StepRecordDto> records)
        {
            using (var form = new Form2())
            {
                form.DisplayTop(records);
                form.ShowDialog(this);
            }
        }

        public void ShowAverageSteps(double average)
        {
            ShowResult("Среднее количество шагов", average.ToString("F2"));
        }

        public void ShowTotalDistance(double distance)
        {
            ShowResult("Общая дистанция", distance.ToString("F2") + " км");
        }

        private void ShowResult(string title, string result)
        {
            using (var form = new Form2())
            {
                form.DisplayResult(title, result);
                form.ShowDialog(this);
            }
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(this, message, "Счётчик шагов");
        }

        public void ClearInputs()
        {
            textBoxId.Clear();
            textBoxDate.Clear();
            textBoxSteps.Clear();
            textBoxDistance.Clear();
            textBoxCalories.Clear();
            textBoxId.Focus();
        }
    }
}
