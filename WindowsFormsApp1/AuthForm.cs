using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class AuthForm : BaseStyledForm
    {
        private Panel titleBar;
        private Label lblTitle;
        private Button btnClose;
        private Label lblName;
        private TextBox txtName;
        private Label lblPass;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;

        public AuthForm()
        {
            InitializeAuthUI();
            UpdateUITexts();
        }

        private void InitializeAuthUI()
        {
            this.Size = new Size(300, 360);

            titleBar = new Panel();
            titleBar.Height = 40;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(45, 45, 48);

            lblTitle = new Label();
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10);

            btnClose = new Button();
            btnClose.Text = "✕";
            btnClose.Size = new Size(40, 40);
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += BtnClose_Click;

            titleBar.Controls.Add(lblTitle);
            titleBar.Controls.Add(btnClose);

            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            lblName = new Label();
            lblName.ForeColor = Color.Gray;
            lblName.Location = new Point(40, 60);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10);

            txtName = new TextBox();
            txtName.Location = new Point(40, 90);
            txtName.Width = 220;
            txtName.Font = new Font("Segoe UI", 14);
            txtName.BackColor = Color.FromArgb(60, 60, 65);
            txtName.ForeColor = Color.White;
            txtName.BorderStyle = BorderStyle.FixedSingle;

            lblPass = new Label();
            lblPass.ForeColor = Color.Gray;
            lblPass.Location = new Point(40, 140);
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(40, 170);
            txtPassword.Width = 220;
            txtPassword.Font = new Font("Segoe UI", 14);
            txtPassword.BackColor = Color.FromArgb(60, 60, 65);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '•';

            btnLogin = new Button();
            btnLogin.Location = new Point(40, 230);
            btnLogin.Size = new Size(105, 40);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnRegister = new Button();
            btnRegister.Location = new Point(155, 230);
            btnRegister.Size = new Size(105, 40);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.BackColor = Color.FromArgb(60, 60, 65);
            btnRegister.ForeColor = Color.White;
            btnRegister.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(titleBar);
            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("AuthTitle");
            lblName.Text = LocalizationManager.Get("NameLbl");
            lblPass.Text = LocalizationManager.Get("PassLbl");
            btnLogin.Text = LocalizationManager.Get("LoginBtn");
            btnRegister.Text = LocalizationManager.Get("RegBtn");
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (ValidateInput() == true)
            {
                string name = txtName.Text.Trim();
                string pass = txtPassword.Text;

                if (UserManager.Login(name, pass) == true)
                {
                    this.Close();
                }
                else
                {
                    string msg = LocalizationManager.Get("ErrLogin");
                    string title = LocalizationManager.Get("ErrorTitle");
                    CustomMessageForm.Show(msg, title);
                }
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (ValidateInput() == true)
            {
                string name = txtName.Text.Trim();
                string pass = txtPassword.Text;

                if (UserManager.Register(name, pass) == true)
                {
                    string msg = LocalizationManager.Get("SuccReg");
                    string title = LocalizationManager.Get("SuccessTitle");
                    CustomMessageForm.Show(msg, title);
                    this.Close();
                }
                else
                {
                    string msg = LocalizationManager.Get("ErrRegExists");
                    string title = LocalizationManager.Get("ErrorTitle");
                    CustomMessageForm.Show(msg, title);
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                string msg = LocalizationManager.Get("ErrFillFields");
                string title = LocalizationManager.Get("ErrorTitle");
                CustomMessageForm.Show(msg, title);
                return false;
            }
            if (txtPassword.Text.Length < 4)
            {
                string msg = LocalizationManager.Get("ErrPassLen");
                string title = LocalizationManager.Get("ErrorTitle");
                CustomMessageForm.Show(msg, title);
                return false;
            }
            return true;
        }
    }
}