using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogical;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public enum Mode
        {
            Top,
            Average,

            TotalDistance
        }

        private IStepBusinessService _businessService;
        private Mode mode;
        public Form2(IStepBusinessService businessService, Mode mode)
        {
            InitializeComponent();

            _businessService = businessService;
            this.mode = mode;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (mode == Mode.Top)
            {
                labelAverage.Visible = false;
                dataGridView1.DataSource = _businessService.TopSteps();
            }
            else if (mode == Mode.Average)
            {
                dataGridView1.Visible = false;

                labelAverage.Text =
                    "Среднее количество шагов: " + _businessService.AverageSteps();
            }
            else if (mode == Mode.TotalDistance)
            {
                dataGridView1.Visible = false;

                labelAverage.Text =
                    "Общая дистанция: " + _businessService.TotalDistance().ToString("F2") + " км";
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
