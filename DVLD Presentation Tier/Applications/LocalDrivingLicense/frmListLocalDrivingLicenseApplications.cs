using DVLD_Business_Tier;
using DVLD_SELF_Version.Licenses;
using DVLD_SELF_Version.Licenses.LocalLicense;
using DVLD_SELF_Version.Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.LocalDrivingLicense
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private DataTable _dtAllLocalDrivingLicenseApplications;

        private clsLocalDrivingLicenseApplication _currentApp;
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                title.Image = IconHelper.Load("Local_Driving_License_Application.svg", 170);
                btnAddUpdateLocalApplication.Image = IconHelper.Load("AddUpdate_Applications.svg", 39);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);

                showApplicationDetailsToolStripMenuItem.Image = IconHelper.Load("Applications.svg", 25);

                editApplicationToolStripMenuItem.Image = IconHelper.Load("Edit_Application_Types.svg", 25);

                deleteApplicationToolStripMenuItem.Image = IconHelper.Load("Delete_Applications.svg", 25);

                cancelApplicationToolStripMenuItem.Image = IconHelper.Load("Cancel_Application.svg", 25);
                secToolStripMenuItem.Image = IconHelper.Load("Schedule_Tests.svg", 25);
                issueDrivingLicenseFirstTimeToolStripMenuItem.Image = IconHelper.Load("Modern_Driving_License_Advanced.svg", 25);
                showLicenseToolStripMenuItem.Image = IconHelper.Load("New_Driving_License.svg", 25);
                showToolStripMenuItem.Image = IconHelper.Load("Show_Person_License_History.svg", 25);
                visionTestToolStripMenuItem.Image = IconHelper.Load("Vision_Driving_License_Test.svg", 25);
                writtenTestToolStripMenuItem.Image = IconHelper.Load("Written_Driving_License_Test.svg", 25);
                streetTestToolStripMenuItem.Image = IconHelper.Load("Street_Driving_License_Test.svg", 25);
                IconHelper.DisableImageScaling(cmsApplicationsMenu);
            }
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplication();
            dgvApplicationsList.DataSource = _dtAllLocalDrivingLicenseApplications;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();

            dgvApplicationsList.Columns[0].HeaderText = "L.D.L.AppID";
            dgvApplicationsList.Columns[0].Width = 70;

            dgvApplicationsList.Columns[1].HeaderText = "Driving Class";
            dgvApplicationsList.Columns[1].Width = 170;

            dgvApplicationsList.Columns[2].HeaderText = "National No.";
            dgvApplicationsList.Columns[2].Width = 55;

            dgvApplicationsList.Columns[3].HeaderText = "Full Name";
            dgvApplicationsList.Columns[3].Width = 170;

            dgvApplicationsList.Columns[4].HeaderText = "Application Date";
            dgvApplicationsList.Columns[4].Width = 110;

            dgvApplicationsList.Columns[5].HeaderText = "Passed Tests";
            dgvApplicationsList.Columns[5].Width = 50;

            dgvApplicationsList.Columns[6].HeaderText = "Status";
            dgvApplicationsList.Columns[6].Width = 60;
        }

        private void btnAddUpdateLocalApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "None")
            {
                txtFilterBy.Visible = false;
            }
            else
            {
                txtFilterBy.Visible = true;
                txtFilterBy.Text = "";
                txtFilterBy.Focus();
            }

            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";

            switch (cbFilterBy.Text)
            {
                case "L.D.L.AppID":
                    ColumnName = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    ColumnName = "NationalNo";
                    break;

                case "Full Name":
                    ColumnName = "FullName";
                    break;

                case "Status":
                    ColumnName = "Status";
                    break;

                default:
                    ColumnName = "None";
                    break;
            }

            if (txtFilterBy.Text.Trim() == "" || ColumnName == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
                return;
            }

            //if (int.TryParse(txtFilterBy.Text.Trim(), out int ApplicationID))
            //{
            //    _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter =
            //        string.Format("[{0}] = {1}", ColumnName, ApplicationID);
            //}
            //else
            //{
            //    // Invalid input
            //}

            if (ColumnName != "LocalDrivingLicenseApplicationID")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", ColumnName, txtFilterBy.Text.Trim());

            }
            else
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilterBy.Text.Trim());
            }

            lblRecordsCount.Text = dgvApplicationsList.Rows.Count.ToString();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.L.AppID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void cmsApplicationsMenu_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvApplicationsList.CurrentRow.Cells[0].Value;
            _currentApp = clsLocalDrivingLicenseApplication.FindByID(LocalDrivingLicenseApplicationID);

            int TotalpassedTests = (int)dgvApplicationsList.CurrentRow.Cells[5].Value;
            bool LicenseExists = _currentApp.IsLicenseIssued();

            cancelApplicationToolStripMenuItem.Enabled = (_currentApp.ApplicationStatus == clsApplication.EnApplicationStatus.New);
            deleteApplicationToolStripMenuItem.Enabled = (_currentApp.ApplicationStatus == clsApplication.EnApplicationStatus.New);
            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (_currentApp.ApplicationStatus == clsApplication.EnApplicationStatus.New);
            secToolStripMenuItem.Enabled = !LicenseExists;
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalpassedTests == 3) && !LicenseExists;
            showLicenseToolStripMenuItem.Enabled = LicenseExists;

            bool PassedVisionTest = _currentApp.DoesPassTestType(clsTestTypes.enTestType.VisionTest);
            bool PassedWrittenTest = _currentApp.DoesPassTestType(clsTestTypes.enTestType.WrittenTest);
            bool PassedStreetTest = _currentApp.DoesPassTestType(clsTestTypes.enTestType.StreetTest);

            secToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (_currentApp.ApplicationStatus == clsApplication.EnApplicationStatus.New);
            if (secToolStripMenuItem.Enabled)
            {
                visionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                writtenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;
                streetTestToolStripMenuItem.Enabled = PassedWrittenTest && !PassedStreetTest;
            }
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplication frm = new frmLocalDrivingLicenseApplication(_currentApp.LocalDrivingLicenseApplicationID);
            frm.ShowDialog();

            //we might not need to refresh because there are no update on the data but this is just a case study
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication(_currentApp.LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this application?",
                                                  "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            if (_currentApp.Delete())
            {
                MessageBox.Show("Application Deleted Successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmListLocalDrivingLicenseApplications_Load(null, null);
            }
            else
            {
                MessageBox.Show("Couldn't delete application, other data depends on it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Cancel this application?",
                                                 "Cancelation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }

            if (_currentApp.SetCancelled())
            {
                MessageBox.Show("Application Canceled Successfully.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmListLocalDrivingLicenseApplications_Load(null, null);
            }
            else
            {
                MessageBox.Show("Couldn't cancel this application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsTestAppointment Appointment =
            clsTestAppointment.GetLastTestAppointment(clsTestTypes.enTestType.VisionTest, _currentApp.LocalDrivingLicenseApplicationID);

            if (Appointment == null)
            {
                MessageBox.Show("No Vision Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypes.enTestType.VisionTest);
            frm.ShowDialog();

        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsLocalDrivingLicenseApplication.DoesPassTestType(_currentApp.LocalDrivingLicenseApplicationID, clsTestTypes.enTestType.VisionTest))
            {
                MessageBox.Show("Person Should Pass the Vision Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsTestAppointment Appointment =
            clsTestAppointment.GetLastTestAppointment(clsTestTypes.enTestType.WrittenTest, _currentApp.LocalDrivingLicenseApplicationID);

            if (Appointment == null)
            {
                MessageBox.Show("No Written Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypes.enTestType.WrittenTest);
            frm.ShowDialog();
        }

        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!clsLocalDrivingLicenseApplication.DoesPassTestType(_currentApp.LocalDrivingLicenseApplicationID, clsTestTypes.enTestType.WrittenTest))
            {
                MessageBox.Show("Person Should Pass the Written Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTestAppointment Appointment =
            clsTestAppointment.GetLastTestAppointment(clsTestTypes.enTestType.StreetTest, _currentApp.LocalDrivingLicenseApplicationID);

            if (Appointment == null)
            {
                MessageBox.Show("No Street Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypes.enTestType.StreetTest);
            frm.ShowDialog();
        }

        private void _scheduleTest(clsTestTypes.enTestType TestType)
        {
            frmListTestAppointments frm = new frmListTestAppointments(_currentApp.LocalDrivingLicenseApplicationID, TestType);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scheduleTest(clsTestTypes.enTestType.VisionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scheduleTest(clsTestTypes.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _scheduleTest(clsTestTypes.enTestType.StreetTest);
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDriverLicenseForFirstTime frm = new frmIssueDriverLicenseForFirstTime(_currentApp.LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = clsLocalDrivingLicenseApplication.FindByID(_currentApp.LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicensesHistory frm = new frmShowLicensesHistory(_currentApp.ApplicantPersonID);
            frm.ShowDialog();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
