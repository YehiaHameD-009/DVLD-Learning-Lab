using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.InternationalLicenses
{
    public partial class frmShowInternationalLicenseInfo : Form
    {
        private int _InternationaLicenseID = -1;
        public frmShowInternationalLicenseInfo(int InternationalLicenseID)
        {
            InitializeComponent();
            _InternationaLicenseID = InternationalLicenseID;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                lblTilte.Image = IconHelper.Load("International_License.svg", 120);
            }
        }

        private void frmShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlInternationalLicenseInfo1.LoadInfo(_InternationaLicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
