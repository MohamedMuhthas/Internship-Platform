using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirtualInternshipProcessForUOV
{
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }
        string conAdmin = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\UOV SUBJECTS\\2 Year 1 Sem\\TICT 2134 -Advanced Computer Programming\\Project\\VirtualInternshipProcessForUOV\\VirtualInternshipProcessForUOV\\PasswordDB.mdf\";Integrated Security=True";
        private void btnLoginAdmin_Click(object sender, EventArgs e)
        {
            string uname=txtUName.Text;
            string password=txtPasswordAdmin.Text;
            
            if (uname == "" && password == "")
            {
                MessageBox.Show("Fill the Fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            using (SqlConnection con = new SqlConnection(conAdmin))
            {
                con.Open();
                string Query = "SELECT * FROM AdminDetails WHERE Admin=@Admin AND Password=@Password";
                using (SqlCommand cmd = new SqlCommand(Query, con))
                {
                    cmd.Parameters.AddWithValue("@Admin", uname);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        Form11 stdDetailsFrm11 = new Form11();
                        stdDetailsFrm11.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            this.Hide();
        }
    }
}
