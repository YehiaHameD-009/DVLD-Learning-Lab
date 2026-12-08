namespace DVLD_SELF_Version.Applications.ReleaseDetainLicense
{
    partial class frmListDetainedLicenses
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
            this.filterBy = new System.Windows.Forms.Label();
            this.cbfilterby = new System.Windows.Forms.ComboBox();
            this.txtfilterby = new System.Windows.Forms.TextBox();
            this.cbIsReleasd = new System.Windows.Forms.ComboBox();
            this.btnDetain = new System.Windows.Forms.Button();
            this.dgvDetainedLicenses = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.Records = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.cmsLicensesDetails = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.releaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRelease = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenses)).BeginInit();
            this.cmsLicensesDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblTitle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblTitle.Location = new System.Drawing.Point(528, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(332, 216);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Detained Licenses";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // filterBy
            // 
            this.filterBy.AutoSize = true;
            this.filterBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterBy.Location = new System.Drawing.Point(24, 276);
            this.filterBy.Name = "filterBy";
            this.filterBy.Size = new System.Drawing.Size(85, 22);
            this.filterBy.TabIndex = 1;
            this.filterBy.Text = "FilterBy:";
            // 
            // cbfilterby
            // 
            this.cbfilterby.FormattingEnabled = true;
            this.cbfilterby.Items.AddRange(new object[] {
            "None",
            "Detain ID",
            "Is Released",
            "National No.",
            "Full Name",
            "Release Application ID"});
            this.cbfilterby.Location = new System.Drawing.Point(115, 275);
            this.cbfilterby.Name = "cbfilterby";
            this.cbfilterby.Size = new System.Drawing.Size(177, 28);
            this.cbfilterby.TabIndex = 2;
            this.cbfilterby.SelectedIndexChanged += new System.EventHandler(this.cbfilterby_SelectedIndexChanged);
            // 
            // txtfilterby
            // 
            this.txtfilterby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtfilterby.Location = new System.Drawing.Point(304, 276);
            this.txtfilterby.Name = "txtfilterby";
            this.txtfilterby.Size = new System.Drawing.Size(202, 26);
            this.txtfilterby.TabIndex = 3;
            this.txtfilterby.TextChanged += new System.EventHandler(this.txtfilterby_TextChanged);
            this.txtfilterby.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtfilterby_KeyPress);
            // 
            // cbIsReleasd
            // 
            this.cbIsReleasd.FormattingEnabled = true;
            this.cbIsReleasd.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cbIsReleasd.Location = new System.Drawing.Point(304, 275);
            this.cbIsReleasd.Name = "cbIsReleasd";
            this.cbIsReleasd.Size = new System.Drawing.Size(121, 28);
            this.cbIsReleasd.TabIndex = 4;
            this.cbIsReleasd.SelectedIndexChanged += new System.EventHandler(this.cbIsReleasd_SelectedIndexChanged);
            // 
            // btnDetain
            // 
            this.btnDetain.Location = new System.Drawing.Point(1176, 253);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(89, 73);
            this.btnDetain.TabIndex = 6;
            this.btnDetain.UseVisualStyleBackColor = true;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            // 
            // dgvDetainedLicenses
            // 
            this.dgvDetainedLicenses.AllowUserToAddRows = false;
            this.dgvDetainedLicenses.AllowUserToDeleteRows = false;
            this.dgvDetainedLicenses.AllowUserToResizeColumns = false;
            this.dgvDetainedLicenses.AllowUserToResizeRows = false;
            this.dgvDetainedLicenses.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvDetainedLicenses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetainedLicenses.ContextMenuStrip = this.cmsLicensesDetails;
            this.dgvDetainedLicenses.Location = new System.Drawing.Point(12, 339);
            this.dgvDetainedLicenses.Name = "dgvDetainedLicenses";
            this.dgvDetainedLicenses.ReadOnly = true;
            this.dgvDetainedLicenses.RowHeadersWidth = 62;
            this.dgvDetainedLicenses.RowTemplate.Height = 28;
            this.dgvDetainedLicenses.Size = new System.Drawing.Size(1255, 327);
            this.dgvDetainedLicenses.TabIndex = 7;
            // 
            // btnClose
            // 
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1156, 679);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(108, 52);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Records
            // 
            this.Records.AutoSize = true;
            this.Records.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Records.Location = new System.Drawing.Point(24, 698);
            this.Records.Name = "Records";
            this.Records.Size = new System.Drawing.Size(91, 20);
            this.Records.TabIndex = 9;
            this.Records.Text = "#Records:";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Location = new System.Drawing.Point(115, 698);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(45, 20);
            this.lblRecordsCount.TabIndex = 10;
            this.lblRecordsCount.Text = "????";
            // 
            // cmsLicensesDetails
            // 
            this.cmsLicensesDetails.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsLicensesDetails.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showToolStripMenuItem,
            this.showLicenseDetailsToolStripMenuItem,
            this.showPersonLicenseHistoryToolStripMenuItem,
            this.toolStripMenuItem1,
            this.releaseToolStripMenuItem});
            this.cmsLicensesDetails.Name = "cmsLicensesDetails";
            this.cmsLicensesDetails.Size = new System.Drawing.Size(310, 138);
            this.cmsLicensesDetails.Opening += new System.ComponentModel.CancelEventHandler(this.cmsLicensesDetails_Opening);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(309, 32);
            this.showToolStripMenuItem.Text = "Show Person Details";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // showLicenseDetailsToolStripMenuItem
            // 
            this.showLicenseDetailsToolStripMenuItem.Name = "showLicenseDetailsToolStripMenuItem";
            this.showLicenseDetailsToolStripMenuItem.Size = new System.Drawing.Size(309, 32);
            this.showLicenseDetailsToolStripMenuItem.Text = "Show License Details";
            this.showLicenseDetailsToolStripMenuItem.Click += new System.EventHandler(this.showLicenseDetailsToolStripMenuItem_Click);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            this.showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            this.showPersonLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(309, 32);
            this.showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            this.showPersonLicenseHistoryToolStripMenuItem.Click += new System.EventHandler(this.showPersonLicenseHistoryToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(306, 6);
            // 
            // releaseToolStripMenuItem
            // 
            this.releaseToolStripMenuItem.Name = "releaseToolStripMenuItem";
            this.releaseToolStripMenuItem.Size = new System.Drawing.Size(309, 32);
            this.releaseToolStripMenuItem.Text = "Release Detained License";
            this.releaseToolStripMenuItem.Click += new System.EventHandler(this.releaseToolStripMenuItem_Click);
            // 
            // btnRelease
            // 
            this.btnRelease.Location = new System.Drawing.Point(1065, 253);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(89, 73);
            this.btnRelease.TabIndex = 5;
            this.btnRelease.UseVisualStyleBackColor = true;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // frmListDetainedLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1293, 758);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.Records);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvDetainedLicenses);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.cbIsReleasd);
            this.Controls.Add(this.txtfilterby);
            this.Controls.Add(this.cbfilterby);
            this.Controls.Add(this.filterBy);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmListDetainedLicenses";
            this.Text = "frmListDetainedLicenses";
            this.Load += new System.EventHandler(this.frmListDetainedLicenses_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetainedLicenses)).EndInit();
            this.cmsLicensesDetails.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label filterBy;
        private System.Windows.Forms.ComboBox cbfilterby;
        private System.Windows.Forms.TextBox txtfilterby;
        private System.Windows.Forms.ComboBox cbIsReleasd;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.DataGridView dgvDetainedLicenses;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label Records;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ContextMenuStrip cmsLicensesDetails;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem releaseToolStripMenuItem;
        private System.Windows.Forms.Button btnRelease;
    }
}