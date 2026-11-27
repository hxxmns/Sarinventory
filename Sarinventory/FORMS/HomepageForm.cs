using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tryulit.CLASSES;

namespace tryulit.FORMS
{
    // Fields
    public partial class HomepageForm : Form
    {
        // /* from https://youtu.be/BtOEztT1Qzk?si=o3uwHUvKif4RxZK7 (RJ Code Advance EN)
        private Button currentButton;
        private Random random;
        private int tempIndex;
        private Form activeForm;

        private LoginPageForm lgf; // Declare as class-level variable
        private ForgotPinForm fpf;

        // Constructor
        public HomepageForm()
        {
            InitializeComponent();
            random = new Random();
            button10.Visible = false;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        public Color SelectThemeColor()
        {
            int index = random.Next(ThemeColor.ColorList.Count);
            while (tempIndex == index)
            {
                index = random.Next(ThemeColor.ColorList.Count);
            }
            tempIndex = index;
            string color = ThemeColor.ColorList[index];
            return ColorTranslator.FromHtml(color);
        }

        public void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    Color color = SelectThemeColor();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = color;
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                    panel3.BackColor = color;
                    panel2.BackColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    ThemeColor.PrimaryColor = color;
                    ThemeColor.SecondaryColor = ThemeColor.ChangeColorBrightness(color, -0.3);
                    button10.Visible = true;
                }
            }
        }

        public void DisableButton()
        {
            foreach (Control previousBtn in panel1.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(51, 51, 76);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
                }
            }
        }

        // child form
        public void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            ActivateButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panel4.Controls.Add(childForm);
            this.panel4.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            label1.Text = childForm.Text;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.AddProductForm(), sender);
            label1.Text = "Add Product";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.UpdateProductForm(), sender);
            label1.Text = "Edit Product";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProductList productListForm = new ProductList(this);
            OpenChildForm(productListForm, sender);
            label1.Text = "Product List";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.SellForm(), sender);
            label1.Text = "Sell";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.SalesList(), sender);
            label1.Text = "Sales List";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.BalanceForm(), sender);
            label1.Text = "Balance";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.DebitForm(), sender);
            label1.Text = "Add Debt";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            DebitList debitList = new DebitList(this);
            OpenChildForm(debitList, sender);
            label1.Text = "Debt List";
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FORMS.PayDebitForm(), sender); // */
            label1.Text = "Pay Debt";
        }

        private void HomepageForm_Load(object sender, EventArgs e)
        {

        }

        private void DisableHomepageFormControls()
        {
            DisableSpecificButtonsRecursive(this);
        }

        private void DisableSpecificButtonsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                // Check if the control is a Button and its name matches "button1" to "button9"
                if (control is Button && control.Name.StartsWith("button"))
                {
                    // Extract the numeric part from the button name
                    if (int.TryParse(control.Name.Substring(6), out int buttonNumber) && buttonNumber >= 1 && buttonNumber <= 9)
                    {
                        control.Enabled = false; // Disable the button
                    }
                }

                // If the control has child controls (e.g., panels), recurse into them
                if (control.Controls.Count > 0)
                {
                    DisableSpecificButtonsRecursive(control);
                }
            }
        }

        public void EnableHomepageFormControls()
        {
            // Recursively enable all controls within the form, including nested containers (e.g., panels)
            EnableControlsRecursive(this);
        }

        private void EnableControlsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Enabled = true;  // Enable the current control

                // If the control is a container (like a Panel or GroupBox), recurse into it
                if (control.Controls.Count > 0)
                {
                    EnableControlsRecursive(control);  // Recurse into the container
                }
            }
        }

        private void ShowLoginPage()
        {
            // Avoid recreating LoginPageForm unnecessarily
            if (lgf == null || lgf.IsDisposed)
            {
                lgf = new LoginPageForm();
                lgf.Owner = this;

                // Ensure the event is subscribed only once
                lgf.Label12DoubleClicked -= LoginPageForm_Label12DoubleClicked;
                lgf.Label12DoubleClicked += LoginPageForm_Label12DoubleClicked;

                // Set LoginPageForm properties
                lgf.TopLevel = false;
                lgf.FormBorderStyle = FormBorderStyle.None;
                lgf.Dock = DockStyle.Fill;
            }

            // Clear and add LoginPageForm to Panel4
            panel4.Controls.Clear();
            panel4.Controls.Add(lgf);

            lgf.KeyPreview = true;

            lgf.Show();
            fpf = new ForgotPinForm();
            fpf.Close();
            label1.Text = "Log in Page";
        }

        private void ShowForgotPinPage()
        {
            // Avoid recreating ForgotPinForm unnecessarily
            if (fpf == null || fpf.IsDisposed)
            {
                fpf = new ForgotPinForm();
                fpf.Owner = this;

                // Ensure the event is subscribed only once
                fpf.PinUpdated -= ForgotPinForm_PinUpdated;
                fpf.PinUpdated += ForgotPinForm_PinUpdated;

                // Set ForgotPinForm properties
                fpf.TopLevel = false;
                fpf.FormBorderStyle = FormBorderStyle.None;
                fpf.Dock = DockStyle.Fill;
            }

            // Clear and add ForgotPinForm to Panel4
            panel4.Controls.Clear();
            panel4.Controls.Add(fpf);

            fpf.Show();
            lgf = new LoginPageForm();
            lgf.Close();
            label1.Text = "Forgot Pin Page";
        }

        private void HomepageForm_Shown(object sender, EventArgs e)
        {
            ShowLoginPage();
            DisableHomepageFormControls();
        }

        // Event handler to show ForgotPinForm in panel4 when Label12 is double-clicked
        private void LoginPageForm_Label12DoubleClicked(object sender, EventArgs e)
        {
            ShowForgotPinPage();
        }

        private void ForgotPinForm_PinUpdated(object sender, EventArgs e)
        {
            ShowLoginPage();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
                activeForm.Close();

            Reset();
        }

        private void Reset()
        {
            DisableButton();
            label1.Text = "Home";
            panel3.BackColor = Color.FromArgb(0, 150, 136);
            panel2.BackColor = Color.FromArgb(39, 39, 58);
            currentButton = null;
            button10.Visible = false;
        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
