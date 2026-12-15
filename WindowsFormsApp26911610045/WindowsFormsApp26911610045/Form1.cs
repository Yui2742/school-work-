using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp26911610045
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //textBox1.Text = "Hello";
            MessageBox.Show(textBox1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            
          textBox1.Text = "";
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox1.ImageLocation = "C:\\Users\\User\\Downloads\\SayThatAgain.jpeg";
            pictureBox1.Load();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
            //pictureBox1.Visible = false;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            textBox2.Text = listBox1.Items[index].ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string str = textBox3.Text.ToString();
            listBox1.Items.Add(str);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            int index = listBox2.SelectedIndex; 
            listBox2.Items.RemoveAt(index);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
        }
    }
}
