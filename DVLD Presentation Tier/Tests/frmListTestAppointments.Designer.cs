namespace DVLD_SELF_Version.Tests
{
    partial class frmListTestAppointments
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
            this.pbTestTypes = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnAddApointment = new System.Windows.Forms.Button();
            this.dgvAppointmentsList = new System.Windows.Forms.DataGridView();
            this.cmsEdit = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.EdittoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.TakeTesttoolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.Records = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.ctrlDrivingLicenseApplicationInfo1 = new DVLD_SELF_Version.Applications.LocalDrivingLicense.ctrlDrivingLicenseApplicationInfo();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentsList)).BeginInit();
            this.cmsEdit.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbTestTypes
            // 
            this.pbTestTypes.Image = global::DVLD_SELF_Version.Properties.Resources.Vision_Test_;
            this.pbTestTypes.Location = new System.Drawing.Point(333, 6);
            this.pbTestTypes.Name = "pbTestTypes";
            this.pbTestTypes.Size = new System.Drawing.Size(216, 162);
            this.pbTestTypes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestTypes.TabIndex = 1;
            this.pbTestTypes.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblTitle.Location = new System.Drawing.Point(277, 178);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 29);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Vision Test Appointments";
            // 
            // btnAddApointment
            // 
            this.btnAddApointment.Location = new System.Drawing.Point(819, 706);
            this.btnAddApointment.Name = "btnAddApointment";
            this.btnAddApointment.Size = new System.Drawing.Size(62, 48);
            this.btnAddApointment.TabIndex = 3;
            this.btnAddApointment.UseVisualStyleBackColor = true;
            this.btnAddApointment.Click += new System.EventHandler(this.btnAddApointment_Click);
            // 
            // dgvAppointmentsList
            // 
            this.dgvAppointmentsList.AllowUserToAddRows = false;
            this.dgvAppointmentsList.AllowUserToDeleteRows = false;
            this.dgvAppointmentsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointmentsList.ContextMenuStrip = this.cmsEdit;
            this.dgvAppointmentsList.Location = new System.Drawing.Point(13, 772);
            this.dgvAppointmentsList.Name = "dgvAppointmentsList";
            this.dgvAppointmentsList.ReadOnly = true;
            this.dgvAppointmentsList.RowHeadersWidth = 62;
            this.dgvAppointmentsList.RowTemplate.Height = 28;
            this.dgvAppointmentsList.Size = new System.Drawing.Size(868, 210);
            this.dgvAppointmentsList.TabIndex = 4;
            this.dgvAppointmentsList.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAppointmentsList_CellMouseDown);
            // 
            // cmsEdit
            // 
            this.cmsEdit.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsEdit.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.EdittoolStripMenuItem1,
            this.TakeTesttoolStripMenuItem2});
            this.cmsEdit.Name = "cmsEdit";
            this.cmsEdit.Size = new System.Drawing.Size(241, 101);
            // 
            // EdittoolStripMenuItem1
            // 
            this.EdittoolStripMenuItem1.Name = "EdittoolStripMenuItem1";
            this.EdittoolStripMenuItem1.Size = new System.Drawing.Size(240, 32);
            this.EdittoolStripMenuItem1.Text = "Edit";
            this.EdittoolStripMenuItem1.Click += new System.EventHandler(this.EdittoolStripMenuItem1_Click);
            // 
            // TakeTesttoolStripMenuItem2
            // 
            this.TakeTesttoolStripMenuItem2.Name = "TakeTesttoolStripMenuItem2";
            this.TakeTesttoolStripMenuItem2.Size = new System.Drawing.Size(240, 32);
            this.TakeTesttoolStripMenuItem2.Text = "Take Test";
            this.TakeTesttoolStripMenuItem2.Click += new System.EventHandler(this.TakeTesttoolStripMenuItem2_Click);
            // 
            // btnClose
            // 
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(759, 988);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 50);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Records
            // 
            this.Records.AutoSize = true;
            this.Records.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Records.Location = new System.Drawing.Point(18, 1002);
            this.Records.Name = "Records";
            this.Records.Size = new System.Drawing.Size(96, 20);
            this.Records.TabIndex = 6;
            this.Records.Text = "# Records:";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Location = new System.Drawing.Point(133, 1002);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 7;
            this.lblRecordsCount.Text = "??";
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            this.ctrlDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(13, 223);
            this.ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            this.ctrlDrivingLicenseApplicationInfo1.Size = new System.Drawing.Size(889, 480);
            this.ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // frmListTestAppointments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 1050);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.Records);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgvAppointmentsList);
            this.Controls.Add(this.btnAddApointment);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pbTestTypes);
            this.Controls.Add(this.ctrlDrivingLicenseApplicationInfo1);
            this.Name = "frmListTestAppointments";
            this.Text = "frmListTestAppointments";
            this.Load += new System.EventHandler(this.frmListTestAppointments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestTypes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentsList)).EndInit();
            this.cmsEdit.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Applications.LocalDrivingLicense.ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo1;
        private System.Windows.Forms.PictureBox pbTestTypes;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAddApointment;
        private System.Windows.Forms.DataGridView dgvAppointmentsList;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label Records;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ContextMenuStrip cmsEdit;
        private System.Windows.Forms.ToolStripMenuItem EdittoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem TakeTesttoolStripMenuItem2;
    }
}