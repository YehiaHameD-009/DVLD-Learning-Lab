using DVLD_Business_Tier;
using DVLD_SELF_Version.Licenses.InternationalLicenses;
using DVLD_SELF_Version.Licenses.LocalLicense;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Licenses.Controls
{
    public partial class CtrlDriverLicenses : UserControl
    {
        private int _DriverID;
        private clsDriver _Driver;
        private DataTable _dtLocalDriverLicenses;
        private DataTable _dtInternationalDriverLicenses;
        public CtrlDriverLicenses()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                showLicenseInfoToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                showLicenseInfoToolStripMenuItem1.Image = IconHelper.Load("International_License.svg", 25);
            }
        }

        private void _LoadLocalLicensesInfo()
        {
            _dtLocalDriverLicenses = clsDriver.GetLicenses(_DriverID);
            dgvLocalLicenses.DataSource = _dtLocalDriverLicenses;
            lblLocalRecordsCount.Text = dgvLocalLicenses.Rows.Count.ToString();

            if (dgvLocalLicenses.Rows.Count > 0) 
            {
                dgvLocalLicenses.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicenses.Columns[0].Width = 50;

                dgvLocalLicenses.Columns[1].HeaderText = "App.ID";
                dgvLocalLicenses.Columns[1].Width = 50;
               
                dgvLocalLicenses.Columns[2].HeaderText = "Class Name";
                dgvLocalLicenses.Columns[2].Width = 170;
                
                dgvLocalLicenses.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicenses.Columns[3].Width = 120;
                
                dgvLocalLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicenses.Columns[4].Width = 120;
                
                dgvLocalLicenses.Columns[5].HeaderText = "Is Active";
                dgvLocalLicenses.Columns[5].Width = 60;
            }
        }

        private void _LoadInternationalLicensesInfo()
        {
            _dtInternationalDriverLicenses = clsDriver.GetInternationalLicenses(_DriverID);
            dgvInternationalLicenses.DataSource = _dtInternationalDriverLicenses;
            lblInternationalRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();
            

            if (dgvInternationalLicenses.Rows.Count > 0) 
            {
                dgvInternationalLicenses.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenses.Columns[0].Width = 70;

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns[1].Width = 70;

                dgvInternationalLicenses.Columns[2].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns[2].Width = 70;

                dgvInternationalLicenses.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns[3].Width = 120;

                dgvInternationalLicenses.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns[4].Width = 120;

                dgvInternationalLicenses.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns[5].Width = 70;
            }
        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriver.FindByDriverID(_DriverID);

            if (_Driver == null) 
            {
                MessageBox.Show("There is no Driver With ID = " + _DriverID + "Please Choose Onther One", "Error", MessageBoxButtons.OK);
                return;
            }

            _LoadLocalLicensesInfo();
            _LoadInternationalLicensesInfo();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);
            if (_Driver == null) 
            {
                MessageBox.Show("There is no Driver Linked with PersonID = " + PersonID + "Please Choose Onther One", "Error", MessageBoxButtons.OK);
                return;
            }
            _DriverID = _Driver.DriverID;

            _LoadLocalLicensesInfo();
            _LoadInternationalLicensesInfo();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvLocalLicenses.CurrentRow.Cells[0].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvInternationalLicenses.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }

        public void Clear()
        {
            _dtLocalDriverLicenses.Clear();
            _dtInternationalDriverLicenses.Clear();
        }
    }
}
