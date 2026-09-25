using System;
using DVLD_SELF_Version.Login;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_SELF_Version.People.Controls;
using DVLD_SELF_Version.People;


namespace DVLD_SELF_Version
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmAddUpdatePerson());
        }
    }
}
