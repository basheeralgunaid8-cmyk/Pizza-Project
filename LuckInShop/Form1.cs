using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LuckInShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateTotal()
        {
            int latteQty = 0, americanoQty = 0, mochaQty = 0;
            int lattePrice = 0, americanoPrice = 0, mochaPrice = 0;
            int.TryParse(txtLatte.Text, out latteQty);
            int.TryParse(txtAmericano.Text, out americanoQty);
            int.TryParse(txtMocha.Text, out mochaQty);
            int totalQty = latteQty + americanoQty + mochaQty;

            
            int.TryParse(lblLattePrice.Text, out lattePrice);
            int.TryParse(lblAmericanoPrice.Text, out americanoPrice);
            int.TryParse(lblMochaPrice.Text, out mochaPrice);
            int totalPrice = (latteQty * lattePrice) + (americanoQty * americanoPrice) + (mochaQty * mochaPrice);

            txtTotalPrice.Text = totalPrice.ToString();
            txtTotalQty.Text = totalQty.ToString();
        }
        private void btnClickLatte_Click(object sender, EventArgs e)
        {
            int qty = 0;
            int.TryParse(txtLatte.Text, out qty);
            txtLatte.Text = (qty + 1).ToString();
            txtLatte.ReadOnly = true;

            UpdateTotal();
        }

        private void btnAmericano_Click(object sender, EventArgs e)
        {

            int qty = 0;
            int.TryParse(txtAmericano.Text, out qty);
            txtAmericano.Text = (qty + 1).ToString();
            txtAmericano.ReadOnly = true;

            UpdateTotal();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            int qty = 0;
            int.TryParse(txtMocha.Text, out qty);
            txtMocha.Text = (qty + 1).ToString();
            txtMocha.ReadOnly = true;

            UpdateTotal();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
            "Are you sure you want to cancel the order?",
            "Cancel Order",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2
                                                   );

            if (result == DialogResult.Yes)
            {
                txtLatte.Text = "0";
                txtAmericano.Text = "0";
                txtMocha.Text = "0";
                txtTotalPrice.Text = "0";
                txtTotalQty.Text = "0";
            }
        }


        private void txtTotalQty_TextChanged(object sender, EventArgs e)
        {

            txtTotalQty.ReadOnly = true;
        }

        private void txtTotalPrice_TextChanged(object sender, EventArgs e)
        {

            UpdateTotal();
            txtTotalPrice.ReadOnly = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int qty = 0;
            int.TryParse(txtLatte.Text, out qty);

            if (qty > 0)
            {
                txtLatte.Text = (qty - 1).ToString();
                UpdateTotal();
            }
        }

        private void btnDecAmeric_Click(object sender, EventArgs e)
        {
            int qty = 0;
            int.TryParse(txtAmericano.Text, out qty);
            if (qty > 0)
            {
                txtAmericano.Text = (qty - 1).ToString();
                UpdateTotal();
            }
        }

        private void btnDecMoch_Click(object sender, EventArgs e)
        {
            int qty = 0;
            int.TryParse(txtMocha.Text, out qty);
            if (qty > 0)
            {
                txtMocha.Text = (qty - 1).ToString();
                UpdateTotal();
            }
        }

       
    }
}
