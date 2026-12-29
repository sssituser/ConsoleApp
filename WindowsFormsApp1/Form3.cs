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
    public partial class Form3 : Form
    {
        public Form3 ()
        {
            InitializeComponent();
        }
        double num1, num2;
        string oper = string.Empty;
        private void button1_Click (object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button2_Click (object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click (object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button4_Click (object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click (object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button6_Click (object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button7_Click (object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click (object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button9_Click (object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button10_Click (object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void btn_add_Click (object sender, EventArgs e)
        {
           
            num1 = double.Parse(textBox1.Text);
            oper = "+";
            textBox1.Text = string.Empty;
        }

        private void btn_sub_Click (object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            oper = "-";
            textBox1.Text = string.Empty;
        }

        private void btn_mul_Click (object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            oper = "*";
            textBox1.Text = string.Empty;
        }

        private void btn_div_Click (object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            oper = "/";
            textBox1.Text = string.Empty;
        }

        private void btn_mod_Click (object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            oper = "%";
            textBox1.Text = string.Empty;
        }

        private void btn_eq_Click (object sender, EventArgs e)
        {
            num2 = double.Parse(textBox1.Text);
            switch (oper)
            {
                case "+":
                    textBox1.Text = (num1 + num2).ToString();
                    break;
                case "-":
                    textBox1.Text = (num1 - num2).ToString();
                    break;
                case "*":
                    textBox1.Text = (num1 * num2).ToString();
                    break;
                case "/":
                    textBox1.Text = (num1 / num2).ToString();
                    break;
                case "%":
                    textBox1.Text = (num1 % num2).ToString();
                    break;
            }
        }
    }
}
