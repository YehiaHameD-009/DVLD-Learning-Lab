using DVLD_Business_Tier;
using DVLD_SELF_Version.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Applications.TestTypes
{
    public partial class FrmEditTestTypes : Form
    {
        private clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.VisionTest;
        private clsTestTypes _currentTestType;
        public FrmEditTestTypes(clsTestTypes.enTestType TestTypeID)
        {
             _TestTypeID = TestTypeID;
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblTitle.Image = IconHelper.Load("Title.svg", 20);
                lblFees.Image = IconHelper.Load("Fees.svg", 20);
                lblDescription.Image = IconHelper.Load("Title.svg", 20);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
            }
        }        

        private void FrmEditTestTypes_Load(object sender, EventArgs e)
        {
          
            _currentTestType = clsTestTypes.Find(_TestTypeID);

            if (_currentTestType != null) 
            {
                lblApplicationTypeID.Text = ((int)_TestTypeID).ToString();
                txtTitleValue.Text = _currentTestType.TestTypeTitle;
                txtDescriptionValue.Text = _currentTestType.TestTypeDescription;
                txtFeesValue.Text = _currentTestType.TestTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Could't find Test Type with ID = " + _TestTypeID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _currentTestType.TestTypeTitle = txtTitleValue.Text.Trim();
            _currentTestType.TestTypeDescription = txtDescriptionValue.Text.Trim();
            _currentTestType.TestTypeFees = Convert.ToSingle(txtFeesValue.Text.Trim());

            if (_currentTestType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Isn't Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtTitleValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitleValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitleValue, "Title Must Be Valid");
            }
            else
            {
                errorProvider1.SetError(txtTitleValue, null);
            }
        }

        private void txtDescriptionValue_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtDescriptionValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescriptionValue, "Give Some Descriptions");
            }
            else
            {
                errorProvider1.SetError(txtDescriptionValue, null);
            }

        }

        private void txtFeesValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFeesValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFeesValue, "Fees Must Be Valid");
            }
            else
            {
                errorProvider1.SetError(txtFeesValue, null);
            }

            if (!clsValidation.IsNumber(txtFeesValue.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFeesValue, "Fees Must Be Number");
            }
            else
            {
                errorProvider1.SetError(txtFeesValue, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
      
    }
}
