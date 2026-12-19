using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasportSD
{
    public partial class Form1 : Form
    {
        List <Vessel> vessels = new List <Vessel>();
        public Form1()
        {
            InitializeComponent();
        }

        private void txtSerial_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSerial.Text))
            {
                labelSerial.Visible = true;
            }
            else labelSerial.Visible = false;
        }

        private void txtDrawing_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDrawing.Text))
            {
                labelDrawing.Visible = true;
            }
            else labelDrawing.Visible = false;
        }

        private void txtLocation_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                labelLocation.Visible = true;
            }
            else labelLocation.Visible = false;
        }

        private void Pressure_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPressure.Text))
            {
                labelPressure.Visible = true;
            }
            else labelPressure.Visible = false;
        }

        private void txtMedium_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedium.Text))
            {
                labelMedium.Visible = true;
            }
            else labelMedium.Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSerial.Text))
            {
                MessageBox.Show("Поле ввода серии сосуда ну может быть пустым","Пустое поле ввода", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int nextId = vessels.Count > 0 ? vessels.Max(v => v.Id) + 1 : 1;
            try
            {
                vessels.Add(new Vessel
                {
                    Id = nextId,
                    DrawingNumber = txtDrawing.Text,
                    Location = txtLocation.Text,
                    Pressure = Convert.ToDecimal(txtPressure.Text.Replace(".", ",")),
                    Mediun = txtMedium.Text
                });

                RefreshVessels();
            }
            catch (FormatException)
            {
                MessageBox.Show("Вы ввели некорректный формат в одном из полей", "Неверный тип данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void RefreshVessels()
        {
            VesselsDataGrid.DataSource = null;
            VesselsDataGrid.DataSource = vessels;
        }

        private void dtnDelete_Click(object sender, EventArgs e)
        {
            vessels.Remove(VesselsDataGrid.CurrentRow.DataBoundItem as Vessel);
            RefreshVessels();
        }
    }
}
