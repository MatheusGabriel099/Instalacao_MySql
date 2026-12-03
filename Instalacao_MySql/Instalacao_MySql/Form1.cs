using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Instalacao_MySql
{
    public partial class Frm_Instalacao : Form
    {
        public Frm_Instalacao()
        {
            InitializeComponent();
        }

        private void Frm_Instalacao_Load(object sender, EventArgs e)
        {

        }

        private void Btn_Menssagem_Click(object sender, EventArgs e)
        {
            notifyIcon1.ShowBalloonTip(10, "Notificação", Txt_message.Text, ToolTipIcon.Warning);
            Txt_message.Clear();
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }
    }
}
