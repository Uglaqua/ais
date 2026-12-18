using BusinessLogical;
using System;
using Model;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Ninject;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private IStepCrudService _crudService;
        private IStepBusinessService _businessService;
        private void UpdateList()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _businessService.GetAll();
        }
        public Form1()
        {
            InitializeComponent();
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            _crudService = kernel.Get<IStepCrudService>();
            _businessService = kernel.Get<IStepBusinessService>();

            UpdateList();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (_businessService.GetAll().Count == 0)
            {
                MessageBox.Show("Записи еще не добавлены");
                return;
            }

            Form2 form2 = new Form2(_businessService, Form2.Mode.Average);
            form2.ShowDialog();
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxId.Text, out int id))
            {
                MessageBox.Show("Номер записи должен быть числом");
                return;
            }
            string date = textBoxDate.Text;

            if (!DateTime.TryParse(date, out DateTime correctDate))
            {
                MessageBox.Show("Введите корректную дату");
                return;
            }


            if (!int.TryParse(textBoxSteps.Text, out int steps))
            {
                MessageBox.Show("Количество шагов должно быть числом");
                return;
            }

            if (!double.TryParse(textBoxDistance.Text, out double distance))
            {
                MessageBox.Show("Расстояние должно быть числом");
                return;
            }

            if (!double.TryParse(textBoxCalories.Text, out double calories))
            {
                MessageBox.Show("Калории должны быть числом");
                return;
            }

            if (_crudService.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером уже существует");
                return;
            }

            if (id <= 0)
            {
                MessageBox.Show("Номер записи должен быть больше 0");
                return;
            }

            if (steps < 0 || distance < 0 || calories < 0)
            {
                MessageBox.Show("Шаги, расстояние и калории не могут быть отрицательными");
                return;
            }

            _crudService.AddRecord(id, date, steps, distance, calories);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _businessService.GetAll();

            textBoxId.Clear();
            textBoxDate.Clear();
            textBoxSteps.Clear();
            textBoxDistance.Clear();
            textBoxCalories.Clear();

            MessageBox.Show("Запись добавлена");
        }
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxId.Text) || string.IsNullOrWhiteSpace(textBoxDate.Text) || string.IsNullOrWhiteSpace(textBoxSteps.Text) || string.IsNullOrWhiteSpace(textBoxDistance.Text) || string.IsNullOrWhiteSpace(textBoxCalories.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!int.TryParse(textBoxId.Text, out int id))
            {
                MessageBox.Show("Номер записи должен быть числом");
                return;
            }

            string date = textBoxDate.Text;


            if (!DateTime.TryParse(date, out DateTime correctDate))
            {
                MessageBox.Show("Введите корректную дату");
                return;
            }


            if (!int.TryParse(textBoxSteps.Text, out int steps))
            {
                MessageBox.Show("Количество шагов должно быть числом");
                return;
            }

            if (!double.TryParse(textBoxDistance.Text, out double distance))
            {
                MessageBox.Show("Расстояние должно быть числом");
                return;
            }

            if (!double.TryParse(textBoxCalories.Text, out double calories))
            {
                MessageBox.Show("Калории должны быть числом");
                return;
            }

            if (id <= 0 || steps < 0 || distance < 0 || calories < 0)
            {
                MessageBox.Show("Введите правильные числовые значения");
                return;
            }

            if (!_crudService.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером не найдена");
                return;
            }

            _crudService.UpdateRecord(id, date, steps, distance, calories);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _businessService.GetAll();

            MessageBox.Show("Запись изменена");
        }
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxId.Text, out int id))
            {
                MessageBox.Show("Введите номер записи числом");
                return;
            }

            if (id <= 0)
            {
                MessageBox.Show("Номер записи должен быть больше 0");
                return;
            }

            if (!_crudService.SearchRecord(id))
            {
                MessageBox.Show("Запись с таким номером не найдена");
                return;
            }

            _crudService.RemoveRecord(id);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _businessService.GetAll();

            MessageBox.Show("Запись удалена");
        }
        private void buttonShow_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _businessService.GetAll();
        }
        private void buttonTop_Click(object sender, EventArgs e)
        {
            if (_businessService.GetAll().Count == 0)
            {
                MessageBox.Show("Записи еще не добавлены");
                return;
            }

            Form2 form2 = new Form2(_businessService, Form2.Mode.Top);
            form2.ShowDialog();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonTotalDistance_Click(object sender, EventArgs e)
        {

            if (_businessService.GetAll().Count == 0)
            {
                MessageBox.Show("Записи еще не добавлены");
                return;
            }

            Form2 form2 = new Form2(_businessService, Form2.Mode.TotalDistance);
            form2.ShowDialog();

        }
    }
}