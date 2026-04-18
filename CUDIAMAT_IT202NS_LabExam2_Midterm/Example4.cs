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
    public partial class Example4 : Form
    {

        int total_qty = 0;
        double total_amount = 0;
        double price, discount_amount, discounted_amount, cash_given, total_amountPaid, change;

        Price_Item_Value price_discountamount_value = new Price_Item_Value();
        Variables variables = new Variables();

        public Example4()
        {
            InitializeComponent();
        }

        private void item_priceValue(string discount_amt, string priceItem)
        {
            price_discountamount_value.SetPriceDiscountAmountValue(discount_amt, priceItem);

            pricetxtbox.Text = (price_discountamount_value.GetPriceItem());
            discounttxtbox.Text =
                        (price_discountamount_value.GetDiscountAmount());

            variables.price = Convert.ToDouble(pricetxtbox.Text);
        }

        private void quantityTxtbox()
        {
            int qty;
            try
            {
                qtyTxtbox.Focus();
                price = Convert.ToDouble(pricetxtbox.Text);
                qty = Convert.ToInt32(qtyTxtbox.Text);
                discount_amount = Convert.ToDouble(discounttxtbox.Text);

                discounted_amount = (price * qty) - discount_amount;

                total_qty += qty;
                totalQtyTxtbox.Text = total_qty.ToString();

                total_amount += discounted_amount;
                totalBillsTxtbox.Text = total_amount.ToString("n");
                discountedtxtbox.Text = discounted_amount.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Enter number of quantity ordered!");
                qtyTxtbox.Focus();
            }
        }

        private void Example4_Load(object sender, EventArgs e)
        {

        }

        //CHECKBOXES

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "500.99");
            quantityTxtbox();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "550.00");
            quantityTxtbox();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "600.99");
            quantityTxtbox();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "700.99");
            quantityTxtbox();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "500.00");
            quantityTxtbox();
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "750.00");
            quantityTxtbox();
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "700.00");
            quantityTxtbox();
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "850.00");
            quantityTxtbox();
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "450.00");
            quantityTxtbox();
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "650.00");
            quantityTxtbox();
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox20_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox19_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox18_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }



        private void checkBox16_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            quantityTxtbox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            checkBoxA1.Checked = false;
            checkBoxA2.Checked = false;
            checkBoxA3.Checked = false;
            checkBoxA4.Checked = false;
            checkBoxA5.Checked = false;

            checkBoxB1.Checked = false;
            checkBoxB2.Checked = false;
            checkBoxB3.Checked = false;
            checkBoxB4.Checked = false;
            checkBoxB5.Checked = false;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Text = string.Empty;
                }

                if (ctrl.HasChildren)
                {
                    foreach (Control childCtrl in ctrl.Controls)
                    {
                        if (childCtrl is TextBox)
                        {
                            childCtrl.Text = string.Empty;
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void displaylistbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            checkBoxA1.Checked = true;
            checkBoxA2.Checked = true;
            checkBoxA3.Checked = true;
            checkBoxA4.Checked = true;
            checkBoxA5.Checked = true;

            checkBoxB1.Checked = false;
            checkBoxB2.Checked = false;
            checkBoxB3.Checked = false;
            checkBoxB4.Checked = false;
            checkBoxB5.Checked = false;

            pricetxtbox.Text = "P1,299.00";
            discounttxtbox.Text = "(15% of the Price) P194.85";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            checkBoxA1.Checked = false;
            checkBoxA2.Checked = false;
            checkBoxA3.Checked = false;
            checkBoxA4.Checked = false;
            checkBoxA5.Checked = false;

            checkBoxB1.Checked = true;
            checkBoxB2.Checked = true;
            checkBoxB3.Checked = true;
            checkBoxB4.Checked = true;
            checkBoxB5.Checked = true;

            pricetxtbox.Text = "P1,299.00";
            discounttxtbox.Text = "(15% of the Price) P194.85";
        }

        //BUTTONS

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                cash_given = Convert.ToDouble(cashGivenTxtbox.Text);
                total_amountPaid = Convert.ToDouble(totalBillsTxtbox.Text);

                change = cash_given - total_amountPaid;
                changeTxtbox.Text = change.ToString("n");

                // Adding items to the ListBox for the final display
                displaylistbox.Items.Add("Total Bills: " + totalBillsTxtbox.Text);
                displaylistbox.Items.Add("Cash Given: " + cashGivenTxtbox.Text);
                displaylistbox.Items.Add("Change: " + changeTxtbox.Text);
                displaylistbox.Items.Add("Total No. of Items: " + totalQtyTxtbox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Enter valid data in cash given textbox!");
                cashGivenTxtbox.Clear();
                cashGivenTxtbox.Focus();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void qtyTxtbox_TextChanged(object sender, EventArgs e)
        {
            int qty;
            try
            {
                price = Convert.ToDouble(pricetxtbox.Text);
                qty = Convert.ToInt32(qtyTxtbox.Text);

                switch (qty)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        discount_amount = ((price * qty) * 0.05);
                        discounttxtbox.Text = discount_amount.ToString("n");
                        discounted_amount = (price * qty) - discount_amount;
                        total_qty += qty;
                        totalQtyTxtbox.Text = total_qty.ToString();
                        total_amount += discounted_amount;
                        totalBillsTxtbox.Text = total_amount.ToString("n");
                        discountedtxtbox.Text = discounted_amount.ToString("n");
                        break;

                    case 6:
                    case 7:
                    case 8:
                    case 9:
                    case 10:
                        discount_amount = ((price * qty) * 0.10);
                        discounttxtbox.Text = discount_amount.ToString("n");
                        discounted_amount = (price * qty) - discount_amount;
                        total_qty += qty;
                        totalQtyTxtbox.Text = total_qty.ToString();
                        total_amount += discounted_amount;
                        totalBillsTxtbox.Text = total_amount.ToString("n");
                        discountedtxtbox.Text = discounted_amount.ToString("n");
                        break;

                    case 11:
                    case 12:
                    case 13:
                    case 14:
                    case 15:
                    case 16:
                    case 17:
                    case 18:
                    case 19:
                    case 20:
                        discount_amount = ((price * qty) * 0.20);
                        discounttxtbox.Text = discount_amount.ToString("n");
                        discounted_amount = (price * qty) - discount_amount;
                        total_qty += qty;
                        totalQtyTxtbox.Text = total_qty.ToString();
                        total_amount += discounted_amount;
                        totalBillsTxtbox.Text = total_amount.ToString("n");
                        discountedtxtbox.Text = discounted_amount.ToString("n");
                        break;

                    default:
                        discount_amount = ((price * qty) * 0.30);
                        discounttxtbox.Text = discount_amount.ToString("n");
                        discounted_amount = (price * qty) - discount_amount;
                        total_qty += qty;
                        totalQtyTxtbox.Text = total_qty.ToString();
                        total_amount += discounted_amount;
                        totalBillsTxtbox.Text = total_amount.ToString("n");
                        discountedtxtbox.Text = discounted_amount.ToString("n");
                        break;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Enter number of quantity ordered!");
                qtyTxtbox.Focus();
            }
        }


    }
    
}
