namespace DVLD_SELF_Version.Applications.LocalDrivingLicense
{
    partial class ctrlDrivingLicenseApplicationInfo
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbDrivingApplicationInfo = new System.Windows.Forms.GroupBox();
            this.lblPassedTests = new System.Windows.Forms.Label();
            this.lblAppliedForLicense = new System.Windows.Forms.Label();
            this.lblDLAppID = new System.Windows.Forms.Label();
            this.llLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.numberofTests = new System.Windows.Forms.Label();
            this.LicenseclassesType = new System.Windows.Forms.Label();
            this.DLID = new System.Windows.Forms.Label();
            this.ctrlApplicationBasicInfo1 = new DVLD_SELF_Version.Applications.Controls.ctrlApplicationBasicInfo();
            this.gbDrivingApplicationInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbDrivingApplicationInfo
            // 
            this.gbDrivingApplicationInfo.Controls.Add(this.lblPassedTests);
            this.gbDrivingApplicationInfo.Controls.Add(this.lblAppliedForLicense);
            this.gbDrivingApplicationInfo.Controls.Add(this.lblDLAppID);
            this.gbDrivingApplicationInfo.Controls.Add(this.llLicenseInfo);
            this.gbDrivingApplicationInfo.Controls.Add(this.numberofTests);
            this.gbDrivingApplicationInfo.Controls.Add(this.LicenseclassesType);
            this.gbDrivingApplicationInfo.Controls.Add(this.DLID);
            this.gbDrivingApplicationInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDrivingApplicationInfo.Location = new System.Drawing.Point(16, 12);
            this.gbDrivingApplicationInfo.Name = "gbDrivingApplicationInfo";
            this.gbDrivingApplicationInfo.Size = new System.Drawing.Size(854, 181);
            this.gbDrivingApplicationInfo.TabIndex = 0;
            this.gbDrivingApplicationInfo.TabStop = false;
            this.gbDrivingApplicationInfo.Text = "Driving License Application Info";
            // 
            // lblPassedTests
            // 
            this.lblPassedTests.AutoSize = true;
            this.lblPassedTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassedTests.Location = new System.Drawing.Point(548, 126);
            this.lblPassedTests.Name = "lblPassedTests";
            this.lblPassedTests.Size = new System.Drawing.Size(44, 20);
            this.lblPassedTests.TabIndex = 6;
            this.lblPassedTests.Text = "[???]";
            // 
            // lblAppliedForLicense
            // 
            this.lblAppliedForLicense.AutoSize = true;
            this.lblAppliedForLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppliedForLicense.Location = new System.Drawing.Point(548, 53);
            this.lblAppliedForLicense.Name = "lblAppliedForLicense";
            this.lblAppliedForLicense.Size = new System.Drawing.Size(44, 20);
            this.lblAppliedForLicense.TabIndex = 5;
            this.lblAppliedForLicense.Text = "[???]";
            // 
            // lblDLAppID
            // 
            this.lblDLAppID.AutoSize = true;
            this.lblDLAppID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDLAppID.Location = new System.Drawing.Point(205, 53);
            this.lblDLAppID.Name = "lblDLAppID";
            this.lblDLAppID.Size = new System.Drawing.Size(44, 20);
            this.lblDLAppID.TabIndex = 4;
            this.lblDLAppID.Text = "[???]";
            // 
            // llLicenseInfo
            // 
            this.llLicenseInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llLicenseInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.llLicenseInfo.Location = new System.Drawing.Point(61, 126);
            this.llLicenseInfo.Name = "llLicenseInfo";
            this.llLicenseInfo.Size = new System.Drawing.Size(190, 42);
            this.llLicenseInfo.TabIndex = 3;
            this.llLicenseInfo.TabStop = true;
            this.llLicenseInfo.Text = "ShowLicenseInfo";
            this.llLicenseInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.llLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llLicenseInfo_LinkClicked);
            // 
            // numberofTests
            // 
            this.numberofTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numberofTests.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.numberofTests.Location = new System.Drawing.Point(334, 108);
            this.numberofTests.Name = "numberofTests";
            this.numberofTests.Size = new System.Drawing.Size(198, 51);
            this.numberofTests.TabIndex = 2;
            this.numberofTests.Text = "Passed Tests:";
            this.numberofTests.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LicenseclassesType
            // 
            this.LicenseclassesType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LicenseclassesType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LicenseclassesType.Location = new System.Drawing.Point(334, 37);
            this.LicenseclassesType.Name = "LicenseclassesType";
            this.LicenseclassesType.Size = new System.Drawing.Size(220, 52);
            this.LicenseclassesType.TabIndex = 1;
            this.LicenseclassesType.Text = "AppliedForLicense:";
            this.LicenseclassesType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DLID
            // 
            this.DLID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DLID.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.DLID.Location = new System.Drawing.Point(57, 44);
            this.DLID.Name = "DLID";
            this.DLID.Size = new System.Drawing.Size(142, 39);
            this.DLID.TabIndex = 0;
            this.DLID.Text = "D.LApp ID:";
            this.DLID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ctrlApplicationBasicInfo1
            // 
            this.ctrlApplicationBasicInfo1.Location = new System.Drawing.Point(2, 193);
            this.ctrlApplicationBasicInfo1.Name = "ctrlApplicationBasicInfo1";
            this.ctrlApplicationBasicInfo1.Size = new System.Drawing.Size(884, 283);
            this.ctrlApplicationBasicInfo1.TabIndex = 1;
            // 
            // ctrlDrivingLicenseApplicationInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ctrlApplicationBasicInfo1);
            this.Controls.Add(this.gbDrivingApplicationInfo);
            this.Name = "ctrlDrivingLicenseApplicationInfo";
            this.Size = new System.Drawing.Size(889, 480);
            this.gbDrivingApplicationInfo.ResumeLayout(false);
            this.gbDrivingApplicationInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDrivingApplicationInfo;
        private System.Windows.Forms.Label DLID;
        private System.Windows.Forms.LinkLabel llLicenseInfo;
        private System.Windows.Forms.Label numberofTests;
        private System.Windows.Forms.Label LicenseclassesType;
        private Controls.ctrlApplicationBasicInfo ctrlApplicationBasicInfo1;
        private System.Windows.Forms.Label lblPassedTests;
        private System.Windows.Forms.Label lblAppliedForLicense;
        private System.Windows.Forms.Label lblDLAppID;
    }
}
