using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tryulit.CLASSES;

namespace tryulit.FORMS
{
    public partial class ProductList : Form
    {
        private HomepageForm homepageForm; // Reference to HomepageForm

        public ProductList(HomepageForm hmpf)
        {
            InitializeComponent();

            //textBox1.TextChanged += textBox1_TextChanged;

            homepageForm = hmpf; // Store the reference

            AddFocusEffect(textBox1);
        }

          // /* from https://youtu.be/BtOEztT1Qzk?si=o3uwHUvKif4RxZK7 (RJ Code Advance EN)
        private void ProductList_Load(object sender, EventArgs e)
        {
            LoadTheme(); // trigger the theme when form loads
            Productlist(); // trigger the theme when form loads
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
            foreach (Control control in this.Controls)
            {
                if (control.GetType() == typeof(Button))
                {
                    Button btn = (Button)control;
                    btn.BackColor = ThemeColor.PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = ThemeColor.SecondaryColor;
                }
            }
        } // */ 

        Database1 db = new Database1(); // call the database

        // design the datagridview and populate it with datas
        private void Productlist()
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
            dataGridView1.DataSource = db.productList();
            dataGridView1.Refresh();
            dataGridView1.ClearSelection(); // Clears any default selection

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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = textBox1.Text; // Assuming textBoxSearch is your search TextBox

            // Check if the search term is empty
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                // If the search box is empty, display the full product list
                dataGridView1.DataSource = db.productList();
            }
            else
            {
                // Otherwise, filter the product list based on the search term
                dataGridView1.DataSource = db.SearchProductByName(searchTerm);
            }
        }

        HomepageForm hmpf = new HomepageForm(); 

        UpdateProductForm updf = new UpdateProductForm();

        // go to update product form and edit the product
        private void button1_Click_1(object sender, EventArgs e)
        {
            string name = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

            DataTable data = db.SearchProductByName(name);
            if (data.Rows.Count > 0)
            {
                // Open UpdateProductForm as a child form on the HomepageForm
                UpdateProductForm updf = new UpdateProductForm();
                homepageForm.OpenChildForm(updf, sender);

                // Pass the product data to the UpdateProductForm
                updf.displayData(data);
            }
            else
            {
                MessageBox.Show("This Product Name Does Not Exist. Enter a New One.", "Name Not Found", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string name = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                //confirmation
                if (MessageBox.Show("Do You Really Want To Delete This Product?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (db.RemoveProduct(name))
                    {
                        MessageBox.Show("Product Removed Successfully", "Product Book", MessageBoxButtons.OK, MessageBoxIcon.Information);                     
                    }
                    else
                    {
                        MessageBox.Show("Product Not Removed. Check If This Product-Name Exists", "Remove Product", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Please Select a Product on the Table | " + ex.Message, "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            dataGridView1.Refresh();
        }
    }
}
    


