using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Linq;
using System.Security.Cryptography;
using BioMini_DemoCS;

namespace Xperix
{
    public partial class Biomini_UserInfo : Form
    {
        //Wajeeh
        public int FingerIndex { get; set; }
        //Wajeeh

        public string UserID
        {
            get { return tbxUserID.Text; }
            set { tbxUserID.Text = value; }
        }

        public string Password
        {
            get { return tbxPassword.Text; }
            set { tbxPassword.Text = value; }
        }

        public Biomini_UserInfo()
        {
            InitializeComponent();
        }

        // Method to hash password using SHA256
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

            // Changed query to get password_hash for verification
            string authQuery = @"SELECT user_id, is_active, role_id, password_hash FROM users 
                        WHERE user_id = @user_id";

            string getDeviceQuery = @"SELECT device_id FROM devices WHERE user_id = @user_id";
            string updateDeviceQuery = @"UPDATE devices SET last_used_at = GETDATE() WHERE device_id = @device_id";
            string auditQuery = @"INSERT INTO sessions (user_id, device_id, login_time, ip_address, is_active)
                                    VALUES (@user_id, @device_id, GETDATE(), @ip_address, 1);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            string attemptQuery = @"INSERT INTO User_Login_Attempts (user_id, IpAddress, GivenPassword, Result,AttemptTime)
                           VALUES (@user_id, @IpAddress, @password, @Result,GETDATE())";
            string checkLastAttemptsQuery = @"SELECT TOP 3 Result FROM User_Login_Attempts 
                                      WHERE user_id = @user_id ORDER BY AttemptTime DESC";
            string updateUserStatusQuery = @"UPDATE users SET is_active = 0 WHERE user_id = @user_id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string username = tbxUserID.Text.Trim();
                    string userId = "";
                    int roleId = 0;
                    string storedPasswordHash = "";

                    // Check if account is already inactive by username first
                    if (IsAccountInactiveByUsername(connection, username))
                    {
                        MessageBox.Show("Your account is inactive due to multiple failed login attempts. Kindly contact your administrator.",
                                      "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Authenticate user - get user data including password hash
                    bool isValidUser = false;
                    bool isActive = false;
                    using (SqlCommand authCommand = new SqlCommand(authQuery, connection))
                    {
                        authCommand.Parameters.Add("@user_id", SqlDbType.VarChar).Value = username;

                        using (SqlDataReader reader = authCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = reader.GetString(0);
                                isActive = reader.GetBoolean(1);
                                roleId = reader.GetInt32(2);
                                storedPasswordHash = reader.GetString(3);

                                // Verify password using SHA256
                                string enteredPasswordHash = HashPassword(tbxPassword.Text);
                                isValidUser = (enteredPasswordHash == storedPasswordHash) && isActive;
                            }
                        }
                    }
                    string userIPAddress = GetUserIPAddress();
                    // Log the attempt FIRST
                    using (SqlCommand attemptCommand = new SqlCommand(attemptQuery, connection))
                    {
                        attemptCommand.Parameters.Add("@user_id", SqlDbType.VarChar).Value = userId;
                        attemptCommand.Parameters.Add("@IpAddress", SqlDbType.VarChar).Value = userIPAddress;
                        attemptCommand.Parameters.Add("@password", SqlDbType.VarChar).Value = "***"; // Don't log actual password
                        attemptCommand.Parameters.Add("@Result", SqlDbType.VarChar).Value = isValidUser ? "VALID" : "INVALID";
                        attemptCommand.ExecuteNonQuery();
                    }

                    if (!isValidUser)
                    {
                        // NOW check if last three attempts (including current one) are invalid
                        bool lastThreeInvalid = CheckLastThreeAttemptsInvalid(connection, userId, checkLastAttemptsQuery);

                        if (lastThreeInvalid)
                        {
                            LockUserAccount(connection, userId, updateUserStatusQuery);
                            MessageBox.Show("Your account is now inactive due to multiple failed login attempts. Kindly contact your administrator.",
                                          "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Username and password combination not found in database.",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        return;
                    }

                    // Check if account is active AFTER successful authentication
                    if (!isActive)
                    {
                        MessageBox.Show("Your account is inactive. Kindly contact your administrator.",
                                      "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    UserSession.UserId = userId;
                    UserSession.Username = username;
                    UserSession.RoleId = roleId;
                    UserSession.IsLoggedIn = true;

                    // Continue with successful login process...
                    int deviceId = 0;
                    using (SqlCommand deviceCommand = new SqlCommand(getDeviceQuery, connection))
                    {
                        deviceCommand.Parameters.AddWithValue("@user_id", userId);
                        object result = deviceCommand.ExecuteScalar();

                        if (result != null)
                        {
                            deviceId = Convert.ToInt32(result);

                            using (SqlCommand updateDeviceCommand = new SqlCommand(updateDeviceQuery, connection))
                            {
                                updateDeviceCommand.Parameters.AddWithValue("@device_id", deviceId);
                                updateDeviceCommand.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            MessageBox.Show("No device found for this user.",
                                          "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    
                    using (SqlCommand auditCommand = new SqlCommand(auditQuery, connection))
                    {
                        auditCommand.Parameters.AddWithValue("@user_id", userId);
                        auditCommand.Parameters.AddWithValue("@device_id", deviceId);
                        auditCommand.Parameters.AddWithValue("@ip_address", userIPAddress);
                        object sessionIdResult = auditCommand.ExecuteScalar();

                        if (sessionIdResult != null && sessionIdResult != DBNull.Value)
                        {
                            int newSessionId = Convert.ToInt32(sessionIdResult);
                            UserSession.SessionId = newSessionId;

                            MessageBox.Show($"Login successful!", "Success",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // This handles the case where the INSERT failed or SCOPE_IDENTITY() returned NULL
                            MessageBox.Show("Login successful, but failed to retrieve Session ID.", "Success",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }

                    if (roleId == 1) // Master user
                    {
                        MainForm mainForm = new MainForm();
                        mainForm.Show();
                        this.Hide();
                    }
                    else if (roleId == 2) // Normal user (lubna)
                    {
                        MainForm mainForm = new MainForm();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Unknown user role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        string userIPAddress = GetUserIPAddress();
                        // For failed attempts where we don't have user_id, we'll log with username only
                        using (SqlCommand attemptCommand = new SqlCommand(attemptQuery, connection))
                        {
                            attemptCommand.Parameters.Add("@user_id", SqlDbType.VarChar).Value = DBNull.Value;
                            attemptCommand.Parameters.Add("@IpAddress", SqlDbType.VarChar).Value = userIPAddress;
                            attemptCommand.Parameters.Add("@password", SqlDbType.VarChar).Value = "***";
                            attemptCommand.Parameters.Add("@Result", SqlDbType.VarChar).Value = "INVALID";
                            attemptCommand.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        // Ignore errors in logging the attempt
                    }

                    MessageBox.Show("Database error: " + ex.Message, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsAccountInactiveByUsername(SqlConnection connection, string username)
        {
            string query = "SELECT is_active FROM users WHERE user_id = @user_id";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@user_id", SqlDbType.VarChar).Value = username;

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return !Convert.ToBoolean(result); // Return true if account is inactive
                }
            }
            return false; // If user not found, treat as active (or handle as needed)
        }

        private bool IsAccountInactive(SqlConnection connection, int userId)
        {
            string query = "SELECT is_active FROM users WHERE user_id = @user_id";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return !Convert.ToBoolean(result); // Return true if account is inactive
                }
            }
            return false; // If user not found, treat as active (or handle as needed)
        }

        private void LockUserAccount(SqlConnection connection, string userId, string updateQuery)
        {
            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                command.Parameters.Add("@user_id", SqlDbType.VarChar).Value = userId;
                command.ExecuteNonQuery();
            }
        }
      private bool CheckLastThreeAttemptsInvalid(SqlConnection connection, string userId, string query)
        {
            try
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@user_id", SqlDbType.VarChar).Value = userId;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int invalidCount = 0;
                        int totalAttempts = 0;

                        while (reader.Read())
                        {
                            totalAttempts++;
                            string result = reader["Result"].ToString();
                            if (result == "INVALID")
                            {
                                invalidCount++;
                            }
                        }

                        // If we have at least 3 attempts and all are invalid
                        return totalAttempts >= 3 && invalidCount == 3;
                    }
                }
            }
            catch (Exception ex)
            {
                // If there's an error checking attempts, allow the login to proceed
                Console.WriteLine("Error checking login attempts: " + ex.Message);
                return false;
            }
        }
        private string GetUserIPAddress()
        {
            try
            {
                string hostName = System.Net.Dns.GetHostName();
                var addresses = System.Net.Dns.GetHostAddresses(hostName);

                foreach (var ip in addresses)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }

                // Fallback: try to get external IP or return localhost
                return "127.0.0.1";
            }
            catch (Exception)
            {
                return "Unknown";
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Biomini_UserInfo());
        }

        private void tbxUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

    public class Nic : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);
        private const uint EM_SETCUEBANNER = 0x1501;

        private Button btnNext;
        private Label label1;
        private Label label2;
        private Label label3;
        public TextBox txtNic;
        public TextBox txtContact;
        public ComboBox cmbArea;
        private Panel panelHeader;
        private Label lblTitle;
        private PictureBox pictureBox1;
        private Panel panelMain;

        // Session storage for user data
        public static string SessionNic { get; set; }
        public static string SessionArea { get; set; }
        public static string SessionContact { get; set; }
        public static string SessionTransactionId { get; set; }
        public static string SessionMachineIdentifier { get; set; }
        public static string SessionClientSessionId { get; set; }
        public static string SessionClientTimeStamp { get; set; }

        private const string ConnectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";
        private static Random random = new Random();

        public Nic()
        {
            InitializeComponent();
        }

        // Function to generate Transaction ID (starts with 6159 + sequence numbers, total 19 digits)
        public static string GenerateTransactionId()
        {
            // The required prefix
            string prefix = "6159";

            int totalLength = 19;
            int suffixLength = totalLength - prefix.Length; // Should be 15

            DateTime now = DateTime.UtcNow;

            long timestampTicks = now.Ticks;

            string timestampPart = now.ToString("yyMMddHHmmssfff"); // 2+2+2+2+2+2+3 = 15 digits

            // Construct the final transaction ID
            string transactionId = prefix + timestampPart;

            if (transactionId.Length != totalLength)
            {
                return transactionId.PadRight(totalLength, '0');
            }

            return transactionId;
        }

        // Function to get MAC Address
        private string GetMacAddress()
        {
            try
            {
                var macAddr = (
                    from nic in NetworkInterface.GetAllNetworkInterfaces()
                    where nic.OperationalStatus == OperationalStatus.Up
                    select nic.GetPhysicalAddress().ToString()
                ).FirstOrDefault();

                // Format MAC address with hyphens
                if (!string.IsNullOrEmpty(macAddr) && macAddr.Length >= 12)
                {
                    return string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
                        macAddr.Substring(0, 2),
                        macAddr.Substring(2, 2),
                        macAddr.Substring(4, 2),
                        macAddr.Substring(6, 2),
                        macAddr.Substring(8, 2),
                        macAddr.Substring(10, 2));
                }
                return "00-00-00-00-00-00";
            }
            catch
            {
                return "00-00-00-00-00-00";
            }
        }

        // Function to generate Client Session ID (random number)
        private string GenerateClientSessionId()
        {
            // Generate a random 9-digit number
            return random.Next(100000000, 999999999).ToString();
        }

        // Function to get current timestamp in dd/MM/yyyy format
        private string GetCurrentTimeStamp()
        {
            return DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nic));
            this.btnNext = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNic = new System.Windows.Forms.TextBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.cmbArea = new System.Windows.Forms.ComboBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();

            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(100, 250);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(120, 40);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Next →";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnNext.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnNext.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(40, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "CNIC Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(40, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Select Area";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(40, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Contact Number";
            // 
            // txtNic
            // 
            this.txtNic.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtNic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNic.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNic.Location = new System.Drawing.Point(40, 60);
            this.txtNic.Name = "txtNic";
            this.txtNic.Size = new System.Drawing.Size(240, 25);
            this.txtNic.TabIndex = 0;
            this.txtNic.MaxLength = 13;
            this.txtNic.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNic_KeyPress);
            this.txtNic.Enter += new System.EventHandler(this.TextBox_Enter);
            this.txtNic.Leave += new System.EventHandler(this.TextBox_Leave);
            SendMessage(this.txtNic.Handle, EM_SETCUEBANNER, IntPtr.Zero, "Enter 13-digit CNIC");
            // 
            // txtContact
            // 
            this.txtContact.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContact.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContact.Location = new System.Drawing.Point(40, 200);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(240, 25);
            this.txtContact.TabIndex = 2;
            this.txtContact.MaxLength = 15;
            this.txtContact.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtContact_KeyPress);
            this.txtContact.Enter += new System.EventHandler(this.TextBox_Enter);
            this.txtContact.Leave += new System.EventHandler(this.TextBox_Leave);
            SendMessage(this.txtContact.Handle, EM_SETCUEBANNER, IntPtr.Zero, "03XXXXXXXXX");
            // 
            // cmbArea
            // 
            this.cmbArea.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmbArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbArea.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbArea.FormattingEnabled = true;
            this.cmbArea.Items.AddRange(new object[] {
        "Khyber Pakhtunkhwa",
        "FATA",
        "Punjab",
        "Sindh",
        "Baluchistan",
        "Islamabad",
        "Gilgit Baltistan",
        "Azad Kashmir"});
            this.cmbArea.Location = new System.Drawing.Point(40, 130);
            this.cmbArea.Name = "cmbArea";
            this.cmbArea.Size = new System.Drawing.Size(240, 25);
            this.cmbArea.TabIndex = 1;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(400, 70);
            this.panelHeader.TabIndex = 7;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(55, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "User Registration";
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            //this.pictureBox1.Location = new System.Drawing.Point(15, 15);
            //this.pictureBox1.Name = "pictureBox1";
            //this.pictureBox1.Size = new System.Drawing.Size(35, 35);
            //this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            //this.pictureBox1.TabIndex = 0;
            //this.pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.txtContact);
            this.panelMain.Controls.Add(this.label3);
            this.panelMain.Controls.Add(this.cmbArea);
            this.panelMain.Controls.Add(this.label2);
            this.panelMain.Controls.Add(this.txtNic);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.btnNext);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(400, 330);
            this.panelMain.TabIndex = 8;
            // 
            // Nic
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Nic";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biometric System - Registration";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #region Visual Effect Handlers
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Enabled)
            {
                button.BackColor = Color.FromArgb(0, 170, 150);
                button.Cursor = Cursors.Hand;
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Enabled)
            {
                button.BackColor = Color.FromArgb(0, 150, 136);
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                textBox.BackColor = Color.White;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                textBox.BackColor = Color.WhiteSmoke;
            }
        }
        #endregion

        private void txtNic_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtContact_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string nicNumber = txtNic.Text.Trim();
            string areaName = cmbArea.SelectedItem?.ToString();
            string contactNumber = txtContact.Text.Trim();

            // Validation for CNIC
            if (string.IsNullOrEmpty(nicNumber))
            {
                MessageBox.Show("Please enter a CNIC number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNic.Focus();
                return;
            }

            if (nicNumber.Length != 13)
            {
                MessageBox.Show("CNIC must be 13 digits long", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNic.Focus();
                return;
            }

            // Validation for Area
            if (string.IsNullOrEmpty(areaName))
            {
                MessageBox.Show("Please select an area", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbArea.Focus();
                return;
            }

            // Validation for Contact Number
            if (string.IsNullOrEmpty(contactNumber))
            {
                MessageBox.Show("Please enter a contact number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContact.Focus();
                return;
            }

            if (contactNumber.Length < 11 || contactNumber.Length > 15)
            {
                MessageBox.Show("Contact number must be between 11-15 digits", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContact.Focus();
                return;
            }

            // Generate and store all required data in session
            SessionNic = nicNumber;
            SessionArea = areaName;
            SessionContact = contactNumber;
            SessionTransactionId = GenerateTransactionId();
            SessionMachineIdentifier = GetMacAddress();
            SessionClientSessionId = GenerateClientSessionId();
            SessionClientTimeStamp = GetCurrentTimeStamp();

            // Show success message with all generated data
            string sessionData = $"✓ Data stored successfully!\n\n" +
                               $"• CNIC: {SessionNic}\n" +
                               $"• Area: {SessionArea}\n" +
                               $"• Contact: {SessionContact}\n" +
                               $"• Transaction ID: {SessionTransactionId}\n" +
                               $"• MAC Address: {SessionMachineIdentifier}\n" +
                               $"• Session ID: {SessionClientSessionId}\n" +
                               $"• Timestamp: {SessionClientTimeStamp}";

            MessageBox.Show(sessionData, "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Proceed to next form - pass all data to constructor
            BiominiExampe_CSharp exampleForm = new BiominiExampe_CSharp(nicNumber, areaName, contactNumber);
            exampleForm.Show();
            this.Hide(); // Use Hide instead of Close to keep the application running
        }
    }
}