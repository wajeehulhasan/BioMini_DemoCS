using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using BioMini_DemoCS;

namespace Xperix
{
    public partial class ChangePassword : Form
    {
        // Database connection string - same as your Biomini_Enroll form
        private string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

        public ChangePassword()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private bool ValidateCurrentPassword(string currentPassword)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT password_hash FROM users WHERE user_id = @user_id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@user_id", UserSession.UserId);

                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            string storedHash = result.ToString();
                            string currentHash = HashPassword(currentPassword);
                            return storedHash == currentHash;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error validating current password: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ChangeUserPassword(string newPassword)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE users SET password_hash = @NewPassword WHERE user_id = @user_id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        string newPasswordHash = HashPassword(newPassword);
                        command.Parameters.AddWithValue("@NewPassword", newPasswordHash);
                        command.Parameters.AddWithValue("@user_id", UserSession.UserId);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing password: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(tbxCurrentPassword.Text))
            {
                MessageBox.Show("Please enter current password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxCurrentPassword.Focus();
                return;
            }

            if (string.IsNullOrEmpty(tbxNewPassword.Text))
            {
                MessageBox.Show("Please enter new password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxNewPassword.Focus();
                return;
            }

            if (tbxNewPassword.Text != tbxConfirmPassword.Text)
            {
                MessageBox.Show("New password and confirm password do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxConfirmPassword.Focus();
                return;
            }

            if (tbxNewPassword.Text.Length < 4)
            {
                MessageBox.Show("New password must be at least 4 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxNewPassword.Focus();
                return;
            }

            // Validate current password
            if (!ValidateCurrentPassword(tbxCurrentPassword.Text))
            {
                MessageBox.Show("Invalid username or current password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbxCurrentPassword.Focus();
                return;
            }

            // Change password
            if (ChangeUserPassword(tbxNewPassword.Text))
            {
                MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to change password. User may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}