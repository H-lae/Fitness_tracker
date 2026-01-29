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
    public partial class user_Register : Form
    {
        dsfitness_trackerTableAdapters.UsersTableAdapter uds = new dsfitness_trackerTableAdapters.UsersTableAdapter();
        string g;
        public user_Register()
        {
            InitializeComponent();
        }

        //Clear Data
        private void ClearData()
        {
            txtUser.Text = "";
            txtFirst.Text = "";
            txtLast.Text = "";
            txtPass.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtWeight.Text = "";
            txtHeight.Text = "";
        }

        //Check Gender
        private string CheckGender()
        {

            if (rdomale.Checked == true)
            {
                g= "Male";

            }
            else if (rdofemale.Checked == true)
            {
                g = "Female";

            }
            return g;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string UserName, Password, Password1;
            UserName = txtUser.Text;
            Password = txtPass.Text;
            Password1 = @"%!@#$%^&*()?/>.<:;'\|}]{[_~";
            char[] Password2 = Password1.ToCharArray();

            if (txtFirst.Text=="")
            {
                MessageBox.Show("Please Enter First Name", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFirst.Focus();
            }
            else if(txtLast.Text=="")
            {
                MessageBox.Show("Please Enter Last Name", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLast.Focus();
            }
            else if(txtUser.Text=="")
            {
                MessageBox.Show("Please Enter User Name", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }

            else if (!UserName.Any(char.IsUpper))
            {
                MessageBox.Show("UserName must contain Upper Char", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }
            else if (!UserName.Any(char.IsLower))
            {
                MessageBox.Show("UserName must contain Lower Char", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.Focus();
            }
            else if (UserName.Length < 5 || UserName.Length > 10)
            {
                MessageBox.Show("UserName must between 5 and 10", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUser.SelectAll();
                txtUser.Focus();
            }

            else if(txtPass.Text=="")
            {
                MessageBox.Show("Please Enter Password", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Focus();
            }
            else if (Password.Length < 8 || Password.Length > 15)
            {
                MessageBox.Show("Password must between 8 and 15", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.SelectAll();
                txtPass.Focus();
            }

            else if (!Password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain Upper Char", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Focus();
            }
            else if (!Password.Any(char.IsLower))
            {
                MessageBox.Show("Password must contain Lower Char", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Focus();
            }
            else if (Password.Contains(" "))
            {
                MessageBox.Show("Password must contain Space Char", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass.Focus();
            }
            else if(txtEmail.Text=="")
            {
                MessageBox.Show("PLease Enter Email", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
            }
            
            else if(txtPhone.Text=="")
            {
                MessageBox.Show("Please Enter Phone Number", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhone.Focus();
            }
            else if(txtAddress.Text=="")
            {
                MessageBox.Show("Please Enter your address", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAddress.Focus();
            }
            else if(txtWeight.Text=="")
            {
                MessageBox.Show("Please Enter Weight", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtWeight.Focus();
            }
            else if(txtHeight.Text=="")
            {
                MessageBox.Show("Please Enter Height", "Reigister Users", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHeight.Focus();
            }
            else
            {
                //
                clsUser u = new clsUser();
                u.UserName = txtUser.Text;
                u.FirstName = txtFirst.Text;
                u.LastName = txtLast.Text;
                u.Password = txtPass.Text;
                u.EmailAddress = txtEmail.Text;
                u.DateofBirth = dtpDOB.Value.ToString();
                u.Gender = CheckGender();
                u.Phone_Number = txtPhone.Text;
                u.Address = txtAddress.Text;
                u.Weight = Convert.ToInt32(txtWeight.Text);
                u.Height = Convert.ToInt32(txtHeight.Text);
                //
                 int data=uds.Register_User(u.FirstName, u.LastName, u.UserName, u.Password, u.EmailAddress, u.DateofBirth, u.Gender, u.Phone_Number, u.Address, u.Weight, u.Height);
                if (data > 0)
                {
                    MessageBox.Show("Register User Success", "Register Users", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearData();

                }
            }       
        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {

        }

        private void rdomale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void user_Register_Load(object sender, EventArgs e)
        {
            rdomale.Checked = true;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            user_Login ul = new user_Login();
            ul.ShowDialog();
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
