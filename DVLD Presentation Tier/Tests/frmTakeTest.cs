using DVLD_Business_Tier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Tests
{
    public partial class frmTakeTest : Form
    {
        private int _AppointmentID;
        private clsTest _Test;
        private clsTestTypes.enTestType _TestType;

        public frmTakeTest(int AppointmentID,clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestType = TestType;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 25);
            }
                
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.TestType = _TestType;
            ctrlScheduledTest1.LoadInfo(_AppointmentID);

            if (ctrlScheduledTest1.TestAppointmentID == -1) 
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }

            int _TestID = ctrlScheduledTest1.TestID;
            if (_TestID != -1) 
            {
                _Test = clsTest.Find(_TestID);
                if (_Test.TestResult)
                {
                    rbPass.Checked = true;
                }
                else
                {
                    rbFail.Checked = true;
                    textBox1.Text = _Test.Notes;
                }
                lblUserMsg.Visible = true;
                rbPass.Enabled = false;
                rbFail.Enabled = false;
            }
            else
            {
                _Test = new clsTest();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save? U will not change the Pass/Fail results after you save?.",
                                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }

            _Test.TestAppointmentID = _AppointmentID;
            _Test.TestResult = rbPass.Checked;
            _Test.Notes = textBox1.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (_Test.Save()) 
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Data Faild To Save .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
