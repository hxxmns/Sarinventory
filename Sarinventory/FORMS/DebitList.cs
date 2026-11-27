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
    public partial class DebitList : Form
    {
        private HomepageForm homepageForm; // Reference to HomepageForm
        public DebitList(HomepageForm hmpf)
        {
            InitializeComponent();

            homepageForm = hmpf; // Store the reference

            AddFocusEffect(textBox1);
        }

        HomepageForm hmpf = new HomepageForm();

        private void DebitList_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
            Debitlist();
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

        // design the debitlist and display to datagridview
        private void Debitlist()
        {
            // Original setup (unchanged)
            dataGridView1.BackgroundColor = Color.FromArgb(245, 245, 245);
            dataGridView1.GridColor = Color.FromArgb(200, 200, 200);
            dataGridView1.Location = dataGridView1.Location;
            dataGridView1.Size = dataGridView1.Size;
            dataGridView1.RowTemplate.Height = 80;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dataGridView1.ScrollBars = ScrollBars.Both;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold); // Smaller font
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 200, 255);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.Cursor = Cursors.Hand;

            // Data source and refresh
            dataGridView1.DataSource = db.DebitList();
            dataGridView1.Refresh();
            dataGridView1.ClearSelection();

            // Customize column headers
            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Customer's Name";
            dataGridView1.Columns[2].HeaderText = "Product";
            dataGridView1.Columns[3].HeaderText = "Price";
            dataGridView1.Columns[4].HeaderText = "Investment Price";
            dataGridView1.Columns[5].HeaderText = "Interest";
            dataGridView1.Columns[6].HeaderText = "Quantity";
            dataGridView1.Columns[7].HeaderText = "Date Debitted";
            dataGridView1.Columns[8].HeaderText = "Pay Date";
            dataGridView1.Columns[9].HeaderText = "Date Paid";
            dataGridView1.Columns[10].HeaderText = "Status";

            // Center-align text in the cells and adjust font size
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; // Center-align header text
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Center-align cell text
                column.DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Regular);        // Set font for cell text
            }

            // Set minimum width for each column to avoid truncation
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.MinimumWidth = 50; // Adjust as needed
            }

            // CellFormatting event to handle font size, row selection, and color coding entire row
            dataGridView1.CellFormatting += (sender, e) =>
            {
                // Retrieve the values of Date Paid, Pay Date, and Status
                DateTime datePaid = DateTime.MinValue;
                DateTime datePay = DateTime.MinValue;
                string status = string.Empty;

                // Get the values for Date Paid (column 9), Pay Date (column 8), and Status (column 10)
                if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
                {
                    if (dataGridView1.Rows[e.RowIndex].Cells[9].Value != DBNull.Value)
                        datePaid = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[9].Value);  // Column 9 - Date Paid

                    if (dataGridView1.Rows[e.RowIndex].Cells[8].Value != DBNull.Value)
                        datePay = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells[8].Value);  // Column 8 - Pay Date

                    status = dataGridView1.Rows[e.RowIndex].Cells[10].Value.ToString();  // Column 10 - Status
                }

                // Check conditions and change entire row color
                if (status == "Paid" && datePaid > datePay)
                {
                    // Change entire row's ForeColor to OrangeRed
                    foreach (DataGridViewCell cell in dataGridView1.Rows[e.RowIndex].Cells)
                    {
                        cell.Style.ForeColor = Color.OrangeRed;
                    }
                }
                else if (status == "Debitted" && datePay < DateTime.Now)
                {
                    // Change entire row's ForeColor to Firebrick (Red)
                    foreach (DataGridViewCell cell in dataGridView1.Rows[e.RowIndex].Cells)
                    {
                        cell.Style.ForeColor = Color.Firebrick;
                    }
                }
                else
                {
                    // Default row color
                    foreach (DataGridViewCell cell in dataGridView1.Rows[e.RowIndex].Cells)
                    {
                        cell.Style.ForeColor = Color.Black;
                    }
                }

                // Update font and alignment for selected row
                if (dataGridView1.Rows[e.RowIndex].Selected)
                {
                    e.CellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else
                {
                    e.CellStyle.Font = new Font("Arial", 10, FontStyle.Regular);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            };
        }

        // all list of debits
        private void button8_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.DebitList();
        }

        // pay debit and go to paydebitform
        private void button1_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            DataTable data = db.SearchDebitByID(id);
            if (data.Rows.Count > 0)
            {
                if (dataGridView1.CurrentRow.Cells[10].Value?.ToString() == "Debitted")
                {
                    // Open UpdateProductForm as a child form on the HomepageForm
                    PayDebitForm payd = new PayDebitForm();
                    homepageForm.OpenChildForm(payd, sender);

                    // Pass the product data to the UpdateProductForm
                    payd.displayData(data);
                }
            }
            else
            {
                return;
            }
        }

        // search debit when textbox 1 text changes
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text; // Assuming textBoxSearch is your search TextBox

            // Check if the search term is empty
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                // If the search box is empty, display the full product list
                dataGridView1.DataSource = db.DebitList();
            }
            else
            {
                // Otherwise, filter the product list based on the search term
                dataGridView1.DataSource = db.SearchDebitByName(searchTerm);
            }
        }

        // due list of debits
        private void button11_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.DueDebitList();
        }

        // list of debits that are not yet paid
        private void button9_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.NotPayedDebitList();
        }

        // list of the payed debits that pays on time
        private void button10_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.PayedDebitList();
        }

        // list of debits paid late
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = db.PaidLateDebitList();
        }
    }
}
