using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class SettingsForm : BaseStyledForm
    {
        private Label lblTitle;
        private Label lblLang;
        private Button btnLangToggle;
        private Label lblSpeedrun;
        private Button btnSpeedrunToggle;
        private Label lblMusic;
        private Button btnMusicToggle;
        private Button btnCloseBottom;

        public SettingsForm()
        {
            this.Size = new Size(300, 420);

            Panel titleBar = new Panel();
            titleBar.Height = 40;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(45, 45, 48);

            lblTitle = new Label();
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10);

            Button btnClose = new Button();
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

            lblLang = new Label();
            lblLang.ForeColor = Color.Gray;
            lblLang.Location = new Point(0, 60);
            lblLang.Size = new Size(300, 20);
            lblLang.AutoSize = false;
            lblLang.TextAlign = ContentAlignment.MiddleCenter;
            lblLang.Font = new Font("Segoe UI", 10);

            btnLangToggle = new Button();
            btnLangToggle.Location = new Point(50, 90);
            btnLangToggle.Size = new Size(200, 40);
            btnLangToggle.FlatStyle = FlatStyle.Flat;
            btnLangToggle.BackColor = Color.FromArgb(60, 60, 65);
            btnLangToggle.ForeColor = Color.White;
            btnLangToggle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLangToggle.Cursor = Cursors.Hand;
            btnLangToggle.FlatAppearance.BorderSize = 0;
            btnLangToggle.Click += BtnLangToggle_Click;

            lblSpeedrun = new Label();
            lblSpeedrun.ForeColor = Color.Gray;
            lblSpeedrun.Location = new Point(0, 150);
            lblSpeedrun.Size = new Size(300, 20);
            lblSpeedrun.AutoSize = false;
            lblSpeedrun.TextAlign = ContentAlignment.MiddleCenter;
            lblSpeedrun.Font = new Font("Segoe UI", 10);

            btnSpeedrunToggle = new Button();
            btnSpeedrunToggle.Location = new Point(50, 180);
            btnSpeedrunToggle.Size = new Size(200, 40);
            btnSpeedrunToggle.FlatStyle = FlatStyle.Flat;
            btnSpeedrunToggle.BackColor = Color.FromArgb(60, 60, 65);
            btnSpeedrunToggle.ForeColor = Color.White;
            btnSpeedrunToggle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSpeedrunToggle.Cursor = Cursors.Hand;
            btnSpeedrunToggle.FlatAppearance.BorderSize = 0;
            btnSpeedrunToggle.Click += BtnSpeedrunToggle_Click;

            lblMusic = new Label();
            lblMusic.ForeColor = Color.Gray;
            lblMusic.Location = new Point(0, 240);
            lblMusic.Size = new Size(300, 20);
            lblMusic.AutoSize = false;
            lblMusic.TextAlign = ContentAlignment.MiddleCenter;
            lblMusic.Font = new Font("Segoe UI", 10);

            btnMusicToggle = new Button();
            btnMusicToggle.Location = new Point(50, 270);
            btnMusicToggle.Size = new Size(200, 40);
            btnMusicToggle.FlatStyle = FlatStyle.Flat;
            btnMusicToggle.BackColor = Color.FromArgb(60, 60, 65);
            btnMusicToggle.ForeColor = Color.White;
            btnMusicToggle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnMusicToggle.Cursor = Cursors.Hand;
            btnMusicToggle.FlatAppearance.BorderSize = 0;
            btnMusicToggle.Click += BtnMusicToggle_Click;

            btnCloseBottom = new Button();
            btnCloseBottom.Location = new Point(90, 340);
            btnCloseBottom.Size = new Size(120, 35);
            btnCloseBottom.FlatStyle = FlatStyle.Flat;
            btnCloseBottom.BackColor = Color.FromArgb(0, 122, 204);
            btnCloseBottom.ForeColor = Color.White;
            btnCloseBottom.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCloseBottom.Cursor = Cursors.Hand;
            btnCloseBottom.FlatAppearance.BorderSize = 0;
            btnCloseBottom.Click += BtnCloseBottom_Click;

            this.Controls.Add(titleBar);
            this.Controls.Add(lblLang);
            this.Controls.Add(btnLangToggle);
            this.Controls.Add(lblSpeedrun);
            this.Controls.Add(btnSpeedrunToggle);
            this.Controls.Add(lblMusic);
            this.Controls.Add(btnMusicToggle);
            this.Controls.Add(btnCloseBottom);

            UpdateUITexts();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCloseBottom_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnLangToggle_Click(object sender, EventArgs e)
        {
            if (LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian)
            {
                LocalizationManager.CurrentLanguage = AppLanguage.English;
            }
            else
            {
                LocalizationManager.CurrentLanguage = AppLanguage.Ukrainian;
            }
            UpdateUITexts();
        }

        private void BtnSpeedrunToggle_Click(object sender, EventArgs e)
        {
            if (UserManager.IsSpeedrunMode == true)
            {
                UserManager.IsSpeedrunMode = false;
            }
            else
            {
                UserManager.IsSpeedrunMode = true;
            }
            UpdateUITexts();
        }

        private void BtnMusicToggle_Click(object sender, EventArgs e)
        {
            if (SoundManager.IsMusicEnabled == true)
            {
                SoundManager.IsMusicEnabled = false;
            }
            else
            {
                SoundManager.IsMusicEnabled = true;
            }
            SoundManager.PlayMenuMusic();
            UpdateUITexts();
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("SettingsTitle");
            lblLang.Text = LocalizationManager.Get("LangLabel");
            lblSpeedrun.Text = LocalizationManager.Get("SpeedrunLabel");
            lblMusic.Text = LocalizationManager.Get("MusicLabel");
            btnCloseBottom.Text = LocalizationManager.Get("CloseBtn");

            if (LocalizationManager.CurrentLanguage == AppLanguage.Ukrainian)
            {
                btnLangToggle.Text = "УКРАЇНСЬКА";
            }
            else
            {
                btnLangToggle.Text = "ENGLISH";
            }

            if (UserManager.IsSpeedrunMode == true)
            {
                btnSpeedrunToggle.Text = LocalizationManager.Get("On");
                btnSpeedrunToggle.BackColor = Color.FromArgb(0, 122, 204);
            }
            else
            {
                btnSpeedrunToggle.Text = LocalizationManager.Get("Off");
                btnSpeedrunToggle.BackColor = Color.FromArgb(60, 60, 65);
            }

            if (SoundManager.IsMusicEnabled == true)
            {
                btnMusicToggle.Text = LocalizationManager.Get("On");
                btnMusicToggle.BackColor = Color.FromArgb(0, 122, 204);
            }
            else
            {
                btnMusicToggle.Text = LocalizationManager.Get("Off");
                btnMusicToggle.BackColor = Color.FromArgb(60, 60, 65);
            }
        }
    }
}