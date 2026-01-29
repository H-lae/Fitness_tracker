using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fitness_TRACKER
{
    public partial class update_user : Form
    {
        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        public update_user()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void update_user_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            int UserID = user_Login.UID;
            dt = uds.Check_UserData(UserID);
            if(dt.Rows.Count>0)
            {
                txtFirst.Text = dt.Rows[0][1].ToString();
                txtLast.Text = dt.Rows[0][2].ToString();
                txtUser.Text = dt.Rows[0][3].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtWeight.Text = dt.Rows[0]["Weight"].ToString();
                txtHeight.Text = dt.Rows[0]["Height"].ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string First_Name, Last_Name, User_Name, Password, Email;
            int Weight, Height;
            int UserID = user_Login.UID;
            First_Name = txtFirst.Text;
            Last_Name = txtLast.Text;
            User_Name = txtUser.Text;
            Password = txtPass.Text;
            Email = txtEmail.Text;
            Weight = Convert.ToInt32(txtWeight.Text);
            Height = Convert.ToInt32(txtHeight.Text);
            int data=uds.Update_User(First_Name, Last_Name, User_Name, Password, Email, Weight, Height, UserID);
            if(data>0)
            {
                MessageBox.Show("Update User Success", "Update User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }    
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
