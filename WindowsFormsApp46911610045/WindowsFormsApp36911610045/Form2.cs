using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp36911610045
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string strShow = "";
            strShow += "Name: " + textBox1.Text + "\n";
            strShow += "Year: " + numericUpDown1.Value.ToString() + "\n";
            strShow += "Course: " + numericUpDown2.Value.ToString() + "\n";
            strShow += "Date of birth: " + dateTimePicker1.Value.ToLongDateString() + "\n";
            MessageBox.Show(strShow);
        }
    }
}
