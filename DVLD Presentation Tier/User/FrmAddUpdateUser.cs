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

namespace DVLD_SELF_Version.User
{
    public partial class FrmAddUpdateUser : Form
    {
        public enum EnMode
        {
            Addnew = 0,Update=1
        };
        private int _UserID = -1;
        private EnMode _Mode;
        clsUser _User;
        public FrmAddUpdateUser()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                Password.Image = IconHelper.Load("password-user.svg", 20);
                Confirm.Image = IconHelper.Load("password-user.svg", 20);
                UserName.Image = IconHelper.Load("Name.svg", 20);
                UserID.Image = IconHelper.Load("Person_ID.svg", 20);
                btnNext.Image = IconHelper.Load("Next_Button.svg", 20);
            }
            _Mode = EnMode.Addnew;
        }

        public FrmAddUpdateUser(int userID)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                btnSave.Image = IconHelper.Load("Save_Button.svg", 20);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 20);
                Password.Image = IconHelper.Load("password-user.svg", 20);
                Confirm.Image = IconHelper.Load("password-user.svg", 20);
                UserName.Image = IconHelper.Load("Name.svg", 20);
                UserID.Image = IconHelper.Load("Person_ID.svg", 20);
                btnNext.Image = IconHelper.Load("Next_Button.svg", 20);
            }
            _UserID = userID;
            _Mode = EnMode.Update;
        }


        private void _ResetDefultValues()
        {
            if (_Mode == EnMode.Addnew) 
            {
                lblTitle.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUser();

                tpLoginInfo.Enabled = false;

                ctrlPersonCardWithFilter1.FilterFocus();
            }
            else
            {
                lblTitle.Text = "Update User";
                this.Text = "Update User";

                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            txtUserNamevalue.Text = "";
            txtPasswordValue.Text = "";
            txtPasswordconfirmation.Text = "";
            chkboxIsActive.Checked = true;
        }

        private void _LoadData()
        {
            _User = clsUser.FindByUserID( _UserID );
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            if (_User==null)
            {
                MessageBox.Show("No User With ID = " + _User , "User Missing",MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                return;
            }

            lblUserID.Text = _User.UserID.ToString();
            txtUserNamevalue.Text = _User.UserName;
            txtPasswordValue.Text = _User.Password;
            txtPasswordconfirmation.Text = _User.Password;
            chkboxIsActive.Checked = _User.IsActive;
            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
        }


        private void FrmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefultValues();

            if (_Mode == EnMode.Update)
            {
                _LoadData();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid , put the mouse over the red icon(s) to see the error",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _User.UserName = txtUserNamevalue.Text;
            _User.Password = txtPasswordValue.Text;
            _User.IsActive = chkboxIsActive.Checked;


            if (_User.Save())
            {
               lblUserID.Text = _User.UserID.ToString();
                _Mode = EnMode.Update;
                lblTitle.Text = "Update User";
                this.Text = "Update User";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtUserNamevalue_Validating(object sender, CancelEventArgs e)
        {
            // if USername is Empty
            if (string.IsNullOrEmpty(txtUserNamevalue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserNamevalue, "Username cannot be Empty");
                return;
            }
            else
            {
                errorProvider1.SetError(txtUserNamevalue, null);
            }

            // if Username is Used By onther in Addnew
            if (_Mode == EnMode.Addnew) 
            {
                if (clsUser.IsUserExistByUserName(txtUserNamevalue.Text.Trim())) 
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtUserNamevalue, "Username is Used by onther");
                    return;
                }
                else
                {
                    errorProvider1.SetError(txtUserNamevalue, null);
                }
            }
            else
            {
                // if Username is Used By onther in Update
                if (_User.UserName != txtUserNamevalue.Text.Trim()) 
                {
                    if (clsUser.IsUserExistByUserName(txtUserNamevalue.Text.Trim()))
                    {
                        e.Cancel = true;
                        errorProvider1.SetError(txtUserNamevalue, "Username is already used by onther");
                        return;
                    }
                    else
                    {
                        errorProvider1.SetError(txtUserNamevalue, null);
                    }
                }
            }
        }

        private void txtPasswordValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPasswordValue.Text.Trim())) 
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPasswordValue, "Password must be valid");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPasswordValue, null);
            }
        }

        private void txtPasswordconfirmation_Validating(object sender, CancelEventArgs e)
        {
            if (txtPasswordconfirmation.Text.Trim() != txtPasswordValue.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPasswordconfirmation, "Dosn't match with the original password");
                return;
            }
            else
            {
                errorProvider1.SetError (txtPasswordconfirmation, null);    
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // In Update mode its already done
            if (_Mode == EnMode.Update) 
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                return;
            }

            // In AddNew mode we need a workflow validation
            if (ctrlPersonCardWithFilter1.PersonID != -1) 
            {
                if (clsUser.IsUserExistByPersonID(ctrlPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("Selected Person already has a user, please choose another one.", "Select Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ctrlPersonCardWithFilter1.FilterFocus();
                }
                else
                {
                    btnSave.Enabled = true;
                    tpLoginInfo.Enabled = true;
                    tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                }
            }
            else
            {
                MessageBox.Show("No Person Selected", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private void FrmAddUpdateUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
