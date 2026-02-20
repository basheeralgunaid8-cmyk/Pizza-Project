using MyWindowsFormsApp1Project.Properties;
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
    public partial class FrmComoBox : Form
    {
        public FrmComoBox()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           if(comboBox1.SelectedIndex==0)
            {
                pictureBox1.Image = Resources.Boy;
                lblTitle.Text = comboBox1.SelectedIndex.ToString();
            }
           else if(comboBox1.SelectedIndex==1)
            {
                pictureBox1.Image = Resources.Girl;
                lblTitle.Text = comboBox1.SelectedIndex.ToString();
            }
           else  if (comboBox1.SelectedIndex == 2)
            {
                pictureBox1.Image = Resources.Book;
                lblTitle.Text = comboBox1.SelectedIndex.ToString();
            }
            else
            {
                pictureBox1.Image = Resources.Pen;
                lblTitle.Text = comboBox1.SelectedIndex.ToString();
            }

        }

        private void FrmComoBox_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            lblTitle.Text = "Boy";
        }
    }
}
