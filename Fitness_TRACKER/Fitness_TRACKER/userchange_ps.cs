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
    public partial class userchange_ps : Form
    {
        public userchange_ps()
        {
            InitializeComponent();
        }

        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        DataTable dt = new DataTable();

        private void btnuchange_Click(object sender, EventArgs e)
        {
            string oldpassword, newpassword;
            oldpassword = txtuoldpws.Text;
            newpassword = txtunewpws.Text;
            dt = uds.Check_UserPassword(oldpassword);
            if (dt.Rows.Count > 0)
            {
                int UID = user_Login.UID;
                int data = uds.Update_password(newpassword,UID);
                if (data > 0)
                {
                    MessageBox.Show("Successfully Changed Password!");
                    this.Close();
                    user_Login ul = new user_Login();
                    ul.Show();
                }
            }
        }

        private void btnuclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
