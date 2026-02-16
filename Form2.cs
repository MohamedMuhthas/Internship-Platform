using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirtualInternshipProcessForUOV
{
    public partial class Form2 : Form
    {
        string RegNofrm2, Namefrm2, Facultyfrm2, Emailfrm2,passwordfrm2, conPasswordfrm2;

        private void txtRegNoFrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtRegNoFrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtRegNoFrm2, "Enter Registration No(Ex:2021-ICTS-XXX)");
            }
            else
            {
                ErrorProviderSignin.SetError(txtRegNoFrm2, "");
            }
        }

        private void txtNameFrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtNameFrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtNameFrm2, "Enter Your Name");
            }
            else
            {
                ErrorProviderSignin.SetError(txtNameFrm2, "");
            }
        }

        private void txtEmailFrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmailFrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtEmailFrm2, "Enter Email Address");
            }
            else
            {
                ErrorProviderSignin.SetError(txtEmailFrm2, "");
            }
        }

        private void txtPhoneNoFrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtPhoneNoFrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtPhoneNoFrm2, "Enter Phone No");
            }
            else
            {
                ErrorProviderSignin.SetError(txtPhoneNoFrm2, "");
            }
        }

        private void CBFaculty_Validating(object sender, CancelEventArgs e)
        {
            if (CBFaculty.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(CBFaculty, "Enter Faculty");
            }
            else
            {
                ErrorProviderSignin.SetError(CBFaculty, "");
            }
        }

        private void txtPasswordfrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtPasswordfrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtPasswordfrm2, "Enter Valid Password");
            }
            else
            {
                ErrorProviderSignin.SetError(txtPasswordfrm2, "");
            }
        }

        private void txtConPasswordfrm2_Validating(object sender, CancelEventArgs e)
        {
            if (txtConPasswordfrm2.Text == string.Empty)
            {
                ErrorProviderSignin.SetError(txtConPasswordfrm2, "Enter Confirm Password");
            }
            else
            {
                ErrorProviderSignin.SetError(txtConPasswordfrm2, "");
            }
        }

        int phoneNofrm2;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            CBFaculty.Items.Add("Technologies Studies");
            CBFaculty.Items.Add("Applied Science");
            CBFaculty.Items.Add("Bussiness Studies");
        }
 // 
        private void btnNext_Click_1(object sender, EventArgs e)
        {
            RegNofrm2 = txtRegNoFrm2.Text;
            Namefrm2 = txtNameFrm2.Text;
            Emailfrm2 = txtEmailFrm2.Text;
            phoneNofrm2 = Convert.ToInt32(txtPhoneNoFrm2.Text);
            Facultyfrm2 = CBFaculty.SelectedItem.ToString();
            passwordfrm2 = txtPasswordfrm2.Text;
            conPasswordfrm2 = txtConPasswordfrm2.Text;
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\UOV SUBJECTS\2 Year 1 Sem\TICT 2134 -Advanced Computer Programming\Project\VirtualInternshipProcessForUOV\VirtualInternshipProcessForUOV\PasswordDB.mdf"";Integrated Security=True");
            if (RegNofrm2 != "" && Namefrm2 != "" && Emailfrm2 != "" && phoneNofrm2.ToString() != "" && Facultyfrm2 != "" && passwordfrm2 != "" && conPasswordfrm2 != "")
            {
                try
                {
                    if (Regex.IsMatch(Emailfrm2,@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$") && Regex.IsMatch(passwordfrm2, @"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[!@#$%&]).{8,}$") && Regex.IsMatch(txtPhoneNoFrm2.Text, @"^0\d{9}$"))
                    {
                        if (passwordfrm2 == conPasswordfrm2)
                        {
                            con.Open();
                            string InsertQ = "INSERT INTO StdDetails(RegNo,Name,Faculty,EmailAddress,PhoneNumber,Password) VALUES (@RegNo,@Name,@Faculty,@EmailAddress,@PhoneNumber,@Password)";
                            SqlCommand cmd = new SqlCommand(InsertQ, con);
                            cmd.Parameters.AddWithValue("@RegNo", RegNofrm2);
                            cmd.Parameters.AddWithValue("@Name", Namefrm2);
                            cmd.Parameters.AddWithValue("@Faculty", Facultyfrm2);
                            cmd.Parameters.AddWithValue("@EmailAddress", Emailfrm2);
                            cmd.Parameters.AddWithValue("@PhoneNumber", phoneNofrm2);
                            cmd.Parameters.AddWithValue("@Password", passwordfrm2);

                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();


                            //cmd.Parameters.AddWithValue("@Password", passwordfrm2);
                            Form4 companyFrm4 = new Form4(RegNofrm2);
                            companyFrm4.Show();

                            this.Hide();
                            MessageBox.Show("Login Successfully");
                        }

                        else
                        {
                            MessageBox.Show("Password not match!", "Validation");
                        }                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid EmailAddress or Password or PhoneNo","Error");
                    }
                }
                catch (Exception er)
                {
                    MessageBox.Show(er.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            else
            {
                MessageBox.Show("Fill All Fileds","Error",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 loginFrm1 = new Form1();
            loginFrm1.Show();
            this.Hide();
        }
    }
}
