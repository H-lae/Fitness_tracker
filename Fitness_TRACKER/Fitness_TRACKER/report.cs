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
    public partial class report : Form
    {
        dsfitness_trackerTableAdapters.View_UserActivityHistoryTableAdapter vds = new dsfitness_trackerTableAdapters.View_UserActivityHistoryTableAdapter();
        dsfitness_trackerTableAdapters.GoalsTableAdapter gds = new dsfitness_trackerTableAdapters.GoalsTableAdapter();
        dsfitness_trackerTableAdapters.Apply_ActivityTableAdapter aads = new dsfitness_trackerTableAdapters.Apply_ActivityTableAdapter();
        public report()
        {
            InitializeComponent();
        }
        private DataTable createDataTable(DataTable dt)
        {
            // Create a new DataTable for display
            DataTable table = new DataTable();

            // Define columns (optional if you just reuse dt directly)
            table.Columns.Add("ApplyActivity_ID", typeof(string));
            table.Columns.Add("Apply_Date", typeof(DateTime));
            table.Columns.Add("ActivityName", typeof(string));
            table.Columns.Add("Metric1", typeof(string));
            table.Columns.Add("A_Metric1", typeof(int));
            table.Columns.Add("Metric2", typeof(string));
            table.Columns.Add("A_Metric2", typeof(int));
            table.Columns.Add("Metric3", typeof(string));
            table.Columns.Add("A_Metric3", typeof(int));
            table.Columns.Add("Unit_Calories", typeof(int));
            table.Columns.Add("Total_Calories", typeof(int));

            // Copy rows from dt to table
            foreach (DataRow row in dt.Rows)
            {
                table.Rows.Add(
                    row["ApplyActivity_ID"],
                    row["Apply_Date"],
                    row["ActivityName"],
                    row["Metric1"],
                    row["A_Metric1"],
                    row["Metric2"],
                    row["A_Metric2"],
                    row["Metric3"],
                    row["A_Metric3"],
                    row["Unit_Calories"],
                    row["Total_Calories"]
                );
            }

            return table;
        }
        private void dgvDisplay_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void report_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = vds.Check_Activity_History(user_Login.UID);
            DataTable table = createDataTable(dt);

            // Bind to DataGridView
            dgvDisplay.DataSource = table;

            // Optional: Auto-size columns for readability
            dgvDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
            private void LoadUserReport()
        { 

        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();
           // dt1 = gds.checkLatestbyID(user_Login.UID);
            int LatestGoal = 0; // default value in case there’s no record

            if (dt1 != null && dt1.Rows.Count > 0)
            {
                // Assuming your SQL query returns a column named "TotalCalories"
                LatestGoal = Convert.ToInt32(dt1.Rows[0]["TotalCalories"]);
            }
            else
            {
                MessageBox.Show("No goal record found for this user.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Latest Activity Calories
            DataTable dt2 = new DataTable();
           // dt2 = aads.checkLatestbyID(user_Login.UID);   // From ApplyActivity table

            int LatestActivityCal = 0;

            if (dt2 != null && dt2.Rows.Count > 0)
            {
                LatestActivityCal = Convert.ToInt32(dt2.Rows[0]["TotalCalories"]);
            }
            else
            {
                MessageBox.Show("No activity record found for this user.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            //  Compare and show result
            if (LatestActivityCal >= LatestGoal && LatestGoal > 0)
            {
                MessageBox.Show(" Goal Achieved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Keep going! You haven't reached your goal yet.", "Motivation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Cus_Home ch = new Cus_Home();
            this.Close();
            ch.ShowDialog();
        }
    }
}

       

        

    


