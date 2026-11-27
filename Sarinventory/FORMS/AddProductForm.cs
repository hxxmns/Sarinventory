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
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
            LoadTheme();
            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
            AddFocusEffect(textBox5);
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

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
        }

        Database1 db = new Database1(); // call the database

        // calculate the interest
        private void CalculateInterest()
        {
            if (int.TryParse(textBox2.Text, out int price) && int.TryParse(textBox3.Text, out int inv_price))
            {
                int interest = price - inv_price;
                textBox4.Text = interest.ToString(); // Round to 2 decimal places
            }
            else
            {
                textBox4.Clear(); // Clear interest if input is invalid
            }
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

        // button to add a product
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.ToLower());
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
                    MessageBox.Show("You must insert data into the required fields.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // convert the text to integers after checking that they're not empty
                    if (int.TryParse(priceText, out int price) &&
                        int.TryParse(intPriceText, out int int_price) &&
                        int.TryParse(interestText, out int interest) &&
                        int.TryParse(quantityText, out int quantity))
                    {
                        // Check if any numeric field is less than or equal to zero
                        if (price <= 0 || int_price <= 0 || interest <= 0 || quantity <= 0)
                        {
                            MessageBox.Show("Price, Investment Price, Interest, and Quantity must be greater than zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            // Check if the product name already exists
                            if (!db.isNameExists(name))
                            {
                                // Proceed with adding the data
                                if (db.addProduct(name, price, int_price, interest, quantity))
                                {
                                    MessageBox.Show("New Product Added Successfully", "New Product", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    // Clear the input fields
                                    textBox1.Clear();
                                    textBox2.Clear();
                                    textBox3.Clear();
                                    textBox4.Clear();
                                    textBox5.Clear();
                                }
                                else
                                {
                                    MessageBox.Show("Product Not Added", "Add-Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("This Product Name Already Exists, Enter A New One", "DATA ENTRY DUPLICATED", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            }
                        }
                    }
                    else
                    {
                        // Show error if conversion fails
                        MessageBox.Show("Please enter valid numbers for Price, Investment Price, Interest, and Quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Data-Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
