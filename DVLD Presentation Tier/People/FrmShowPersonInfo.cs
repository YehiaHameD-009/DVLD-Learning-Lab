using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_SELF_Version.People
{
    public partial class FrmShowPersonInfo : Form
    {
        public FrmShowPersonInfo(int personID)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(personID);
        }


        public FrmShowPersonInfo(string NationalNo)
        {
            InitializeComponent();
            ctrlPersonCard1.LoadPersonInfo(NationalNo);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
