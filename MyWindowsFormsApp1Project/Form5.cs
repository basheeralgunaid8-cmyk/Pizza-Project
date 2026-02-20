using MyWindowsFormsApp1Project.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWindowsFormsApp1Project
{
    public partial class Form5 : Form
    {
        string currentlink = "";
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            cmbPract.SelectedIndex = 0;
        }

        private void cmbPract_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (cmbPract.SelectedIndex)
            {
                case 0:
                    ptcLablePract.Image = Resources.Mohammed;
                    lblName.Text = "د.محمد ابوهدهود";
                    currentlink = "https://programmingadvices.com/";
                    linkLabel1.Text = "Programmingadvices";

                    break;
                case 1:
                    ptcLablePract.Image = Resources.Mohameed2;
                    lblName.Text = "د.محمد الدوسقي";
                    currentlink = "https://www.youtube.com/@DesoukiEgypt";
                    linkLabel1.Text = " قناة د.محمد الدوسقي ";
                    break;
                case 2:
                    ptcLablePract.Image = Resources.Adil;
                    label1.Text = "المهندس";
                    lblName.Text = " م.عادل نسيم";
                    label2.Text = ": قناة المنهدس";
                    currentlink = "https://www.youtube.com/@AdelNasim";
                    linkLabel1.Text = "Adil Nasim";
                    break;

            }
            linkLabel1.LinkVisited = false; // reset visited color
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(currentlink);
            if (string.IsNullOrEmpty(currentlink))
                return;

            linkLabel1.LinkVisited = true;

            System.Diagnostics.Process.Start(currentlink);


        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
      
            if (string.IsNullOrEmpty(currentlink))
                return;

            linkLabel1.LinkVisited = true;

            System.Diagnostics.Process.Start(currentlink);

        }
    }
}
