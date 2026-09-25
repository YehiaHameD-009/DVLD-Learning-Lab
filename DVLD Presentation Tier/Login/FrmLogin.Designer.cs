namespace DVLD_SELF_Version.Login
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.Welcome = new System.Windows.Forms.Label();
            this.ProgramAdviLogo = new System.Windows.Forms.Label();
            this.ShowPasswordIcon = new System.Windows.Forms.Button();
            this.LoginIcon = new System.Windows.Forms.Label();
            this.PasswordIcon = new System.Windows.Forms.Label();
            this.UserNameIcon = new System.Windows.Forms.Label();
            this.Loginbtn = new System.Windows.Forms.Button();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.PassWordlbl = new System.Windows.Forms.Label();
            this.UserNamelbl = new System.Windows.Forms.Label();
            this.loginlbl = new System.Windows.Forms.Label();
            this.Closebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.splitContainer1.Panel1.Controls.Add(this.Welcome);
            this.splitContainer1.Panel1.Controls.Add(this.ProgramAdviLogo);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Panel2.Controls.Add(this.ShowPasswordIcon);
            this.splitContainer1.Panel2.Controls.Add(this.LoginIcon);
            this.splitContainer1.Panel2.Controls.Add(this.PasswordIcon);
            this.splitContainer1.Panel2.Controls.Add(this.UserNameIcon);
            this.splitContainer1.Panel2.Controls.Add(this.Loginbtn);
            this.splitContainer1.Panel2.Controls.Add(this.chkRememberMe);
            this.splitContainer1.Panel2.Controls.Add(this.txtPassword);
            this.splitContainer1.Panel2.Controls.Add(this.txtUserName);
            this.splitContainer1.Panel2.Controls.Add(this.PassWordlbl);
            this.splitContainer1.Panel2.Controls.Add(this.UserNamelbl);
            this.splitContainer1.Panel2.Controls.Add(this.loginlbl);
            this.splitContainer1.Panel2.Controls.Add(this.Closebtn);
            this.splitContainer1.Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel2_Paint);
            this.splitContainer1.Size = new System.Drawing.Size(803, 543);
            this.splitContainer1.SplitterDistance = 394;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // Welcome
            // 
            this.Welcome.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Welcome.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Welcome.Location = new System.Drawing.Point(33, 295);
            this.Welcome.Name = "Welcome";
            this.Welcome.Size = new System.Drawing.Size(293, 191);
            this.Welcome.TabIndex = 1;
            this.Welcome.Text = "WELCOME TO \r\nDRIVING && VEHICLE LICENSE DEPARTMENT (DVLD) SYSTEM\r\n\r\n\r\n";
            this.Welcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProgramAdviLogo
            // 
            this.ProgramAdviLogo.Image = ((System.Drawing.Image)(resources.GetObject("ProgramAdviLogo.Image")));
            this.ProgramAdviLogo.Location = new System.Drawing.Point(70, 32);
            this.ProgramAdviLogo.Name = "ProgramAdviLogo";
            this.ProgramAdviLogo.Size = new System.Drawing.Size(230, 261);
            this.ProgramAdviLogo.TabIndex = 0;
            this.ProgramAdviLogo.Text = "label1";
            // 
            // ShowPasswordIcon
            // 
            this.ShowPasswordIcon.BackColor = System.Drawing.Color.White;
            this.ShowPasswordIcon.Location = new System.Drawing.Point(327, 243);
            this.ShowPasswordIcon.Name = "ShowPasswordIcon";
            this.ShowPasswordIcon.Size = new System.Drawing.Size(25, 23);
            this.ShowPasswordIcon.TabIndex = 11;
            this.ShowPasswordIcon.UseVisualStyleBackColor = false;
            this.ShowPasswordIcon.Click += new System.EventHandler(this.ShowPasswordIcon_Click_1);
            // 
            // LoginIcon
            // 
            this.LoginIcon.BackColor = System.Drawing.Color.White;
            this.LoginIcon.Location = new System.Drawing.Point(157, 342);
            this.LoginIcon.Name = "LoginIcon";
            this.LoginIcon.Size = new System.Drawing.Size(31, 37);
            this.LoginIcon.TabIndex = 10;
            // 
            // PasswordIcon
            // 
            this.PasswordIcon.Location = new System.Drawing.Point(123, 236);
            this.PasswordIcon.Name = "PasswordIcon";
            this.PasswordIcon.Size = new System.Drawing.Size(44, 35);
            this.PasswordIcon.TabIndex = 9;
            // 
            // UserNameIcon
            // 
            this.UserNameIcon.Location = new System.Drawing.Point(124, 185);
            this.UserNameIcon.Name = "UserNameIcon";
            this.UserNameIcon.Size = new System.Drawing.Size(44, 35);
            this.UserNameIcon.TabIndex = 8;
            // 
            // Loginbtn
            // 
            this.Loginbtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.Loginbtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.Loginbtn.Font = new System.Drawing.Font("Palatino Linotype", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Loginbtn.Location = new System.Drawing.Point(151, 339);
            this.Loginbtn.Name = "Loginbtn";
            this.Loginbtn.Size = new System.Drawing.Size(99, 44);
            this.Loginbtn.TabIndex = 7;
            this.Loginbtn.Text = "Login";
            this.Loginbtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Loginbtn.UseVisualStyleBackColor = true;
            this.Loginbtn.Click += new System.EventHandler(this.Loginbtn_Click);
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRememberMe.Location = new System.Drawing.Point(200, 280);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(153, 28);
            this.chkRememberMe.TabIndex = 6;
            this.chkRememberMe.Text = "Remember Me";
            this.chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(169, 240);
            this.txtPassword.Multiline = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(187, 29);
            this.txtPassword.TabIndex = 2;
            // 
            // txtUserName
            // 
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(170, 189);
            this.txtUserName.Multiline = true;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(187, 29);
            this.txtUserName.TabIndex = 1;
            // 
            // PassWordlbl
            // 
            this.PassWordlbl.AutoSize = true;
            this.PassWordlbl.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassWordlbl.Location = new System.Drawing.Point(50, 248);
            this.PassWordlbl.Name = "PassWordlbl";
            this.PassWordlbl.Size = new System.Drawing.Size(97, 24);
            this.PassWordlbl.TabIndex = 3;
            this.PassWordlbl.Text = "PassWord:";
            // 
            // UserNamelbl
            // 
            this.UserNamelbl.AutoSize = true;
            this.UserNamelbl.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserNamelbl.Location = new System.Drawing.Point(48, 195);
            this.UserNamelbl.Name = "UserNamelbl";
            this.UserNamelbl.Size = new System.Drawing.Size(103, 24);
            this.UserNamelbl.TabIndex = 2;
            this.UserNamelbl.Text = "UserName:";
            // 
            // loginlbl
            // 
            this.loginlbl.AutoSize = true;
            this.loginlbl.Font = new System.Drawing.Font("Palatino Linotype", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginlbl.Location = new System.Drawing.Point(103, 106);
            this.loginlbl.Name = "loginlbl";
            this.loginlbl.Size = new System.Drawing.Size(303, 37);
            this.loginlbl.TabIndex = 1;
            this.loginlbl.Text = "Login To Your Account";
            // 
            // Closebtn
            // 
            this.Closebtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Closebtn.Location = new System.Drawing.Point(351, 8);
            this.Closebtn.Margin = new System.Windows.Forms.Padding(4);
            this.Closebtn.Name = "Closebtn";
            this.Closebtn.Size = new System.Drawing.Size(38, 37);
            this.Closebtn.TabIndex = 7;
            this.Closebtn.UseVisualStyleBackColor = true;
            this.Closebtn.Click += new System.EventHandler(this.Closebtn_Click);
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 543);
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Monotype Corsiva", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "]";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button Closebtn;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label PassWordlbl;
        private System.Windows.Forms.Label UserNamelbl;
        private System.Windows.Forms.Label loginlbl;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button Loginbtn;
        private System.Windows.Forms.Label PasswordIcon;
        private System.Windows.Forms.Label UserNameIcon;
        private System.Windows.Forms.Label LoginIcon;
        private System.Windows.Forms.Label ProgramAdviLogo;
        private System.Windows.Forms.Label Welcome;
        private System.Windows.Forms.Button ShowPasswordIcon;
    }
}