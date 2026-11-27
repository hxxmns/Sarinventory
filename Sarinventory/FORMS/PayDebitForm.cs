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
    public partial class PayDebitForm : Form
    {
        public PayDebitForm()
        {
            InitializeComponent();

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
            AddFocusEffect(textBox5);
            AddFocusEffect(textBox6);
            AddFocusEffect(textBox7);
        }

        private void PayDebitForm_Load(object sender, EventArgs e)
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

        // display the data to textboxes after searching
        public void displayData(DataTable data)
        {
            // display product data
            int id = Convert.ToInt32(data.Rows[0][0].ToString());
            textBox7.Text = id.ToString();

            textBox1.Text = data.Rows[0][1].ToString();

            textBox2.Text = data.Rows[0][2].ToString();

            int value2 = Convert.ToInt32(data.Rows[0][3]);
            textBox3.Text = value2.ToString();

            int value3 = Convert.ToInt32(data.Rows[0][4]);
            textBox4.Text = value3.ToString();

            int value4 = Convert.ToInt32(data.Rows[0][5]);
            textBox5.Text = value4.ToString();

            int value5 = Convert.ToInt32(data.Rows[0][6]);
            textBox6.Text = value5.ToString();

            DateTime value6 = Convert.ToDateTime(data.Rows[0][7]);
            dateTimePicker1.Value = value6;

            DateTime value7 = Convert.ToDateTime(data.Rows[0][8]);
            dateTimePicker2.Value = value7;
        }

        // pay debit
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
                int id = Convert.ToInt32(textBox7.Text);
                DateTime date = dateTimePicker1.Value;
                DateTime datePay = dateTimePicker2.Value;
                DateTime datePaid = dateTimePicker3.Value;

                // Check if any required field is empty
                if (string.IsNullOrWhiteSpace(cname) ||
                    string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(textBox3.Text) ||
                    string.IsNullOrWhiteSpace(textBox4.Text) ||
                    string.IsNullOrWhiteSpace(textBox5.Text) ||
                    string.IsNullOrWhiteSpace(textBox6.Text) ||
                    string.IsNullOrWhiteSpace(textBox7.Text))
                {
                    MessageBox.Show("You must insert data into the required fields.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Proceed with adding the sale
                if (db.PayDebit(id, cname, name, price, int_price, interest, quantity, date, datePay, datePaid, "Paid"))
                {
                    MessageBox.Show("Debit Payed Successfully", "Pay Debit", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear all text fields
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    textBox6.Clear();
                    textBox7.Clear();
                    dateTimePicker1.Value = DateTime.Now;
                    dateTimePicker2.Value = DateTime.Now;
                    dateTimePicker3.Value = DateTime.Now;

                    // Update balance with sale price and interest
                    if (db.UpdateBalanceAfterSale(price, int_price, interest, price))
                    {
                       MessageBox.Show("Balance Updated Successfully", "Balance Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                       MessageBox.Show("Failed to Update Balance", "Balance Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Pay Debit Failed", "Pay-Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Data-Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        Database1 db = new Database1();
        private void button1_Click(object sender, EventArgs e)
        {
            string id = textBox7.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter a valid Debit ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable data = db.searchDebit(id);

            if (data.Rows.Count > 0)
            {
                displayData(data);
            }
            else
            {
                MessageBox.Show("This Debit ID Does Not Exist. Enter a new one.", "ID Not Found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    }
}
