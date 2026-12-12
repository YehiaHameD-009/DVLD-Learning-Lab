using DVLD_Business_Tier;
using DVLD_SELF_Version.Licenses;
using DVLD_SELF_Version.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.Driver
{
    public partial class frmListDrivers : Form
    {
        private DataTable _dtAllDrivers;
        public frmListDrivers()
        {            
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                title.Image = IconHelper.Load("Driver_License_Services.svg", 150);
                btnClose.Image = IconHelper.Load("Close_Button.svg", 25);
                showPersonDetailsToolStripMenuItem.Image = IconHelper.Load("Show_Person_Details.svg", 25);
                showToolStripMenuItem.Image = IconHelper.Load("Show_Person_License_History.svg", 25);
            }
                
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _dtAllDrivers = clsDriver.GetAllDrivers();
            dgvAllDrivers.DataSource = _dtAllDrivers;
            lblRecordsCount.Text = dgvAllDrivers.Rows.Count.ToString();
            if (dgvAllDrivers.Rows.Count > 0) 
            {
                dgvAllDrivers.Columns[0].HeaderText = "Driver ID";
                dgvAllDrivers.Columns[0].Width = 60;

                dgvAllDrivers.Columns[1].HeaderText = "Person ID";
                dgvAllDrivers.Columns[1].Width = 60;

                dgvAllDrivers.Columns[2].HeaderText = "National No.";
                dgvAllDrivers.Columns[2].Width = 100;

                dgvAllDrivers.Columns[3].HeaderText = "Full Name";
                dgvAllDrivers.Columns[3].Width = 210;

                dgvAllDrivers.Columns[4].HeaderText = "Date";
                dgvAllDrivers.Columns[4].Width = 110;

                dgvAllDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvAllDrivers.Columns[5].Width = 80;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Visible = (cbFilterBy.Text != "None");

            if (cbFilterBy.Text == "None") 
            {
                txtFilterBy.Enabled = false;
            }
            else
            {
                txtFilterBy.Enabled = true;
            }

            txtFilterBy.Text = "";
            txtFilterBy.Focus();
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            string FilterValue = "";

            switch(cbFilterBy.Text) 
            {
                case "Driver ID":
                    FilterValue = "DriverID";
                    break;

                case "Person ID":
                    FilterValue = "PersonID";
                    break;

                case "National No.":
                    FilterValue = "NationalNo";
                    break;


                case "Full Name":
                    FilterValue = "FullName";
                    break;

                default:
                    FilterValue = "None";
                    break;
            }

            if (txtFilterBy.Text.Trim() == "" || FilterValue == "None")  
            {
                _dtAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvAllDrivers.Rows.Count.ToString();
                return;
            }

            if (FilterValue != "FullName" && FilterValue != "NationalNo") 
            {
                //numbers
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterValue, txtFilterBy.Text.Trim());
            }
            else
            {
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterValue, txtFilterBy.Text.Trim());
            }

            lblRecordsCount.Text = dgvAllDrivers.Rows.Count.ToString();
        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Driver ID" || cbFilterBy.Text == "Person ID") 
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvAllDrivers.CurrentRow.Cells[1].Value;
            FrmShowPersonInfo frm = new FrmShowPersonInfo(PersonID);
            frm.ShowDialog();

        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvAllDrivers.CurrentRow.Cells[1].Value;
            frmShowLicensesHistory frm = new frmShowLicensesHistory(PersonID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
