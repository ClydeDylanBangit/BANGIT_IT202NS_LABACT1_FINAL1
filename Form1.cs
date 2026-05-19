using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace BANGIT_IT202NS_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        private Vehicle currentVehicle = null;
        private Button selectedSlotButton = null;

        public Form1()
        {
            InitializeComponent();
            AttachSlotButtonEvents();
        }

        private void AttachSlotButtonEvents()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is GroupBox && ctrl.Text == "Parking Status")
                {
                    foreach (Control btn in ctrl.Controls)
                    {
                        if (btn is Button)
                        {
                            btn.Click += ParkingSlot_Click;
                        }
                    }
                }
            }
        }

        private void ParkingSlot_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            if (clickedButton.BackColor == Color.Red)
            {
                MessageBox.Show("This slot is already occupied!", "Slot Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            selectedSlotButton = clickedButton;
            txtSlot.Text = clickedButton.Text;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            cmbType.Items.Add("Car");
            cmbType.Items.Add("Motorcycle");
            cmbType.Items.Add("Van");

            cmbDiscount.Items.Add("None");
            cmbDiscount.Items.Add("Senior Citizen");
            cmbDiscount.Items.Add("Employee");


            cmbType.SelectedIndex = 0;
            cmbDiscount.SelectedIndex = 0;
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    
        private void btnRegister_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtPlate.Text) || string.IsNullOrEmpty(cmbType.Text) ||
                string.IsNullOrEmpty(txtHours.Text) || string.IsNullOrEmpty(txtSlot.Text))
            {
                MessageBox.Show("Please complete all registration fields and select an empty slot.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtHours.Text, out int hours))
            {
                MessageBox.Show("Please enter a valid number for hours parked.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string discount = cmbDiscount.Text == "" ? "None" : cmbDiscount.Text;
            currentVehicle = new Vehicle(txtPlate.Text, cmbType.Text, hours, txtSlot.Text, discount);

            txtPlateSum.Text = currentVehicle.PlateNumber;
            txtInfo.Text = currentVehicle.VehicleType;
            txtHoursSum.Text = currentVehicle.HoursParked + " hrs";
            txtSet.Text = currentVehicle.SlotNumber;
            txtOTFeeSum.Text = "P" + currentVehicle.CalculateOvertimeFee().ToString("F2");

            txtSFee.Text = "P" + currentVehicle.CalculateStandardFee().ToString("F2");
            txtSCharge.Text = "P" + currentVehicle.GetServiceCharge().ToString("F2");
            txtTotalSum.Text = "P" + currentVehicle.CalculateTotalAmount().ToString("F2");

            if (selectedSlotButton != null)
            {
                selectedSlotButton.BackColor = Color.Red;
                selectedSlotButton.Text = currentVehicle.PlateNumber; 
            }
        }

        private void txtOTFee_Enter(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtSlot.Clear();
            txtPayAmnt.Clear();
            cmbType.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;
            txtReceipt.Clear();

            if (selectedSlotButton != null)
            {
                selectedSlotButton.BackColor = Color.Lime;
            }
            currentVehicle = null;
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            txtReceipt.Clear();
            txtReceipt.AppendText("\tSMART PARKING SYSTEM\n");
            txtReceipt.AppendText("--------------------------------------------------\n");
            txtReceipt.AppendText($"Date: {DateTime.Now.ToString("MM/dd/yyyy HH:mm")}\n");
            txtReceipt.AppendText($"Plate Number: {txtPlate.Text}\n");
            txtReceipt.AppendText($"Vehicle Type: {cmbType.Text}\n");
            txtReceipt.AppendText($"Slot: {txtSlot.Text}\n");
            txtReceipt.AppendText($"Duration: {txtHours.Text}\n");
            txtReceipt.AppendText("--------------------------------------------------\n");
            txtReceipt.AppendText($"TOTAL AMOUNT: P{txtTotal.Text}\n");
            txtReceipt.AppendText("--------------------------------------------------\n");
            txtReceipt.AppendText("\tThank you for parking!");
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (currentVehicle == null) return;

            txtReceipt.Clear();
            txtReceipt.AppendText("=== SMART PARKING SYSTEM ===\n");
            txtReceipt.AppendText($"Plate No: {currentVehicle.PlateNumber}\n");
            txtReceipt.AppendText($"Vehicle Type: {currentVehicle.VehicleType}\n");
            txtReceipt.AppendText($"Slot Assigned: {currentVehicle.SlotNumber}\n");
            txtReceipt.AppendText($"Duration: {currentVehicle.HoursParked} Hours\n");
            txtReceipt.AppendText("----------------------------\n");
            txtReceipt.AppendText($"Standard Fee: P{currentVehicle.CalculateStandardFee():F2}\n");
            txtReceipt.AppendText($"Overtime Fee: P{currentVehicle.CalculateOvertimeFee():F2}\n");
            txtReceipt.AppendText($"Service Charge: P{currentVehicle.GetServiceCharge():F2}\n");
            txtReceipt.AppendText($"Discount Type: {currentVehicle.DiscountType}\n");
            txtReceipt.AppendText("----------------------------\n");
            txtReceipt.AppendText($"TOTAL PAID: P{currentVehicle.CalculateTotalAmount():F2}\n");
            txtReceipt.AppendText("============================\n");
        }
    }
    }
