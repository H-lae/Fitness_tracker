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

    public partial class Apply_ACTIVITY : Form
    {
        dsfitness_trackerTableAdapters.Apply_ActivityTableAdapter aads = new dsfitness_trackerTableAdapters.Apply_ActivityTableAdapter();
        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        dsfitness_trackerTableAdapters.ActivityTableAdapter ads = new dsfitness_trackerTableAdapters.ActivityTableAdapter();
        dsfitness_trackerTableAdapters.GoalsTableAdapter gds = new dsfitness_trackerTableAdapters.GoalsTableAdapter();
        dsfitness_trackerTableAdapters.Apply_Activity_DetailTableAdapter aadds = new dsfitness_trackerTableAdapters.Apply_Activity_DetailTableAdapter();
      //  int User_Weight;
        int Total_ACTIVITY=0;
        decimal Unit_Calories=0;
        double Calorie_Data=0;
        int Remove_Data;
        DataTable newtable = new DataTable();
        DataRow dr;

        public Apply_ACTIVITY()
        {
            InitializeComponent();
        }

        // To create a new DataTable with activity details and display it in the DataGridView
        private void CreateDataTable()
        {
            dr = newtable.NewRow();
            newtable.Columns.Add("Activity ID").ToString();
            newtable.Columns.Add("Activity Name").ToString();
            newtable.Columns.Add("Metric1").ToString();
            newtable.Columns.Add("Metric2").ToString();
            newtable.Columns.Add("Metric3").ToString();
            newtable.Columns.Add("Calories").ToString();
            dgvDisplay.DataSource = newtable;
            dgvDisplay.Refresh();
        }


        private void AutoID()
        {
            DataTable dt = new DataTable();
            dt = aads.GetData();
            if (dt.Rows.Count == 0)
            {
                lblApActivityID.Text = "AA_001";
            }
            else
            {
                int sizerow = dt.Rows.Count - 1;
                string OldID = dt.Rows[sizerow][0].ToString();
                int NewID = Convert.ToInt32(OldID.Substring(3, 3));
                if (NewID >= 0 && NewID <= 9)
                {
                    lblApActivityID.Text = "AA_00" + (NewID + 1);
                }
                else if (NewID >= 10 && NewID <= 99)
                {
                    lblApActivityID.Text = "AA_0" + (NewID + 1);
                }
                else
                {
                    lblApActivityID.Text = "AA_" + (NewID + 1);
                }
            }
        }
        private void Apply_ACTIVITY_Load(object sender, EventArgs e)
        {
            CreateDataTable();
            DataTable dt = new DataTable();

            AutoID();
            txtMetric1.Text = "0";
            txtMetric2.Text = "0";
            txtMetric3.Text = "0";
            txtTotalCalories.Enabled = false;
            txtTotal_ACTIVITY.Enabled = false;

            //to display user info When form loaded
           
            int UserID = user_Login.UID;
            dt = uds.Check_UserData(UserID);
            if (dt.Rows.Count > 0)
            {
                txtFullName.Text = dt.Rows[0][1].ToString() + "" + dt.Rows[0][2].ToString();
                txtGender.Text = dt.Rows[0]["Gender"].ToString();
                txtweight.Text = dt.Rows[0]["Weight"].ToString();
            }

            //To display activity names in the combobox from the database

            DataTable dtt = new DataTable();
            dtt = ads.GetData();
            if (dtt.Rows.Count > 0)
            {
                for (int i = 0; i < dtt.Rows.Count; i++)
                {
                    cboActivity_name.Items.Add(dtt.Rows[i][1].ToString());
                }
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void cboActivity_name_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string Aname = cboActivity_name.SelectedItem.ToString();
            dt = ads.Check_AcTiViTy(Aname);
            if (dt.Rows.Count > 0)
            {
                lblMetric1.Text = dt.Rows[0][2].ToString();
                lblMetric2.Text = dt.Rows[0][3].ToString();
                lblMetric3.Text = dt.Rows[0][4].ToString();
            }

            DataTable dtt = new DataTable();
            int M1, M2, M3;
            M1 = Convert.ToInt32(txtMetric1.Text);
            M2 = Convert.ToInt32(txtMetric2.Text);
            M3 = Convert.ToInt32(txtMetric3.Text);
            if (cboActivity_name.SelectedIndex == 0)
            {
                int UserID = user_Login.UID;
                dtt = gds.Check_Calories(UserID);
                if (dtt.Rows.Count > 0)
                {
                    int Target_tCalories = Convert.ToInt32(dtt.Rows[0][4].ToString());

                }
            }
            else if (cboActivity_name.SelectedIndex == 1)
            {

            }
            else if (cboActivity_name.SelectedIndex == 2)
            {

            }
            else if (cboActivity_name.SelectedIndex == 3)
            {

            }
            else if (cboActivity_name.SelectedIndex == 4)
            {

            }
            else if (cboActivity_name.SelectedIndex == 5)
            {

            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable dtt = new DataTable();
            int M1, M2, M3;
            M1 = Convert.ToInt32(txtMetric1.Text);
            M2 = Convert.ToInt32(txtMetric2.Text);
            M3 = Convert.ToInt32(txtMetric3.Text);   // usually time in minutes
            int UserWeight = Convert.ToInt32(txtweight.Text); // kg

            int UserID = user_Login.UID;
            dtt = gds.Check_Calories(UserID);
            if (dtt.Rows.Count > 0)
            {
                int Target_Cal = Convert.ToInt32(dtt.Rows[0]["Total_Calories"].ToString());

                double MET = 0;      // base value for each activity
                double calories = 0; // store calculated calories for this activity

                // Activity 0 = Walking
                if (cboActivity_name.SelectedIndex == 0)
                {
                    MET = 3.5;  // light intensity
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }
                // Activity 1 = Swimming
                else if (cboActivity_name.SelectedIndex == 1)
                {
                    MET = 6.0;  // moderate swimming
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }
                // Activity 2 = Running
                else if (cboActivity_name.SelectedIndex == 2)
                {
                    MET = 8.5;  // moderate running
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }
                // Activity 3 = Cycling
                else if (cboActivity_name.SelectedIndex == 3)
                {
                    MET = 7.5;  // medium cycling
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }
                // Activity 4 = Pilates
                else if (cboActivity_name.SelectedIndex == 4)
                {
                    MET = 3.0;  // light to moderate
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }
                // Activity 5 = Jump Rope
                else if (cboActivity_name.SelectedIndex == 5)
                {
                    MET = 10.0;  // high intensity
                    calories = ((MET * 3.5 * UserWeight) / 200) * M3;
                }

                // Add current calories to total once
                Unit_Calories += Convert.ToDecimal(calories);
                txtTotalCalories.Text = Unit_Calories.ToString("0.00");
            }

            string ACTIVITY = cboActivity_name.SelectedItem.ToString();
            bool RowExit = false;
            foreach (DataGridViewRow row in dgvDisplay.Rows)
            {
                if (row.Cells[1].Value != null && row.Cells[1].Value.ToString().Equals(ACTIVITY))
                {
                    RowExit = true;
                    break;
                }
            }

            if (RowExit)
            {
                MessageBox.Show("Activity already exists. Pick a different one.");
            }
            else
            {
                DataTable dttt = ads.Check_AcTiViTy(ACTIVITY);

                DataRow dr = newtable.NewRow();
                dr["Activity ID"] = dttt.Rows[0][0];
                dr["Activity Name"] = cboActivity_name.SelectedItem.ToString();
                dr["Metric1"] = txtMetric1.Text;
                dr["Metric2"] = txtMetric2.Text;
                dr["Metric3"] = txtMetric3.Text;

                // show current activity’s calories (not total)
                dr["Calories"] = Math.Round(Convert.ToDecimal((Unit_Calories - Convert.ToDecimal(txtTotalCalories.Text)) + Convert.ToDecimal(txtTotalCalories.Text)), 2);

                // increase total activity count
                Total_ACTIVITY += 1;
                txtTotal_ACTIVITY.Text = Total_ACTIVITY.ToString();

                newtable.Rows.Add(dr);
                dgvDisplay.DataSource = newtable;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (cboActivity_name.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose an activity.", "Apply Activity", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboActivity_name.Focus();
                return;
            }

            if (dgvDisplay.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one activity.", "Apply Activity", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime ApplyActivity_Date = DateTime.Now;
            string Apply_Status = "Pending";

            // Use decimal for calories safely
            decimal totalCalories = 0;
            decimal.TryParse(txtTotalCalories.Text, out totalCalories);

            int result = aads.Insert(
                lblApActivityID.Text,
                ApplyActivity_Date,
                Convert.ToInt32(txtTotal_ACTIVITY.Text),
                Convert.ToInt32(Math.Round(totalCalories, 0)),
                user_Login.UID,
                Apply_Status
            );

            // Insert Apply Activity Details
            for (int i = 0; i < newtable.Rows.Count; i++)
            {
                int AID = Convert.ToInt32(dgvDisplay["Activity ID", i].Value);
                decimal APM1 = Convert.ToDecimal(dgvDisplay["Metric1", i].Value);
                decimal APM2 = Convert.ToDecimal(dgvDisplay["Metric2", i].Value);
                decimal APM3 = Convert.ToDecimal(dgvDisplay["Metric3", i].Value);
                decimal Cal = Convert.ToDecimal(dgvDisplay["Calories", i].Value);

                //  Fixed parameter order
                aadds.Insert(lblApActivityID.Text, AID,
                             Convert.ToInt32(APM1),
                             Convert.ToInt32(APM2),
                             Convert.ToInt32(APM3),
                             Convert.ToInt32(Math.Round(Cal, 0)));
            }

            if (result > 0)
            {
                MessageBox.Show("Apply Activity Saved Successfully", "Apply Activity Entry", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataTable GDT = gds.Check_Calories(user_Login.UID);
                if (GDT.Rows.Count > 0)
                {
                    int TargetCalories = Convert.ToInt32(GDT.Rows[0]["Total_Calories"]);
                    if (Convert.ToDecimal(txtTotalCalories.Text) >= TargetCalories)
                    {
                        MessageBox.Show("Target Achieved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //else
                    //{
                    //    MessageBox.Show("Target Not Reached Yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //}
                }
            }
        }

        private void dgvDisplay_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDisplay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Remove_Data = dgvDisplay.CurrentRow.Index;
             Calorie_Data = Convert.ToDouble(dgvDisplay[5, Remove_Data].Value.ToString());
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            {
                //Check if any row is selected
                if (dgvDisplay.Rows.Count > 0)
                {
                    MessageBox.Show("Removed Successfully");
                    dgvDisplay.Rows.RemoveAt(Remove_Data);
                    txtTotalCalories.Text = Convert.ToString(Convert.ToInt32(txtTotal_ACTIVITY.Text) - 1);

                }
                else
                {
                    MessageBox.Show("Please select the entire row");

                }
            }
        }

        private void lblApActivityID_Click(object sender, EventArgs e)
        {

        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotalCalories_TextChanged(object sender, EventArgs e)
        {
                
        }
    }
}
