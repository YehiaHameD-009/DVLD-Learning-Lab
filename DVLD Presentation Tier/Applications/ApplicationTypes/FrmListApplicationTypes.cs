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

namespace DVLD_SELF_Version.Applications.ApplicationTypes
{
    public partial class FrmListApplicationTypes : Form
    {
        private  DataTable _dtAllApplicationTypes; 
        public FrmListApplicationTypes()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                lblTitle.Image = IconHelper.Load("Manage_Application_Types.svg", 150);
                btnclose.Image = IconHelper.Load("Close_Button.svg", 20);
                editApplicationTypeToolStripMenuItem.Image = IconHelper.Load("Edit_Application_Types.svg", 25);
            }
                
        }

        private void FrmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtAllApplicationTypes;
            lblRecordsCount.Text = dgvApplicationTypes.Rows.Count.ToString();          
            
                dgvApplicationTypes.Columns[0].HeaderText = "ID";
                dgvApplicationTypes.Columns[0].Width = 105;

                dgvApplicationTypes.Columns[1].HeaderText = "Title";
                dgvApplicationTypes.Columns[1].Width = 230;

                dgvApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvApplicationTypes.Columns[2].Width = 105;            
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEditApplicationTypes frm = new FrmEditApplicationTypes((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmListApplicationTypes_Load(null, null);
        }
    }
}
