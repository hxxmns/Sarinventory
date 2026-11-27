using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tryulit.CLASSES;

namespace tryulit.FORMS
{
    public partial class UpdateProductForm : Form
    {
        public UpdateProductForm()
        {
            InitializeComponent();

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
            AddFocusEffect(textBox5);
            AddFocusEffect(textBox6);
        }

        private void UpdateProductForm_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
        }

        private void AddFocusEffect(TextBox textBox)
        {
            // Create a wrapper panel to act as the border
            Panel wrapperPanel = new Panel
            {
                BorderStyle = BorderStyle.None, // Remove default border
                BackColor = textBox.BackColor,
                Size = new Size(textBox.Width + 2, textBox.Height + 2), // Adjust size for 1px border
                Location = new Point(textBox.Location.X - 1, textBox.Location.Y - 1) // Center TextBox
            };

            // Replace TextBox with the wrapper panel
            textBox.Parent.Controls.Add(wrapperPanel);
            wrapperPanel.Controls.Add(textBox);
            textBox.Location = new Point(1, 1); // Center TextBox inside panel

            // Set focus events
            textBox.Enter += (s, e) =>
            {
                wrapperPanel.BackColor = Color.Blue; // Set focus border color
            };

            textBox.Leave += (s, e) =>
            {
                wrapperPanel.BackColor = textBox.BackColor; // Reset border color
            };
        }


        // apply the theme to buttons
        private void LoadTheme()
        {
            foreach (Control btns in this.Controls)
            {
                if (btns.GetType() == typeof(Button))
                {
                    Button btn = (Button)btns;
                    btn.BackColor = ThemeColor.PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                }
            }
        }

        Database1 db = new Database1(); // call the database

        // calculate the interest
        private void CalculateInterest()
        {
            if (int.TryParse(textBox2.Text, out int price) && int.TryParse(textBox3.Text, out int inv_price))
            {
                int interest = price - inv_price;
                textBox4.Text = interest.ToString();
            }
            else
            {
                textBox4.Clear(); // Clear interest if input is invalid
            }
        }

        // display the data to textboxes after searching
        public void displayData(DataTable data)
        {
            // display product data
            textBox1.Text = data.Rows[0][0].ToString();

            int value = Convert.ToInt32(data.Rows[0][1]);
            textBox2.Text = value.ToString();

            int value2 = Convert.ToInt32(data.Rows[0][2]);
            textBox3.Text = value2.ToString();

            int value3 = Convert.ToInt32(data.Rows[0][3]);
            textBox4.Text = value3.ToString();

            int value4 = Convert.ToInt32(data.Rows[0][4]);
            textBox5.Text = value4.ToString();

            textBox6.Text = data.Rows[0][0].ToString();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.Trim().ToLower());

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a valid Product Name.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable data = db.searchProduct(name);

            if (data.Rows.Count > 0)
            {
                displayData(data);
                CalculateInterest();
            }
            else
            {
                MessageBox.Show("This Product Name Does Not Exist. Enter a new one.", "Product Not Found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Get data
            string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.ToLower());
            string nName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox6.Text.ToLower());
            string priceText = textBox2.Text;
            string intPriceText = textBox3.Text;
            string interestText = textBox4.Text;
            string quantityText = textBox5.Text;

            // Check if any required field is empty
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(priceText) ||
                string.IsNullOrWhiteSpace(intPriceText) ||
                string.IsNullOrWhiteSpace(interestText) ||
                string.IsNullOrWhiteSpace(quantityText))
            {
                MessageBox.Show("You must fill in all the required fields.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Convert inputs after validation
            int price = Convert.ToInt32(priceText);
            int int_price = Convert.ToInt32(intPriceText); // Assuming 'int_price' refers to investment price
            int interest = Convert.ToInt32(interestText);
            int quantity = Convert.ToInt32(quantityText);

            try
            {
                // Check if quantity, price, int_price, or interest is zero or less
                if (price <= 0 || int_price <= 0 || interest <= 0 || quantity < 0)
                {
                    MessageBox.Show("Price, Investment Price, Interest, and Quantity must be greater than zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Proceed with updating the product
                if (db.editProduct(name, nName, price, int_price, interest, quantity))
                {
                    MessageBox.Show("Product Updated Successfully", "Edit Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Clear the input fields
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                }
                else
                {
                    MessageBox.Show("Product Not Edited", "Edit Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CalculateInterest();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            CalculateInterest();
        }
    }
}
