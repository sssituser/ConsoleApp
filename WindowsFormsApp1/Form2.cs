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
    public partial class Form2 : Form
    {
        public Form2 ()
        {
            InitializeComponent();
        }

        int num1,num2;
        public void ReadNums ()
        {
            num1 = int.Parse(textBox1.Text);
            num2 = int.Parse(textBox2.Text);
        }
        private void button1_Click (object sender, EventArgs e)
        {
            ReadNums();   
            label3.Text = $"Sum : {num1 + num2}";
        }

        private void button2_Click (object sender, EventArgs e)
        {
            ReadNums();
            label3.Text = $"Sub : {num1 - num2}";
        }

        private void button3_Click (object sender, EventArgs e)
        {
            ReadNums ();
            label3.Text = $"Mul : {num1 * num2}";
        }

        private void button4_Click (object sender, EventArgs e)
        {
            ReadNums();
            label3.Text = $"Quo : {num1 / num2}";
        }
    }
}
