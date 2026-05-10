using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class MenuForm : BaseStyledForm
    {
        private Panel titleBar;
        private Label labelTitle;
        private Button btnClose;
        private Label lblProfile;
        private Label lblAuthPrompt;
        private Label lblSizePrompt;
        private NumericUpDown numSize;
        private Button btnContinueGame;
        private Button btnNewGame;
        private Button btnStats;
        private Button btnSettings;
        private Button btnAuth;

        public MenuForm()
        {
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            titleBar = new Panel();
            titleBar.Height = 40;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(45, 45, 48);

            labelTitle = new Label();
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(10, 10);
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 10);

            btnClose = new Button();
            btnClose.Text = "✕";
            btnClose.Size = new Size(40, 40);
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += BtnClose_Click;

            titleBar.Controls.Add(labelTitle);
            titleBar.Controls.Add(btnClose);

            SetupDrag(titleBar);
            SetupDrag(labelTitle);

            lblProfile = new Label();
            lblProfile.ForeColor = Color.FromArgb(0, 122, 204);
            lblProfile.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblProfile.Location = new Point(0, 60);
            lblProfile.Size = new Size(400, 25);
            lblProfile.TextAlign = ContentAlignment.MiddleCenter;

            lblAuthPrompt = new Label();
            lblAuthPrompt.ForeColor = Color.Gray;
            lblAuthPrompt.Font = new Font("Segoe UI", 9);
            lblAuthPrompt.Location = new Point(0, 85);
            lblAuthPrompt.Size = new Size(400, 20);
            lblAuthPrompt.TextAlign = ContentAlignment.MiddleCenter;

            lblSizePrompt = new Label();
            lblSizePrompt.ForeColor = Color.White;
            lblSizePrompt.Font = new Font("Segoe UI", 10);
            lblSizePrompt.Location = new Point(0, 130);
            lblSizePrompt.Size = new Size(400, 20);
            lblSizePrompt.TextAlign = ContentAlignment.MiddleCenter;

            numSize = new NumericUpDown();
            numSize.Location = new Point(75, 160);
            numSize.Size = new Size(250, 30);
            numSize.Minimum = 3;
            numSize.Maximum = 10;
            numSize.Value = 4;
            numSize.Font = new Font("Segoe UI", 12);
            numSize.BackColor = Color.FromArgb(60, 60, 65);
            numSize.ForeColor = Color.White;
            numSize.BorderStyle = BorderStyle.FixedSingle;

            btnContinueGame = new Button();
            btnContinueGame.Location = new Point(75, 210);
            btnContinueGame.Size = new Size(122, 45);
            btnContinueGame.FlatStyle = FlatStyle.Flat;
            btnContinueGame.BackColor = Color.FromArgb(0, 122, 204);
            btnContinueGame.ForeColor = Color.White;
            btnContinueGame.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnContinueGame.Cursor = Cursors.Hand;
            btnContinueGame.FlatAppearance.BorderSize = 0;
            btnContinueGame.Click += BtnContinueGame_Click;

            btnNewGame = new Button();
            btnNewGame.Location = new Point(203, 210);
            btnNewGame.Size = new Size(122, 45);
            btnNewGame.FlatStyle = FlatStyle.Flat;
            btnNewGame.BackColor = Color.FromArgb(60, 60, 65);
            btnNewGame.ForeColor = Color.White;
            btnNewGame.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnNewGame.Cursor = Cursors.Hand;
            btnNewGame.FlatAppearance.BorderSize = 0;
            btnNewGame.Click += BtnNewGame_Click;

            btnStats = new Button();
            btnStats.Location = new Point(75, 270);
            btnStats.Size = new Size(250, 45);
            btnStats.FlatStyle = FlatStyle.Flat;
            btnStats.BackColor = Color.FromArgb(60, 60, 65);
            btnStats.ForeColor = Color.White;
            btnStats.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnStats.Cursor = Cursors.Hand;
            btnStats.FlatAppearance.BorderSize = 0;
            btnStats.Click += BtnStats_Click;

            btnSettings = new Button();
            btnSettings.Location = new Point(75, 330);
            btnSettings.Size = new Size(250, 45);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.BackColor = Color.FromArgb(60, 60, 65);
            btnSettings.ForeColor = Color.White;
            btnSettings.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.Click += BtnSettings_Click;

            btnAuth = new Button();
            btnAuth.Location = new Point(75, 390);
            btnAuth.Size = new Size(250, 45);
            btnAuth.FlatStyle = FlatStyle.Flat;
            btnAuth.BackColor = Color.FromArgb(60, 60, 65);
            btnAuth.ForeColor = Color.White;
            btnAuth.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAuth.Cursor = Cursors.Hand;
            btnAuth.FlatAppearance.BorderSize = 0;
            btnAuth.Click += BtnAuth_Click;

            this.Controls.Add(titleBar);
            this.Controls.Add(lblProfile);
            this.Controls.Add(lblAuthPrompt);
            this.Controls.Add(lblSizePrompt);
            this.Controls.Add(numSize);
            this.Controls.Add(btnContinueGame);
            this.Controls.Add(btnNewGame);
            this.Controls.Add(btnStats);
            this.Controls.Add(btnSettings);
            this.Controls.Add(btnAuth);

            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnStats_Click(object sender, EventArgs e)
        {
            StatsForm statsForm = new StatsForm();
            statsForm.ShowDialog(this);
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm();
            settingsForm.ShowDialog(this);
            UpdateUITexts();
        }

        private void BtnContinueGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            SoundManager.StopMusic();

            int savedSize = UserManager.CurrentUser.SavedSize;
            GameForm game = new GameForm(savedSize, true);
            game.ShowDialog();

            this.Show();
            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            this.Hide();
            SoundManager.StopMusic();

            if (UserManager.CurrentUser != null)
            {
                UserManager.CurrentUser.HasSavedGame = false;
                UserManager.SaveUsers();
            }

            int selectedSize = (int)numSize.Value;
            GameForm game = new GameForm(selectedSize, false);
            game.ShowDialog();

            this.Show();
            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void BtnAuth_Click(object sender, EventArgs e)
        {
            if (UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest")
            {
                this.Hide();
                AuthForm authForm = new AuthForm();
                authForm.ShowDialog(this);
                this.Show();
            }
            else
            {
                UserManager.Logout();
            }
            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            labelTitle.Text = LocalizationManager.Get("MenuTitle");
            lblSizePrompt.Text = LocalizationManager.Get("InputSize");
            btnStats.Text = LocalizationManager.Get("StatsBtn");
            btnSettings.Text = LocalizationManager.Get("SettingsBtn");
            numSize.Enabled = true;

            if (UserManager.CurrentUser != null)
            {
                if (string.IsNullOrEmpty(UserManager.CurrentUser.Name) == false)
                {
                    if (UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest")
                    {
                        lblProfile.Text = LocalizationManager.Get("ProfileGuest");
                        lblAuthPrompt.Text = LocalizationManager.Get("AuthPrompt");
                        btnAuth.Text = LocalizationManager.Get("AuthBtn");
                    }
                    else
                    {
                        lblProfile.Text = LocalizationManager.Get("Profile") + UserManager.CurrentUser.Name;
                        lblAuthPrompt.Text = "";
                        btnAuth.Text = LocalizationManager.Get("LogoutBtn");
                    }
                }

                if (UserManager.CurrentUser.HasSavedGame == true)
                {
                    btnContinueGame.Visible = true;
                    btnContinueGame.Text = LocalizationManager.Get("ContinueBtn");
                    btnContinueGame.Font = new Font("Segoe UI", 8, FontStyle.Bold);

                    btnNewGame.Location = new Point(203, 210);
                    btnNewGame.Size = new Size(122, 45);
                    btnNewGame.Font = new Font("Segoe UI", 8, FontStyle.Bold);

                    if (LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian)
                    {
                        btnNewGame.Text = "НОВА ГРА";
                    }
                    else
                    {
                        btnNewGame.Text = "NEW GAME";
                    }

                    if (UserManager.CurrentUser.SavedSize >= numSize.Minimum && UserManager.CurrentUser.SavedSize <= numSize.Maximum)
                    {
                        numSize.Value = UserManager.CurrentUser.SavedSize;
                    }
                }
                else
                {
                    btnContinueGame.Visible = false;
                    btnNewGame.Location = new Point(75, 210);
                    btnNewGame.Size = new Size(250, 45);
                    btnNewGame.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btnNewGame.Text = LocalizationManager.Get("StartGame");
                }
            }
            else
            {
                lblProfile.Text = LocalizationManager.Get("ProfileGuest");
                lblAuthPrompt.Text = LocalizationManager.Get("AuthPrompt");
                btnAuth.Text = LocalizationManager.Get("AuthBtn");
                btnContinueGame.Visible = false;
                btnNewGame.Location = new Point(75, 210);
                btnNewGame.Size = new Size(250, 45);
                btnNewGame.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnNewGame.Text = LocalizationManager.Get("StartGame");
            }
        }
    }
}