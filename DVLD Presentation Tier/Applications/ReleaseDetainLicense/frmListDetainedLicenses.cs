using DVLD_Business_Tier;
using DVLD_SELF_Version.Licenses.DetainLicense;
using DVLD_SELF_Version.Licenses.LocalLicense;
using DVLD_SELF_Version.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DVLD_SELF_Version.Applications.ReleaseDetainLicense
{
    public partial class frmListDetainedLicenses : Form
    {
        private DataTable _dtAllDetainedLicenses;
        public frmListDetainedLicenses()
        {
            InitializeComponent();
            if(LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblTitle.Image = IconHelper.Load("Manage_Detained_License.svg", 120);
                btnDetain.Image = IconHelper.Load("detained-driver-license.svg", 45);
                btnRelease.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 45);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                showPersonLicenseHistoryToolStripMenuItem.Image = IconHelper.Load("Show_Person_License_History.svg", 25);
                showLicenseDetailsToolStripMenuItem.Image = IconHelper.Load("Local_Driving_License.svg", 25);
                showToolStripMenuItem.Image = IconHelper.Load("Show_Person_Details.svg", 25);
                releaseToolStripMenuItem.Image = IconHelper.Load("Release_Detained_License_Alt.svg", 25);
            }
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            _dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtAllDetainedLicenses;
            cbfilterby.SelectedIndex = 0;
            lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();

            if (dgvDetainedLicenses.Rows.Count > 0) 
            {
                dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";
                dgvDetainedLicenses.Columns[0].Width = 40;

                dgvDetainedLicenses.Columns[1].HeaderText = "L.ID";
                dgvDetainedLicenses.Columns[1].Width = 40;

                dgvDetainedLicenses.Columns[2].HeaderText = "D.Date";
                dgvDetainedLicenses.Columns[2].Width = 120;

                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicenses.Columns[3].Width = 70;

                dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicenses.Columns[4].Width = 70;

                dgvDetainedLicenses.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicenses.Columns[5].Width = 120;

                dgvDetainedLicenses.Columns[6].HeaderText = "N.No.";
                dgvDetainedLicenses.Columns[6].Width = 70;

                dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicenses.Columns[7].Width = 150;

                dgvDetainedLicenses.Columns[8].HeaderText = "Rlease App.ID";
                dgvDetainedLicenses.Columns[8].Width = 100;
            }
        }

        private void txtfilterby_TextChanged(object sender, EventArgs e)
        {
            string ColumnValue = "";

            switch(cbfilterby.Text)
            {
                case "Detain ID":
                    ColumnValue = "DetainID";
                    break;
                case "Is Released":
                    ColumnValue = "IsReleased";
                    break;
                case "National No.":
                    ColumnValue = "NationalNo";
                    break;
                case "Full Name":
                    ColumnValue = "FullName";
                    break;
                case "Release Application ID":
                    ColumnValue = "ReleaseApplicationID";
                    break;

                default:
                    ColumnValue = "None";
                    break;

                    




            }

            // Empty Case
            if (txtfilterby.Text.Trim() == "" || ColumnValue == "None") 
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
                return;
            }

            // Number or chars
            if (ColumnValue == "DetainID" || ColumnValue == "ReleaseApplicationID") 
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnValue, txtfilterby.Text.Trim());
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", ColumnValue, txtfilterby.Text.Trim());
            }

            lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
        }

        private void cbfilterby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbfilterby.Text == "Is Released") 
            {
                txtfilterby.Visible = false;
                cbIsReleasd.Visible = true;
                cbIsReleasd.Focus();
                cbIsReleasd.SelectedIndex = 0;
            }
            else
            {
                txtfilterby.Visible = (cbfilterby.Text != "None");
                cbIsReleasd.Visible = false;

                if (cbfilterby.Text == "None") 
                {
                    txtfilterby.Enabled = false;
                }
                else
                {
                    txtfilterby.Enabled = true;
                }

                txtfilterby.Text = "";
                txtfilterby.Focus();
            }
        }

        private void cbIsReleasd_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterName = "IsReleased";
            string Filtervalue = cbIsReleasd.Text;

            switch(cbIsReleasd.Text)
            {
                case "All":
                    break;
                case "Yes":
                    Filtervalue = "1";
                    break;
                case "No":
                    Filtervalue = "0";
                    break;
            }

            if (Filtervalue == "All") 
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterName, Filtervalue);
            }

            lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
        }

        private void txtfilterby_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbfilterby.Text == "Detain ID" || cbfilterby.Text == "Release Application ID") 
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;
            int PersonID = clsLicense.Find(LicenseID).DriverInfo.PersonID;
            FrmShowPersonInfo frm = new FrmShowPersonInfo(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Emplemented Yet", "Under Construction", MessageBoxButtons.OK);
        }

        private void releaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense(LicenseID);
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicense frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
            frmListDetainedLicenses_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmsLicensesDetails_Opening(object sender, CancelEventArgs e)
        {
            releaseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value;
        }
    }
}
