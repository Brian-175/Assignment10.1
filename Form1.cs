using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Xaml;
using System.Xml.Serialization;

namespace WinFormsApp4
{
    public partial class Form1 : Form
    {

        private List<Car> cars = new List<Car>();
        public Form1()
        {
            InitializeComponent();
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            try
            {
                Car newCar = new Car(
                    int.Parse(carIDTextBox.Text),
                    manuTextBox.Text,
                    modelTextBox.Text
                );

                cars.Add(newCar);
                MessageBox.Show($"Car added: {newCar.CarID} - {newCar.Manufacturer} {newCar.Model}");

                carIDTextBox.Clear();
                manuTextBox.Clear();
                modelTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating car: {ex.Message}");
            }
        }

        private void sJsonButton_Click(object sender, EventArgs e)
        {
            try
            {
                string json = JsonSerializer.Serialize(cars, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("cars.json", json);
                MessageBox.Show("Cars serialized to cars.json");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error serializing to JSON: {ex.Message}");
            }
        }

        private void dJsonButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists("cars.json"))
                {
                    MessageBox.Show("No JSON file found!");
                    return;
                }

                string json = File.ReadAllText("cars.json");
                cars = JsonSerializer.Deserialize<List<Car>>(json);

                string carList = string.Join(Environment.NewLine, cars.ConvertAll(c => $"{c.CarID}: {c.Manufacturer} {c.Model}"));
                MessageBox.Show("Cars loaded from JSON:\n\n" + carList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deserializing JSON: {ex.Message}");
            }
        }

        private void sXamlButton_Click(object sender, EventArgs e)
        {
            try
            {
                var xs = new XmlSerializer(typeof(List<Car>));
                using (var fs = new FileStream("cars.xml", FileMode.Create))
                {
                    xs.Serialize(fs, cars);
                }
                MessageBox.Show("Cars serialized to cars.xml");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error serializing to XML: {ex.Message}");
            }
        }

        private void dXamlButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists("cars.xml"))
                {
                    MessageBox.Show("No XML file found!");
                    return;
                }

                var xs = new XmlSerializer(typeof(List<Car>));
                using (var fs = new FileStream("cars.xml", FileMode.Open))
                {
                    cars = (List<Car>)xs.Deserialize(fs);
                }

                string carList = string.Join(Environment.NewLine, cars.ConvertAll(c => $"{c.CarID}: {c.Manufacturer} {c.Model}"));
                MessageBox.Show("Cars loaded from XML:\n\n" + carList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deserializing XML: {ex.Message}");
            }
        }
    }
}
