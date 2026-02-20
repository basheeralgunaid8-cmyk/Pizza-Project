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
    public partial class TaskMaskText : Form
    {
        public TaskMaskText()
        {
            InitializeComponent();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (maskedTextBox1.MaskFull)
            {
                maskedTextBox1.BackColor = maskedTextBox1.MaskFull ? Color.Green : Color.Red;
                MessageBox.Show("information full", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}