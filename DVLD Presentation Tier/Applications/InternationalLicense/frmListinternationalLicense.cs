using DVLD_Business_Tier;
using DVLD_SELF_Version.Licenses.InternationalLicenses;
using DVLD_SELF_Version.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.InternationalLicense
{
    public partial class frmListinternationalLicense : Form
    {
        private DataTable _dtAllInternationalLicenseApplications;
        private clsInternationalLicense _currentApp;
        public frmListinternationalLicense()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                title.Image = IconHelper.Load("International_Driving_License_Application.svg", 170);
                btnAddUpdateLocalApplication.Image = IconHelper.Load("AddUpdate_Applications.svg", 39);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                showLicenseDetailsToolStripMenuItem.Image = IconHelper.Load("New_Driving_License.svg", 25);
                showPersonDetailsToolStripMenuItem.Image = IconHelper.Load("Show_Person_Details.svg", 25);
                showPersonLicenseHistoryToolStripMenuItem.Image = IconHelper.Load("Show_Person_License_History.svg", 25);               
                IconHelper.DisableImageScaling(cmsApplicationsMenu);
            }
        }

        private void frmListinternationalLicense_Load(object sender, EventArgs e)
        {
            _dtAllInternationalLicenseApplications = clsInternationalLicense.GetAllInternationalLicenses();
            dgvApplicationsList.DataSource = _dtAllInternationalLicenseApplications;
            cbFilterBy.SelectedIndex = 0;          
            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
            if (dgvApplicationsList.Rows.Count > 0)
            {
                dgvApplicationsList.Columns[0].HeaderText = "Int.LicenseID";
                dgvApplicationsList.Columns[0].Width = 80;

                dgvApplicationsList.Columns[1].HeaderText = "ApplicationID";
                dgvApplicationsList.Columns[1].Width = 80;

                dgvApplicationsList.Columns[2].HeaderText = "DriverID";
                dgvApplicationsList.Columns[2].Width = 70;

                dgvApplicationsList.Columns[3].HeaderText = "L.LicenseID";
                dgvApplicationsList.Columns[3].Width = 70;

                dgvApplicationsList.Columns[4].HeaderText = "Issue Date";
                dgvApplicationsList.Columns[4].Width = 110;

                dgvApplicationsList.Columns[5].HeaderText = "Expiration Date";
                dgvApplicationsList.Columns[5].Width = 110;

                dgvApplicationsList.Columns[6].HeaderText = "IsActive";
                dgvApplicationsList.Columns[6].Width = 90;
            }

        }

        private void btnAddUpdateLocalApplication_Click(object sender, EventArgs e)
        {
            frmNewInterNationalLicense frm = new frmNewInterNationalLicense();
            frm.ShowDialog();
            frmListinternationalLicense_Load(null, null);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "IsActive") 
            {
                txtFilterBy.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.Focus();
                cbIsReleased.SelectedIndex = 0;
            }
            else
            {
                txtFilterBy.Visible = (txtFilterBy.Text != "None");
                cbIsReleased.Visible = false;
                if (cbFilterBy.Text == "None")
                {
                    txtFilterBy.Enabled= false;
                }
                else
                {
                    txtFilterBy.Enabled = true;
                    txtFilterBy.Text = "";
                    txtFilterBy.Focus();
                }
               
            }


        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ColumnName = "IsActive";
            string FilterValue = cbIsReleased.Text;
            switch(FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All") 
            {
                _dtAllInternationalLicenseApplications.DefaultView.RowFilter = "";                
            }
            else
            {
                _dtAllInternationalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, FilterValue);               
            }
            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";
            switch(cbFilterBy.Text)
            {

                case "Int.LicenseID":
                    ColumnName = "InternationalLicenseID";
                    break;
                case "ApplicationID":
                    ColumnName = "ApplicationID";
                    break;
                case "DriverID":
                    ColumnName = "DriverID";
                    break;
                case "L.LicenseID":
                    ColumnName = "IssuedUsingLocalLicenseID";
                    break;               
                case "IsActive":
                    ColumnName = "IsActive";
                    break;

                default:
                    ColumnName = "None";
                    break;
            }

            if (txtFilterBy.Text.Trim() == "" || ColumnName == "None") 
            {                
                _dtAllInternationalLicenseApplications.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
                return;
            }

            _dtAllInternationalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilterBy.Text.Trim());
            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvApplicationsList.CurrentRow.Cells[0].Value;
            _currentApp = clsInternationalLicense.Find(InternationalLicenseID);
            int PersonID = _currentApp.DriverInfo.PersonID;
            FrmShowPersonInfo frm = new FrmShowPersonInfo(PersonID);
            frm.ShowDialog();           
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int InternationalLicenseID = (int)dgvApplicationsList.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(InternationalLicenseID);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Emplemented Yet", "Under Construction", MessageBoxButtons.OK);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
