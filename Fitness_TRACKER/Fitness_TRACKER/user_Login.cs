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
    public partial class user_Login : Form
    {
        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        int count = 0;
        public static String fName, lName, UserName;
        public static int UID;
        public user_Login()
        {
            InitializeComponent();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            user_Register r = new user_Register();
            r.ShowDialog();
        }

        private void user_Login_Load(object sender, EventArgs e)
        {

        }

        private void lnkSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            user_Register r = new user_Register();
            this.Hide();
            r.ShowDialog();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string UserNameInput = txtUserName.Text.Trim();
            string Password = txtPassword.Text.Trim();

            // Input validation
            if (string.IsNullOrEmpty(UserNameInput))
            {
                MessageBox.Show("Please enter a username.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
                return;
            }
            else if (!UserNameInput.Any(char.IsUpper))
            {
                MessageBox.Show("Username must contain at least one uppercase letter.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
                return;
            }
            else if (!UserNameInput.Any(char.IsLower))
            {
                MessageBox.Show("Username must contain at least one lowercase letter.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
                return;
            }
            else if (UserNameInput.Length < 5 || UserNameInput.Length > 10)
            {
                MessageBox.Show("Username must be between 5 and 10 characters.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.SelectAll();
                txtUserName.Focus();
                return;
            }
            else if (UserNameInput.Contains(" "))
            {
                MessageBox.Show("Username not contain space char.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.SelectAll();
                txtUserName.Focus();
                return;
            }
            // --- PASSWORD VALIDATION ---
            if (string.IsNullOrEmpty(Password))
            {
                MessageBox.Show("Please enter a password.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return;
            }

            // Check credentials using your table adapter
            dt = uds.CheckUser(UserNameInput, Password);

            if (dt.Rows.Count > 0)
            {
                // Save login info
                fName = dt.Rows[0]["First_Name"].ToString();
                lName = dt.Rows[0]["Last_Name"].ToString();
                UID = Convert.ToInt32(dt.Rows[0]["UserID"].ToString());
                UserName = dt.Rows[0]["User_Name"].ToString();

                MessageBox.Show("Login successful!", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Navigate based on username (admin vs user)
                if (UserName.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    this.Hide();
                    Admin_Home adminHome = new Admin_Home();
                    adminHome.ShowDialog();
                }
                else
                {
                    this.Hide();
                    Cus_Home cusHome = new Cus_Home();
                    cusHome.ShowDialog();
                }
            }
            else
            {
                // Login failed
                MessageBox.Show("Invalid Username or Password!", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                count++;

                if (count >= 3)
                {
                    MessageBox.Show("You have exceeded 3 login attempts. Please try again later.", "Login Form", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
            }
        }
    }
}
