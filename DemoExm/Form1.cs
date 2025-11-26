using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.MonthCalendar;

namespace DemoExm
{
    public partial class Form1 : Form
    {
        private List<MobileOperator> operators = new List<MobileOperator>();//лист всех операторов
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)//добавление оператора связи
        {
            string name = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Введите незаполненные поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(textBox2.Text, out double stoimost) || stoimost <= 0)
            {
                MessageBox.Show("Стоимость не может превышать 1000 рублей", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(textBox3.Text, out double area) || area <= 0)
            {
                MessageBox.Show("Площадь покрытия не может превышать 10000000", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MobileOperator op;
            if (checkBox1.Checked)
            {
                op = new MobileOperatorSoed(name, stoimost, area, true);
            }
            else
            {
                op = new MobileOperator(name, stoimost, area);
            }
            operators.Add(op);
            listBox1.Items.Add($"{name} [{(op is MobileOperatorSoed ? "С платой" : "Без оплаты")}]");
        }

        private void button2_Click(object sender, EventArgs e)//кнопка вывода информации о операторах связи
        {
            if (listBox1.SelectedIndex >= 0)
            {
                var op = operators[listBox1.SelectedIndex];
                label4.Text = op.GetInfo();
            }
            else
            {
                MessageBox.Show("Выберите оператора из списка", "Ошибка", MessageBoxButtons.OK);
            }
        }
    }
}
