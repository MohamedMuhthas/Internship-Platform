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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            btnBrowse detailsFrm7 = new btnBrowse();
            detailsFrm7.Show();
            this.Hide();
        }

        private void btnBackfrm6_Click(object sender, EventArgs e)
        {
            Form5 jobsFrm5 = new Form5();
            jobsFrm5.Show();
            this.Hide();
        }
    }
}
