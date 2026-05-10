using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace Puzzle15
{
    public class GameForm : BaseStyledForm
    {
        private GameEngine engine;
        private Button[,] buttons;
        private int size;
        private Panel titleBar;
        private Label labelTitle;
        private Button btnClose;
        private TableLayoutPanel gameGrid;

        private Panel statsPanel;
        private PictureBox statsBox;
        private Button btnPause;
        private Button btnAutoSolve;
        private Panel pausePanel;
        private Label lblPauseMsg;

        private Timer uiTimer;
        private Stopwatch gameStopwatch;
        private int baseTimeMs = 0;

        private Timer autoTimer;
        private bool isPaused = false;
        private bool isAutoSolving = false;

        private string lastStatsText = "";

        public GameForm(int size, bool loadSave = false)
        {
            this.size = size;
            engine = new GameEngine(size);
            gameStopwatch = new Stopwatch();

            if (loadSave == true && UserManager.CurrentUser != null)
            {
                engine.LoadState(UserManager.CurrentUser.SavedMoves, UserManager.CurrentUser.SavedBoard);
                baseTimeMs = UserManager.CurrentUser.SavedTime;
            }

            buttons = new Button[size, size];
            this.DoubleBuffered = true;

            InitializeCustomUI();
            UpdateUITexts();
            UpdateUI();
            UpdateStats();

            uiTimer = new Timer();
            uiTimer.Interval = 40;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            gameStopwatch.Start();

            autoTimer = new Timer();
            autoTimer.Interval = 120;
            autoTimer.Tick += AutoTimer_Tick;
        }

        private void InitializeCustomUI()
        {
            this.Size = new Size(450, 550);
            this.MinimumSize = new Size(450, 550);
            this.Padding = new Padding(4);

            titleBar = new Panel();
            titleBar.Height = 40;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(45, 45, 48);

            labelTitle = new Label();
            labelTitle.ForeColor = Color.White;
            labelTitle.Font = new Font("Segoe UI", 10);
            labelTitle.Location = new Point(10, 10);
            labelTitle.AutoSize = true;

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

            statsPanel = new Panel();
            statsPanel.Height = 50;
            statsPanel.Dock = DockStyle.Bottom;
            statsPanel.BackColor = Color.FromArgb(45, 45, 48);

            btnPause = new Button();
            btnPause.Dock = DockStyle.Right;
            btnPause.Width = 90;
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.BackColor = Color.FromArgb(60, 60, 65);
            btnPause.ForeColor = Color.White;
            btnPause.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnPause.Cursor = Cursors.Hand;
            btnPause.FlatAppearance.BorderSize = 0;
            btnPause.Click += TogglePause;

            btnAutoSolve = new Button();
            btnAutoSolve.Dock = DockStyle.Right;
            btnAutoSolve.Width = 110;
            btnAutoSolve.FlatStyle = FlatStyle.Flat;
            btnAutoSolve.BackColor = Color.FromArgb(0, 122, 204);
            btnAutoSolve.ForeColor = Color.White;
            btnAutoSolve.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAutoSolve.Cursor = Cursors.Hand;
            btnAutoSolve.FlatAppearance.BorderSize = 0;
            btnAutoSolve.Click += BtnAutoSolve_Click;

            statsBox = new PictureBox();
            statsBox.Dock = DockStyle.Fill;
            statsBox.Paint += StatsBox_Paint;

            statsPanel.Controls.Add(statsBox);
            statsPanel.Controls.Add(btnAutoSolve);
            statsPanel.Controls.Add(btnPause);

            gameGrid = new TableLayoutPanel();
            gameGrid.Dock = DockStyle.Fill;
            gameGrid.Padding = new Padding(10);
            gameGrid.RowCount = size;
            gameGrid.ColumnCount = size;

            float percent = 100f / size;
            for (int i = 0; i < size; i++)
            {
                gameGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
                gameGrid.RowStyles.Add(new RowStyle(SizeType.Percent, percent));
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    buttons[i, j] = new Button();
                    buttons[i, j].Dock = DockStyle.Fill;
                    buttons[i, j].Margin = new Padding(3);
                    buttons[i, j].FlatStyle = FlatStyle.Flat;
                    buttons[i, j].BackColor = Color.FromArgb(60, 60, 65);
                    buttons[i, j].ForeColor = Color.White;
                    buttons[i, j].FlatAppearance.BorderSize = 0;

                    float fontSize;
                    if (size >= 9) { fontSize = 9f; }
                    else if (size >= 7) { fontSize = 12f; }
                    else { fontSize = 14f; }

                    buttons[i, j].Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                    buttons[i, j].Tag = new Point(i, j);
                    buttons[i, j].Click += Button_Click;
                    buttons[i, j].MouseEnter += Button_MouseEnter;

                    gameGrid.Controls.Add(buttons[i, j], j, i);
                }
            }

            pausePanel = new Panel();
            pausePanel.Dock = DockStyle.Fill;
            pausePanel.BackColor = Color.FromArgb(32, 32, 32);
            pausePanel.Visible = false;

            lblPauseMsg = new Label();
            lblPauseMsg.ForeColor = Color.Gray;
            lblPauseMsg.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblPauseMsg.Dock = DockStyle.Fill;
            lblPauseMsg.TextAlign = ContentAlignment.MiddleCenter;

            pausePanel.Controls.Add(lblPauseMsg);

            this.Controls.Add(pausePanel);
            this.Controls.Add(gameGrid);
            this.Controls.Add(titleBar);
            this.Controls.Add(statsPanel);
            pausePanel.BringToFront();
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            UpdateStats();
        }

        private void StatsBox_Paint(object sender, PaintEventArgs e)
        {
            using (Font f = new Font("Consolas", 10, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, lastStatsText, f, statsBox.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            if (UserManager.IsSpeedrunMode == true && isPaused == false && isAutoSolving == false)
            {
                Button_Click(sender, e);
            }
        }

        private void UpdateUITexts()
        {
            labelTitle.Text = LocalizationManager.Get("GameTitle") + " (" + size + "x" + size + ")";
            btnPause.Text = isPaused ? LocalizationManager.Get("ResumeBtn") : LocalizationManager.Get("PauseBtn");
            btnAutoSolve.Text = LocalizationManager.Get("AutoSolveBtn");
            lblPauseMsg.Text = LocalizationManager.Get("PauseOverlay");
            UpdateStats();
        }

        private void TogglePause(object sender, EventArgs e)
        {
            if (isAutoSolving == true) return;
            isPaused = !isPaused;
            if (isPaused)
            {
                gameStopwatch.Stop();
                uiTimer.Stop();
                pausePanel.Visible = true;
                btnPause.Text = LocalizationManager.Get("ResumeBtn");
                btnPause.BackColor = Color.FromArgb(0, 122, 204);
            }
            else
            {
                gameStopwatch.Start();
                uiTimer.Start();
                pausePanel.Visible = false;
                btnPause.Text = LocalizationManager.Get("PauseBtn");
                btnPause.BackColor = Color.FromArgb(60, 60, 65);
            }
        }

        private void BtnAutoSolve_Click(object sender, EventArgs e)
        {
            if (isAutoSolving == true || isPaused == true) return;
            if (engine.History.Count == 0)
            {
                CustomMessageForm.Show(LocalizationManager.Get("NoHistory"), LocalizationManager.Get("ErrorTitle"));
                return;
            }
            isAutoSolving = true;
            gameStopwatch.Stop();
            uiTimer.Stop();
            btnPause.Enabled = false;
            btnAutoSolve.BackColor = Color.FromArgb(180, 50, 50);
            autoTimer.Start();
        }

        private void AutoTimer_Tick(object sender, EventArgs e)
        {
            if (engine.History.Count > 0)
            {
                Point lastPos = engine.History[engine.History.Count - 1];
                engine.History.RemoveAt(engine.History.Count - 1);
                engine.ReverseMove(lastPos.X, lastPos.Y);
                UpdateUI();
                UpdateStats();
            }
            else
            {
                autoTimer.Stop();
                CheckVictoryLogic();
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            if (isPaused == true || isAutoSolving == true) return;

            Button btn = (Button)sender;
            Point p = (Point)btn.Tag;

            if (engine.TryMove(p.X, p.Y))
            {
                if (UserManager.IsSpeedrunMode == false)
                {
                    SoundManager.PlayMove();
                }

                UpdateUI();
                UpdateStats();

                if (engine.CheckWin() == true)
                {
                    CheckVictoryLogic();
                }
            }
        }

        private void CheckVictoryLogic()
        {
            gameStopwatch.Stop();
            uiTimer.Stop();
            int totalMs = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
            TimeSpan ts = TimeSpan.FromMilliseconds(totalMs);
            string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            DialogResult result;

            if (isAutoSolving == true)
            {
                isAutoSolving = false;
                btnPause.Enabled = true;
                btnAutoSolve.BackColor = Color.FromArgb(0, 122, 204);
                if (UserManager.CurrentUser != null)
                {
                    UserManager.CurrentUser.HasSavedGame = false;
                    UserManager.SaveUsers();
                }
                VictoryForm autoSolveWin = new VictoryForm(LocalizationManager.Get("SuccessTitle"), LocalizationManager.Get("AutoSolveComplete"));
                result = autoSolveWin.ShowDialog(this);
            }
            else
            {
                if (UserManager.CurrentUser != null)
                {
                    bool recordUpdated = false;
                    if (UserManager.CurrentUser.BestMoves == 0 || engine.Moves < UserManager.CurrentUser.BestMoves)
                    {
                        UserManager.CurrentUser.BestMoves = engine.Moves;
                        recordUpdated = true;
                    }
                    if (UserManager.CurrentUser.BestTime == 0 || totalMs < UserManager.CurrentUser.BestTime)
                    {
                        UserManager.CurrentUser.BestTime = totalMs;
                        recordUpdated = true;
                    }
                    string sizeKey = size.ToString();
                    if (UserManager.CurrentUser.WinsPerSize == null) UserManager.CurrentUser.WinsPerSize = new Dictionary<string, int>();
                    if (UserManager.CurrentUser.WinsPerSize.ContainsKey(sizeKey) == false) UserManager.CurrentUser.WinsPerSize[sizeKey] = 0;
                    UserManager.CurrentUser.WinsPerSize[sizeKey]++;
                    recordUpdated = true;
                    UserManager.CurrentUser.HasSavedGame = false;
                    if (recordUpdated == true) UserManager.SaveUsers();
                }

                SoundManager.PlayWin();

                string msg = string.Format(LocalizationManager.Get("VicMsg"), timeStr, engine.Moves);
                VictoryForm humanWin = new VictoryForm(LocalizationManager.Get("VicTitle"), msg);
                result = humanWin.ShowDialog(this);
            }

            if (result == DialogResult.Abort) this.Close();
            else
            {
                baseTimeMs = 0;
                gameStopwatch.Restart();
                uiTimer.Start();
                engine.StartNewGame();
                UpdateUI();
                UpdateStats();
            }
        }

        private void UpdateUI()
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int val = engine.GetValue(i, j);

                    if (val == 0)
                    {
                        buttons[i, j].Text = "";
                    }
                    else
                    {
                        buttons[i, j].Text = val.ToString();
                    }

                    buttons[i, j].Visible = val != 0;

                    int expectedValue = i * size + j + 1;
                    if (val == expectedValue && val != 0)
                    {
                        buttons[i, j].BackColor = Color.FromArgb(145, 145, 150);
                    }
                    else
                    {
                        buttons[i, j].BackColor = Color.FromArgb(60, 60, 65);
                    }
                }
            }
        }

        private void UpdateStats()
        {
            int totalMs = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
            TimeSpan ts = TimeSpan.FromMilliseconds(totalMs);
            string timeStr = string.Format("{0:D2}:{1:D2}.{2:D2}", ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            string currentText = string.Format(LocalizationManager.Get("StatsFmt"), engine.Moves, timeStr);
            if (currentText != lastStatsText)
            {
                lastStatsText = currentText;
                if (statsBox != null && statsBox.IsDisposed == false) statsBox.Invalidate();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (autoTimer != null) autoTimer.Stop();
            if (uiTimer != null) uiTimer.Stop();
            if (gameStopwatch != null) gameStopwatch.Stop();
            isAutoSolving = false;
            base.OnFormClosing(e);

            if (UserManager.CurrentUser != null)
            {
                if (engine.CheckWin() == false)
                {
                    UserManager.CurrentUser.HasSavedGame = true;
                    UserManager.CurrentUser.SavedSize = size;
                    UserManager.CurrentUser.SavedMoves = engine.Moves;
                    UserManager.CurrentUser.SavedTime = baseTimeMs + (int)gameStopwatch.ElapsedMilliseconds;
                    UserManager.CurrentUser.SavedBoard = engine.GetFlatBoard();
                }
                UserManager.SaveUsers();
            }
        }

        protected override void WndProc(ref Message m)
        {
            int WM_NCHITTEST = 0x84;
            int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14, HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;
            if (m.Msg == WM_NCHITTEST)
            {
                int x = (int)(m.LParam.ToInt64() & 0xFFFF);
                int y = (int)((m.LParam.ToInt64() & 0xFFFF0000) >> 16);
                Point pt = PointToClient(new Point(x, y));
                int border = 5;
                if (pt.X <= border && pt.Y <= border) { m.Result = (IntPtr)HTTOPLEFT; return; }
                if (pt.X >= ClientSize.Width - border && pt.Y <= border) { m.Result = (IntPtr)HTTOPRIGHT; return; }
                if (pt.X <= border && pt.Y >= ClientSize.Height - border) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
                if (pt.X >= ClientSize.Width - border && pt.Y >= ClientSize.Height - border) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
                if (pt.X <= border) { m.Result = (IntPtr)HTLEFT; return; }
                if (pt.X >= ClientSize.Width - border) { m.Result = (IntPtr)HTRIGHT; return; }
                if (pt.Y <= border) { m.Result = (IntPtr)HTTOP; return; }
                if (pt.Y >= ClientSize.Height - border) { m.Result = (IntPtr)HTBOTTOM; return; }
            }
            base.WndProc(ref m);
        }
    }
}