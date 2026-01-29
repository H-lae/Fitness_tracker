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
    public partial class Exercise : Form
    {
        dsfitness_trackerTableAdapters.ActivityTableAdapter ads = new dsfitness_trackerTableAdapters.ActivityTableAdapter();
        public Exercise()
        {
            InitializeComponent();
        }

        private void Exercise_Load(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtExercise.Text = "";
            txtMetric1.Text = "";
            txtMetric2.Text = "";
            txtMetric3.Text = "";
            txtExercise.Focus();
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtExercise.Text == "")
            {
                MessageBox.Show("Pls Enter Activity", "Exercise", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if(txtMetric1.Text=="")
            {
                MessageBox.Show("Pls Enter Metric1", "Exercise", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtMetric2.Text == "")
            {
                MessageBox.Show("Pls Enter Metric2", "Exercise", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if(txtMetric3.Text=="")
            {
                MessageBox.Show("Pls Enter Metric3", "Exercise", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                clsActivity a = new clsActivity();
                a.ACTIVITYNAME = txtExercise.Text;
                a.METRIC1 = txtMetric1.Text;
                a.METRIC2 = txtMetric2.Text;
                a.METRIC3 = txtMetric3.Text;
                a.DESCRIPTION = txtDescription.Text;
                int data = ads.Insert(a.ACTIVITYNAME, a.METRIC1, a.METRIC2, a.METRIC3, a.DESCRIPTION);
                if (data >= 0)
                {
                    MessageBox.Show("Successfully assigned an activity", "Goals Entry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
