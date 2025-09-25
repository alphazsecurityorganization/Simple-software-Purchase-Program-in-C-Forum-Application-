using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           var x = MessageBox.Show("1. To Purchased My Software Press Yes \n 2. Trial For 30 Days Press No \n 3. Cancel Press Cancel", "Software Purchase",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Information);

            if (x == DialogResult.Yes)
            {
                label3.Text = "Thanks For Purchased My Software";
            }
            if (x == DialogResult.No)
            {
                label3.Text = "Trial for 30 Days";
            }
            if (x == DialogResult.Cancel) {
                label3.Text = "You are Cancelled";
            }
        }
    }
}
