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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnShowPart1_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm = new Form4();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form frm = new TaskMaskText();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form frm = new FrmComoBox();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form frm = new Form5();
            frm.Show();
        }

        private void btnCheckListBox_Click(object sender, EventArgs e)
        {
            Form frm = new CheckListFormcs();
            frm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form frm = new TreeViewForm();
            frm.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form frm = new ProgressBarFormcs();
            frm.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form frm = new ListViewForc();
            frm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form frm = new TrackBarForm();
            frm.Show();

        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form frm = new Form6();
            frm.Show();
        }
    }
}
