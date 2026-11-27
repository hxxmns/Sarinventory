using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tryulit.CLASSES;

namespace tryulit.FORMS
{
    public partial class ForgotPinForm : Form
    {
        public event EventHandler PinUpdated;
        public ForgotPinForm()
        {
            InitializeComponent();
            pictureBox1.Click += pictureBox1_Click;
            AddFocusEffect(textBox1);

            this.KeyDown += new KeyEventHandler(ForgotPinForm_KeyDown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ForgotPinForm_KeyDown);
        }

        Database1 db = new Database1();

        private System.Windows.Forms.Timer fadeInTimer;  // Timer for fade-in animation
        private System.Windows.Forms.Timer fadeOutTimer; // Timer for fade-out animation
        private int fadeAlphaPanel2 = 0; // Alpha value for panel2
        private int fadeAlphaPanel3 = 255; // Alpha value for panel3

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;

            string username = textBox1.Text;
            if (String.IsNullOrWhiteSpace(username))
            {
                label2.Visible = true;
            }

            DataTable table = db.editPINwithUser(username);
            if (table.Rows.Count > 0)
            {
                textBox1.Clear();
                panel1.Visible = true;
                panel2.Visible = true;
                panel3.Visible = false;
                panel4.Visible = false;
            }
            else
            {
                label1.Visible = true;
                textBox1.Clear();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PinUpdated?.Invoke(this, EventArgs.Empty);

            this.Close();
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
        private void ForgotPinForm_Load(object sender, EventArgs e)
        {
            this.Focus();
            this.KeyPreview = true;

            panel1.Visible = false;
            panel2.Visible = false;
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
        }

        string pin = "";
        string reEnterPin = "";
        private void label31_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "1";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label32_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "2";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label33_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "3";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label34_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "4";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label35_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "5";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label36_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "6";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label37_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "7";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label38_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "8";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label39_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "9";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label40_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label20.ForeColor == Color.Gray)
                {
                    label20.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                }
                else if (label21.ForeColor == Color.Gray)
                {
                    label21.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                }
                else if (label22.ForeColor == Color.Gray)
                {
                    label22.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                }
                else if (label23.ForeColor == Color.Gray)
                {
                    label23.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                }
                else if (label24.ForeColor == Color.Gray)
                {
                    label24.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                }
                else if (label25.ForeColor == Color.Gray)
                {
                    label25.ForeColor = Color.Black;
                    reEnterPin = reEnterPin + "0";
                    updatePin();
                }
            }
            else // for re-enter of new pin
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
                    pinEntered();
                }
            }
        }

        private void label41_Click(object sender, EventArgs e)
        {
            if (label42.Text == "Re-enter your new password")
            {
                if (label25.ForeColor == Color.Black)
                {
                    label25.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
                else if (label24.ForeColor == Color.Black)
                {
                    label24.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
                else if (label23.ForeColor == Color.Black)
                {
                    label23.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
                else if (label22.ForeColor == Color.Black)
                {
                    label22.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
                else if (label21.ForeColor == Color.Black)
                {
                    label21.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
                else if (label20.ForeColor == Color.Black)
                {
                    label20.ForeColor = Color.Gray;
                    reEnterPin = reEnterPin.Length > 0 ? reEnterPin.Substring(0, reEnterPin.Length - 1) : reEnterPin;
                }
            }
            else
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
        }

        // function to login when the pin colors are all black
        private void updatePin()
        {
            if (label20.ForeColor == Color.Black &&
                label21.ForeColor == Color.Black &&
                label22.ForeColor == Color.Black &&
                label23.ForeColor == Color.Black &&
                label24.ForeColor == Color.Black &&
                label25.ForeColor == Color.Black)
            {
                if (ValidateReEnterPassword(pin, reEnterPin))
                {
                    if (db.UpdatePin(pin))
                    {
                        pin = "";
                        reEnterPin = "";

                        // Reset the PIN entry labels to Gray to indicate that there is no entry
                        label20.ForeColor = Color.Gray;
                        label21.ForeColor = Color.Gray;
                        label22.ForeColor = Color.Gray;
                        label23.ForeColor = Color.Gray;
                        label24.ForeColor = Color.Gray;
                        label25.ForeColor = Color.Gray;

                        label42.Text = "Enter your new PIN now.";

                        this.Close();
                        PinUpdated?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }

        private bool ValidateReEnterPassword(string password, string reEnterPassword)
        {
            if (password != reEnterPassword)
            {

                label42.Text = "Enter your new PIN now.";
                pin = "";
                reEnterPin = "";

                label20.ForeColor = Color.Gray;
                label21.ForeColor = Color.Gray;
                label22.ForeColor = Color.Gray;
                label23.ForeColor = Color.Gray;
                label24.ForeColor = Color.Gray;
                label25.ForeColor = Color.Gray;
                ShakeLabels();
                label3.Visible = true;
                return false;
            }
            return true;
        }

        private void pinEntered()
        {
            if (label20.ForeColor == Color.Black &&
                label21.ForeColor == Color.Black &&
                label22.ForeColor == Color.Black &&
                label23.ForeColor == Color.Black &&
                label24.ForeColor == Color.Black &&
                label25.ForeColor == Color.Black)
            {
                // Reset the PIN entry labels to Gray to indicate that there is no entry
                label20.ForeColor = Color.Gray;
                label21.ForeColor = Color.Gray;
                label22.ForeColor = Color.Gray;
                label23.ForeColor = Color.Gray;
                label24.ForeColor = Color.Gray;
                label25.ForeColor = Color.Gray;

                label42.Text = "Re-enter your new password";
                label3.Visible = false;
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

        private void ForgotPinForm_KeyDown(object sender, KeyEventArgs e)
        {
            // Ensure that the key press is only processed once per key
            if (e.Handled)
                return;

            if (panel1.Visible == true)
            {

                switch (e.KeyCode) // Handle the key press based on the key code
                {
                    case Keys.D0: // For '0' (top row)
                    case Keys.NumPad0: // For '0' (numeric keypad)
                        label40_Click(sender, e);
                        break;
                    case Keys.D1: // For '1' (top row)
                    case Keys.NumPad1: // For '1' (numeric keypad)
                        label31_Click(sender, e);
                        break;
                    case Keys.D2: // For '2' (top row)
                    case Keys.NumPad2: // For '2' (numeric keypad)
                        label32_Click(sender, e);
                        break;
                    case Keys.D3: // For '3' (top row)
                    case Keys.NumPad3: // For '3' (numeric keypad)
                        label33_Click(sender, e);
                        break;
                    case Keys.D4: // For '4' (top row)
                    case Keys.NumPad4: // For '4' (numeric keypad)
                        label34_Click(sender, e);
                        break;
                    case Keys.D5: // For '5' (top row)
                    case Keys.NumPad5: // For '5' (numeric keypad)
                        label35_Click(sender, e);
                        break;
                    case Keys.D6: // For '6' (top row)
                    case Keys.NumPad6: // For '6' (numeric keypad)
                        label36_Click(sender, e);
                        break;
                    case Keys.D7: // For '7' (top row)
                    case Keys.NumPad7: // For '7' (numeric keypad)
                        label37_Click(sender, e);
                        break;
                    case Keys.D8: // For '8' (top row)
                    case Keys.NumPad8: // For '8' (numeric keypad)
                        label38_Click(sender, e);
                        break;
                    case Keys.D9: // For '9' (top row)
                    case Keys.NumPad9: // For '9' (numeric keypad)
                        label39_Click(sender, e);
                        break;
                    case Keys.Back: // For backspace
                        label41_Click(sender, e);
                        break;
                }
            }

            // Mark the event as handled to prevent multiple triggers
            e.Handled = true;
        }
    }
}
