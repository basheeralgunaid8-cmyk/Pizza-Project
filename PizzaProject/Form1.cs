using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class lblPizza : Form
    {
        int totalPrice = 0;
        public lblPizza()
        {
            InitializeComponent();
        }
        private void ResetForm()
        {
            gbSize.Enabled = true;
            gbCrust.Enabled = true;
            grbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            btnOrder.Enabled = true;
            foreach (Control c in grbToppings.Controls)
            {
                if (c is CheckBox cb)
                {
                    cb.Checked = false;
                }
            }

        }
        private void grbToppings_Enter(object sender, EventArgs e)
        {

        }
        private int GetToppingsPrice()
        {

            int toppingPrice = 0;

            foreach(Control c in grbToppings.Controls)
            {
                if(c is CheckBox cb && cb.Checked)
                {
                    toppingPrice += Convert.ToInt32(cb.Tag);
                }
            }
            return toppingPrice;
        }
        private int GetSizePrice()
        {
            int SizePrice = 0;
            foreach (Control c in gbSize.Controls)
            {
                if (c is RadioButton cb && cb.Checked)
                {
                    SizePrice += Convert.ToInt32(cb.Tag);
                }
            }
           
            return SizePrice;
        }
        private int WhereToEat()
        {
            int WhereToEat = 0;
            foreach(Control c in gbWhereToEat.Controls)
            {
                if( c is RadioButton cb && cb.Checked)
                {
                    WhereToEat += Convert.ToInt32(cb.Tag);
                }
            }
            return WhereToEat;
        }
        private int GetCrustPrice()
        {
            int CrustPrice = 0;
            foreach(Control c in gbCrust.Controls)
            {
                if(c is RadioButton cb && cb.Checked)
                {
                    CrustPrice += Convert.ToInt32(cb.Tag);
                }
            }
       
            return CrustPrice;
        }
        private string GetSelectedToppingsText()
        {
            List<string> toppings = new List<string>();
            foreach (Control c in grbToppings.Controls)
            {
                if (c is CheckBox cb && cb.Checked)
                {
                    toppings.Add(cb.Text);
                    
                }
            }

            if (toppings.Count == 0)
                return "None";

            return string.Join(",", toppings);

        }
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to submit the order?",
            "Cancel Order",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
            
            if(result == DialogResult.Yes)
            {
                MessageBox.Show("Order Placed Succesfully", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
                btnOrder.Enabled = false;
                grbToppings.Enabled = false;
                gbCrust.Enabled = false;
                gbSize.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
            
            

        }
        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            RadioButton rb = sender as RadioButton;

            if (rb != null && rb.Checked)
            {
                lblSizeSam.Text = rb.Text;
               
            }

        }
        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            lblToppinsSam.Text = GetSelectedToppingsText();
           
        }
        private void rdThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            RadioButton rd = sender as RadioButton;

            if(rd !=null && rd.Checked)
            {
                lblSummaryCrust.Text = rd.Text;
                
            }
        }
        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
            RadioButton rd = sender as RadioButton;
            if(rd !=null && rd.Checked)
            {
                lblSummaryWhereToEat.Text = rd.Text;
             
            }
        }
        private float CalculateTotalPrice()
        {
            return  GetToppingsPrice() + GetCrustPrice() + GetSizePrice()+ WhereToEat();
            
        }
        private void UpdateTotalPrice()
        {
            lblPrice.Text = "$" + CalculateTotalPrice().ToString();
        }
        private void btnResetForm_Click(object sender, EventArgs e)
        {
            DialogResult result=  MessageBox.Show("Are you sure you want to reset the form",
                "Cancel Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (result == DialogResult.Yes)
            {
                ResetForm();
            }
        }

       
    }
}
