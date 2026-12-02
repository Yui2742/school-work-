using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace methodre3ex
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double PI = 3.1416;
            double a = Convert.ToDouble(textBox1.Text);
            double c = PI * a * a;
            textBox3.Text = c.ToString();
        }
    }
}
