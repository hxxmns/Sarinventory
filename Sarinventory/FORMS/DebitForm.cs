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
    public partial class DebitForm : Form
    {
        public DebitForm()
        {
            InitializeComponent();

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
            AddFocusEffect(textBox5);
            AddFocusEffect(textBox6);
        }

        private void DebitForm_Load(object sender, EventArgs e)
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
        Database1 db = new Database1();
        // Store initial values as fields
        private int initialPrice;
        private int initialInvPrice;
        private bool isPriceSet = false;
        private bool isInvPriceSet = false;

        // display data to textboxes
        public void displayData(DataTable data)
        {
            // display book data
            textBox2.Text = data.Rows[0][0].ToString();

            int value = Convert.ToInt32(data.Rows[0][1]);
            textBox3.Text = value.ToString();

            int value2 = Convert.ToInt32(data.Rows[0][2]);
            textBox4.Text = value2.ToString();

            int value3 = Convert.ToInt32(data.Rows[0][3]);
            textBox5.Text = value3.ToString();

            // Capture initial values after displaying data
            if (!isPriceSet && int.TryParse(textBox3.Text, out initialPrice))
            {
                isPriceSet = true;
            }
            if (!isInvPriceSet && int.TryParse(textBox4.Text, out initialInvPrice))
            {
                isInvPriceSet = true;
            }

            int value4 = Convert.ToInt32(data.Rows[0][4]);
            MessageBox.Show("Quantity is: " + value4.ToString(), "Quantity", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // search product and to fill the textboxes with proper data with name
        private void button1_Click(object sender, EventArgs e)
        {
            textBox6.Clear();

            string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox2.Text.Trim().ToLower());

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a product name.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable data = db.searchProduct(name);

            if (data.Rows.Count > 0)
            {
                // Reset flags to capture initial values for each new search
                isPriceSet = false;
                isInvPriceSet = false;

                // Display the product data and capture initial values
                displayData(data);
            }
            else
            {
                MessageBox.Show("This Product Does Not Exist. Enter a new one.", "Product Not Found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // calculate price and inv price with quantity
        private void CalculatePrice()
        {
            if (isPriceSet && int.TryParse(textBox6.Text, out int quantity))
            {
                // Calculate based on the initial price value
                int priceQty = initialPrice * quantity;
                textBox3.Text = priceQty.ToString();
            }
            if (isInvPriceSet && int.TryParse(textBox6.Text, out quantity))
            {
                // Calculate based on the initial inv_price value
                int invPriceQty = initialInvPrice * quantity;
                textBox4.Text = invPriceQty.ToString();
            }
        }

        // debit
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string cname = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.ToLower());
                string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox2.Text.ToLower());
                int price = Convert.ToInt32(textBox3.Text);
                int int_price = Convert.ToInt32(textBox4.Text); // Assuming 'int_price' refers to investment price
                int interest = Convert.ToInt32(textBox5.Text);
                int quantity = Convert.ToInt32(textBox6.Text); // Correctly assigned to quantity
                DateTime date = dateTimePicker1.Value;
                DateTime datep = dateTimePicker2.Value;
                int saleTotal = price;

                // Check if any required field is empty
                if (string.IsNullOrWhiteSpace(cname) ||
                    string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    MessageBox.Show("You must insert data into the required fields.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if quantity is 0 or below
                if (quantity <= 0)
                {
                    MessageBox.Show("Quantity cannot be less than or equal to zero. Please enter a valid quantity.", "Quantity Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if the product exists
                if (!db.CheckProductExists(name))
                {
                    MessageBox.Show("The product does not exist. Please check the product name.", "Product Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if there is enough quantity available for the sale
                int availableQuantity = db.GetAvailableQuantity(name);
                if (availableQuantity < quantity)
                {
                    MessageBox.Show("Insufficient quantity available for sale. Available quantity: " + availableQuantity, "Quantity Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Proceed with adding the sale
                if (db.AddDebit(cname, name, price, int_price, interest, quantity, date, datep, "Debitted"))
                {
                    MessageBox.Show("New Debit Added Successfully", "New Debit", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear all text fields
                    textBox2.Clear();
                    textBox1.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    dateTimePicker1.Value = DateTime.Now;
                    dateTimePicker2.Value = DateTime.Now;

                    // Adjust quantity based on amount sold
                    if (db.QuantityMinusAmount(name, quantity))
                    {
                        MessageBox.Show("Quantity Updated Successfully", "Quantity Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        MessageBox.Show("Failed to Update Quantity", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Debit Not Added", "Debit-Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Data-Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // calculate price and invprice when text changes in numbers
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            // Check if textBox5 is empty or contains non-numeric characters
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                // Reset textBox2 and textBox3 to their initial values
                textBox3.Text = initialPrice.ToString();
                textBox4.Text = initialInvPrice.ToString();

                // Calculate interest based on initial values
                int initialInterest = initialPrice - initialInvPrice;
                textBox5.Text = initialInterest.ToString();
            }
            else
            {
                // Otherwise, perform the price calculations
                CalculatePrice();

                // Calculate the interest based on updated textBox2 and textBox3 values
                if (int.TryParse(textBox3.Text, out int price) && int.TryParse(textBox4.Text, out int inv_price))
                {
                    int interest = price - inv_price;
                    textBox5.Text = interest.ToString(); // Display the calculated interest in textBox4
                }
            }
        }
    }
}
