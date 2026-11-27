using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tryulit.CLASSES;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace tryulit.FORMS
{
    public partial class LoginPageForm : Form
    {
        public event EventHandler Label12DoubleClicked;
        public LoginPageForm()
        {
            InitializeComponent();
            this.KeyDown += new KeyEventHandler(LoginPageForm_KeyDown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LoginPageForm_KeyDown);

            this.KeyPreview = true; // Ensure form intercepts key presses

            AddFocusEffect(textBox1);
            AddFocusEffect(textBox2);
            AddFocusEffect(textBox3);

            RestrictToSixNumericCharacters(textBox2);
            RestrictToSixNumericCharacters(textBox3);
        }

        string pin = "";
        private void label1_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "1";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "1";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "1";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "1";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "1";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "1";
                login();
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

        private void LoginPageForm_Load(object sender, EventArgs e)
        {
            this.Focus();
            this.KeyPreview = true;

            panel3.Visible = false;
            panel4.Visible = false;

            label27.Visible = false;
            label18.Visible = false;
            label19.Visible = false;
            label26.Visible = false;
            label28.Visible = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "2";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "2";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "2";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "2";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "2";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "2";
                login();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "3";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "3";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "3";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "3";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "3";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "3";
                login();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "4";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "4";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "4";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "4";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "4";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "4";
                login();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "5";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "5";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "5";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "5";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "5";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "5";
                login();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "6";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "6";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "6";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "6";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "6";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "6";
                login();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "7";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "7";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "7";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "7";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "7";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "7";
                login();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "8";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "8";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "8";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "8";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "8";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "8";
                login();
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "9";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "9";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "9";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "9";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "9";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "9";
                login();
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            if (label20.ForeColor == Color.Gray)
            {
                label20.ForeColor = Color.Black;
                pin = pin + "0";
            }
            else if (label21.ForeColor == Color.Gray)
            {
                label21.ForeColor = Color.Black;
                pin = pin + "0";
            }
            else if (label22.ForeColor == Color.Gray)
            {
                label22.ForeColor = Color.Black;
                pin = pin + "0";
            }
            else if (label23.ForeColor == Color.Gray)
            {
                label23.ForeColor = Color.Black;
                pin = pin + "0";
            }
            else if (label24.ForeColor == Color.Gray)
            {
                label24.ForeColor = Color.Black;
                pin = pin + "0";
            }
            else if (label25.ForeColor == Color.Gray)
            {
                label25.ForeColor = Color.Black;
                pin = pin + "0";
                login();
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            if (label25.ForeColor == Color.Black)
            {
                label25.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
            else if (label24.ForeColor == Color.Black)
            {
                label24.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
            else if (label23.ForeColor == Color.Black)
            {
                label23.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
            else if (label22.ForeColor == Color.Black)
            {
                label22.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
            else if (label21.ForeColor == Color.Black)
            {
                label21.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
            else if (label20.ForeColor == Color.Black)
            {
                label20.ForeColor = Color.Gray;
                pin = pin.Length > 0 ? pin.Substring(0, pin.Length - 1) : pin;
            }
        }

        Database1 db = new Database1();

        // function to login when the pin colors are all black
        private void login()
        {
            if (label20.ForeColor == Color.Black &&
                label21.ForeColor == Color.Black &&
                label22.ForeColor == Color.Black &&
                label23.ForeColor == Color.Black &&
                label24.ForeColor == Color.Black &&
                label25.ForeColor == Color.Black)
            {

                DataTable Table = db.checkPin();

                if (Table.Rows.Count == 0)
                {
                    MessageBox.Show("You don't have an account yet. Please sign up first.", "No account", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }

                // Call the login method from Database class and get the result in a DataTable
                DataTable table = db.login(pin);

                if (table.Rows.Count > 0) // if user exists in the database
                {
                    // Inside your LoginPageForm after successful login
                    HomepageForm homepageForm = this.Owner as HomepageForm;  //  the LoginPageForm's owner is set to HomepageForm
                    if (homepageForm != null)
                    {
                        homepageForm.EnableHomepageFormControls();  // Re-enable all controls in HomepageForm
                    }
                    this.Close();  // Close the LoginPageForm
                    homepageForm.label1.Text = "Home";
                }
                else // if no matching record found
                {
                    pin = "";
                    // Reset the PIN entry labels to Gray
                    label20.ForeColor = Color.Gray;
                    label21.ForeColor = Color.Gray;
                    label22.ForeColor = Color.Gray;
                    label23.ForeColor = Color.Gray;
                    label24.ForeColor = Color.Gray;
                    label25.ForeColor = Color.Gray;

                    // Perform shake animation for the PIN labels when inputted a wrong PIN
                    ShakeLabels();
                }
            }
            else
            {
                MessageBox.Show("Please complete the PIN entry.", "Incomplete PIN", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // shake animation
        private void ShakeLabels()
        {
            // Store original positions of the labels
            Point[] originalPositions = new Point[]
            {
                label20.Location, label21.Location, label22.Location,
                label23.Location, label24.Location, label25.Location
            };

            int shakeCount = 0; // Counter for shaking
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer
            {
                Interval = 50 // Timer interval in milliseconds
            };

            timer.Tick += (s, e) =>
            {
                // Apply offset to simulate shaking
                int offset = (shakeCount % 2 == 0) ? 5 : -5;
                label20.Location = new Point(originalPositions[0].X + offset, originalPositions[0].Y);
                label21.Location = new Point(originalPositions[1].X + offset, originalPositions[1].Y);
                label22.Location = new Point(originalPositions[2].X + offset, originalPositions[2].Y);
                label23.Location = new Point(originalPositions[3].X + offset, originalPositions[3].Y);
                label24.Location = new Point(originalPositions[4].X + offset, originalPositions[4].Y);
                label25.Location = new Point(originalPositions[5].X + offset, originalPositions[5].Y);

                shakeCount++;

                // Stop shaking after 6 iterations
                if (shakeCount > 6)
                {
                    timer.Stop(); // Stop the timer

                    // Restore original positions
                    label20.Location = originalPositions[0];
                    label21.Location = originalPositions[1];
                    label22.Location = originalPositions[2];
                    label23.Location = originalPositions[3];
                    label24.Location = originalPositions[4];
                    label25.Location = originalPositions[5];
                }
            };

            timer.Start(); // Start the shake animation
        }

        private void LoginPageForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Ensure that the key press is only processed once per key
            if (e.Handled)
                return;

            if (panel1.Visible)
            {

                switch (e.KeyCode) // Handle the key press based on the key code
                {
                    case Keys.D0: // For '0' (top row)
                    case Keys.NumPad0: // For '0' (numeric keypad)
                        label10_Click(sender, e);
                        break;
                    case Keys.D1: // For '1' (top row)
                    case Keys.NumPad1: // For '1' (numeric keypad)
                        label1_Click(sender, e);
                        break;
                    case Keys.D2: // For '2' (top row)
                    case Keys.NumPad2: // For '2' (numeric keypad)
                        label2_Click(sender, e);
                        break;
                    case Keys.D3: // For '3' (top row)
                    case Keys.NumPad3: // For '3' (numeric keypad)
                        label3_Click(sender, e);
                        break;
                    case Keys.D4: // For '4' (top row)
                    case Keys.NumPad4: // For '4' (numeric keypad)
                        label4_Click(sender, e);
                        break;
                    case Keys.D5: // For '5' (top row)
                    case Keys.NumPad5: // For '5' (numeric keypad)
                        label5_Click(sender, e);
                        break;
                    case Keys.D6: // For '6' (top row)
                    case Keys.NumPad6: // For '6' (numeric keypad)
                        label6_Click(sender, e);
                        break;
                    case Keys.D7: // For '7' (top row)
                    case Keys.NumPad7: // For '7' (numeric keypad)
                        label7_Click(sender, e);
                        break;
                    case Keys.D8: // For '8' (top row)
                    case Keys.NumPad8: // For '8' (numeric keypad)
                        label8_Click(sender, e);
                        break;
                    case Keys.D9: // For '9' (top row)
                    case Keys.NumPad9: // For '9' (numeric keypad)
                        label9_Click(sender, e);
                        break;
                    case Keys.Back: // For backspace
                        label11_Click(sender, e);
                        break;
                }
            }

            // Mark the event as handled to prevent multiple triggers
            e.Handled = true;
        }

        // show the forgotpinform when this label is double clicked
        private void label12_DoubleClick(object sender, EventArgs e)
        {
            // Trigger the event when label12 is double-clicked
            Label12DoubleClicked?.Invoke(this, e);
            HomepageForm hmpf = new HomepageForm();
            hmpf.label1.Text = "Forgot Pin";

            this.Close();
        }

        private void label13_DoubleClick(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = true;
            panel4.Visible = true;

            pin = "";

            // Reset the PIN entry labels to Gray
            label20.ForeColor = Color.Gray;
            label21.ForeColor = Color.Gray;
            label22.ForeColor = Color.Gray;
            label23.ForeColor = Color.Gray;
            label24.ForeColor = Color.Gray;
            label25.ForeColor = Color.Gray;

            HomepageForm hmpf = new HomepageForm();
            hmpf.label1.Text = "Sign up";
        }

        private void label15_DoubleClick(object sender, EventArgs e)
        {
            panel3.Visible = false;
            panel4.Visible = false;
            panel1.Visible = true;
            panel2.Visible = true;

            HomepageForm hmpf = new HomepageForm();
            hmpf.label1.Text = "Log in Page";
        }

        private void RestrictToSixNumericCharacters(TextBox textBox)
        {
            // Add a KeyPress event handler to the TextBox
            textBox.KeyPress += (sender, e) =>
            {
                // Check if the input is not a digit and allow Backspace
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true; // Disallow the character
                }
            };

            // Add a TextChanged event handler to enforce the maximum length
            textBox.TextChanged += (sender, e) =>
            {
                // If the TextBox has more than 6 characters, trim the excess
                if (textBox.Text.Length > 6)
                {
                    textBox.Text = textBox.Text.Substring(0, 6);
                    textBox.SelectionStart = textBox.Text.Length; // Move the caret to the end
                }
            };
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace) and numeric digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the key press if not allowed
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace) and numeric digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the key press if not allowed
            }
        }

        private void LoginPageForm_Shown(object sender, EventArgs e)
        {
            this.Focus();
            this.KeyPreview = true;
        }

        private void button100_Click(object sender, EventArgs e)
        {
            label27.Visible = false;
            label18.Visible = false;
            label19.Visible = false;
            label26.Visible = false;
            label28.Visible = false;

            string username = textBox1.Text;
            string PIN = textBox2.Text;
            string rePIN = textBox3.Text;

            if (string.IsNullOrEmpty(username))
            {
                label19.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(PIN))
            {
                label26.Visible = true;
                return;
            }
            if (string.IsNullOrEmpty(rePIN))
            {
                label27.Visible = true;
                return;
            }
            else if (PIN != rePIN)
            {
                label18.Visible = true;
                return;
            }
            if (PIN.Length != 6)
            {
                label28.Visible = true;
                return;
            }

            if (db.createPin(username, PIN))
            {
                MessageBox.Show("PIN created sucessfully", "PIN created", MessageBoxButtons.OK, MessageBoxIcon.Information);

                panel1.Visible = true;
                panel2.Visible = true;
                panel3.Visible = false;
                panel4.Visible = false;
                return;
            }
            else
            {
                MessageBox.Show("PIN create failed", "Creation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
