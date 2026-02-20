using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWindowsFormsApp1Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox3.Text = textBox2.Text;
        }
        private void MouseEnter(object sender, EventArgs e)
        {
            textBox3.Text = textBox2.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox3.Text = textBox2.Text;
            label1.Text= textBox2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Enabled = false;
            button2.Enabled = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.Enabled = true;
            button2.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox2.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox2.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox2.BackColor = Color.Red;
            button1.BackColor= Color.Red;
            this.BackColor= Color.Red; 
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox2.BackColor = Color.White;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Text = "Basheer";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label1.Text = "BASHEER AL-GUNAID";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
