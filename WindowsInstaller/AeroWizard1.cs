using System;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public partial class AeroWizard1 : Form
    {
        public AeroWizard1()
        {
            InitializeComponent();
        }

        private void AeroWizard1_FormClosing(object sender, FormClosingEventArgs e)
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
