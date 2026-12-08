using DVLD_Business_Tier;
using DVLD_SELF_Version.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD_Business_Tier.clsTestTypes;

namespace DVLD_SELF_Version.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestTypes.enTestType _TestType = clsTestTypes.enTestType.VisionTest;

        public frmListTestAppointments(int LocalDrivingLicenseApplicationID , clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _TestType = TestType;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                btnAddApointment.Image = IconHelper.Load("Schedule_Tests.svg", 20);
            }
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {

                case clsTestTypes.enTestType.VisionTest:
                    {
                        lblTitle.Text = "Vision Test Appointments";
                        this.Text = lblTitle.Text;
                        pbTestTypes.Image = Resources.Vision_Test_;
                        break;
                    }

                case clsTestTypes.enTestType.WrittenTest:
                    {
                        lblTitle.Text = "Written Test Appointments";
                        this.Text = lblTitle.Text;
                        pbTestTypes.Image = Resources.Written_Test_;
                        break;
                    }
                case clsTestTypes.enTestType.StreetTest:
                    {
                        lblTitle.Text = "Street Test Appointments";
                        this.Text = lblTitle.Text;
                        pbTestTypes.Image = Resources.Street_Test_Driving_;
                        break;
                    }
            }
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {

            _LoadTestTypeImageAndTitle();

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _TestType);

            dgvAppointmentsList.DataSource = _dtLicenseTestAppointments;
            lblRecordsCount.Text = dgvAppointmentsList.Rows.Count.ToString();

            if (dgvAppointmentsList.Rows.Count > 0) 
            {
                dgvAppointmentsList.Columns[0].HeaderText = "Appointment ID";
                dgvAppointmentsList.Columns[0].Width = 145;

                dgvAppointmentsList.Columns[1].HeaderText = "Appointment Date";
                dgvAppointmentsList.Columns[1].Width = 170;

                dgvAppointmentsList.Columns[2].HeaderText = "Paid Fees";
                dgvAppointmentsList.Columns[2].Width = 100;

                dgvAppointmentsList.Columns[3].HeaderText = "Is Locked";
                dgvAppointmentsList.Columns[3].Width = 100;
            }
        }

        private void EdittoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvAppointmentsList.CurrentRow.Cells[0].Value;
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, TestAppointmentID);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void dgvAppointmentsList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0) 
            {
                dgvAppointmentsList.CurrentCell = dgvAppointmentsList.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnAddApointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByID(_LocalDrivingLicenseApplicationID);

            if (localDrivingLicenseApplication.IsThereAnActiveScheduledTest(_TestType)) 
            {
                MessageBox.Show("Person Already have an active appointment for this test, adding new appointment is Not allowed", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = localDrivingLicenseApplication.GetLastTestPerTestType(_TestType);

            if (LastTest == null) 
            {
                frmScheduleTest frm1 = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
                frm1.ShowDialog();
                frmListTestAppointments_Load(null, null);
                return;
            }

            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before,retake test in case Faild ", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm2 = new frmScheduleTest(LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _TestType);
            frm2.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TakeTesttoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvAppointmentsList.CurrentRow.Cells[0].Value;
            frmTakeTest frm1 = new frmTakeTest(TestAppointmentID, _TestType);
            frm1.ShowDialog();
            frmListTestAppointments_Load(null, null);
        }
    }
}
