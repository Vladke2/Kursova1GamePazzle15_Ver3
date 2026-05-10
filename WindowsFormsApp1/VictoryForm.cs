using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class VictoryForm : BaseStyledForm
    {
        public VictoryForm(string header, string message)
        {
            this.Size = new Size(350, 220);
            this.BackColor = Color.FromArgb(45, 45, 48);

            Panel titleBar = new Panel();
            titleBar.Height = 35;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(30, 30, 30);

            Label lblTitle = new Label();
            lblTitle.Text = header;
            lblTitle.ForeColor = Color.Gray;
            lblTitle.Font = new Font("Segoe UI", 9);
            lblTitle.Location = new Point(10, 8);
            lblTitle.AutoSize = true;

            titleBar.Controls.Add(lblTitle);

            SetupDrag(titleBar);
            SetupDrag(lblTitle);

            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.ForeColor = Color.White;
            lblMessage.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Dock = DockStyle.Top;
            lblMessage.Height = 120;

            Button btnOk = new Button();
            btnOk.Text = LocalizationManager.Get("ContinueBtn");
            btnOk.Size = new Size(140, 40);
            btnOk.Location = new Point(30, 160);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.BackColor = Color.FromArgb(0, 122, 204);
            btnOk.ForeColor = Color.White;
            btnOk.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnOk.Cursor = Cursors.Hand;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.FlatAppearance.BorderSize = 0;

            Button btnMenu = new Button();
            btnMenu.Text = LocalizationManager.Get("ToMenuBtn");
            btnMenu.Size = new Size(140, 40);
            btnMenu.Location = new Point(180, 160);
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.BackColor = Color.FromArgb(60, 60, 65);
            btnMenu.ForeColor = Color.White;
            btnMenu.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnMenu.Cursor = Cursors.Hand;
            btnMenu.DialogResult = DialogResult.Abort;
            btnMenu.FlatAppearance.BorderSize = 0;

            this.Controls.Add(btnOk);
            this.Controls.Add(btnMenu);
            this.Controls.Add(lblMessage);
            this.Controls.Add(titleBar);
        }
    }
}