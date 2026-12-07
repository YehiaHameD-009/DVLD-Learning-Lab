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

namespace DVLD_SELF_Version.Applications.ApplicationTypes
{
    public partial class FrmEditApplicationTypes : Form
    {
        private int _ApplicationTypeID = -1;
        private clsApplicationType _CurrentAppType;
        public FrmEditApplicationTypes(int ApplicationTypeID)
        {
            _ApplicationTypeID = ApplicationTypeID;

            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblTitle.Image = IconHelper.Load("Title.svg", 20);
                lblFees.Image = IconHelper.Load("Fees.svg", 20);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
            }
        }

        private void FrmEditApplicationTypes_Load(object sender, EventArgs e)
        {
            lblApplicationTypeID.Text = _ApplicationTypeID.ToString();

            _CurrentAppType = clsApplicationType.FindApplicationTypeByID(_ApplicationTypeID);

            if (_CurrentAppType != null) 
            {
                txtTitleValue.Text = _CurrentAppType.ApplicationTypeTitle;
                txtFeesValue.Text = _CurrentAppType.ApplicationTypeFees.ToString();
            }
        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {                
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _CurrentAppType.ApplicationTypeTitle = txtTitleValue.Text.Trim();
            _CurrentAppType.ApplicationTypeFees = Convert.ToSingle(txtFeesValue.Text.Trim());

            if (_CurrentAppType.Save()) 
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
                e.Cancel= true;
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
