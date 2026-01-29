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
    public partial class Fitness_Home : Form
    {
        public Fitness_Home()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lnktlogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        private void lnktreg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        private void lnkuserloginlink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            user_Login ul = new user_Login();
            ul.Show();
            this.Hide();
        }

        private void lnkuserlogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            user_Register UserReg = new user_Register();
            UserReg.Show();
            this.Hide();
        }
    }
}
