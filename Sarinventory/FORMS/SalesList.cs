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
    public partial class SalesList : Form
    {
        public SalesList()
        {
            InitializeComponent();

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);
        }

        private void SalesList_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
            SaleList(); // trigger the grid view design and populate with datas when the form loads
            // Display revenue, ROI, and profit
            var (revenue, roi, profit) = db.GetTotalSalesSummary();
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));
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
        // design the datagridview and populate it with datas
        private void SaleList()
        {
            // Set background color and style for DataGridView (neutral, darker tones)
            dataGridView1.BackgroundColor = Color.FromArgb(245, 245, 245);  // Darker neutral tone background
            dataGridView1.GridColor = Color.FromArgb(200, 200, 200);  // Darker gridlines for better contrast

            // Maintain original size (do not resize)
            dataGridView1.Location = dataGridView1.Location; // Keep current position
            dataGridView1.Size = dataGridView1.Size;         // Maintain existing size

            // Set row height and enable text wrapping
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Enable column resizing and fit content
            dataGridView1.AllowUserToResizeColumns = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None; // Prevent automatic row height adjustment

            // Add scroll bars
            dataGridView1.ScrollBars = ScrollBars.Both;

            // Customize alternating row colors
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235); // Slightly lighter dark color for alternating rows
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);  // Default darker background

            // Customize header design
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220); // Darker header background
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black; // White text for headers
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Arial", 13, FontStyle.Bold); // Bigger font for headers
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;  // Centered header text
            dataGridView1.EnableHeadersVisualStyles = false;

            // Set border style (add visible separator lines between rows and columns)
            dataGridView1.BorderStyle = BorderStyle.FixedSingle; // Make borders more defined

            // Change cell click color
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 200, 255); // Darker selection color
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;      // Keep text black on selection

            // Set hover effect (optional)
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;  // Text color when hovering over cells
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Default cell color
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;  // Line separator for each cell

            // Apply rounded corners (simulate by changing background styles, if required for borders)
            // This requires advanced techniques like custom cell painting if strict rounded borders are needed.

            // Change cursor style
            dataGridView1.Cursor = Cursors.Hand;

            // Data source and refresh
            dataGridView1.DataSource = db.SalesList();
            dataGridView1.Refresh();

            // Center-align text in the cells and increase font size
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Center align text in each cell
                column.DefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Regular);  // Regular font size for cells
            }

            // CellFormatting event to handle font size and alignment on row selection
            dataGridView1.CellFormatting += (sender, e) =>
            {
                // Check if the current cell is part of a selected row
                if (dataGridView1.Rows[e.RowIndex].Selected)
                {
                    // Set font size and alignment for selected row
                    e.CellStyle.Font = new Font("Arial", 13, FontStyle.Bold); // Increase font size and bold
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Center align text in selected cell
                }
                else
                {
                    // Default font size and alignment for non-selected rows
                    e.CellStyle.Font = new Font("Arial", 11, FontStyle.Regular); // Regular font size
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // Center align text in non-selected cell
                }
            };
        }

        // all sales
        private void button8_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now; // set the date time picker now

            dataGridView1.DataSource = db.SalesListAll(); // Get all sales data and bind to DataGridView

            // Display revenue, ROI, and profit
            var (revenue, roi, profit) = db.GetTotalSalesSummary();
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = "Revenue:";
            label2.Text = "Investment Returned:";
            label3.Text = "Profit:";
        }

        // daily sales
        private void button9_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value;

            // Get daily sales data and bind to DataGridView
            dataGridView1.DataSource = db.GetDailySales(selectedDate);

            // Display revenue, ROI, and profit
            var (revenue, roi, profit) = db.GetDailySalesSummary(selectedDate);
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = " Daily revenue on " + formattedDate + ":";
            label2.Text = " Daily investment returned on " + formattedDate + ":";
            label3.Text = " Daily profit on " + formattedDate + ":";
        }

        // weekly sales
        private void button10_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value; // Get the selected date from dateTimePicker1

            // Display weekly sales in DataGridView
            dataGridView1.DataSource = db.GetWeeklySales(selectedDate);

            // Display revenue, ROI, and profit
            var (revenue, roi, profit) = db.GetWeeklySalesSummary(selectedDate);
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = "Weekly revenue on " + formattedDate + ":";
            label2.Text = "Weekly investment returned on " + formattedDate + ":";
            label3.Text = "Weekly profit on " + formattedDate + ":";
        }

        // monthly sales
        private void button11_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value; // Get the selected date from dateTimePicker1

            // Display monthly sales in DataGridView
            dataGridView1.DataSource = db.SalesListMonthly(selectedDate);

            // Retrieve and display the monthly sales summary
            var (revenue, roi, profit) = db.GetMonthlySalesSummary(selectedDate);
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = "Monthly revenue on " + formattedDate + ":";
            label2.Text = "Monthly investment returned on " + formattedDate + ":";
            label3.Text = "Monthly profit on " + formattedDate + ":";
        }

        // yearly sales
        private void button12_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value; // Get the selected date from dateTimePicker1

            // Display yearly sales in DataGridView
            dataGridView1.DataSource = db.SalesListYearly(selectedDate);

            // Retrieve and display the yearly sales summary
            var (revenue, roi, profit) = db.GetYearlySalesSummary(selectedDate);
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = "Yearly revenue on " + formattedDate + ":";
            label2.Text = "Yearly investment returned on " + formattedDate + ":";
            label3.Text = "Yearly profit on " + formattedDate + ":";
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value;

            // Get daily sales data and bind to DataGridView
            dataGridView1.DataSource = db.GetDailySales(selectedDate);

            // Display revenue, ROI, and profit
            var (revenue, roi, profit) = db.GetDailySalesSummary(selectedDate);
            textBox1.Text = revenue.ToString("C", new CultureInfo("fil-PH"));
            textBox2.Text = roi.ToString("C", new CultureInfo("fil-PH"));
            textBox3.Text = profit.ToString("C", new CultureInfo("fil-PH"));

            string formattedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            label1.Text = " Daily revenue on " + formattedDate + ":";
            label2.Text = " Daily investment returned on " + formattedDate + ":";
            label3.Text = " Daily profit on " + formattedDate + ":";
        }
    }
}
