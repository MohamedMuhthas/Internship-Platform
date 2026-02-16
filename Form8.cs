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
    public partial class Form8 : Form
    {
        string regNoFrm8;
        public Form8(string regNoFrm4)
        {
            InitializeComponent();
            regNoFrm8 = regNoFrm4;
            MakePictureBoxRound(ProfileUpload);
        }
        private void MakePictureBoxRound(PictureBox picBox)
        {
            GraphicsPath path=new GraphicsPath();
            path.AddEllipse(0, 0, picBox.Width, picBox.Height);
            picBox.Region=new Region(path);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginFrm1 = new Form1();
            loginFrm1.Show();
            this.Hide();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            lblNamefrm8.Text = regNoFrm8;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog profile=new OpenFileDialog();
            profile.Title = "Upload the Profile";
            profile.Filter = "JPG Files|*.jpg|JPEG Files|*.jpeg";
            if (profile.ShowDialog()==DialogResult.OK)
            {
                ProfileUpload.Image=new Bitmap(profile.FileName);
            }
        }
    }
}
