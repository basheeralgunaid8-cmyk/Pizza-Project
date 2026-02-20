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
    public partial class ListViewForc : Form
    {
        public ListViewForc()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtID.Text))
                return;

            ListViewItem item = new ListViewItem(txtID.Text.Trim());

            if (rdMale.Checked)
                item.ImageIndex = 0;
            else
                item.ImageIndex = 1;

            item.SubItems.Add(txtName.Text.Trim());
            listView1.Items.Add(item);

            txtName.Clear();
            txtID.Clear();
            txtID.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if(listView1.Items.Count>0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
        }

        private void btnFillRandomly_Click(object sender, EventArgs e)
        {
            for(int i=1;i<=10;i++)
            {
                ListViewItem item = new ListViewItem(i.ToString());

                if(i%2==0)
                    item.ImageIndex = 0;
                else
                    item.ImageIndex = 1;
                item.SubItems.Add("Person" + i);
                listView1.Items.Add(item);

            }
        }

        private void rdDetails_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;
        }

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;
        }

        private void rdTile_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;
        }

        private void rdList_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;
        }

        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
