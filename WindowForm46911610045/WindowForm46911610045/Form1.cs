using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowForm46911610045
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
        }

            private void exitToolStripMenuItem_Click(object sender, EventArgs e)
            {
            this.Close();
            }

            private void colorToolStripMenuItem_Click(object sender, EventArgs e)
            {
            colorDialog1.Color = this.ForeColor;
            colorDialog1.ShowDialog();
            this.ForeColor = colorDialog1.Color;

        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = label1.Font;
            fontDialog1.ShowDialog();
            label1.Font = fontDialog1.Font;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string str = "";
            str += "Name " + textBox1.Text + "\n";
            str += "Year " + numericUpDown1.Value.ToString() + "\n";
            str += "Course " + numericUpDown2.Value.ToString() + "\n";
            str += "DoB " + dateTimePicker1.Value.ToLongDateString() + "\n";
            MessageBox.Show(str);
        }
        int A = 0, B = 0, sum;

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 100;
            timer1.Start();
        }
        int count;
        private void progressBar1_Click(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            count++;
            if (count == 100)
                timer1.Stop();
            progressBar1.Value = count;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            
            label6.Text = DateTime.Now.ToString();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = textBox5.Text;
            Form2 f2 = new Form2(textBox5.Text);
            f2.Show();



        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            B = trackBar1.Value;
            textBox3.Text = B.ToString();
            sum = A + B;
            textBox4.Text = sum.ToString();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            A = trackBar1.Value;
            textBox2.Text = A.ToString();
            sum = A + B;
            textBox4.Text = sum.ToString();
        }
    }

}
