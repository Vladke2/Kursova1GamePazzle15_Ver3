using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Puzzle15
{
    public class StatsForm : BaseStyledForm
    {
        private Label lblTitle;
        private Button btnPersonal;
        private Button btnGlobal;
        private Label lblStatsDisplay;
        private Button btnCloseBottom;

        public StatsForm()
        {
            this.Size = new Size(350, 450);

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

            btnPersonal = new Button();
            btnPersonal.Location = new Point(20, 50);
            btnPersonal.Size = new Size(150, 35);
            btnPersonal.FlatStyle = FlatStyle.Flat;
            btnPersonal.BackColor = Color.FromArgb(0, 122, 204);
            btnPersonal.ForeColor = Color.White;
            btnPersonal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnPersonal.Cursor = Cursors.Hand;
            btnPersonal.FlatAppearance.BorderSize = 0;
            btnPersonal.Click += BtnPersonal_Click;

            btnGlobal = new Button();
            btnGlobal.Location = new Point(180, 50);
            btnGlobal.Size = new Size(150, 35);
            btnGlobal.FlatStyle = FlatStyle.Flat;
            btnGlobal.BackColor = Color.FromArgb(60, 60, 65);
            btnGlobal.ForeColor = Color.White;
            btnGlobal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnGlobal.Cursor = Cursors.Hand;
            btnGlobal.FlatAppearance.BorderSize = 0;
            btnGlobal.Click += BtnGlobal_Click;

            lblStatsDisplay = new Label();
            lblStatsDisplay.Location = new Point(20, 100);
            lblStatsDisplay.Size = new Size(310, 280);
            lblStatsDisplay.ForeColor = Color.White;
            lblStatsDisplay.Font = new Font("Consolas", 10, FontStyle.Regular);
            lblStatsDisplay.BackColor = Color.FromArgb(45, 45, 48);
            lblStatsDisplay.Padding = new Padding(10);
            lblStatsDisplay.TextAlign = ContentAlignment.TopLeft;
            lblStatsDisplay.AutoSize = false;

            btnCloseBottom = new Button();
            btnCloseBottom.Location = new Point(115, 395);
            btnCloseBottom.Size = new Size(120, 35);
            btnCloseBottom.FlatStyle = FlatStyle.Flat;
            btnCloseBottom.BackColor = Color.FromArgb(60, 60, 65);
            btnCloseBottom.ForeColor = Color.White;
            btnCloseBottom.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnCloseBottom.Cursor = Cursors.Hand;
            btnCloseBottom.FlatAppearance.BorderSize = 0;
            btnCloseBottom.Click += BtnCloseBottom_Click;

            this.Controls.Add(titleBar);
            this.Controls.Add(btnPersonal);
            this.Controls.Add(btnGlobal);
            this.Controls.Add(lblStatsDisplay);
            this.Controls.Add(btnCloseBottom);

            UpdateUITexts();
            ShowPersonalStats();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCloseBottom_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnPersonal_Click(object sender, EventArgs e)
        {
            ShowPersonalStats();
        }

        private void BtnGlobal_Click(object sender, EventArgs e)
        {
            ShowGlobalStats();
        }

        private void ShowPersonalStats()
        {
            btnPersonal.BackColor = Color.FromArgb(0, 122, 204);
            btnGlobal.BackColor = Color.FromArgb(60, 60, 65);

            if (UserManager.CurrentUser == null || UserManager.CurrentUser.Name == "Гість" || UserManager.CurrentUser.Name == "Guest")
            {
                lblStatsDisplay.Text = LocalizationManager.Get("NoStats");
                return;
            }

            string timeStr = "--:--.--";
            if (UserManager.CurrentUser.BestTime > 0)
            {
                TimeSpan ts = TimeSpan.FromMilliseconds(UserManager.CurrentUser.BestTime);
                timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            }

            string movesStr;
            if (UserManager.CurrentUser.BestMoves == 0)
            {
                movesStr = "-";
            }
            else
            {
                movesStr = UserManager.CurrentUser.BestMoves.ToString();
            }

            string stats = string.Format(LocalizationManager.Get("PersonalStatsText"), UserManager.CurrentUser.Name, timeStr, movesStr);

            if (UserManager.CurrentUser.WinsPerSize != null && UserManager.CurrentUser.WinsPerSize.Count > 0)
            {
                var sortedWins = UserManager.CurrentUser.WinsPerSize.OrderBy(w => w.Key);
                foreach (var win in sortedWins)
                {
                    stats = stats + "- Поле " + win.Key + "x" + win.Key + ": " + win.Value + "\n";
                }
            }
            else
            {
                stats = stats + "0\n";
            }

            lblStatsDisplay.Text = stats;
        }

        private void ShowGlobalStats()
        {
            btnGlobal.BackColor = Color.FromArgb(0, 122, 204);
            btnPersonal.BackColor = Color.FromArgb(60, 60, 65);

            string globalStats = LocalizationManager.Get("GlobalStatsText");

            List<User> topPlayers = UserManager.AllUsers
                .Where(u => u.Name != "Гість" && u.Name != "Guest" && u.BestTime > 0)
                .OrderBy(u => u.BestTime)
                .Take(5)
                .ToList();

            if (topPlayers.Count == 0)
            {
                globalStats = globalStats + LocalizationManager.Get("NoStats");
            }
            else
            {
                for (int i = 0; i < topPlayers.Count; i++)
                {
                    TimeSpan ts = TimeSpan.FromMilliseconds(topPlayers[i].BestTime);
                    string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
                    globalStats = globalStats + (i + 1) + ". " + topPlayers[i].Name.PadRight(15) + " " + timeStr + "\n";
                }
            }

            lblStatsDisplay.Text = globalStats;
        }

        private void UpdateUITexts()
        {
            lblTitle.Text = LocalizationManager.Get("StatsFormTitle");
            btnPersonal.Text = LocalizationManager.Get("TabPersonal");
            btnGlobal.Text = LocalizationManager.Get("TabGlobal");
            btnCloseBottom.Text = LocalizationManager.Get("CloseBtn");
        }
    }
}