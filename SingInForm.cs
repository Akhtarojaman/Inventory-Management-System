using InventoryManagement;
using InventoryManagment.InventoryManagment;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagment
{
    public partial class SingInForm : Form
    {
        public SingInForm()
        {
            InitializeComponent();

            chkShowPassword.Checked = false;
            txtPassword.PasswordChar = '\0';
            txtPassword.UseSystemPasswordChar = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';

            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Input validation
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            string connectionString =
                @"Data Source=.\SQLEXPRESS;Initial Catalog=InventoryAssignmentDB;Integrated Security=True";

            try
            {
                bool isValid = false;

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"SELECT PasswordHash, PasswordSalt
                         FROM Users
                         WHERE Username = @Username";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Username", SqlDbType.NVarChar, 50)
                            .Value = username;

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                byte[] hash =
                                    (byte[])reader["PasswordHash"];

                                byte[] salt =
                                    (byte[])reader["PasswordSalt"];

                                isValid = PasswordHelper.VerifyPassword(
                                    password, salt, hash);
                            }
                        }
                    }
                }

                if (isValid)
                {
                    MessageBox.Show("Login Successful!");

                    txtPassword.Clear();
                    this.Hide();

                    using (Form1 mainForm = new Form1())
                    {
                        mainForm.ShowDialog();
                    }

                    this.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SingUpForm signup = new SingUpForm())
            {
                signup.ShowDialog();
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }
    }
}
