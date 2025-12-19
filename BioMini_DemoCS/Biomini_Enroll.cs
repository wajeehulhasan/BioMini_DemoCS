using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace Xperix
{
    public partial class Biomini_Enroll : Form
    {
        UFScanner m_Scanner;

        byte[][] m_EnrollTemplate_input;
        int[] m_EnrollTemplateSize_input;
        byte[][] m_EnrollTemplate_output;
        int[] m_EnrollTemplateSize_output;

        int m_extract_num;
        int m_output_num;
        int m_quality;
        bool m_try_extract;
        bool m_bFingerCheck;

        const int MAX_TEMPLATE_INPUT_NUM = 4;
        const int MAX_TEMPLATE_OUTPUT_NUM = 2;
        const int MAX_TEMPLATE_SIZE = 2048;

        // Database connection string - update with your actual connection string
        private string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

        public UFScanner hScanner
        {
            get
            {
                return m_Scanner;
            }
            set
            {
                m_Scanner = value;
            }
        }

        public int OutputNum
        {
            get
            {
                return m_output_num;
            }
            set
            {
                m_output_num = value;
            }
        }

        public int Quality
        {
            get
            {
                return m_quality;
            }
            set
            {
                m_quality = value;
            }
        }

        public byte[][] EnrollTemplateInput
        {
            get
            {
                return m_EnrollTemplate_input;
            }
            set
            {
                m_EnrollTemplate_input = value;
            }
        }

        public int[] EnrollTemplateInputSize
        {
            get
            {
                return m_EnrollTemplateSize_input;
            }
            set
            {
                m_EnrollTemplateSize_input = value;
            }
        }

        public byte[][] EnrollTemplateOutput
        {
            get
            {
                return m_EnrollTemplate_output;
            }
            set
            {
                m_EnrollTemplate_output = value;
            }
        }

        public int[] EnrollTemplateOutputSize
        {
            get
            {
                return m_EnrollTemplateSize_output;
            }
            set
            {
                m_EnrollTemplateSize_output = value;
            }
        }

        private bool ValidatePhone(string phone)
        {
            // Check if phone number is exactly 11 digits and contains only numbers
            if (phone.Length != 11)
                return false;

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private bool ValidateEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return true; // Email is optional

            // Simple email validation regex
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool ValidateIPAddress(string ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
                return false;

            // Simple IP address validation
            return !string.IsNullOrWhiteSpace(ipAddress);
        }

        private bool SaveUserData()
        {
            try
            {
                // Validate Role ID selection
                if (cmbRoleID.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Role ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }


                if (string.IsNullOrEmpty(tbxName.Text))
                {
                    MessageBox.Show("Please enter Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Validate phone number
                if (!ValidatePhone(tbxPhone.Text))
                {
                    MessageBox.Show("Phone number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Validate email
                if (!ValidateEmail(tbxEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Validate password
                if (string.IsNullOrEmpty(tbxPassword.Text))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Validate IP address
                if (!ValidateIPAddress(tbxIPAddress.Text))
                {
                    MessageBox.Show("Please enter a valid IP address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Begin transaction to ensure both user and device are saved
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Get the selected Role ID and convert to numeric value
                            string selectedRole = cmbRoleID.SelectedItem.ToString();
                            int roleId = selectedRole == "Admin" ? 1 : 2;

                            string passwordHash = HashPassword(tbxPassword.Text);

                            // Insert user data
                            string userQuery = @"INSERT INTO users 
                               (user_id,role_id, username, phone, email, password_hash,is_active) 
                               VALUES 
                               (@user_id,@RoleID, @UserName, @Phone, @Email, @Password,1);"; // Get the newly created user ID

                            string userId = txtUserID.Text; 

                            using (SqlCommand command = new SqlCommand(userQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@user_id", txtUserID.Text);
                                command.Parameters.AddWithValue("@RoleID", roleId);
                                command.Parameters.AddWithValue("@UserName", tbxName.Text);
                                command.Parameters.AddWithValue("@Phone", tbxPhone.Text);
                                command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(tbxEmail.Text) ? DBNull.Value : (object)tbxEmail.Text);
                                command.Parameters.AddWithValue("@Password", passwordHash);

                                // Execute and get the new user ID
                                int userResult = command.ExecuteNonQuery();

                                if (userResult > 0)
                                {
                                    // Insert device data
                                    string deviceQuery = @"INSERT INTO devices 
                                  (user_id, device_type, user_agent, serial_number, last_used_at) 
                                  VALUES 
                                  (@UserID, @DeviceType, @UserAgent, @serial_number, @LastUsedAt)";

                                    using (SqlCommand deviceCommand = new SqlCommand(deviceQuery, connection, transaction))
                                    {
                                        deviceCommand.Parameters.AddWithValue("@UserID", userId);
                                        deviceCommand.Parameters.AddWithValue("@DeviceType", "Biomini Slim 2");
                                        deviceCommand.Parameters.AddWithValue("@UserAgent", tbxName.Text);
                                        deviceCommand.Parameters.AddWithValue("@serial_number", tbxIPAddress.Text);
                                        deviceCommand.Parameters.AddWithValue("@LastUsedAt", DateTime.Now);

                                        int deviceResult = deviceCommand.ExecuteNonQuery();

                                        if (deviceResult > 0)
                                        {
                                            transaction.Commit();
                                            MessageBox.Show("User data and device information saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            return true;
                                        }
                                        else
                                        {
                                            transaction.Rollback();
                                            MessageBox.Show("Failed to save device information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return false;
                                        }
                                    }
                                }
                                else
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Failed to save user data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return false;
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert byte array to a string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public Biomini_Enroll()
        {
            InitializeComponent();
        }

        private void Biomini_Enroll_Load(object sender, EventArgs e)
        {
            // Initialize template arrays
            m_extract_num = 0;
            m_try_extract = true;
            m_bFingerCheck = false;

            int i;

            m_EnrollTemplate_input = new byte[MAX_TEMPLATE_INPUT_NUM][];
            m_EnrollTemplateSize_input = new int[MAX_TEMPLATE_INPUT_NUM];
            for (i = 0; i < MAX_TEMPLATE_INPUT_NUM; i++)
            {
                m_EnrollTemplate_input[i] = new byte[MAX_TEMPLATE_SIZE];
                m_EnrollTemplateSize_input[i] = 0;
            }

            m_EnrollTemplate_output = new byte[m_output_num][];
            m_EnrollTemplateSize_output = new int[m_output_num];
            for (i = 0; i < m_output_num; i++)
            {
                m_EnrollTemplate_output[i] = new byte[MAX_TEMPLATE_SIZE];
                m_EnrollTemplateSize_output[i] = 0;
            }

            // Initialize Role ID combo box with display text
            cmbRoleID.Items.Clear();
            cmbRoleID.Items.Add("Admin");
            cmbRoleID.Items.Add("User");

            // Start fingerprint capture if scanner is available
            if (m_Scanner != null)
            {
                UFS_STATUS ufs_res;
                string strError;

                m_Scanner.ClearCaptureImageBuffer();
                m_Scanner.Timeout = 0;
                m_Scanner.CaptureEvent += new UFS_CAPTURE_PROC(EnrollEvent);

                ufs_res = m_Scanner.StartCapturing();
                if (ufs_res != UFS_STATUS.OK)
                {
                    UFScanner.GetErrorString(ufs_res, out strError);
                    MessageBox.Show("UFScanner StartCapturing: " + strError, "Scanner Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Biomini_Enroll_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_Scanner != null)
            {
                UFS_STATUS ufs_res;
                ufs_res = m_Scanner.AbortCapturing();
                m_Scanner.CaptureEvent -= EnrollEvent;

                while (true)
                {
                    if (m_Scanner.IsCapturing)
                        System.Threading.Thread.Sleep(10);
                    else
                        break;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Save data when OK is clicked
            if (SaveUserData())
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public int EnrollEvent(object sender, UFScannerCaptureEventArgs e)
        {
            // This method handles fingerprint events but doesn't display them in the UI anymore
            byte[] Template;
            int TemplateSize;
            int nEnrollQuality;
            UFS_STATUS ufs_res;
            string strError;

            Template = new byte[MAX_TEMPLATE_SIZE];

            if (!m_try_extract)
            {
                if (!e.FingerOn)
                {
                    m_try_extract = true;
                    m_bFingerCheck = false;
                }
                else
                {
                    if (!m_bFingerCheck)
                    {
                        m_bFingerCheck = true;
                    }
                }
                return 1;
            }

            if (e.FingerOn && m_try_extract)
            {
                ufs_res = m_Scanner.ExtractEx(MAX_TEMPLATE_SIZE, Template, out TemplateSize, out nEnrollQuality);
                if (ufs_res == UFS_STATUS.OK)
                {
                    if (nEnrollQuality >= m_quality)
                    {
                        System.Array.Copy(Template, 0, m_EnrollTemplate_input[m_extract_num], 0, TemplateSize);
                        m_EnrollTemplateSize_input[m_extract_num] = TemplateSize;
                        m_extract_num++;
                        m_try_extract = false;

                        if (m_extract_num == MAX_TEMPLATE_INPUT_NUM)
                        {
                            ufs_res = m_Scanner.SelectTemplateEx(MAX_TEMPLATE_SIZE, m_EnrollTemplate_input, m_EnrollTemplateSize_input, 4, m_EnrollTemplate_output, m_EnrollTemplateSize_output, m_output_num);
                            if (ufs_res == UFS_STATUS.OK)
                            {
                                MessageBox.Show("Fingerprint extraction completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Fingerprint extraction failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            return 0;
                        }
                    }
                }
            }

            return 1;
        }
        

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void lblIPAddress_Click(object sender, EventArgs e)
        {

        }

        private void tbxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }
    }
}