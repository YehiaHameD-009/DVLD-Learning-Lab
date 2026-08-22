using DVLD_SELF_Version.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version
{
    public partial class FrmMain : Form
    {
        FrmLogin _frmLogin;
        public FrmMain(FrmLogin frm)
        {
            InitializeComponent();
            _frmLogin = frm;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
