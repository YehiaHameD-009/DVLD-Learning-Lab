using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Svg;
using DVLD_Business_Tier;

namespace DVLD_SELF_Version.Login
{
    public partial class FrmLogin : Form
    { 
        public FrmLogin()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                Closebtn.Image = IconHelper.Load("x-mark.svg", 20);
                UserNameIcon.Image = IconHelper.Load("user-edit.svg", 25);
                PasswordIcon.Image = IconHelper.Load("password-user.svg", 25);
                LoginIcon.Image = IconHelper.Load("login-2.svg", 20);
                ShowPasswordIcon.Image = IconHelper.Load("eye.svg", 17);
            }            
            Closebtn.ImageAlign = ContentAlignment.MiddleCenter;
            Closebtn.Text = "";
        }     

        private void Closebtn_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {            
            string username = "", password = "";

            if (clsGlobal.GetStoredCredential(ref username, ref password))
            {                
                txtUserName.Text = username;
                txtPassword.Text = password;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked = false;
            }
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.FindByUserNameAndPassword(txtUserName.Text.Trim(),txtPassword.Text.Trim());
            if (User != null)
            {
                if (chkRememberMe.Checked)
                {
                    clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                }
                else
                {
                    clsGlobal.RememberUsernameAndPassword("", "");
                }
                if (!User.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your Account is not Active. Contact Admin.", "Inactive Account",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                } 
                clsGlobal.CurrentUser = User;
                this.Hide();
                FrmMain frm = new FrmMain(this);
                frm.ShowDialog();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.","Wrong Credentials",MessageBoxButtons.OK, MessageBoxIcon.Error);                
            }
        }    

        private void ShowPasswordIcon_Click_1(object sender, EventArgs e)
        {
            //txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            if (txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
