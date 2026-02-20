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
    public partial class TreeViewForm : Form
    {
        public TreeViewForm()
        {
            InitializeComponent();
        }

        private void TreeViewForm_Load(object sender, EventArgs e)
        {
            TreeNode Drinks = new TreeNode("Drinks");

            TreeNode Coffee = new TreeNode("Coffee");
            Coffee.Nodes.Add("Latte");
            Coffee.Nodes.Add("Mocha");
            Coffee.Nodes.Add("Americano");

            TreeNode Tea = new TreeNode("Tea");
            Tea.Nodes.Add("Green Tea");
            Tea.Nodes.Add("Red Tea");

            Drinks.Nodes.Add(Coffee);
            Drinks.Nodes.Add(Tea);
            treeView2.Nodes.Add(Drinks);
            treeView2.ExpandAll();


        }

       private void CheckedTreeViewNode(TreeNode Node,Boolean IsChecked)
        {
            foreach(TreeNode item in Node.Nodes)
            {
                item.Checked = IsChecked;

                if(item.Nodes.Count>0)
                {
                    this.CheckedTreeViewNode(item, IsChecked);
                }
            }

        }

        private void TreeViewNode(object sender, TreeViewEventArgs e)
        {
            CheckedTreeViewNode(e.Node, e.Node.Checked);
        }

        private void TreeView2Aftercheck(object sender, TreeViewEventArgs e)
        {
            CheckedTreeViewNode(e.Node, e.Node.Checked);
        }

        private void treeView2_AfterSelect(object sender, TreeViewEventArgs e)
        {
            

            if (e.Node.Nodes.Count > 0)
            {
                foreach (TreeNode child in e.Node.Nodes)
                {
                    checkedListBoxItems.Items.Add(child.Text);
                }
            }

            lblSelected.Text = "Selected: " + e.Node.Text;
        }

        private void checkedListBoxItems_SelectedIndexChanged(object sender, EventArgs e)
        {

            string reuslt = "You chose:\n";
            foreach ( var item in checkedListBoxItems.Items)
            {
                reuslt += item.ToString()+"\n";
            }
            lblSelected.Text = reuslt;
        }
    }
}
