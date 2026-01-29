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
    public partial class Set_Goals : Form
    {
        dsfitness_trackerTableAdapters.GoalsTableAdapter sgds = new dsfitness_trackerTableAdapters.GoalsTableAdapter();
        public Set_Goals()
        {
            InitializeComponent();
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (txtCalories.Text == "")
            {
                MessageBox.Show("Pls Enter Target Calories", "Goals Entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                clsGoals g = new clsGoals();
                g.Start_Date = dtpStartDate.Value;
                g.End_Date = dtpEndDate.Value;
                string Status = "Accept";
                g.Target_Cal = Convert.ToInt32(txtCalories.Text);
                int data = sgds.Save_Goals(user_Login.UID, g.Start_Date.ToString(), g.End_Date.ToString(), g.Target_Cal, Status);
                if (data >= 0)
                {
                    MessageBox.Show("SetGoals Success", "Goals Entry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private void Set_Goals_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
