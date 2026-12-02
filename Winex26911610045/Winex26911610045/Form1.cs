using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Winex26911610045
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double cm = 100;
            double inch = 39.3701;
            double feet = 3.28084;
            double a = Convert.ToDouble(textBox1.Text);
            double Cm = a * cm;
            double Inch = a * inch;
            double Feet = a * feet;
            textBox2.Text = Cm.ToString();
            textBox3.Text = Inch.ToString();
            textBox4.Text = Feet.ToString();

        }
    }
}
