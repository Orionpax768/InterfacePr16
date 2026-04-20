using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InterfacePr16
{
        public class ComputingDevice : IComputingDevice
        {
            public string Name { get; set; }
            public double Power { get; set; }
            public uint Speed { get; set; }

            public void Input()
            {
            }

            public void Output()
            {
                MessageBox.Show($"Устройство: {Name}\nМощность: {Power} Вт\nСкорость: {Speed} операц./с");
            }

            public double CalculateEfficiency()
            {
                if (Power <= 0)
                    throw new ArgumentException("Мощность должна быть больше нуля.");
                return Speed / Power;
            }
        }
    }