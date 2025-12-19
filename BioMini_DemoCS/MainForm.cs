using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using BioMini_DemoCS;

namespace Xperix
{
    public partial class MainForm : Form
    {
        private Form currentForm = null;
        private string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

        public MainForm()
        {
            InitializeComponent();
            InitializeApplication();
            SetupSidebarBasedOnRole();
        }

        private void SetupSidebarBasedOnRole()
        {
            if (UserSession.RoleId == 1) // Admin
            {
                // Admin can see all options
                btnEnroll.Visible = true;
                btnListUsers.Visible = true;
                btnNewUser.Visible = true;
                btnBioVerisysNadra.Visible = true;
            }
            else if (UserSession.RoleId == 2) // Normal user
            {
                // Normal user can only see Change Password and Bio Verisys NADRA
                btnEnroll.Visible = false;
                btnListUsers.Visible = false;
                btnNewUser.Visible = true; // Change Password
                btnBioVerisysNadra.Visible = true;
            }
            else
            {
                // Default to normal user permissions
                btnEnroll.Visible = false;
                btnListUsers.Visible = false;
                btnNewUser.Visible = true;
                btnBioVerisysNadra.Visible = true;
            }
        }
        private void InitializeApplication()
        {
            lblTitle.Text = "Biometric System";

        }

        private void OpenForm(Form form)
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm = null;
            }

            currentForm = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (UserSession.RoleId != 1)
            {
                MessageBox.Show("Access denied. Admin privileges required.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            lblTitle.Text = "Enroll - Biometric System";
            OpenForm(new Biomini_Enroll());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Logout - Biometric System";
            if (UserSession.IsLoggedIn && UserSession.SessionId > 0)
            {
                UpdateSessionLogoutTime(UserSession.SessionId);
            }
            UserSession.ClearSession();
            Biomini_UserInfo loginForm = new Biomini_UserInfo();

            // Iterate through all currently open forms
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                // Close every form except the one we are about to show
                if (Application.OpenForms[i].Name != loginForm.Name)
                {
                    Application.OpenForms[i].Close();
                }
            }

            // Open the new form
            loginForm.Show();
        }

        private void UpdateSessionLogoutTime(int sessionId)
        {
            // Ensure this connection string is accurate for your environment
            string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

            // The SQL query to update the session record
            string updateQuery = @"
                                    UPDATE sessions 
                                    SET logout_time = GETDATE(), 
                                        is_active = 0 
                                    WHERE session_id = @sessionId;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    try
                    {
                        connection.Open();
                        // Assumes your sessions table ID column is named 'Id' (int)
                        command.Parameters.AddWithValue("@sessionId", sessionId);
                        command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't stop the logout process
                        Console.WriteLine("Error updating session logout time: " + ex.Message);
                    }
                }
            }
        }
        private void btnNewUser_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "New User - Biometric System";
            ChangePassword changePassword = new ChangePassword();
            changePassword.Show();
        }

        private void btnBioVerisysNadra_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Bio Verisys NADRA - Biometric System";
            // Create and show the Nic form
            Nic nicForm = new Nic();
            nicForm.Show();
        }

        private void btnListUsers_Click(object sender, EventArgs e)
        {
            if (UserSession.RoleId != 1)
            {
                MessageBox.Show("Access denied. Admin privileges required.", "Access Denied",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            lblTitle.Text = "List of Users - Biometric System";
            OpenForm(new UsersListForm());
        }

        public void UpdateHeaderTitle(string title)
        {
            lblTitle.Text = title;
        }
    }

    // New form for displaying users list
    public class UsersListForm : Form
    {
        private DataGridView dataGridViewUsers;
   //    private Button btnRefresh;
        private string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

        public UsersListForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.dataGridViewUsers = new System.Windows.Forms.DataGridView();
      //      this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).BeginInit();
            this.SuspendLayout();

            // 
            // dataGridViewUsers
            // 
            this.dataGridViewUsers.AllowUserToAddRows = false;
            this.dataGridViewUsers.AllowUserToDeleteRows = false;
            this.dataGridViewUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUsers.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewUsers.Location = new System.Drawing.Point(0, 40);
            this.dataGridViewUsers.Name = "dataGridViewUsers";
            this.dataGridViewUsers.ReadOnly = true;
            this.dataGridViewUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewUsers.Size = new System.Drawing.Size(1346, 592);
            this.dataGridViewUsers.TabIndex = 0;
            this.dataGridViewUsers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewUsers_CellContentClick);

            // 
            // btnRefresh
            // 
     //       this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
       //     this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Top;
         //   this.btnRefresh.FlatAppearance.BorderSize = 0;
          //  this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
          //  this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          //  this.btnRefresh.ForeColor = System.Drawing.Color.White;
          //  this.btnRefresh.Location = new System.Drawing.Point(0, 0);
          //  this.btnRefresh.Name = "btnRefresh";
          //  this.btnRefresh.Size = new System.Drawing.Size(1346, 40);
          //  this.btnRefresh.TabIndex = 1;
          //  this.btnRefresh.Text = "Refresh List";
           // this.btnRefresh.UseVisualStyleBackColor = false;
            //this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // UsersListForm
            // 
            this.ClientSize = new System.Drawing.Size(1346, 632);
            this.Controls.Add(this.dataGridViewUsers);
        //    this.Controls.Add(this.btnRefresh);
            this.Name = "UsersListForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).EndInit();
            this.ResumeLayout(false);
        }


    /*    private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear the current data and reload
                dataGridViewUsers.DataSource = null;
                LoadUsers();

                // Optional: Show success message
                MessageBox.Show("User list refreshed successfully!", "Refresh",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing users: " + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }*/
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // UPDATE THIS QUERY TO INCLUDE ALL COLUMNS
                    string query = @"SELECT 
                    user_id, 
                    username, 
                    email,
                    phone,
                    role_id,    
                    is_active
                    FROM users
                    ORDER BY user_id DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        adapter.Fill(dataTable);

                        // Clear existing columns
                        dataGridViewUsers.Columns.Clear();

                        // Bind the data first
                        dataGridViewUsers.DataSource = dataTable;

                        // Add Edit button column AFTER binding
                        DataGridViewButtonColumn editButton = new DataGridViewButtonColumn();
                        editButton.Name = "EditColumn";
                        editButton.HeaderText = "Action";
                        editButton.Text = "Edit";
                        editButton.UseColumnTextForButtonValue = true;
                        dataGridViewUsers.Columns.Add(editButton);

                        // Now format the columns
                        dataGridViewUsers.AutoGenerateColumns = false;

                        // Set column properties safely
                        foreach (DataGridViewColumn column in dataGridViewUsers.Columns)
                        {
                            switch (column.Name)
                            {
                                case "user_id":
                                    column.HeaderText = "User ID";
                                    column.Width = 80;
                                    break;
                                case "username":
                                    column.HeaderText = "Username";
                                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                                    break;
                                case "email":
                                    column.HeaderText = "Email";
                                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                                    break;
                                case "phone":
                                    column.HeaderText = "Phone";
                                    column.Width = 120;
                                    break;
                                case "role_id":    // ADD THIS
                                    column.HeaderText = "Role";
                                    column.Width = 80;
                                    // Format role_id to show Admin/User instead of 1/2
                                    if (column is DataGridViewTextBoxColumn textColumn)
                                    {
                                        textColumn.DefaultCellStyle.Format = "##";
                                    }
                                    break;
                                case "is_active":
                                    column.HeaderText = "Active";
                                    column.Width = 60;
                                    break;
                                case "EditColumn":
                                    column.Width = 80;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Handle edit button click
            if (e.RowIndex >= 0 && dataGridViewUsers.Columns[e.ColumnIndex].Name == "EditColumn")
            {
                try
                {
                    // Safely get values with null checking
                    DataGridViewRow row = dataGridViewUsers.Rows[e.RowIndex];

                    int userId = Convert.ToInt32(row.Cells["user_id"].Value);
                    string username = row.Cells["username"].Value?.ToString() ?? "";
                    string email = row.Cells["email"].Value?.ToString() ?? "";
                    string phone = row.Cells["phone"].Value?.ToString() ?? "";

                    // Handle is_active - it's BIT but nullable
                    bool isActive = true; // default to true
                    if (row.Cells["is_active"].Value != null && row.Cells["is_active"].Value != DBNull.Value)
                    {
                        isActive = Convert.ToBoolean(row.Cells["is_active"].Value);
                    }

                    // FETCH THE MISSING DATA FROM DATABASE
                    string fullName = "";
                    string roleId = "2"; // Default to User

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "SELECT username, role_id FROM users WHERE user_id = @UserId";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    fullName = reader["username"] != DBNull.Value ? reader["username"].ToString() : "";
                                    roleId = reader["role_id"] != DBNull.Value ? reader["role_id"].ToString() : "2";
                                }
                            }
                        }
                    }

                    // NOW open edit form with ALL the data
                    EditUserForm editForm = new EditUserForm(userId, username, fullName, email, phone, roleId, isActive);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadUsers(); // Refresh the list after editing
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading user data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Placeholder for Edit User Form - You can implement this next
        public class EditUserForm : Form
        {
            private int userId;
            private bool isActive;
            private string connectionString = "Server=WAJEEH-ULHASSAN\\SQLEXPRESS;Database=BioSys;Trusted_Connection=True;";

            private TextBox txtUsername;
            private TextBox txtFullName;
            private TextBox txtEmail;
            private TextBox txtPhone;
            private TextBox txtPassword;
            private ComboBox cmbRoleID;
            private CheckBox chkActive;
            private Button btnSave;
            private Button btnUnblock;
            private Button btnCancel;
            private Label lblTitle;
            private Label lblUserId;

            public EditUserForm(int userId, string username, string fullName, string email, string phone, string roleId, bool isActive)
            {
                this.userId = userId;
                this.isActive = isActive;
                InitializeComponent();

                // Populate fields
                lblUserId.Text = $"User ID: {userId}";
                txtUsername.Text = username;
                txtEmail.Text = email;
                txtPhone.Text = phone;

                // Set Role ID
                if (roleId == "1")
                    cmbRoleID.SelectedItem = "Admin";
                else if (roleId == "2")
                    cmbRoleID.SelectedItem = "User";

                chkActive.Checked = isActive;

                // Update button text based on active status
                UpdateUnblockButtonText();
            }

            private void InitializeComponent()
            {
                this.lblTitle = new Label();
                this.lblUserId = new Label();
                this.txtUsername = new TextBox();
                this.txtFullName = new TextBox();
                this.txtEmail = new TextBox();
                this.txtPhone = new TextBox();
                this.txtPassword = new TextBox();
                this.cmbRoleID = new ComboBox();
                this.chkActive = new CheckBox();
                this.btnSave = new Button();
                this.btnUnblock = new Button();
                this.btnCancel = new Button();

                // 
                // lblTitle
                // 
                this.lblTitle.AutoSize = true;
                this.lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
                this.lblTitle.Location = new Point(120, 20);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Size = new Size(150, 24);
                this.lblTitle.TabIndex = 0;
                this.lblTitle.Text = "Edit User Details";
                this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
                // 
                // lblUserId
                // 
                this.lblUserId.AutoSize = true;
                this.lblUserId.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                this.lblUserId.Location = new Point(150, 50);
                this.lblUserId.Name = "lblUserId";
                this.lblUserId.Size = new Size(90, 17);
                this.lblUserId.TabIndex = 1;
                this.lblUserId.Text = "User ID: {0}";
                this.lblUserId.TextAlign = ContentAlignment.MiddleCenter;
                // 
                // txtUsername
                // 
                this.txtUsername.Location = new Point(120, 90);
                this.txtUsername.Name = "txtUsername";
                this.txtUsername.Size = new Size(200, 20);
                this.txtUsername.TabIndex = 2;
                // 
                // txtEmail
                // 
                this.txtEmail.Location = new Point(120, 150);
                this.txtEmail.Name = "txtEmail";
                this.txtEmail.Size = new Size(200, 20);
                this.txtEmail.TabIndex = 4;
                // 
                // txtPhone
                // 
                this.txtPhone.Location = new Point(120, 180);
                this.txtPhone.Name = "txtPhone";
                this.txtPhone.Size = new Size(200, 20);
                this.txtPhone.TabIndex = 5;
                // 
                // txtPassword
                // 
                this.txtPassword.Location = new Point(120, 210);
                this.txtPassword.Name = "txtPassword";
                this.txtPassword.Size = new Size(200, 20);
                this.txtPassword.TabIndex = 6;
                this.txtPassword.PasswordChar = '*';
                //this.txtPassword.PlaceholderText = "Leave blank to keep current";
                // 
                // cmbRoleID
                // 
                this.cmbRoleID.DropDownStyle = ComboBoxStyle.DropDownList;
                this.cmbRoleID.FormattingEnabled = true;
                this.cmbRoleID.Items.AddRange(new object[] { "Admin", "User" });
                this.cmbRoleID.Location = new Point(120, 240);
                this.cmbRoleID.Name = "cmbRoleID";
                this.cmbRoleID.Size = new Size(200, 21);
                this.cmbRoleID.TabIndex = 7;
                // 
                // chkActive
                // 
                this.chkActive.AutoSize = true;
                this.chkActive.Location = new Point(120, 270);
                this.chkActive.Name = "chkActive";
                this.chkActive.Size = new Size(87, 17);
                this.chkActive.TabIndex = 8;
                this.chkActive.Text = "Active User";
                this.chkActive.UseVisualStyleBackColor = true;
                this.chkActive.CheckedChanged += new EventHandler(this.chkActive_CheckedChanged);
                // 
                // btnSave
                // 
                this.btnSave.BackColor = Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
                this.btnSave.FlatStyle = FlatStyle.Flat;
                this.btnSave.ForeColor = Color.White;
                this.btnSave.Location = new Point(80, 310);
                this.btnSave.Name = "btnSave";
                this.btnSave.Size = new Size(75, 30);
                this.btnSave.TabIndex = 9;
                this.btnSave.Text = "Save";
                this.btnSave.UseVisualStyleBackColor = false;
                this.btnSave.Click += new EventHandler(this.btnSave_Click);
                // 
                // btnUnblock
                // 
                this.btnUnblock.BackColor = Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
                this.btnUnblock.FlatStyle = FlatStyle.Flat;
                this.btnUnblock.ForeColor = Color.White;
                this.btnUnblock.Location = new Point(165, 310);
                this.btnUnblock.Name = "btnUnblock";
                this.btnUnblock.Size = new Size(75, 30);
                this.btnUnblock.TabIndex = 10;
                this.btnUnblock.Text = "Unblock";
                this.btnUnblock.UseVisualStyleBackColor = false;
                this.btnUnblock.Click += new EventHandler(this.btnUnblock_Click);
                // 
                // btnCancel
                // 
                this.btnCancel.BackColor = Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
                this.btnCancel.FlatStyle = FlatStyle.Flat;
                this.btnCancel.ForeColor = Color.White;
                this.btnCancel.Location = new Point(250, 310);
                this.btnCancel.Name = "btnCancel";
                this.btnCancel.Size = new Size(75, 30);
                this.btnCancel.TabIndex = 11;
                this.btnCancel.Text = "Cancel";
                this.btnCancel.UseVisualStyleBackColor = false;
                this.btnCancel.Click += new EventHandler(this.btnCancel_Click);



                // 
                // EditUserForm
                // 
                this.ClientSize = new Size(400, 370);
                this.Controls.Add(this.btnCancel);
                this.Controls.Add(this.btnUnblock);
                this.Controls.Add(this.btnSave);
                this.Controls.Add(this.chkActive);
                this.Controls.Add(this.cmbRoleID);
                this.Controls.Add(this.txtPassword);
                this.Controls.Add(this.txtPhone);
                this.Controls.Add(this.txtEmail);
                this.Controls.Add(this.txtFullName);
                this.Controls.Add(this.txtUsername);
                this.Controls.Add(this.lblUserId);
                this.Controls.Add(this.lblTitle);

                // Add labels for field names
                AddFieldLabels();

                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "EditUserForm";
                this.StartPosition = FormStartPosition.CenterParent;
                this.Text = "Edit User";
                this.ResumeLayout(false);
                this.PerformLayout();
            }

            private void AddFieldLabels()
            {
                // Username label
                Label lblUsername = new Label();
                lblUsername.AutoSize = true;
                lblUsername.Location = new Point(50, 93);
                lblUsername.Name = "lblUsername";
                lblUsername.Size = new Size(60, 13);
                lblUsername.Text = "Username:";
                this.Controls.Add(lblUsername);

                
                // Email label
                Label lblEmail = new Label();
                lblEmail.AutoSize = true;
                lblEmail.Location = new Point(50, 153);
                lblEmail.Name = "lblEmail";
                lblEmail.Size = new Size(35, 13);
                lblEmail.Text = "Email:";
                this.Controls.Add(lblEmail);

                // Phone label
                Label lblPhone = new Label();
                lblPhone.AutoSize = true;
                lblPhone.Location = new Point(50, 183);
                lblPhone.Name = "lblPhone";
                lblPhone.Size = new Size(41, 13);
                lblPhone.Text = "Phone:";
                this.Controls.Add(lblPhone);

                // Password label
                Label lblPassword = new Label();
                lblPassword.AutoSize = true;
                lblPassword.Location = new Point(50, 213);
                lblPassword.Name = "lblPassword";
                lblPassword.Size = new Size(56, 13);
                lblPassword.Text = "Password:";
                this.Controls.Add(lblPassword);

                // Role ID label
                Label lblRoleID = new Label();
                lblRoleID.AutoSize = true;
                lblRoleID.Location = new Point(50, 243);
                lblRoleID.Name = "lblRoleID";
                lblRoleID.Size = new Size(46, 13);
                lblRoleID.Text = "Role ID:";
                this.Controls.Add(lblRoleID);
            }

            private void UpdateUnblockButtonText()
            {
                if (chkActive.Checked)
                {
                    btnUnblock.Text = "Block User";
                    btnUnblock.BackColor = Color.FromArgb(255, 87, 87); // Red for block
                }
                else
                {
                    btnUnblock.Text = "Unblock User";
                    btnUnblock.BackColor = Color.FromArgb(76, 175, 80); // Green for unblock
                }
            }

            private void chkActive_CheckedChanged(object sender, EventArgs e)
            {
                UpdateUnblockButtonText();
            }

            private void btnSave_Click(object sender, EventArgs e)
            {
                if (ValidateInput())
                {
                    SaveUserChanges();
                }
            }

            private void btnUnblock_Click(object sender, EventArgs e)
            {
                // Toggle active status
                chkActive.Checked = !chkActive.Checked;
                SaveUserStatus();
            }

            private void btnCancel_Click(object sender, EventArgs e)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }

            private bool ValidateInput()
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUsername.Focus();
                    return false;
                }


                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter a phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPhone.Focus();
                    return false;
                }

                // Validate phone number (11 digits)
                if (txtPhone.Text.Length != 11 || !txtPhone.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Phone number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPhone.Focus();
                    return false;
                }

                // Validate email if provided
                if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtEmail.Focus();
                    return false;
                }

                // Validate Role ID selection
                if (cmbRoleID.SelectedItem == null)
                {
                    MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cmbRoleID.Focus();
                    return false;
                }

                return true;
            }

            private bool IsValidEmail(string email)
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }

            private void SaveUserChanges()
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Convert role selection to numeric value
                        string selectedRole = cmbRoleID.SelectedItem.ToString();
                        int roleId = selectedRole == "Admin" ? 1 : 2;

                        // Build query based on whether password is being updated
                        string query;
                        if (string.IsNullOrWhiteSpace(txtPassword.Text))
                        {
                            // Update without password
                            query = @"UPDATE users 
                        SET username = @Username, 
                            email = @Email, 
                            phone = @Phone,
                            role_id = @RoleId,
                            is_active = @IsActive
                        WHERE user_id = @UserId";
                        }
                        else
                        {
                            // Update with password
                            query = @"UPDATE users 
                        SET username = @Username, 
                            email = @Email, 
                            phone = @Phone,
                            role_id = @RoleId,
                            password_hash = @Password,
                            is_active = @IsActive
                        WHERE user_id = @UserId";
                        }

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", txtUsername.Text);
                            command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : (object)txtEmail.Text);
                            command.Parameters.AddWithValue("@Phone", txtPhone.Text);
                            command.Parameters.AddWithValue("@RoleId", roleId);
                            command.Parameters.AddWithValue("@IsActive", chkActive.Checked ? 1 : 0);
                            command.Parameters.AddWithValue("@UserId", userId);

                            // Only add password parameter if password is provided
                            if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                            {
                                command.Parameters.AddWithValue("@Password", txtPassword.Text);
                            }

                            int result = command.ExecuteNonQuery();

                            if (result > 0)
                            {
                                MessageBox.Show("User details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Failed to update user details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating user: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void SaveUserStatus()
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string query = @"UPDATE users
                    SET is_active = @IsActive
                    WHERE user_id = @UserId";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@IsActive", chkActive.Checked ? 1 : 0);
                            command.Parameters.AddWithValue("@UserId", userId);

                            int result = command.ExecuteNonQuery();

                            if (result > 0)
                            {
                                string action = chkActive.Checked ? "unblocked" : "blocked";
                                MessageBox.Show($"User {action} successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Failed to update user status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating user status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}