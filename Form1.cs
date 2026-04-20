using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InterfacePr16
{
    public partial class Form1 : Form
    {
        private IComputingDevice device;

        public Form1()
        {
            InitializeComponent();
            device = new ComputingDevice();
            labelResult.Text = "Готов к вводу данных.";
            labelResult.ForeColor = System.Drawing.Color.DarkGreen;
        }

        private void buttonInput_Click_1(object sender, EventArgs e)
        {
            try
            {
                device.Name = textBoxName.Text;
                if (!Double.TryParse(textBoxPower.Text, out double powerValue) || powerValue <= 0)
                    throw new ArgumentException("Мощность должна быть положительным числом.");
                device.Power = powerValue;
                if (!uint.TryParse(textBoxSpeed.Text, out uint speedValue) || speedValue == 0)
                    throw new ArgumentException("Скорость должна быть целым положительным числом.");
                device.Speed = speedValue;
                device.Input();
                labelResult.Text = "Данные успешно введены!";
                labelResult.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelResult.Text = "Ошибка! Проверьте введенные данные.";
                labelResult.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void buttonOutput_Click_1(object sender, EventArgs e)
        {
            try
            {
                device.Output();
                double efficiency = device.CalculateEfficiency();
                labelResult.Text = $"Энергоэффективность: {efficiency:F2} операций/Вт";
                labelResult.ForeColor = System.Drawing.Color.DarkBlue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelResult.Text = "Ошибка расчета!";
                labelResult.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}