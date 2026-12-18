using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
        }

        public void DisplayTop(List<StepRecordDto> records)
        {
            Text = "Топ дней по шагам";
            labelAverage.Visible = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.DataSource = records;
        }

        public void DisplayResult(string title, string result)
        {
            Text = title;
            dataGridView1.Visible = false;
            labelAverage.Text = title + ": " + result;
            labelAverage.Top = 25;
            buttonBack.Top = labelAverage.Bottom + 25;
            ClientSize = new System.Drawing.Size(
                Math.Max(360, labelAverage.Right + 30), buttonBack.Bottom + 20);
            buttonBack.Left = (ClientSize.Width - buttonBack.Width) / 2;
            buttonBack.Top = ClientSize.Height - buttonBack.Height - 20;
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
