namespace DVLD_SELF_Version.User
{
    partial class FrmAddUpdateUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tcUserInfo = new System.Windows.Forms.TabControl();
            this.tpPersonalInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.tpLoginInfo = new System.Windows.Forms.TabPage();
            this.chkboxIsActive = new System.Windows.Forms.CheckBox();
            this.txtPasswordconfirmation = new System.Windows.Forms.TextBox();
            this.txtPasswordValue = new System.Windows.Forms.TextBox();
            this.txtUserNamevalue = new System.Windows.Forms.TextBox();
            this.Confirm = new System.Windows.Forms.Label();
            this.Password = new System.Windows.Forms.Label();
            this.UserName = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.UserID = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.ctrlPersonCardWithFilter1 = new DVLD_SELF_Version.People.Controls.ctrlPersonCardWithFilter();
            this.tcUserInfo.SuspendLayout();
            this.tpPersonalInfo.SuspendLayout();
            this.tpLoginInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Nirmala Text", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblTitle.Location = new System.Drawing.Point(384, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(294, 54);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add New User";
            // 
            // tcUserInfo
            // 
            this.tcUserInfo.Controls.Add(this.tpPersonalInfo);
            this.tcUserInfo.Controls.Add(this.tpLoginInfo);
            this.tcUserInfo.Location = new System.Drawing.Point(12, 79);
            this.tcUserInfo.Name = "tcUserInfo";
            this.tcUserInfo.SelectedIndex = 0;
            this.tcUserInfo.Size = new System.Drawing.Size(1051, 632);
            this.tcUserInfo.TabIndex = 1;
            // 
            // tpPersonalInfo
            // 
            this.tpPersonalInfo.Controls.Add(this.btnNext);
            this.tpPersonalInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPersonalInfo.Location = new System.Drawing.Point(4, 29);
            this.tpPersonalInfo.Name = "tpPersonalInfo";
            this.tpPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpPersonalInfo.Size = new System.Drawing.Size(1043, 599);
            this.tpPersonalInfo.TabIndex = 0;
            this.tpPersonalInfo.Text = "PersonalInfo";
            this.tpPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.Location = new System.Drawing.Point(769, 534);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(155, 50);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Next";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tpLoginInfo
            // 
            this.tpLoginInfo.Controls.Add(this.chkboxIsActive);
            this.tpLoginInfo.Controls.Add(this.txtPasswordconfirmation);
            this.tpLoginInfo.Controls.Add(this.txtPasswordValue);
            this.tpLoginInfo.Controls.Add(this.txtUserNamevalue);
            this.tpLoginInfo.Controls.Add(this.Confirm);
            this.tpLoginInfo.Controls.Add(this.Password);
            this.tpLoginInfo.Controls.Add(this.UserName);
            this.tpLoginInfo.Controls.Add(this.lblUserID);
            this.tpLoginInfo.Controls.Add(this.UserID);
            this.tpLoginInfo.Location = new System.Drawing.Point(4, 29);
            this.tpLoginInfo.Name = "tpLoginInfo";
            this.tpLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpLoginInfo.Size = new System.Drawing.Size(1043, 599);
            this.tpLoginInfo.TabIndex = 1;
            this.tpLoginInfo.Text = "LoginInfo";
            this.tpLoginInfo.UseVisualStyleBackColor = true;
            // 
            // chkboxIsActive
            // 
            this.chkboxIsActive.AutoSize = true;
            this.chkboxIsActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxIsActive.Location = new System.Drawing.Point(379, 300);
            this.chkboxIsActive.Name = "chkboxIsActive";
            this.chkboxIsActive.Size = new System.Drawing.Size(115, 29);
            this.chkboxIsActive.TabIndex = 8;
            this.chkboxIsActive.Text = "IsActive";
            this.chkboxIsActive.UseVisualStyleBackColor = true;
            // 
            // txtPasswordconfirmation
            // 
            this.txtPasswordconfirmation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPasswordconfirmation.Location = new System.Drawing.Point(334, 241);
            this.txtPasswordconfirmation.Name = "txtPasswordconfirmation";
            this.txtPasswordconfirmation.Size = new System.Drawing.Size(158, 26);
            this.txtPasswordconfirmation.TabIndex = 7;
            this.txtPasswordconfirmation.Validating += new System.ComponentModel.CancelEventHandler(this.txtPasswordconfirmation_Validating);
            // 
            // txtPasswordValue
            // 
            this.txtPasswordValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPasswordValue.Location = new System.Drawing.Point(241, 189);
            this.txtPasswordValue.Name = "txtPasswordValue";
            this.txtPasswordValue.Size = new System.Drawing.Size(158, 26);
            this.txtPasswordValue.TabIndex = 6;
            this.txtPasswordValue.Validating += new System.ComponentModel.CancelEventHandler(this.txtPasswordValue_Validating);
            // 
            // txtUserNamevalue
            // 
            this.txtUserNamevalue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserNamevalue.Location = new System.Drawing.Point(241, 137);
            this.txtUserNamevalue.Name = "txtUserNamevalue";
            this.txtUserNamevalue.Size = new System.Drawing.Size(158, 26);
            this.txtUserNamevalue.TabIndex = 5;
            this.txtUserNamevalue.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserNamevalue_Validating);
            // 
            // Confirm
            // 
            this.Confirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Confirm.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Confirm.Location = new System.Drawing.Point(48, 237);
            this.Confirm.Name = "Confirm";
            this.Confirm.Size = new System.Drawing.Size(280, 29);
            this.Confirm.TabIndex = 4;
            this.Confirm.Text = "Confirm PassWord:";
            this.Confirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Password
            // 
            this.Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Password.Location = new System.Drawing.Point(53, 185);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(177, 29);
            this.Password.TabIndex = 3;
            this.Password.Text = "PassWord:";
            this.Password.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UserName
            // 
            this.UserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserName.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UserName.Location = new System.Drawing.Point(53, 133);
            this.UserName.Name = "UserName";
            this.UserName.Size = new System.Drawing.Size(182, 29);
            this.UserName.TabIndex = 2;
            this.UserName.Text = "UserName:";
            this.UserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserID.Location = new System.Drawing.Point(197, 81);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(65, 29);
            this.lblUserID.TabIndex = 1;
            this.lblUserID.Text = "????";
            // 
            // UserID
            // 
            this.UserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.UserID.Location = new System.Drawing.Point(53, 81);
            this.UserID.Name = "UserID";
            this.UserID.Size = new System.Drawing.Size(138, 29);
            this.UserID.TabIndex = 0;
            this.UserID.Text = "UserID:";
            this.UserID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSave
            // 
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(901, 717);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 50);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(726, 717);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(155, 50);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(21, 15);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddnewPerson = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(964, 578);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // FrmAddUpdateUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1097, 828);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tcUserInfo);
            this.Controls.Add(this.lblTitle);
            this.Name = "FrmAddUpdateUser";
            this.Text = "FrmAddUpdateUser";
            this.Activated += new System.EventHandler(this.FrmAddUpdateUser_Activated);
            this.Load += new System.EventHandler(this.FrmAddUpdateUser_Load);
            this.tcUserInfo.ResumeLayout(false);
            this.tpPersonalInfo.ResumeLayout(false);
            this.tpLoginInfo.ResumeLayout(false);
            this.tpLoginInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tcUserInfo;
        private System.Windows.Forms.TabPage tpPersonalInfo;
        private System.Windows.Forms.TabPage tpLoginInfo;
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label UserID;
        private System.Windows.Forms.TextBox txtPasswordconfirmation;
        private System.Windows.Forms.TextBox txtPasswordValue;
        private System.Windows.Forms.TextBox txtUserNamevalue;
        private System.Windows.Forms.Label Confirm;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.Label UserName;
        private System.Windows.Forms.CheckBox chkboxIsActive;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}