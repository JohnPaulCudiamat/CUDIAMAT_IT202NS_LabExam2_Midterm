using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CUDIAMAT_IT202NS_LabExam2_Midterm
{
    public partial class Example1 : Form
    {
        // FUNCTION CODES

        private int quantity = 0;
        private double price = 0.0,
        amount_paid = 0.0,
        cash_given = 0.0,
        change = 0.0;

        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        private void GetPriceItemValue()
        {
            itemnameTxtbox.Text = (price_item_value.GetItemName());
            pricetxtbox.Text = (price_item_value.GetPrice());
        }

        private void quantityTxtbox()
        {
            try
            {
                price = Convert.ToDouble(pricetxtbox.Text);
                quantity = Convert.ToInt32(qtyTxtbox.Text);
                amount_paid = price * quantity;
                amt_paidtxtbox.Text = amount_paid.ToString("n");
                cash_giventxt.Focus();

            }
            catch (Exception)
            {
                MessageBox.Show("Invalid Data Input");
                qtyTxtbox.Clear();
                qtyTxtbox.Focus();
            }
            
        }

        public Example1()
        {
            InitializeComponent();
        }

        // PICTURE BOX

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal A", "90.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal B", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal C", "88.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal D", "100.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 1", "95.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 2", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 3", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal 4", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Combo A", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Budget A", "110");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Double A", "220,50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Couple A", "100.99");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Friend A", "129.70");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Combo D", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Double A", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Couple A", "100.99");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Friend A", "129.70");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Meal Combo D", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void Example1_Load(object sender, EventArgs e)
        {

        }

        private void qtyTxtbox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                variables.price = Convert.ToDouble(pricetxtbox.Text);
                variables.quantity = Convert.ToInt32(qtyTxtbox.Text);
                variables.amount_paid = variables.price * variables.quantity;
                amt_paidtxtbox.Text = variables.amount_paid.ToString("n");
                cash_giventxt.Focus();
            }
            catch (Exception) { }

        }

        //BUTTONS

        private void button2_Click(object sender, EventArgs e)
        {
            itemnameTxtbox.Clear();
            pricetxtbox.Clear();
            qtyTxtbox.Clear();
            cash_giventxt.Clear();
            amt_paidtxtbox.Clear();
            changeTxt.Clear();
            qtyTxtbox.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                variables.amount_paid = Convert.ToDouble(amt_paidtxtbox.Text);
                variables.cash_given = Convert.ToDouble(cash_giventxt.Text);
                variables.change = variables.cash_given - variables.amount_paid;

                changeTxt.Text = variables.change.ToString("C");
                amt_paidtxtbox.Text = variables.amount_paid.ToString("C");
                cash_giventxt.Text = variables.cash_given.ToString("C");
            }
            catch (Exception) { }

        }
    }
}
