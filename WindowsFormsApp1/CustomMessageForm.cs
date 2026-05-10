using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class CustomMessageForm : BaseStyledForm
    {
        public CustomMessageForm(string message, string title)
        {
            this.Size = new Size(350, 180);
            this.BackColor = Color.FromArgb(45, 45, 48);

            Panel titleBar = new Panel();
            titleBar.Height = 35;
            titleBar.Dock = DockStyle.Top;
            titleBar.BackColor = Color.FromArgb(30, 30, 30);

            Label lblTitle = new Label();
            lblTitle.Text = title;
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
            lblMessage.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Dock = DockStyle.Top;
            lblMessage.Height = 85;

            Button btnOk = new Button();
            btnOk.Text = LocalizationManager.Get("OkBtn");
            btnOk.Size = new Size(120, 35);
            btnOk.Location = new Point(115, 130);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.BackColor = Color.FromArgb(0, 122, 204);
            btnOk.ForeColor = Color.White;
            btnOk.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            this.Controls.Add(btnOk);
            this.Controls.Add(lblMessage);
            this.Controls.Add(titleBar);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static void Show(string message, string title)
        {
            CustomMessageForm msgForm = new CustomMessageForm(message, title);
            msgForm.ShowDialog();
            msgForm.Dispose();
        }
    }
}