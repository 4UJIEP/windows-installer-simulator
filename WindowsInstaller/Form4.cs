using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public partial class Form4 : Form
    {
        public Form4(WindowsInstaller wi)
        {
            InitializeComponent();
            this.Size = new Size(Screen.PrimaryScreen.WorkingArea.Size.Width - 200, Screen.PrimaryScreen.WorkingArea.Height - 100);
            pictureBox1.Size = new Size(pictureBox1.Size.Width, pictureBox1.Size.Width);

        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style &= ~0xC00000; // WS_CAPTION
                cp.Style &= ~0x00C00000; // WS_SYSMENU
                cp.Style |= 0x20000; // WS_MINIMIZEBOX
                //cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }

        // Override the OnPaint method to create a rounded rectangle for the form
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            GraphicsPath path = new GraphicsPath();
            Rectangle bounds = new Rectangle(0, 0, Width, Height);
            int arcRadius = 20; // Adjust this value to control the roundness of the edges
            path.AddArc(bounds.X, bounds.Y, arcRadius, arcRadius, 180, 90);
            path.AddArc(bounds.X + bounds.Width - arcRadius, bounds.Y, arcRadius, arcRadius, 270, 90);
            path.AddArc(bounds.X + bounds.Width - arcRadius, bounds.Y + bounds.Height - arcRadius, arcRadius, arcRadius, 0, 90);
            path.AddArc(bounds.X, bounds.Y + bounds.Height - arcRadius, arcRadius, arcRadius, 90, 90);
            path.CloseFigure();
            Region = new Region(path);
        }

        private void rjButton1_Click(object sender, EventArgs e)
        {
            wizardPageContainer1.NextPage();
        }

        private async void rjButton10_Click(object sender, EventArgs e)
        {
            wizardPageContainer1.NextPage();
            await Task.Delay(5000);
            wizardPageContainer1.NextPage();
        }

        private void rjTextBox2__TextChanged(object sender, EventArgs e)
        {
            rjButton12.Enabled = !(rjTextBox2.Texts == string.Empty);
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pictureBox9.Image = Properties.Resources.Group_2__1_;
            rjButton12.Enabled = true;
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            pictureBox18.Image = Properties.Resources.Group_15;
        }

        private void rjButton19_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
