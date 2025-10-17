using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsInstaller
{
    public abstract class DialogShow
    {
        public void OnClose(Form f)
        {
            DialogResult result;
            result = MessageBox.Show("Вы действительно хотите завершить установку Windows?", "", MessageBoxButtons.YesNo);
            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                f.Close();
            }
        }
    }
}
