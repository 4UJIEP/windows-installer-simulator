using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public partial class Form3 : Form
    {
        const int WM_NCLBUTTONDOWN = 0x00A1;
        const int WM_NCHITTEST = 0x0084;
        const int HTCAPTION = 2;
        [DllImport("User32.dll")]
        static extern int SendMessage(IntPtr hWnd,
        int Msg, IntPtr wParam, IntPtr lParam);

        bool toClose = false;

        public WindowsInstaller form1 = null;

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

        public delegate void ChangeProgressBar(int pb, int value);
        public event ChangeProgressBar ChPB;
        public delegate void Del_Loading();
        public event Del_Loading DL;
        public Form3(WindowsInstaller wi)
        {
            InitializeComponent();
            form1 = wi;
            ChPB += wi.ChangeProgressBar;
            ChPB(1, 20);
            DL += wi.Del_Loading;
            DriveInfo[] allDrives = DriveInfo.GetDrives();
            int c = 0;
            


            foreach (DriveInfo d in allDrives)
            {
                if (d.IsReady == true)
                {
                    ListViewItem i = listView1.Items.Add("");
                    ListViewItem.ListViewSubItem name = new ListViewItem.ListViewSubItem();
                    ListViewItem.ListViewSubItem size = new ListViewItem.ListViewSubItem();
                    ListViewItem.ListViewSubItem free = new ListViewItem.ListViewSubItem();
                    ListViewItem.ListViewSubItem type = new ListViewItem.ListViewSubItem();
                    
                    name.Text = "Незанятое пространство на диске " + c;
                    c++;
                    if (d.AvailableFreeSpace > 1073741824)
                    {
                        size.Text = Math.Round(Convert.ToDecimal(d.TotalSize) / 1073741824, 2).ToString() + " ГБ";
                    }
                    else
                    {
                        size.Text = Math.Round(Convert.ToDecimal(d.TotalSize) / 1048576, 2).ToString() + " МБ";
                    }
                    if (d.AvailableFreeSpace > 1073741824)
                    {
                        free.Text = Math.Round(Convert.ToDecimal(d.AvailableFreeSpace) / 1073741824, 2).ToString() + " ГБ";
                    }
                    else
                    {
                        free.Text = Math.Round(Convert.ToDecimal(d.AvailableFreeSpace) / 1048576, 2).ToString() + " МБ";
                    }
                    type.Text = d.DriveType.ToString();
                    i.SubItems.Add(name);
                    i.SubItems.Add(size);
                    i.SubItems.Add(free);
                    i.SubItems.Add(type);
                }
            }
        }

        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !toClose)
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
            ChPB(1, 30);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            button2.Enabled = checkBox1.Checked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
            ChPB(1, 50);
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
        }

        private void label10_MouseEnter(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Underline;
            newFontStyle |= FontStyle.Bold;
            label10.Font = new Font(label10.Font.FontFamily, label10.Font.Size, newFontStyle);
        }

        private void label10_MouseLeave(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Bold;
            label10.Font = new Font(label10.Font.FontFamily, label10.Font.Size, newFontStyle);
        }

        private void label9_MouseEnter(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Underline;
            newFontStyle |= FontStyle.Bold;
            label10.Font = new Font(label10.Font.FontFamily, label10.Font.Size, newFontStyle);
        }

        private void label9_MouseLeave(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Bold;
            label10.Font = new Font(label10.Font.FontFamily, label10.Font.Size, newFontStyle);
        }


        private void label8_MouseEnter(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Underline;
            newFontStyle |= FontStyle.Bold;
            label7.Font = new Font(label7.Font.FontFamily, label7.Font.Size, newFontStyle);
        }

        private void label7_MouseEnter(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Underline;
            newFontStyle |= FontStyle.Bold;
            label7.Font = new Font(label7.Font.FontFamily, label7.Font.Size, newFontStyle);
        }

        private void label7_MouseLeave(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Bold;
            label7.Font = new Font(label7.Font.FontFamily, label7.Font.Size, newFontStyle);
        }

        private void label8_MouseLeave(object sender, EventArgs e)
        {
            System.Drawing.FontStyle newFontStyle = FontStyle.Regular;
            newFontStyle |= FontStyle.Bold;
            label7.Font = new Font(label7.Font.FontFamily, label7.Font.Size, newFontStyle);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
            ChPB(1, 70);
        }

        private void label9_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
            ChPB(1, 70);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                button4.Enabled = true;
                button5.Enabled = true;
                button7.Enabled = true;
                button9.Enabled = true;
            }
            else 
            {
                button4.Enabled = false;
                button5.Enabled = false;
                button7.Enabled = false;
                button9.Enabled = false;
            }
        }

        private async void button9_Click(object sender, EventArgs e)
        {
            InstallPages.NextPage();
            ChPB(1, 100);
            lastInstallPB();
        }

        private async void lastInstallPB()
        {
            for (int i = 10; i >= 0; i--)
            {
                await Task.Delay(1000);
                progressBar1.Value = 100 - i * 10;
                ChPB(2, progressBar1.Value);
                label13.Text = "Перезагрузка через " + i + " сек.";
            }
            DL();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            toClose = true;
            DL();
            this.Close();
            Form4 form4 = new Form4(form1);
            form4.Show();
            form4.Activate();
        }
    }
}
