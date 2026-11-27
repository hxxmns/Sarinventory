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
    public partial class BalanceForm : Form
    {
        public BalanceForm()
        {
            InitializeComponent();

            AddFocusEffect(textBox5);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
            AddFocusEffect(textBox4);
        }

        private void BalanceForm_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
            LoadBalanceData2(); // trigger the function to fill the textbox with datas when form loads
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

        private void CalculatTotal()
        {
            if (int.TryParse(textBox3.Text, out int roi) && int.TryParse(textBox4.Text, out int profit))
            {
                int total = roi + profit;
                textBox5.Text = total.ToString();
            }
            else
            {
                textBox5.Clear(); // Clear interest if input is invalid
            }
        }

        // Fill textboxes with data (Panel 2)
        private void LoadBalanceData2()
        {
            // Call the Balance method to get the data
            DataTable Balance = db.Balance();

            // Check if there are any rows returned
            if (Balance.Rows.Count > 0)
            {
                // Convert each value to a decimal (without formatting)
                textBox2.Text = Convert.ToDecimal(Balance.Rows[0][0]).ToString(); // Revenue
                textBox3.Text = Convert.ToDecimal(Balance.Rows[0][1]).ToString(); // ROI
                textBox4.Text = Convert.ToDecimal(Balance.Rows[0][2]).ToString(); // Profit
                textBox5.Text = Convert.ToDecimal(Balance.Rows[0][3]).ToString(); // Additional Column (if applicable)
            }
            else
            {
                // Handle the case where the balance table has no rows
                textBox2.Text = "0";
                textBox3.Text = "0";
                textBox4.Text = "0";
                textBox5.Text = "0";
            }
        }

        Database1 db = new Database1();

        // add balance
        private void button6_Click(object sender, EventArgs e)
        {
            // Assuming textBox6 is for cashBala and textBox7 for cashBalaInt
            if (int.TryParse(textBox2.Text, out int revenue) &&
                int.TryParse(textBox3.Text, out int roi) &&
                int.TryParse(textBox4.Text, out int profit) &&
                int.TryParse(textBox5.Text, out int total))
            {
                if (db.AddBalance(revenue, roi, profit, total))
                {
                    MessageBox.Show("Balance added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBalanceData2();
                }
                else
                {
                    MessageBox.Show("Failed to add balance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter valid values for the balance fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            CalculatTotal();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            CalculatTotal();
        }

        // edit balance
        private void button7_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int revenue) &&
                int.TryParse(textBox3.Text, out int roi) &&
                int.TryParse(textBox4.Text, out int profit) &&
                int.TryParse(textBox5.Text, out int total))
            {
                if (db.EditCashBalance(revenue, roi, profit, total))
                {
                    MessageBox.Show("Balance updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBalanceData2(); // Reload the data to reflect changes
                }
                else
                {
                    MessageBox.Show("Failed to update balance.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter valid values for the balance fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
