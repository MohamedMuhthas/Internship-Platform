using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirtualInternshipProcessForUOV
{
    public partial class Form4 : Form
    {
        string regNoFrm4;
        public Form4(string RegNofrm2)
        {
            regNoFrm4 = RegNofrm2;
            InitializeComponent();
        }

        private void btnVisitABC_Click(object sender, EventArgs e)
        {
            Form5 jobsFrm5 = new Form5();
            jobsFrm5.Show();
            this.Hide();
        }

        private void btnBackfrm4_Click(object sender, EventArgs e)
        {
            Form1 loginFrm1 = new Form1();
            loginFrm1.Show();
            this.Close();
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            lblName.Text = regNoFrm4;
        }

        private void btnProfileFrm8_Click(object sender, EventArgs e)
        {
            Form8 profileFrm8 = new Form8(regNoFrm4);
            profileFrm8.Show();
        }

    }
}
