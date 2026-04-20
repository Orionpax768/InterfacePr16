using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacePr16
{
    internal interface IComputingDevice
    {
        string Name { get; set; }
        double Power { get; set; }
        uint Speed { get; set; }

        void Input();
        void Output();
        double CalculateEfficiency();
    }
}