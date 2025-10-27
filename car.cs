using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp4
{
    

    internal class Car
    {
        public int CarID { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }

        public Car(int carID, string manufacturer, string model)
        {
            CarID = carID;
            Manufacturer = manufacturer;
            Model = model;
        }
    }
}
