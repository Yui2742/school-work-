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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        int A = 0, B = 0, sum;
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            A = trackBar1.Value;
            textBox1.Text = A.ToString();
            sum = A + B;
            textBox3.Text = sum.ToString();
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            B = trackBar1.Value;
            textBox2.Text = B.ToString();
            sum = A + B;
            textBox3.Text = sum.ToString();
        }
    }
}
