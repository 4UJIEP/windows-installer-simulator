using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public partial class WindowsInstaller : Form
    {
        public WindowsInstaller()
        {
            InitializeComponent();
        }

        private void WindowsInstaller_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            Form2 form2 = new Form2(this);
            form2.Show();
            form2.Activate();
        }

        public void Show_Loading()
        {
            progressBar1.Show();
            progressBar2.Show();
            label1.Show();
            label2.Show();
            label3.Show();
            label4.Show();
        }

        public void Show_Start()
        {
            label5.Show();
        }

        public void Del_Start()
        {
            this.Controls.Remove(label5);
        }

        public void Del_Loading()
        {
            this.Controls.Remove(progressBar1);
            this.Controls.Remove(progressBar2);
            this.Controls.Remove(label1);
            this.Controls.Remove(label2);
            this.Controls.Remove(label3);
            this.Controls.Remove(label4);
            this.BackgroundImage = Properties.Resources.Frame_26086138;
        }

        public void ChangeProgressBar(int pb, int value)
        {
            switch (pb)
            {
                case 1:
                    progressBar1.Value = value;
                    break;
                case 2:
                    progressBar2.Value = value;
                    break;
                default:
                    break;
            }
        }

        private void WindowsInstaller_FormClosing(object sender, FormClosingEventArgs e)
        {
            /* DialogResult result;
             result = MessageBox.Show("Вы действительно хотите завершить установку Windows?", "", MessageBoxButtons.YesNo);
             if (result == System.Windows.Forms.DialogResult.Yes)
                e.Cancel = true;
            else
                e.Cancel = false;*/
        }

        internal class RButton
        {
        }
    }
}
