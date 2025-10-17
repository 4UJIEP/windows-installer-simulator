using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public partial class Form2 : Form
    {
        const int WM_NCLBUTTONDOWN = 0x00A1;
        const int WM_NCHITTEST = 0x0084;
        const int HTCAPTION = 2;
        [DllImport("User32.dll")]
        static extern int SendMessage(IntPtr hWnd,
        int Msg, IntPtr wParam, IntPtr lParam);

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCLBUTTONDOWN)
            {
                int result = SendMessage(m.HWnd, WM_NCHITTEST,
                IntPtr.Zero, m.LParam);
                if (result == HTCAPTION)
                    return;
            }
            base.WndProc(ref m);
        }

        public delegate void Show_Loading();
        public event Show_Loading Show_Loading1;

        public delegate void Show_Start();
        public event Show_Start ShS;

        public delegate void Del_Start();
        public event Del_Start DelS;

        public WindowsInstaller form1 = null;
        public Form2(WindowsInstaller wi)
        {
            InitializeComponent();
            Show_Loading1 += wi.Show_Loading;
            ShS += wi.Show_Start;
            DelS += wi.Del_Start;
            form1 = wi;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShS();
            await Task.Delay(5000);
            DelS();
            Show_Loading1();
            Form3 IP = new Form3(form1);
            IP.Show();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result;
                result = MessageBox.Show("Вы действительно хотите завершить установку Windows?", "Установка Windows", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                    e.Cancel = true;
                else
                {
                    e.Cancel = false;
                    Application.Exit();
                }
            }
        }
    }
}
