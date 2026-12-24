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
    public partial class SingUpForm : Form
    {
        public SingUpForm()
        {
            InitializeComponent();
        }

        private void btnSingUp_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Input validation
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            string connectionString =
                @"Data Source=.\SQLEXPRESS;Initial Catalog=InventoryAssignmentDB;Integrated Security=True";

            try
            {
                byte[] salt = PasswordHelper.GenerateSalt();

                byte[] hash =
                    PasswordHelper.HashPassword(password, salt);

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        @"INSERT INTO Users
                (Username, PasswordHash, PasswordSalt)
                VALUES (@Username, @Hash, @Salt)";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add(
                            "@Username", SqlDbType.NVarChar, 50)
                            .Value = username;

                        cmd.Parameters.Add(
                            "@Hash", SqlDbType.VarBinary, 32)
                            .Value = hash;

                        cmd.Parameters.Add(
                            "@Salt", SqlDbType.VarBinary, 16)
                            .Value = salt;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registration Successful!");

                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Username already exists!");
                }
                else
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
            txtConfirmPassword.PasswordChar = '\0';

            txtPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;

            txtConfirmPassword.UseSystemPasswordChar =
                !chkShowPassword.Checked;
        }

        private void lnkSingIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
