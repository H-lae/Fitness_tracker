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
    public partial class Cus_Home : Form
    {
        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        public Cus_Home()
        {
            InitializeComponent();
        }

        private void Cus_Home_Load(object sender, EventArgs e)
        {

            lblDisplay.Text = "Welcome  "+" "+user_Login.fName +" "+user_Login.lName;
            lblSub.Text = "Stay active, set your goals, and track your progress!";
        }

        private void mnuSetGoals_Click(object sender, EventArgs e)
        {
            Set_Goals sg = new Set_Goals();
            sg.ShowDialog();
        }

        private void mnuProfile_Click(object sender, EventArgs e)
        {
            update_user uu = new update_user();
            uu.ShowDialog();
        }

        private void mnuRemove_Click(object sender, EventArgs e)
        {
            int UserID = user_Login.UID;
            int data=uds.Remove_Account(UserID);
            if(data>0)
            {
                MessageBox.Show("Remove Account Success", "User Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }

        }

        private void mnuProgress_Click(object sender, EventArgs e)
        {
            Apply_ACTIVITY aa = new Apply_ACTIVITY();
            aa.ShowDialog();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            report r = new report();
            r.ShowDialog();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
