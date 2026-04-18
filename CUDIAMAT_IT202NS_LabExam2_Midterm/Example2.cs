using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CUDIAMAT_IT202NS_LabExam2_Midterm
{
    public partial class Example2 : Form
    {
        int quantity;
        double price, discount_amt, discounted_amt, cash_rendered, change;

        int qty_total = 0;
        double discount_totalgiven = 0;
        double discounted_total = 0;


        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        private void quantityTxtbox()
        {
            quantitytxtbox.Clear();
            quantitytxtbox.Focus();
        }

        private void quantity_price_convert()
        {
            quantity = Convert.ToInt32(quantitytxtbox.Text);
            price = Convert.ToDouble(pricetxtbox.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            variables.discounted_amt = (variables.quantity * variables.price) - variables.discount_amt;
            discounttxtbox.Text = variables.discount_amt.ToString("n");
            discountedtxtbox.Text = variables.discounted_amt.ToString("n");
        }

        public Example2()
        {
            InitializeComponent();
        }

        private void Example2_Load(object sender, EventArgs e)
        {
        }

        //PICTURE BOX
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue("Combo Meal A", "89.50");
            quantityTxtbox();
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name2lbl.Text, "101.50");
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name3lbl.Text, "100.50");
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name4lbl.Text, "111.50");
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name5lbl.Text, "120.50");
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name6lbl.Text, "90.50");
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name7lbl.Text, "101.50");
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name8lbl.Text, "123.50");
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name9lbl.Text, "188.00");
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name10lbl.Text, "680.50");
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name11lbl.Text, "199.50");
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name12lbl.Text, "99.50");
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name13lbl.Text, "190.50");
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name14lbl.Text, "121.50");
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name15lbl.Text, "599.50");
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name16lbl.Text, "91.50");
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name17lbl.Text, "81.50");
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name18lbl.Text, "71.50");
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name19lbl.Text, "211.50");
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            price_item_value.SetPriceItemValue(name20lbl.Text, "576.00");
            quantityTxtbox();
        }

        //RADIO BUTTON

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_convert();
                variables.discount_amt = (variables.quantity * variables.price) * 0.30;
                computation_Formula_and_DisplayData();
                regularRbtn.Checked = false;
                EmployeeRdbtn.Checked = false;
                noTaxRdbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input Is Invalid");
                quantityTxtbox();
            }
        }

        private void noTaxRdbtn_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                variables.discount_amt = (variables.quantity * variables.price) * 0;
                computation_Formula_and_DisplayData();
                radioButton1.Checked = false;
                regularRbtn.Checked = false;
                EmployeeRdbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid data input in quantity");
                quantityTxtbox();
            }
        }

        private void regularRbtn_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_convert();
                variables.discount_amt = (variables.quantity * variables.price) *
                                         0.10;
                computation_Formula_and_DisplayData();
                radioButton1.Checked = false;
                EmployeeRdbtn.Checked = false;
                noTaxRdbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input Is Invalid");
                quantityTxtbox();
            }
        }

        private void EmployeeRdbtn_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_convert();
                variables.discount_amt = (variables.quantity * variables.price) *
                                         0.15;
                computation_Formula_and_DisplayData();
                radioButton1.Checked = false;
                regularRbtn.Checked = false;
                noTaxRdbtn.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid data input in quantity");
                quantityTxtbox();
            }
        }

        //BUTTONS

        private void button1_Click(object sender, EventArgs e)
        {
            
           try
                {
                    variables.quantity = Convert.ToInt32(quantitytxtbox.Text);
                    variables.discount_amt = Convert.ToDouble(discounttxtbox.Text);
                    variables.discounted_amt = Convert.ToDouble(discountedtxtbox.Text);
                    variables.cash_given = Convert.ToDouble(cashre_renderedtxtbox.Text);

                    variables.qty_total += variables.quantity;
                    variables.discount_totalgiven += variables.discount_amt;
                    variables.discounted_total += variables.discounted_amt;
                    variables.change = variables.cash_given - variables.discounted_amt;

                    qty_totaltxtbox.Text = variables.qty_total.ToString();
                    discont_totaltxtbox.Text =
                                variables.discount_totalgiven.ToString("n");
                    disconted_totaltxtbox.Text =
                                variables.discounted_total.ToString("n");
                    changetxtbox.Text = variables.change.ToString("n");
                    cashre_renderedtxtbox.Text = variables.cash_given.ToString("n");
                
            }
            catch (Exception)
            {
                MessageBox.Show("Make sure cash given textbox is not empty, invalid");
                cashre_renderedtxtbox.Clear();
                cashre_renderedtxtbox.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Text = string.Empty;
                }
                if (ctrl.HasChildren)
                {
                    foreach (Control childKey in ctrl.Controls)
                    {
                        if (childKey is TextBox)
                        {
                            childKey.Text = string.Empty;
                        }
                    }
                }
            }
            noTaxRdbtn.Checked = true;

            qty_total = 0;
            discount_totalgiven = 0;
            discounted_total = 0;

            quantitytxtbox.Focus();
        }
    }
}
