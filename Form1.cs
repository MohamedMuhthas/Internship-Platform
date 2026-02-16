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
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace VirtualInternshipProcessForUOV
{
    public partial class Form1 : Form
    {
        string regNofrm1,passwordfrm1;
        public Form1()
        {
            InitializeComponent();
            MakePictureBoxRound(PictureBoxFrm1);
        }
        private void MakePictureBoxRound(PictureBox picBox)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, picBox.Width, picBox.Height);
            picBox.Region = new Region(path);
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            Form2 loginFrm2 = new Form2();
            loginFrm2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        string connctionStringDB = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\UOV SUBJECTS\\2 Year 1 Sem\\TICT 2134 -Advanced Computer Programming\\Project\\VirtualInternshipProcessForUOV\\VirtualInternshipProcessForUOV\\PasswordDB.mdf\";Integrated Security=True";
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            regNofrm1=txtRegNo.Text;
            passwordfrm1=txtPassword.Text;
            if (regNofrm1 == "" && passwordfrm1=="")
            {
                MessageBox.Show("Username or Password Incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            using (SqlConnection con = new SqlConnection(connctionStringDB))
            {
                try
                {
                    con.Open();
                    string Query = "SELECT * FROM StdDetails WHERE RegNo=@RegNo AND Password=@Password";
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.Parameters.AddWithValue("@RegNo", regNofrm1);
                        cmd.Parameters.AddWithValue("@Password", passwordfrm1);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            Form4 companyFrm4 = new Form4(regNofrm1);
                            companyFrm4.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
            this.Hide();    
        }
    }
}
