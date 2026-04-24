using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Viloria_IT_WM201_LabExam2_Midterm_2_
{
    public partial class Form1 : Form
    {
        private int qty;
        private double price;
        private double discount_amt;
        private double discounted_amt;
        public Form1()
        {
            InitializeComponent();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void quantitytextbox()
        {
            textBox2.Clear();  
            textBox2.Focus();
        }

        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(textBox2.Text);   
            price = Convert.ToDouble(textBox1.Text); 
        }

        private void formula_needed_display()
        {
            discounted_amt = (qty * price) * discount_amt;
            textBox3.Text = discounted_amt.ToString(); 
            textBox4.Text = (qty * price * discount_amt).ToString(); 
        }

        public void price_item_TextValue(string itemname, string priceValue)
        {
            textBox5.Text = itemname;  
            textBox1.Text = priceValue; 
        }

        private void radioButton4_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = 0;
                formula_needed_display();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton3.Checked = false;
            }
            catch
            {
                MessageBox.Show("Invalid data input");
                quantitytextbox();
            }
        }

        private void radioButton2_Click(object sender, EventArgs e) 
        {
            try
            {
                quantity_price_Convert();
                discount_amt = 0.30;
                formula_needed_display();
                radioButton1.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
            }
            catch
            {
                MessageBox.Show("Invalid data input");
                quantitytextbox();
            }
        }

        private void radioButton3_Click(object sender, EventArgs e) 
        {
            try
            {
                quantity_price_Convert();
                discount_amt = 0.15;
                formula_needed_display();
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                radioButton4.Checked = false;
            }
            catch
            {
                MessageBox.Show("Invalid data input");
                quantitytextbox();
            }
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = 0.30;
                formula_needed_display();
                radioButton2.Checked = false;
                radioButton3.Checked = false;
                radioButton4.Checked = false;
            }
            catch
            {
                MessageBox.Show("Invalid data input");
                quantitytextbox();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e) { price_item_TextValue("Combo Meal A", "89.50"); quantitytextbox(); }
        private void pictureBox2_Click(object sender, EventArgs e) { price_item_TextValue("Breakfast Meal 1", "101.50"); quantitytextbox(); }
        private void pictureBox3_Click(object sender, EventArgs e) { price_item_TextValue("Breakfast Meal 2", "100.50"); quantitytextbox(); }
        private void pictureBox4_Click(object sender, EventArgs e) { price_item_TextValue("Meal 4", "111.50"); quantitytextbox(); }
        private void pictureBox5_Click(object sender, EventArgs e) { price_item_TextValue("Meal 5", "120.50"); quantitytextbox(); }
        private void pictureBox6_Click(object sender, EventArgs e) { price_item_TextValue("Meal 6", "90.50"); quantitytextbox(); }
        private void pictureBox7_Click(object sender, EventArgs e) { price_item_TextValue("Meal 7", "101.50"); quantitytextbox(); }
        private void pictureBox8_Click(object sender, EventArgs e) { price_item_TextValue("Meal 8", "123.50"); quantitytextbox(); }
        private void pictureBox9_Click(object sender, EventArgs e) { price_item_TextValue("Meal 9", "188.00"); quantitytextbox(); }
        private void pictureBox10_Click(object sender, EventArgs e) { price_item_TextValue("Meal 10", "680.50"); quantitytextbox(); }
        private void pictureBox11_Click(object sender, EventArgs e) { price_item_TextValue("Meal 11", "199.50"); quantitytextbox(); }
        private void pictureBox12_Click(object sender, EventArgs e) { price_item_TextValue("Meal 12", "99.00"); quantitytextbox(); }
        private void pictureBox13_Click(object sender, EventArgs e) { price_item_TextValue("Meal 13", "190.50"); quantitytextbox(); }
        private void pictureBox14_Click(object sender, EventArgs e) { price_item_TextValue("Meal 14", "121.50"); quantitytextbox(); }
        private void pictureBox15_Click(object sender, EventArgs e) { price_item_TextValue("Meal 15", "599.50"); quantitytextbox(); }
        private void pictureBox16_Click(object sender, EventArgs e) { price_item_TextValue("Meal 16", "91.50"); quantitytextbox(); }
        private void pictureBox17_Click(object sender, EventArgs e) { price_item_TextValue("Meal 17", "81.50"); quantitytextbox(); }
        private void pictureBox18_Click(object sender, EventArgs e) { price_item_TextValue("Meal 18", "71.50"); quantitytextbox(); }
        private void pictureBox19_Click(object sender, EventArgs e) { price_item_TextValue("Meal 19", "211.50"); quantitytextbox(); }
        private void pictureBox20_Click(object sender, EventArgs e) { price_item_TextValue("Meal 20", "576.00"); quantitytextbox(); }
    }
}

