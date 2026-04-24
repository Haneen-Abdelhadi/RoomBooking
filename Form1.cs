using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RoomBooking
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
        }


        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbRooms.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a room first!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("You cannot book a room in the past!", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Booking myReservation = new Booking(cmbRooms.SelectedItem.ToString(), dtpDate.Value.ToShortDateString());

            MessageBox.Show("Success! Your request has been sent to the system. " + cmbRooms.SelectedItem.ToString() + "on " + dtpDate.Value.ToShortDateString(), "Processing", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
