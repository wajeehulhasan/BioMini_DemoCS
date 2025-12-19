using System;
using System.Drawing;
using System.Windows.Forms;

namespace Xperix
{
    partial class BiominiExampe_CSharp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //Wajeeh
        private System.Windows.Forms.ComboBox cbFingerIndex;
        private System.Windows.Forms.Label label8;
        //Wajeeh

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Visual Effect Handlers
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Enabled)
            {
                // Lighten the button color on hover
                var currentColor = button.BackColor;
                button.BackColor = ControlPaint.Light(currentColor, 0.1f);
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.Enabled)
            {
                // Restore original button colors based on text
                switch (button.Text)
                {
                    case "Init":
                    case "Save Template":
                        button.BackColor = Color.FromArgb(0, 150, 136);
                        break;
                    case "Uninit":
                        button.BackColor = Color.FromArgb(189, 189, 189);
                        break;
                    case "Clear":
                    case "Delete All":
                    case "Delete Template":
                        button.BackColor = Color.FromArgb(244, 67, 54);
                        break;
                    case "Start Capturing":
                    case "Capture Single":
                    case "Auto Capture":
                        button.BackColor = Color.FromArgb(33, 150, 243);
                        break;
                    case "Extract":
                    case "Update Template":
                        button.BackColor = Color.FromArgb(255, 152, 0);
                        break;
                    case "Enroll":
                        button.BackColor = Color.FromArgb(76, 175, 80);
                        break;
                    case "Verify":
                        button.BackColor = Color.FromArgb(156, 39, 176);
                        break;
                    case "Identify":
                        button.BackColor = Color.FromArgb(103, 58, 183);
                        break;
                    case "Save Image":
                        button.BackColor = Color.FromArgb(255, 193, 7);
                        break;
                    case "Update":
                        button.BackColor = Color.FromArgb(96, 125, 139);
                        break;
                }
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button btnInit;
            System.Windows.Forms.Button btnUninit;
            System.Windows.Forms.Button btnClear;
            System.Windows.Forms.Button btnStartCapturing;
            System.Windows.Forms.Button btnExtract;
            System.Windows.Forms.Button btnEnroll;
            System.Windows.Forms.Button btnVerify;
            System.Windows.Forms.Button btnIdentify;
            System.Windows.Forms.Button btnSaveTemplate;
            System.Windows.Forms.Button btnSaveImage;
            System.Windows.Forms.Button btnAbortCapturing;
            System.Windows.Forms.Button btnCaptureSingle;
            System.Windows.Forms.Button btnUpdate;
            System.Windows.Forms.Button btnDeleteAll;
            System.Windows.Forms.Button btnUpdateTemplate;
            System.Windows.Forms.Button btnDeleteTemplate;
            System.Windows.Forms.Button btnAutoCapture;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BiominiExampe_CSharp));
            this.tbxMessage = new System.Windows.Forms.TextBox();
            this.pbImageFrame = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbScannerList = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbEnDetectFakeAdvanced = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbFakeLevel = new System.Windows.Forms.ComboBox();
            this.cbDetectCore = new System.Windows.Forms.CheckBox();
            this.nudSensitivity = new System.Windows.Forms.NumericUpDown();
            this.nudBrightness = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbTimeout = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbScanTemplateType = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbFingerIndex = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbFastMode = new System.Windows.Forms.CheckBox();
            this.cbSecurityLevel = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lvFingerDataList = new System.Windows.Forms.ListView();
            this.rbtnOneTemplateAdvanced = new System.Windows.Forms.RadioButton();
            this.rbtnTwoTemplateNormal = new System.Windows.Forms.RadioButton();
            this.rbtnOneTemplateNormal = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rbtnOneTemplateNormal2 = new System.Windows.Forms.RadioButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.cbLanguage = new System.Windows.Forms.ComboBox();
            this.cbEnrollUI = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbQuality = new System.Windows.Forms.ComboBox();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelMain = new System.Windows.Forms.Panel();
            btnInit = new System.Windows.Forms.Button();
            btnUninit = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            btnStartCapturing = new System.Windows.Forms.Button();
            btnExtract = new System.Windows.Forms.Button();
            btnEnroll = new System.Windows.Forms.Button();
            btnVerify = new System.Windows.Forms.Button();
            btnIdentify = new System.Windows.Forms.Button();
            btnSaveTemplate = new System.Windows.Forms.Button();
            btnSaveImage = new System.Windows.Forms.Button();
            btnAbortCapturing = new System.Windows.Forms.Button();
            btnCaptureSingle = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDeleteAll = new System.Windows.Forms.Button();
            btnUpdateTemplate = new System.Windows.Forms.Button();
            btnDeleteTemplate = new System.Windows.Forms.Button();
            btnAutoCapture = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageFrame)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSensitivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBrightness)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnInit
            // 
            btnInit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            btnInit.FlatAppearance.BorderSize = 0;
            btnInit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnInit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnInit.ForeColor = System.Drawing.Color.White;
            btnInit.Location = new System.Drawing.Point(15, 15);
            btnInit.Name = "btnInit";
            btnInit.Size = new System.Drawing.Size(80, 30);
            btnInit.TabIndex = 0;
            btnInit.Text = "Init";
            btnInit.UseVisualStyleBackColor = false;
            btnInit.Click += new System.EventHandler(this.btnInit_Click);
            btnInit.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnInit.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnUninit
            // 
            btnUninit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            btnUninit.Enabled = false;
            btnUninit.FlatAppearance.BorderSize = 0;
            btnUninit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUninit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnUninit.ForeColor = System.Drawing.Color.White;
            btnUninit.Location = new System.Drawing.Point(195, 15);
            btnUninit.Name = "btnUninit";
            btnUninit.Size = new System.Drawing.Size(80, 30);
            btnUninit.TabIndex = 1;
            btnUninit.Text = "Uninit";
            btnUninit.UseVisualStyleBackColor = false;
            btnUninit.Click += new System.EventHandler(this.btnUninit_Click);
            btnUninit.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnUninit.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnClear
            // 
            btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            btnClear.Enabled = false;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location = new System.Drawing.Point(395, 425);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(80, 30);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += new System.EventHandler(this.btnClear_Click);
            btnClear.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnClear.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnStartCapturing
            // 
            btnStartCapturing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            btnStartCapturing.FlatAppearance.BorderSize = 0;
            btnStartCapturing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStartCapturing.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnStartCapturing.ForeColor = System.Drawing.Color.White;
            btnStartCapturing.Location = new System.Drawing.Point(10, 20);
            btnStartCapturing.Name = "btnStartCapturing";
            btnStartCapturing.Size = new System.Drawing.Size(120, 35);
            btnStartCapturing.TabIndex = 10;
            btnStartCapturing.Text = "Start Capturing";
            btnStartCapturing.UseVisualStyleBackColor = false;
            btnStartCapturing.Click += new System.EventHandler(this.btnStartCapturing_Click);
            btnStartCapturing.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnStartCapturing.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnExtract
            // 
            btnExtract.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            btnExtract.Enabled = false;
            btnExtract.FlatAppearance.BorderSize = 0;
            btnExtract.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnExtract.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnExtract.ForeColor = System.Drawing.Color.White;
            btnExtract.Location = new System.Drawing.Point(110, 43);
            btnExtract.Name = "btnExtract";
            btnExtract.Size = new System.Drawing.Size(80, 30);
            btnExtract.TabIndex = 11;
            btnExtract.Text = "Extract";
            btnExtract.UseVisualStyleBackColor = false;
            btnExtract.Visible = false;
            btnExtract.Click += new System.EventHandler(this.btnExtract_Click);
            btnExtract.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnExtract.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnEnroll
            // 
            btnEnroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            btnEnroll.Enabled = false;
            btnEnroll.FlatAppearance.BorderSize = 0;
            btnEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEnroll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnEnroll.ForeColor = System.Drawing.Color.White;
            btnEnroll.Location = new System.Drawing.Point(10, 165);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new System.Drawing.Size(110, 30);
            btnEnroll.TabIndex = 12;
            btnEnroll.Text = "Enroll";
            btnEnroll.UseVisualStyleBackColor = false;
            btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            btnEnroll.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnEnroll.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnVerify
            // 
            btnVerify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            btnVerify.Enabled = false;
            btnVerify.FlatAppearance.BorderSize = 0;
            btnVerify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVerify.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnVerify.ForeColor = System.Drawing.Color.White;
            btnVerify.Location = new System.Drawing.Point(120, 78);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new System.Drawing.Size(90, 30);
            btnVerify.TabIndex = 13;
            btnVerify.Text = "Verify";
            btnVerify.UseVisualStyleBackColor = false;
            btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            btnVerify.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnVerify.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnIdentify
            // 
            btnIdentify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(58)))), ((int)(((byte)(183)))));
            btnIdentify.Enabled = false;
            btnIdentify.FlatAppearance.BorderSize = 0;
            btnIdentify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnIdentify.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnIdentify.ForeColor = System.Drawing.Color.White;
            btnIdentify.Location = new System.Drawing.Point(120, 110);
            btnIdentify.Name = "btnIdentify";
            btnIdentify.Size = new System.Drawing.Size(90, 30);
            btnIdentify.TabIndex = 15;
            btnIdentify.Text = "Identify";
            btnIdentify.UseVisualStyleBackColor = false;
            btnIdentify.Click += new System.EventHandler(this.btnIdentify_Click);
            btnIdentify.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnIdentify.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnSaveTemplate
            // 
            btnSaveTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            btnSaveTemplate.Enabled = false;
            btnSaveTemplate.FlatAppearance.BorderSize = 0;
            btnSaveTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveTemplate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnSaveTemplate.ForeColor = System.Drawing.Color.White;
            btnSaveTemplate.Location = new System.Drawing.Point(135, 210);
            btnSaveTemplate.Name = "btnSaveTemplate";
            btnSaveTemplate.Size = new System.Drawing.Size(110, 30);
            btnSaveTemplate.TabIndex = 16;
            btnSaveTemplate.Text = "Save Template";
            btnSaveTemplate.UseVisualStyleBackColor = false;
            btnSaveTemplate.Click += new System.EventHandler(this.btnSaveTemplate_Click);
            btnSaveTemplate.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnSaveTemplate.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnSaveImage
            // 
            btnSaveImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            btnSaveImage.FlatAppearance.BorderSize = 0;
            btnSaveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveImage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnSaveImage.ForeColor = System.Drawing.Color.White;
            btnSaveImage.Location = new System.Drawing.Point(15, 55);
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.Size = new System.Drawing.Size(105, 35);
            btnSaveImage.TabIndex = 17;
            btnSaveImage.Text = "Save Image";
            btnSaveImage.UseVisualStyleBackColor = false;
            btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            btnSaveImage.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnSaveImage.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnAbortCapturing
            // 
            btnAbortCapturing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            btnAbortCapturing.Enabled = false;
            btnAbortCapturing.FlatAppearance.BorderSize = 0;
            btnAbortCapturing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAbortCapturing.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnAbortCapturing.ForeColor = System.Drawing.Color.White;
            btnAbortCapturing.Location = new System.Drawing.Point(110, 20);
            btnAbortCapturing.Name = "btnAbortCapturing";
            btnAbortCapturing.Size = new System.Drawing.Size(80, 35);
            btnAbortCapturing.TabIndex = 13;
            btnAbortCapturing.Text = "Abort";
            btnAbortCapturing.UseVisualStyleBackColor = false;
            btnAbortCapturing.Visible = false;
            btnAbortCapturing.Click += new System.EventHandler(this.btnAbortCapturing_Click);
            btnAbortCapturing.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnAbortCapturing.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnCaptureSingle
            // 
            btnCaptureSingle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            btnCaptureSingle.Enabled = false;
            btnCaptureSingle.FlatAppearance.BorderSize = 0;
            btnCaptureSingle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCaptureSingle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnCaptureSingle.ForeColor = System.Drawing.Color.White;
            btnCaptureSingle.Location = new System.Drawing.Point(10, 43);
            btnCaptureSingle.Name = "btnCaptureSingle";
            btnCaptureSingle.Size = new System.Drawing.Size(95, 30);
            btnCaptureSingle.TabIndex = 14;
            btnCaptureSingle.Text = "Capture Single";
            btnCaptureSingle.UseVisualStyleBackColor = false;
            btnCaptureSingle.Visible = false;
            btnCaptureSingle.Click += new System.EventHandler(this.btnCaptureSingle_Click);
            btnCaptureSingle.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnCaptureSingle.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            btnUpdate.Enabled = false;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnUpdate.ForeColor = System.Drawing.Color.White;
            btnUpdate.Location = new System.Drawing.Point(105, 15);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(80, 30);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            btnUpdate.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnUpdate.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            btnDeleteAll.Enabled = false;
            btnDeleteAll.FlatAppearance.BorderSize = 0;
            btnDeleteAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDeleteAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnDeleteAll.ForeColor = System.Drawing.Color.White;
            btnDeleteAll.Location = new System.Drawing.Point(135, 165);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new System.Drawing.Size(110, 30);
            btnDeleteAll.TabIndex = 20;
            btnDeleteAll.Text = "Delete All";
            btnDeleteAll.UseVisualStyleBackColor = false;
            btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            btnDeleteAll.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnDeleteAll.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnUpdateTemplate
            // 
            btnUpdateTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            btnUpdateTemplate.Enabled = false;
            btnUpdateTemplate.FlatAppearance.BorderSize = 0;
            btnUpdateTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdateTemplate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnUpdateTemplate.ForeColor = System.Drawing.Color.White;
            btnUpdateTemplate.Location = new System.Drawing.Point(10, 188);
            btnUpdateTemplate.Name = "btnUpdateTemplate";
            btnUpdateTemplate.Size = new System.Drawing.Size(110, 30);
            btnUpdateTemplate.TabIndex = 21;
            btnUpdateTemplate.Text = "Update Template";
            btnUpdateTemplate.UseVisualStyleBackColor = false;
            btnUpdateTemplate.Click += new System.EventHandler(this.btnUpdateTemplate_Click);
            btnUpdateTemplate.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnUpdateTemplate.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnDeleteTemplate
            // 
            btnDeleteTemplate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            btnDeleteTemplate.Enabled = false;
            btnDeleteTemplate.FlatAppearance.BorderSize = 0;
            btnDeleteTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDeleteTemplate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnDeleteTemplate.ForeColor = System.Drawing.Color.White;
            btnDeleteTemplate.Location = new System.Drawing.Point(135, 188);
            btnDeleteTemplate.Name = "btnDeleteTemplate";
            btnDeleteTemplate.Size = new System.Drawing.Size(110, 30);
            btnDeleteTemplate.TabIndex = 22;
            btnDeleteTemplate.Text = "Delete Template";
            btnDeleteTemplate.UseVisualStyleBackColor = false;
            btnDeleteTemplate.Click += new System.EventHandler(this.btnDeleteTemplate_Click);
            btnDeleteTemplate.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnDeleteTemplate.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnAutoCapture
            // 
            btnAutoCapture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            btnAutoCapture.Enabled = false;
            btnAutoCapture.FlatAppearance.BorderSize = 0;
            btnAutoCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAutoCapture.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnAutoCapture.ForeColor = System.Drawing.Color.White;
            btnAutoCapture.Location = new System.Drawing.Point(10, 76);
            btnAutoCapture.Name = "btnAutoCapture";
            btnAutoCapture.Size = new System.Drawing.Size(110, 30);
            btnAutoCapture.TabIndex = 18;
            btnAutoCapture.Text = "Auto Capture";
            btnAutoCapture.UseVisualStyleBackColor = false;
            btnAutoCapture.Visible = false;
            btnAutoCapture.Click += new System.EventHandler(this.btnAutoCapture_Click);
            btnAutoCapture.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            btnAutoCapture.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // tbxMessage
            // 
            this.tbxMessage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tbxMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbxMessage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxMessage.Location = new System.Drawing.Point(15, 425);
            this.tbxMessage.Multiline = true;
            this.tbxMessage.Name = "tbxMessage";
            this.tbxMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbxMessage.Size = new System.Drawing.Size(370, 68);
            this.tbxMessage.TabIndex = 2;
            this.tbxMessage.WordWrap = false;
            this.tbxMessage.Enter += new System.EventHandler(this.TextBox_Enter);
            this.tbxMessage.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // pbImageFrame
            // 
            this.pbImageFrame.BackColor = System.Drawing.Color.White;
            this.pbImageFrame.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbImageFrame.Location = new System.Drawing.Point(215, 15);
            this.pbImageFrame.Name = "pbImageFrame";
            this.pbImageFrame.Size = new System.Drawing.Size(240, 265);
            this.pbImageFrame.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImageFrame.TabIndex = 4;
            this.pbImageFrame.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(15, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Scanner List";
            // 
            // lbScannerList
            // 
            this.lbScannerList.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbScannerList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbScannerList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbScannerList.FormattingEnabled = true;
            this.lbScannerList.ItemHeight = 15;
            this.lbScannerList.Location = new System.Drawing.Point(15, 230);
            this.lbScannerList.Name = "lbScannerList";
            this.lbScannerList.Size = new System.Drawing.Size(190, 62);
            this.lbScannerList.TabIndex = 6;
            this.lbScannerList.SelectedValueChanged += new System.EventHandler(this.lbScannerList_SelectedValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.cbEnDetectFakeAdvanced);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cbFakeLevel);
            this.groupBox1.Controls.Add(this.cbDetectCore);
            this.groupBox1.Controls.Add(this.nudSensitivity);
            this.groupBox1.Controls.Add(this.nudBrightness);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cbTimeout);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox1.Location = new System.Drawing.Point(15, 140);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(190, 145);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Scanner Parameters";
            this.groupBox1.Visible = false;
            // 
            // cbEnDetectFakeAdvanced
            // 
            this.cbEnDetectFakeAdvanced.AutoSize = true;
            this.cbEnDetectFakeAdvanced.Enabled = false;
            this.cbEnDetectFakeAdvanced.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbEnDetectFakeAdvanced.Location = new System.Drawing.Point(135, 120);
            this.cbEnDetectFakeAdvanced.Name = "cbEnDetectFakeAdvanced";
            this.cbEnDetectFakeAdvanced.Size = new System.Drawing.Size(40, 17);
            this.cbEnDetectFakeAdvanced.TabIndex = 9;
            this.cbEnDetectFakeAdvanced.Text = "Ex";
            this.cbEnDetectFakeAdvanced.UseVisualStyleBackColor = true;
            this.cbEnDetectFakeAdvanced.CheckedChanged += new System.EventHandler(this.cbEnDetectFakeAdvanced_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(10, 120);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "FakeLevel";
            // 
            // cbFakeLevel
            // 
            this.cbFakeLevel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbFakeLevel.Enabled = false;
            this.cbFakeLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFakeLevel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFakeLevel.FormattingEnabled = true;
            this.cbFakeLevel.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cbFakeLevel.Location = new System.Drawing.Point(80, 117);
            this.cbFakeLevel.Name = "cbFakeLevel";
            this.cbFakeLevel.Size = new System.Drawing.Size(50, 21);
            this.cbFakeLevel.TabIndex = 7;
            this.cbFakeLevel.SelectedIndexChanged += new System.EventHandler(this.cbFakeLevel_SelectedIndexChanged);
            // 
            // cbDetectCore
            // 
            this.cbDetectCore.AutoSize = true;
            this.cbDetectCore.Enabled = false;
            this.cbDetectCore.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDetectCore.Location = new System.Drawing.Point(10, 93);
            this.cbDetectCore.Name = "cbDetectCore";
            this.cbDetectCore.Size = new System.Drawing.Size(85, 17);
            this.cbDetectCore.TabIndex = 6;
            this.cbDetectCore.Text = "Detect Core";
            this.cbDetectCore.UseVisualStyleBackColor = true;
            this.cbDetectCore.CheckedChanged += new System.EventHandler(this.cbDetectCore_CheckedChanged);
            // 
            // nudSensitivity
            // 
            this.nudSensitivity.BackColor = System.Drawing.Color.WhiteSmoke;
            this.nudSensitivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSensitivity.Enabled = false;
            this.nudSensitivity.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSensitivity.Location = new System.Drawing.Point(95, 66);
            this.nudSensitivity.Name = "nudSensitivity";
            this.nudSensitivity.Size = new System.Drawing.Size(50, 22);
            this.nudSensitivity.TabIndex = 5;
            this.nudSensitivity.ValueChanged += new System.EventHandler(this.nudSensitivity_ValueChanged);
            // 
            // nudBrightness
            // 
            this.nudBrightness.BackColor = System.Drawing.Color.WhiteSmoke;
            this.nudBrightness.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudBrightness.Enabled = false;
            this.nudBrightness.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudBrightness.Location = new System.Drawing.Point(95, 42);
            this.nudBrightness.Name = "nudBrightness";
            this.nudBrightness.Size = new System.Drawing.Size(50, 22);
            this.nudBrightness.TabIndex = 4;
            this.nudBrightness.ValueChanged += new System.EventHandler(this.nudBrightness_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Sensitivity";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Brightness";
            // 
            // cbTimeout
            // 
            this.cbTimeout.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbTimeout.Enabled = false;
            this.cbTimeout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbTimeout.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTimeout.FormattingEnabled = true;
            this.cbTimeout.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3",
            "4",
            "5*"});
            this.cbTimeout.Location = new System.Drawing.Point(80, 19);
            this.cbTimeout.Name = "cbTimeout";
            this.cbTimeout.Size = new System.Drawing.Size(50, 21);
            this.cbTimeout.TabIndex = 1;
            this.cbTimeout.SelectedIndexChanged += new System.EventHandler(this.cbTimeout_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Timeout";
            // 
            // cbScanTemplateType
            // 
            this.cbScanTemplateType.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbScanTemplateType.Enabled = false;
            this.cbScanTemplateType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbScanTemplateType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbScanTemplateType.FormattingEnabled = true;
            this.cbScanTemplateType.Location = new System.Drawing.Point(50, 134);
            this.cbScanTemplateType.Name = "cbScanTemplateType";
            this.cbScanTemplateType.Size = new System.Drawing.Size(150, 23);
            this.cbScanTemplateType.TabIndex = 13;
            this.cbScanTemplateType.SelectedIndexChanged += new System.EventHandler(this.cbScanTemplateType_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label9.Location = new System.Drawing.Point(10, 119);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 15);
            this.label9.TabIndex = 13;
            this.label9.Text = "Template Type: ";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(btnAutoCapture);
            this.groupBox2.Controls.Add(btnCaptureSingle);
            this.groupBox2.Controls.Add(btnAbortCapturing);
            this.groupBox2.Controls.Add(btnExtract);
            this.groupBox2.Controls.Add(btnSaveImage);
            this.groupBox2.Controls.Add(btnStartCapturing);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox2.Location = new System.Drawing.Point(15, 295);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(240, 90);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Use Scanner";
            // 
            // cbFingerIndex
            // 
            this.cbFingerIndex.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbFingerIndex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFingerIndex.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFingerIndex.FormattingEnabled = true;
            this.cbFingerIndex.Items.AddRange(new object[] {
            "Right Thumb",
            "Right Index",
            "Right Middle",
            "Right Ring",
            "Right Little",
            "Left Thumb",
            "Left Index",
            "Left Middle",
            "Left Ring",
            "Left Little"});
            this.cbFingerIndex.Location = new System.Drawing.Point(100, 53);
            this.cbFingerIndex.Name = "cbFingerIndex";
            this.cbFingerIndex.Size = new System.Drawing.Size(110, 23);
            this.cbFingerIndex.TabIndex = 29;
            this.cbFingerIndex.SelectedIndexChanged += new System.EventHandler(this.cbFingerIndex_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(15, 56);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 15);
            this.label8.TabIndex = 28;
            this.label8.Text = "Finger Index:";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.White;
            this.groupBox3.Controls.Add(btnIdentify);
            this.groupBox3.Controls.Add(btnVerify);
            this.groupBox3.Controls.Add(this.cbFastMode);
            this.groupBox3.Controls.Add(this.cbSecurityLevel);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox3.Location = new System.Drawing.Point(215, 280);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(240, 140);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Match";
            // 
            // cbFastMode
            // 
            this.cbFastMode.AutoSize = true;
            this.cbFastMode.Enabled = false;
            this.cbFastMode.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFastMode.Location = new System.Drawing.Point(10, 57);
            this.cbFastMode.Name = "cbFastMode";
            this.cbFastMode.Size = new System.Drawing.Size(79, 17);
            this.cbFastMode.TabIndex = 7;
            this.cbFastMode.Text = "Fast Mode";
            this.cbFastMode.UseVisualStyleBackColor = true;
            this.cbFastMode.CheckedChanged += new System.EventHandler(this.cbFastMode_CheckedChanged);
            // 
            // cbSecurityLevel
            // 
            this.cbSecurityLevel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbSecurityLevel.Enabled = false;
            this.cbSecurityLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSecurityLevel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSecurityLevel.FormattingEnabled = true;
            this.cbSecurityLevel.Items.AddRange(new object[] {
            "1 (FAR1/100)",
            "2 (1/1,000)",
            "3 (1/10,000)",
            "4*(1/100,000)",
            "5 (1/1,000,000)",
            "6 (1/10,000,000)",
            "7 (1/100,000,000)"});
            this.cbSecurityLevel.Location = new System.Drawing.Point(100, 25);
            this.cbSecurityLevel.Name = "cbSecurityLevel";
            this.cbSecurityLevel.Size = new System.Drawing.Size(125, 21);
            this.cbSecurityLevel.TabIndex = 13;
            this.cbSecurityLevel.SelectedIndexChanged += new System.EventHandler(this.cbSecurityLevel_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(10, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Security Level";
            // 
            // lvFingerDataList
            // 
            this.lvFingerDataList.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lvFingerDataList.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lvFingerDataList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvFingerDataList.Enabled = false;
            this.lvFingerDataList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lvFingerDataList.FullRowSelect = true;
            this.lvFingerDataList.GridLines = true;
            this.lvFingerDataList.HideSelection = false;
            this.lvFingerDataList.Location = new System.Drawing.Point(465, 15);
            this.lvFingerDataList.MultiSelect = false;
            this.lvFingerDataList.Name = "lvFingerDataList";
            this.lvFingerDataList.Size = new System.Drawing.Size(295, 265);
            this.lvFingerDataList.TabIndex = 19;
            this.lvFingerDataList.UseCompatibleStateImageBehavior = false;
            this.lvFingerDataList.View = System.Windows.Forms.View.Details;
            // 
            // rbtnOneTemplateAdvanced
            // 
            this.rbtnOneTemplateAdvanced.AutoSize = true;
            this.rbtnOneTemplateAdvanced.Enabled = false;
            this.rbtnOneTemplateAdvanced.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnOneTemplateAdvanced.Location = new System.Drawing.Point(10, 57);
            this.rbtnOneTemplateAdvanced.Name = "rbtnOneTemplateAdvanced";
            this.rbtnOneTemplateAdvanced.Size = new System.Drawing.Size(139, 17);
            this.rbtnOneTemplateAdvanced.TabIndex = 23;
            this.rbtnOneTemplateAdvanced.TabStop = true;
            this.rbtnOneTemplateAdvanced.Text = "1-Template Advanced";
            this.rbtnOneTemplateAdvanced.UseVisualStyleBackColor = true;
            // 
            // rbtnTwoTemplateNormal
            // 
            this.rbtnTwoTemplateNormal.AutoSize = true;
            this.rbtnTwoTemplateNormal.Enabled = false;
            this.rbtnTwoTemplateNormal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnTwoTemplateNormal.Location = new System.Drawing.Point(10, 74);
            this.rbtnTwoTemplateNormal.Name = "rbtnTwoTemplateNormal";
            this.rbtnTwoTemplateNormal.Size = new System.Drawing.Size(139, 17);
            this.rbtnTwoTemplateNormal.TabIndex = 24;
            this.rbtnTwoTemplateNormal.TabStop = true;
            this.rbtnTwoTemplateNormal.Text = "2-Template Advanced";
            this.rbtnTwoTemplateNormal.UseVisualStyleBackColor = true;
            // 
            // rbtnOneTemplateNormal
            // 
            this.rbtnOneTemplateNormal.AutoSize = true;
            this.rbtnOneTemplateNormal.Enabled = false;
            this.rbtnOneTemplateNormal.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnOneTemplateNormal.Location = new System.Drawing.Point(10, 23);
            this.rbtnOneTemplateNormal.Name = "rbtnOneTemplateNormal";
            this.rbtnOneTemplateNormal.Size = new System.Drawing.Size(83, 17);
            this.rbtnOneTemplateNormal.TabIndex = 25;
            this.rbtnOneTemplateNormal.TabStop = true;
            this.rbtnOneTemplateNormal.Text = "1-Template";
            this.rbtnOneTemplateNormal.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.White;
            this.groupBox4.Controls.Add(this.rbtnOneTemplateNormal2);
            this.groupBox4.Controls.Add(this.rbtnOneTemplateNormal);
            this.groupBox4.Controls.Add(this.rbtnTwoTemplateNormal);
            this.groupBox4.Controls.Add(this.rbtnOneTemplateAdvanced);
            this.groupBox4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox4.Location = new System.Drawing.Point(10, 23);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(190, 90);
            this.groupBox4.TabIndex = 26;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Enroll Mode";
            // 
            // rbtnOneTemplateNormal2
            // 
            this.rbtnOneTemplateNormal2.AutoSize = true;
            this.rbtnOneTemplateNormal2.Enabled = false;
            this.rbtnOneTemplateNormal2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnOneTemplateNormal2.Location = new System.Drawing.Point(10, 40);
            this.rbtnOneTemplateNormal2.Name = "rbtnOneTemplateNormal2";
            this.rbtnOneTemplateNormal2.Size = new System.Drawing.Size(83, 17);
            this.rbtnOneTemplateNormal2.TabIndex = 26;
            this.rbtnOneTemplateNormal2.TabStop = true;
            this.rbtnOneTemplateNormal2.Text = "2-Template";
            this.rbtnOneTemplateNormal2.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.Color.White;
            this.groupBox5.Controls.Add(this.groupBox6);
            this.groupBox5.Controls.Add(this.cbEnrollUI);
            this.groupBox5.Controls.Add(this.label5);
            this.groupBox5.Controls.Add(this.cbQuality);
            this.groupBox5.Controls.Add(this.groupBox4);
            this.groupBox5.Controls.Add(btnDeleteTemplate);
            this.groupBox5.Controls.Add(btnUpdateTemplate);
            this.groupBox5.Controls.Add(btnDeleteAll);
            this.groupBox5.Controls.Add(btnEnroll);
            this.groupBox5.Controls.Add(btnSaveTemplate);
            this.groupBox5.Controls.Add(this.cbScanTemplateType);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox5.Location = new System.Drawing.Point(465, 280);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(295, 235);
            this.groupBox5.TabIndex = 27;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Template";
            // 
            // groupBox6
            // 
            this.groupBox6.BackColor = System.Drawing.Color.White;
            this.groupBox6.Controls.Add(this.cbLanguage);
            this.groupBox6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.groupBox6.Location = new System.Drawing.Point(200, 90);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(90, 50);
            this.groupBox6.TabIndex = 28;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Language";
            // 
            // cbLanguage
            // 
            this.cbLanguage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbLanguage.Enabled = false;
            this.cbLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbLanguage.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLanguage.FormattingEnabled = true;
            this.cbLanguage.Items.AddRange(new object[] {
            "EN",
            "KR",
            "PS"});
            this.cbLanguage.Location = new System.Drawing.Point(10, 20);
            this.cbLanguage.Name = "cbLanguage";
            this.cbLanguage.Size = new System.Drawing.Size(70, 21);
            this.cbLanguage.TabIndex = 0;
            this.cbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbLanguage_SelectedIndexChanged);
            // 
            // cbEnrollUI
            // 
            this.cbEnrollUI.AutoSize = true;
            this.cbEnrollUI.Enabled = false;
            this.cbEnrollUI.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbEnrollUI.Location = new System.Drawing.Point(210, 67);
            this.cbEnrollUI.Name = "cbEnrollUI";
            this.cbEnrollUI.Size = new System.Drawing.Size(65, 17);
            this.cbEnrollUI.TabIndex = 27;
            this.cbEnrollUI.Text = "EnrollUI";
            this.cbEnrollUI.UseVisualStyleBackColor = true;
            this.cbEnrollUI.CheckedChanged += new System.EventHandler(this.cbEnrollUI_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(210, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Quality";
            // 
            // cbQuality
            // 
            this.cbQuality.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbQuality.Enabled = false;
            this.cbQuality.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbQuality.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbQuality.FormattingEnabled = true;
            this.cbQuality.Items.AddRange(new object[] {
            "90",
            "80",
            "70",
            "60",
            "50",
            "40*",
            "30",
            "20",
            "10",
            "None"});
            this.cbQuality.Location = new System.Drawing.Point(210, 36);
            this.cbQuality.Name = "cbQuality";
            this.cbQuality.Size = new System.Drawing.Size(65, 21);
            this.cbQuality.TabIndex = 7;
            this.cbQuality.SelectedIndexChanged += new System.EventHandler(this.cbQuality_SelectedIndexChanged);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.pictureBox1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(784, 60);
            this.panelHeader.TabIndex = 30;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(55, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(215, 25);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "BioMini Scanner Demo";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(15, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(35, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.groupBox5);
            this.panelMain.Controls.Add(this.lvFingerDataList);
            this.panelMain.Controls.Add(this.groupBox3);
            this.panelMain.Controls.Add(this.cbFingerIndex);
            this.panelMain.Controls.Add(this.label8);
            this.panelMain.Controls.Add(this.groupBox2);
            this.panelMain.Controls.Add(this.groupBox1);
            this.panelMain.Controls.Add(this.lbScannerList);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.pbImageFrame);
            this.panelMain.Controls.Add(btnUpdate);
            this.panelMain.Controls.Add(btnClear);
            this.panelMain.Controls.Add(this.tbxMessage);
            this.panelMain.Controls.Add(btnUninit);
            this.panelMain.Controls.Add(btnInit);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(15);
            this.panelMain.Size = new System.Drawing.Size(784, 501);
            this.panelMain.TabIndex = 31;
            // 
            // BiominiExampe_CSharp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "BiominiExampe_CSharp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BioMini Scanner System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Biomini_Demo_FormClosing);
            this.Load += new System.EventHandler(this.Biomini_Demo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImageFrame)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSensitivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBrightness)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tbxMessage;
        private System.Windows.Forms.PictureBox pbImageFrame;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbScannerList;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudBrightness;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbTimeout;
        private System.Windows.Forms.NumericUpDown nudSensitivity;
        private System.Windows.Forms.CheckBox cbDetectCore;
        private System.Windows.Forms.CheckBox cbFastMode;
        private System.Windows.Forms.ComboBox cbSecurityLevel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbScanTemplateType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListView lvFingerDataList;
        private System.Windows.Forms.RadioButton rbtnOneTemplateAdvanced;
        private System.Windows.Forms.RadioButton rbtnTwoTemplateNormal;
        private System.Windows.Forms.RadioButton rbtnOneTemplateNormal;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.RadioButton rbtnOneTemplateNormal2;
        private System.Windows.Forms.ComboBox cbQuality;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.CheckBox cbEnrollUI;
        private System.Windows.Forms.ComboBox cbLanguage;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbFakeLevel;
        private System.Windows.Forms.CheckBox cbEnDetectFakeAdvanced;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelMain;
    }
}