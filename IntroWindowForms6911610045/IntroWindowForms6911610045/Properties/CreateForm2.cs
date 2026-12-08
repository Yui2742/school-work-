using System;
using System.Drawing;
using System.Windows.Forms;
namespace WindowForm
{
    static class CreateForm2
    {
        static void Main()
        {
            Form form1 = new Form();
            form1.Text = "This is a Form ";
            form1.HelpButton = true;
            form1.MaximizeBox = true;
            form1.MinimizeBox = true;
            form1.BackColor = Color.Black;
            form1.ShowDialog();
        }
    }
}

