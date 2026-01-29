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
    public partial class Admin_Home : Form
    {
        public Admin_Home()
        {
            InitializeComponent();
        }

        private void mnuReport_Click(object sender, EventArgs e)
        {
            Report_Users ru = new Report_Users();
            ru.ShowDialog();
        }

        private void mnuActivity_Click(object sender, EventArgs e)
        {
            Exercise ex = new Exercise();
            ex.ShowDialog();
        }

        private void Admin_Home_Load(object sender, EventArgs e)
        {

        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
