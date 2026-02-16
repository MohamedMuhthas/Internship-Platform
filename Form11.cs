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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conView = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\UOV SUBJECTS\2 Year 1 Sem\TICT 2134 -Advanced Computer Programming\Project\VirtualInternshipProcessForUOV\VirtualInternshipProcessForUOV\PasswordDB.mdf"";Integrated Security=True");
            try
            {
                conView.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM StdDetails", conView);
                cmd.CommandType = CommandType.Text;
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dtStd = new DataTable();
                dtStd.Load(reader);
                DataViewStdDetails.DataSource = dtStd;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conView.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string email, Password,regNo;
            regNo =txtSearchRegNo.Text;
            email=txtUpdateEmail.Text;
            Password=txtUpdatePassword.Text;

            SqlConnection conUpdate = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\UOV SUBJECTS\2 Year 1 Sem\TICT 2134 -Advanced Computer Programming\Project\VirtualInternshipProcessForUOV\VirtualInternshipProcessForUOV\PasswordDB.mdf"";Integrated Security=True");
            if (email != "" && Password != "" && regNo!="")
            {
                try
                {
                    conUpdate.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE StdDetails SET EmailAddress=@emailAdd,Password=@password WHERE RegNo=@RegNo", conUpdate);
                    cmd.Parameters.AddWithValue("@RegNo", regNo);
                    cmd.Parameters.AddWithValue("@emailAdd",email);
                    cmd.Parameters.AddWithValue("@password",Password);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Successfully Updated");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                { conUpdate.Close(); }
            }
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearchRegNo.Text != "")
            {
                string searchRegno=txtSearchRegNo.Text;
                SqlConnection conSearch = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\UOV SUBJECTS\2 Year 1 Sem\TICT 2134 -Advanced Computer Programming\Project\VirtualInternshipProcessForUOV\VirtualInternshipProcessForUOV\PasswordDB.mdf"";Integrated Security=True");
                try
                {
                    conSearch.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM StdDetails WHERE RegNo=@SearchRegNo", conSearch);
                    cmd.Parameters.AddWithValue("@SearchRegNo", searchRegno);
                    cmd.CommandType = CommandType.Text;

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        txtUpdateEmail.Text = reader.GetValue(3).ToString();
                        txtUpdatePassword.Text = reader.GetValue(5).ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conSearch.Close();
                }
            }
        }

        private void btnDeleteRegNo_Click(object sender, EventArgs e)
        {
            if (txtDeleteRegNo.Text!="")
            {
                string deleteRegNo=txtDeleteRegNo.Text;
                SqlConnection conDelete = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\UOV SUBJECTS\2 Year 1 Sem\TICT 2134 -Advanced Computer Programming\Project\VirtualInternshipProcessForUOV\VirtualInternshipProcessForUOV\PasswordDB.mdf"";Integrated Security=True");
                try
                {
                    conDelete.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM StdDetails WHERE RegNo=@RegNo", conDelete);
                    cmd.Parameters.AddWithValue("@RegNo",deleteRegNo);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Successfully Deleted");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conDelete.Close();
                }
            }
        }
    }
}
