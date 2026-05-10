using System;
using System.Drawing;
using System.Windows.Forms;

namespace Puzzle15
{
    public class BaseStyledForm : Form
    {
        protected Point dragOffset;

        public BaseStyledForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        protected void StartDrag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                dragOffset = this.PointToClient(Cursor.Position);
            }
        }

        protected void DoDrag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Point newLocation = new Point();
                newLocation.X = Cursor.Position.X - dragOffset.X;
                newLocation.Y = Cursor.Position.Y - dragOffset.Y;
                this.Location = newLocation;
            }
        }

        protected void SetupDrag(Control control)
        {
            control.MouseDown += StartDrag;
            control.MouseMove += DoDrag;
        }
    }
}