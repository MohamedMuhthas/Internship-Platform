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
    public partial class btnBrowse : Form
    {
        public btnBrowse()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                string fullName, emailAdd, cv;
                int age, phoneNo;
                fullName = txtFullNameFrm7.Text;
                age = Convert.ToInt32(txtAgeFrm7.Text);
                emailAdd = txtEmailAddFrm7.Text;
                phoneNo = Convert.ToInt32(txtPhoneNumFrm7.Text);
                cv = txtFilePath.Text;
                if (fullName != "" && age.ToString() != "" && emailAdd != "" && phoneNo.ToString() != "" && cv != "")
                {
                    MessageBox.Show("Your Details Successfully Submitted.", "ABC Company", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Enter all Filels ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            this.Hide();
        }

        private void btnBackfrm7_Click(object sender, EventArgs e)
        {
            Form6 jobDetailsFrm6 = new Form6();
            jobDetailsFrm6.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PDF Files |*.pdf|Word Files|*.docx|All Files|*.*";
            ofd.FileName = "CV Attachment";
            if (ofd.ShowDialog()==DialogResult.OK)
            {
                txtFilePath.Text = ofd.FileName;
            }
        }

        private void txtFullNameFrm7_Validating(object sender, CancelEventArgs e)
        {
            if (txtFullNameFrm7.Text == string.Empty)
            {
                ErrorProviderAppDetails.SetError(txtFullNameFrm7, "Enter Full Name");
            }
            else
            {
                ErrorProviderAppDetails.SetError(txtFullNameFrm7, "");
            }
        }

        private void txtAgeFrm7_Validating(object sender, CancelEventArgs e)
        {
            if (txtAgeFrm7.Text == string.Empty)
            {
                ErrorProviderAppDetails.SetError(txtAgeFrm7, "Enter Age");
            }
            else
            {
                ErrorProviderAppDetails.SetError(txtAgeFrm7, "");
            }
        }

        private void txtEmailAddFrm7_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmailAddFrm7.Text == string.Empty)
            {
                ErrorProviderAppDetails.SetError(txtEmailAddFrm7, "Enter Email Address");
            }
            else
            {
                ErrorProviderAppDetails.SetError(txtEmailAddFrm7, "");
            }
        }

        private void txtPhoneNumFrm7_Validating(object sender, CancelEventArgs e)
        {
            if (txtPhoneNumFrm7.Text == string.Empty)
            {
                ErrorProviderAppDetails.SetError(txtPhoneNumFrm7, "Enter Phone Number");
            }
            else
            {
                ErrorProviderAppDetails.SetError(txtPhoneNumFrm7, "");
            }
        }

        private void txtFilePath_Validating(object sender, CancelEventArgs e)
        {
            if (txtFilePath.Text == string.Empty)
            {
                ErrorProviderAppDetails.SetError(txtFilePath, "Enter Phone Number");
            }
            else
            {
                ErrorProviderAppDetails.SetError(txtFilePath, "");
            }
        }
    }
}
