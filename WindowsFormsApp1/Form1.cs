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
    public partial class Form1 : Form
    {
        private Logic logic = new Logic();
        public Form1()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (logic.GetAll().Count == 0)
            {
                MessageBox.Show("Записи еще не добавлены");
                return;
            }

            Form2 form2 = new Form2(logic, Form2.Mode.Average);
            form2.ShowDialog();
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBoxId.Text);
            string date = textBoxDate.Text;
            int steps = int.Parse(textBoxSteps.Text);
            double distance = double.Parse(textBoxDistance.Text);
            double calories = double.Parse(textBoxCalories.Text);

            if (logic.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером уже существует");
                return;
            }

            logic.AddRecord(id, date, steps, distance, calories);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = logic.GetAll();

            MessageBox.Show("Запись добавлена");
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBoxId.Text);
            string date = textBoxDate.Text;
            int steps = int.Parse(textBoxSteps.Text);
            double distance = double.Parse(textBoxDistance.Text);
            double calories = double.Parse(textBoxCalories.Text);

            if (!logic.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером не найдена");
                return;
            }

            logic.UpdateRecord(id, date, steps, distance, calories);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = logic.GetAll();

            MessageBox.Show("Запись изменена");
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(textBoxId.Text);

            if (!logic.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером не найдена");
                return;
            }

            logic.RemoveRecord(id);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = logic.GetAll();

            MessageBox.Show("Запись удалена");
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = logic.GetAll();
        }

        private void buttonTop_Click(object sender, EventArgs e)
        {
            if (logic.GetAll().Count == 0)
            {
                MessageBox.Show("Записи еще не добавлены");
                return;
            }

            Form2 form2 = new Form2(logic, Form2.Mode.Top);
            form2.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
