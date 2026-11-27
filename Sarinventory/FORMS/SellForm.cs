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
    public partial class SellForm : Form
    {
        public SellForm()
        {
            InitializeComponent();

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
            AddFocusEffect(textBox5);
            AddFocusEffect(textBox6);
            AddFocusEffect(textBox7);
            AddFocusEffect(textBox8);
            AddFocusEffect(textBox9);
        }

        private void SellForm_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
            LoadBalanceData();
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

        Database1 db = new Database1(); // call the database

        // fill textboxes with data 
        private void LoadBalanceData()
        {
            // Call the Balance method to get the data
            DataTable Balance = db.Balance();

            // Check if there are any rows returned
            if (Balance.Rows.Count > 0)
            {
                // Convert each value to a decimal and format as Philippine Peso
                textBox6.Text = Convert.ToDecimal(Balance.Rows[0][0]).ToString("C", new CultureInfo("fil-PH")); // Revenue
                textBox7.Text = Convert.ToDecimal(Balance.Rows[0][1]).ToString("C", new CultureInfo("fil-PH")); // ROI
                textBox8.Text = Convert.ToDecimal(Balance.Rows[0][2]).ToString("C", new CultureInfo("fil-PH")); // Profit
                textBox9.Text = Convert.ToDecimal(Balance.Rows[0][3]).ToString("C", new CultureInfo("fil-PH")); // Additional Column (if applicable)
            }
            else
            {
                // Handle the case where the balance table has no rows
                textBox6.Text = "₱0.00";
                textBox7.Text = "₱0.00";
                textBox8.Text = "₱0.00";
                textBox9.Text = "₱0.00";
            }
        }

        // display data to textboxes
        public void displayData(DataTable data)
        {
            // display book data
            textBox1.Text = data.Rows[0][0].ToString();

            double value = Convert.ToDouble(data.Rows[0][1]);
            textBox2.Text = value.ToString();

            double value2 = Convert.ToDouble(data.Rows[0][2]);
            textBox3.Text = value2.ToString();

            double value3 = Convert.ToDouble(data.Rows[0][3]);
            textBox4.Text = value3.ToString();

            // Capture initial values after displaying data
            if (!isPriceSet && int.TryParse(textBox2.Text, out initialPrice))
            {
                isPriceSet = true;
            }
            if (!isInvPriceSet && int.TryParse(textBox3.Text, out initialInvPrice))
            {
                isInvPriceSet = true;
            }

            double value4 = Convert.ToDouble(data.Rows[0][4]);
            MessageBox.Show("Quantity is: " + value4.ToString(), "Quantity", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // search product and to fill the textboxes with proper data with name
        private void button4_Click(object sender, EventArgs e)
        {
            textBox5.Clear();

            string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.Trim().ToLower());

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

        // Store initial values as fields
        private int initialPrice;
        private int initialInvPrice;
        private bool isPriceSet = false;
        private bool isInvPriceSet = false;

        // multiply price and inv price with quantity
        private void CalculatePrice()
        {
            if (isPriceSet && int.TryParse(textBox5.Text, out int quantity))
            {
                // Calculate based on the initial price value
                int priceQty = initialPrice * quantity;
                textBox2.Text = priceQty.ToString();
            }

            if (isInvPriceSet && int.TryParse(textBox5.Text, out quantity))
            {
                // Calculate based on the initial inv_price value
                int invPriceQty = initialInvPrice * quantity;
                textBox3.Text = invPriceQty.ToString();
            }
        }

        // sell
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(textBox1.Text.ToLower());
                int price = Convert.ToInt32(textBox2.Text);
                int int_price = Convert.ToInt32(textBox3.Text); // Assuming 'int_price' refers to investment price
                int interest = Convert.ToInt32(textBox4.Text);
                int quantity = Convert.ToInt32(textBox5.Text); // Correctly assigned to quantity
                DateTime date = dateTimePicker1.Value;
                int saleTotal = price;

                // Check if any required field is empty
                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(textBox2.Text) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text))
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

                // Check if any numeric field is less than or equal to zero
                if (price <= 0 || int_price <= 0 || interest <= 0 || quantity <= 0)
                {
                    MessageBox.Show("Price, Investment Price, Interest, and Quantity must be greater than zero.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Proceed with adding the sale
                if (db.AddSale(name, price, int_price, interest, quantity, date))
                {
                    MessageBox.Show("Sell Added Successfully", "New Sell", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Clear all text fields
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    dateTimePicker1.Value = DateTime.Now;

                    // Adjust quantity based on amount sold
                    if (db.QuantityMinusAmount(name, quantity))
                    {
                        MessageBox.Show("Quantity Updated", "Quantity Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Update balance with sale price and interest
                        if (db.UpdateBalanceAfterSale(price, int_price, interest, saleTotal))
                        {
                            MessageBox.Show("Balance Updated Successfully", "Balance Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBalanceData(); // Reload the data to reflect changes
                        }
                        else
                        {
                            MessageBox.Show("Failed to Update Balance", "Balance Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to Update Quantity", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Product Not Added", "Add-Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Data-Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // calculate the price when text changes in numbers
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            // Check if textBox5 is empty or contains non-numeric characters
            if (string.IsNullOrEmpty(textBox5.Text))
            {
                // Reset textBox2 and textBox3 to their initial values
                textBox2.Text = initialPrice.ToString();
                textBox3.Text = initialInvPrice.ToString();

                // Calculate interest based on initial values
                int initialInterest = initialPrice - initialInvPrice;
                textBox4.Text = initialInterest.ToString();
            }
            else
            {
                // Otherwise, perform the price calculations
                CalculatePrice();

                // Calculate the interest based on updated textBox2 and textBox3 values
                if (int.TryParse(textBox2.Text, out int price) && int.TryParse(textBox3.Text, out int inv_price))
                {
                    int interest = price - inv_price;
                    textBox4.Text = interest.ToString(); // Display the calculated interest in textBox4
                }
            }
        }
    }
}
