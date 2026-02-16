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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void btnArrow_Click(object sender, EventArgs e)
        {
            if (CBUser.SelectedItem.ToString() == "Student")
            {
                Form1 loginfrm1 = new Form1();
                loginfrm1.Show();
            }
            else
            {
                Form10 adminFrm10 = new Form10();
                adminFrm10.Show();
            }
            this.Hide();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            CBUser.Items.Add("Admin");
            CBUser.Items.Add("Student");
        }
    }
}
