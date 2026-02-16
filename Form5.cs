using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirtualInternshipProcessForUOV
{
    public partial class Form5 : Form
    {
        string regNofrm5;
        public Form5()
        {
            InitializeComponent();
        }

        private void btnDetailsSE_Click(object sender, EventArgs e)
        {
            Form6 jobsDetailsFrm6 = new Form6();
            jobsDetailsFrm6.Show();
            this.Hide();
        }

        private void btnBackfrm5_Click(object sender, EventArgs e)
        {
            Form4 companyFrm4 = new Form4(regNofrm5);
            companyFrm4.Show();
        }

    }
}
