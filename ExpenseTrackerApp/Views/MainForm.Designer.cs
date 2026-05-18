using System;
using System.Drawing;
using System.Windows.Forms;

namespace ExpenseTrackerApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Form Settings
            this.Text = "Expense Tracker System";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ========== PANELS ==========

            // Navigation Sidebar Panel
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavTransactions = new System.Windows.Forms.Button();
            this.btnNavCategories = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavProfile = new System.Windows.Forms.Button();
            this.btnNavChangePassword = new System.Windows.Forms.Button();
            this.btnNavLogout = new System.Windows.Forms.Button();

            // Login Panel
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblRegisterLink = new System.Windows.Forms.LinkLabel();
            this.lblLoginError = new System.Windows.Forms.Label();

            // Register Panel
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.txtRegFirstName = new System.Windows.Forms.TextBox();
            this.txtRegLastName = new System.Windows.Forms.TextBox();
            this.txtRegEmail = new System.Windows.Forms.TextBox();
            this.txtRegUsername = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.txtRegConfirmPassword = new System.Windows.Forms.TextBox();
            this.datePickerDOB = new System.Windows.Forms.DateTimePicker();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.lblRegError = new System.Windows.Forms.Label();
            this.lblRegSuccess = new System.Windows.Forms.Label();
            this.lblRegFirstName = new System.Windows.Forms.Label();
            this.lblRegLastName = new System.Windows.Forms.Label();
            this.lblRegEmail = new System.Windows.Forms.Label();
            this.lblRegUsername = new System.Windows.Forms.Label();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.lblRegConfirmPassword = new System.Windows.Forms.Label();
            this.lblRegDOB = new System.Windows.Forms.Label();

            // Dashboard Panel
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.lblDashTitle = new System.Windows.Forms.Label();
            this.grpIncome = new System.Windows.Forms.GroupBox();
            this.lblTotalIncome = new System.Windows.Forms.Label();
            this.grpExpense = new System.Windows.Forms.GroupBox();
            this.lblTotalExpense = new System.Windows.Forms.Label();
            this.grpBalance = new System.Windows.Forms.GroupBox();
            this.lblBalance = new System.Windows.Forms.Label();
            this.grpRecent = new System.Windows.Forms.GroupBox();
            this.dgvRecentTransactions = new System.Windows.Forms.DataGridView();
            this.btnRefreshDashboard = new System.Windows.Forms.Button();

            // Transactions Panel
            this.pnlTransactions = new System.Windows.Forms.Panel();
            this.lblTransTitle = new System.Windows.Forms.Label();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.grpTransForm = new System.Windows.Forms.GroupBox();
            this.cmbTransCategory = new System.Windows.Forms.ComboBox();
            this.cmbTransType = new System.Windows.Forms.ComboBox();
            this.txtTransAmount = new System.Windows.Forms.TextBox();
            this.datePickerTrans = new System.Windows.Forms.DateTimePicker();
            this.btnAddTransaction = new System.Windows.Forms.Button();
            this.btnUpdateTransaction = new System.Windows.Forms.Button();
            this.btnDeleteTransaction = new System.Windows.Forms.Button();
            this.btnClearTransForm = new System.Windows.Forms.Button();
            this.lblTransCategory = new System.Windows.Forms.Label();
            this.lblTransType = new System.Windows.Forms.Label();
            this.lblTransAmount = new System.Windows.Forms.Label();
            this.lblTransDate = new System.Windows.Forms.Label();
            this.lblTransError = new System.Windows.Forms.Label();

            // Categories Panel
            this.pnlCategories = new System.Windows.Forms.Panel();
            this.lblCatTitle = new System.Windows.Forms.Label();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.grpCatForm = new System.Windows.Forms.GroupBox();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.cmbCategoryType = new System.Windows.Forms.ComboBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.btnUpdateCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnClearCatForm = new System.Windows.Forms.Button();
            this.lblCatName = new System.Windows.Forms.Label();
            this.lblCatType = new System.Windows.Forms.Label();
            this.lblCatError = new System.Windows.Forms.Label();

            // Profile Panel
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.txtProfileFirstName = new System.Windows.Forms.TextBox();
            this.txtProfileLastName = new System.Windows.Forms.TextBox();
            this.txtProfileEmail = new System.Windows.Forms.TextBox();
            this.lblProfileUsername = new System.Windows.Forms.Label();
            this.datePickerProfileDOB = new System.Windows.Forms.DateTimePicker();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.btnCancelProfile = new System.Windows.Forms.Button();
            this.lblProfileMsg = new System.Windows.Forms.Label();
            this.lblProfileFirstName = new System.Windows.Forms.Label();
            this.lblProfileLastName = new System.Windows.Forms.Label();
            this.lblProfileEmail = new System.Windows.Forms.Label();
            this.lblProfileDOB = new System.Windows.Forms.Label();

            // Change Password Panel
            this.pnlChangePassword = new System.Windows.Forms.Panel();
            this.lblChPwdTitle = new System.Windows.Forms.Label();
            this.txtOldPassword = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmNewPassword = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnCancelPwd = new System.Windows.Forms.Button();
            this.lblPwdMsg = new System.Windows.Forms.Label();
            this.lblOldPassword = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();

            // Reports Panel
            this.pnlReports = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.grpMonthlyReport = new System.Windows.Forms.GroupBox();
            this.cmbReportMonth = new System.Windows.Forms.ComboBox();
            this.cmbReportYear = new System.Windows.Forms.ComboBox();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.grpDateRange = new System.Windows.Forms.GroupBox();
            this.datePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.datePickerTo = new System.Windows.Forms.DateTimePicker();
            this.btnGetSummary = new System.Windows.Forms.Button();
            this.lblReportIncome = new System.Windows.Forms.Label();
            this.lblReportExpense = new System.Windows.Forms.Label();
            this.lblReportBalance = new System.Windows.Forms.Label();
            this.rtbReportDetails = new System.Windows.Forms.RichTextBox();
            this.grpReportHistory = new System.Windows.Forms.GroupBox();
            this.dgvReportHistory = new System.Windows.Forms.DataGridView();

            // ========== NAVIGATION PANEL ==========
            this.pnlNavigation.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.grpIncome.SuspendLayout();
            this.grpExpense.SuspendLayout();
            this.grpBalance.SuspendLayout();
            this.grpRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).BeginInit();
            this.pnlTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.grpTransForm.SuspendLayout();
            this.pnlCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.grpCatForm.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.pnlChangePassword.SuspendLayout();
            this.pnlReports.SuspendLayout();
            this.grpMonthlyReport.SuspendLayout();
            this.grpDateRange.SuspendLayout();
            this.grpReportHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportHistory)).BeginInit();
            this.SuspendLayout();

            // ========== CONFIGURE NAVIGATION SIDEBAR ==========
            this.pnlNavigation.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavigation.Size = new System.Drawing.Size(220, 700);

            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(12, 20);
            this.lblWelcome.Size = new System.Drawing.Size(196, 50);
            this.lblWelcome.Text = "Welcome, User";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.StyleNavButton(this.btnNavDashboard);
            this.btnNavDashboard.Text = "📊 Dashboard";
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);

            this.StyleNavButton(this.btnNavTransactions);
            this.btnNavTransactions.Text = "💰 Transactions";
            this.btnNavTransactions.Click += new System.EventHandler(this.btnNavTransactions_Click);

            this.StyleNavButton(this.btnNavCategories);
            this.btnNavCategories.Text = "🏷️ Categories";
            this.btnNavCategories.Click += new System.EventHandler(this.btnNavCategories_Click);

            this.StyleNavButton(this.btnNavReports);
            this.btnNavReports.Text = "📄 Reports";
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);

            this.StyleNavButton(this.btnNavProfile);
            this.btnNavProfile.Text = "👤 Profile";
            this.btnNavProfile.Click += new System.EventHandler(this.btnNavProfile_Click);

            this.StyleNavButton(this.btnNavChangePassword);
            this.btnNavChangePassword.Text = "🔑 Change Password";
            this.btnNavChangePassword.Click += new System.EventHandler(this.btnNavChangePassword_Click);

            this.StyleNavButton(this.btnNavLogout);
            this.btnNavLogout.Text = "🚪 Logout";
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);

            this.pnlNavigation.Controls.Add(this.lblWelcome);
            this.pnlNavigation.Controls.Add(this.btnNavDashboard);
            this.pnlNavigation.Controls.Add(this.btnNavTransactions);
            this.pnlNavigation.Controls.Add(this.btnNavCategories);
            this.pnlNavigation.Controls.Add(this.btnNavReports);
            this.pnlNavigation.Controls.Add(this.btnNavProfile);
            this.pnlNavigation.Controls.Add(this.btnNavChangePassword);
            this.pnlNavigation.Controls.Add(this.btnNavLogout);

            // ========== LOGIN PANEL ==========
            this.pnlLogin.Location = new System.Drawing.Point(220, 0);
            this.pnlLogin.Size = new System.Drawing.Size(980, 700);
            this.pnlLogin.BackColor = System.Drawing.Color.White;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblTitle.Location = new System.Drawing.Point(340, 100);
            this.lblTitle.Size = new System.Drawing.Size(300, 62);
            this.lblTitle.Text = "Expense Tracker";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(390, 162);
            this.lblSubtitle.Size = new System.Drawing.Size(200, 28);
            this.lblSubtitle.Text = "Sign in to your account";

            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsername.Location = new System.Drawing.Point(340, 220);
            this.lblUsername.Size = new System.Drawing.Size(82, 23);
            this.lblUsername.Text = "Username:";

            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.Location = new System.Drawing.Point(340, 246);
            this.txtUsername.Size = new System.Drawing.Size(300, 32);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassword.Location = new System.Drawing.Point(340, 290);
            this.lblPassword.Size = new System.Drawing.Size(77, 23);
            this.lblPassword.Text = "Password:";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.Location = new System.Drawing.Point(340, 316);
            this.txtPassword.Size = new System.Drawing.Size(300, 32);
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtPassword.PasswordChar = '*';

            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(340, 370);
            this.btnLogin.Size = new System.Drawing.Size(300, 45);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lblRegisterLink.AutoSize = true;
            this.lblRegisterLink.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRegisterLink.LinkColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblRegisterLink.Location = new System.Drawing.Point(400, 430);
            this.lblRegisterLink.Size = new System.Drawing.Size(180, 23);
            this.lblRegisterLink.Text = "Don't have an account? Register";
            this.lblRegisterLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblRegisterLink_LinkClicked);

            this.lblLoginError.AutoSize = true;
            this.lblLoginError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoginError.ForeColor = System.Drawing.Color.Red;
            this.lblLoginError.Location = new System.Drawing.Point(340, 470);
            this.lblLoginError.Size = new System.Drawing.Size(0, 20);
            this.lblLoginError.Visible = false;

            this.pnlLogin.Controls.Add(this.lblTitle);
            this.pnlLogin.Controls.Add(this.lblSubtitle);
            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.lblRegisterLink);
            this.pnlLogin.Controls.Add(this.lblLoginError);

            // ========== REGISTER PANEL ==========
            this.pnlRegister.Location = new System.Drawing.Point(220, 0);
            this.pnlRegister.Size = new System.Drawing.Size(980, 700);
            this.pnlRegister.BackColor = System.Drawing.Color.White;
            this.pnlRegister.Visible = false;

            this.lblRegTitle.AutoSize = true;
            this.lblRegTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblRegTitle.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblRegTitle.Location = new System.Drawing.Point(370, 30);
            this.lblRegTitle.Size = new System.Drawing.Size(240, 54);
            this.lblRegTitle.Text = "Create Account";

            // First Name
            this.lblRegFirstName.AutoSize = true;
            this.lblRegFirstName.Location = new System.Drawing.Point(300, 100);
            this.lblRegFirstName.Size = new System.Drawing.Size(80, 20);
            this.lblRegFirstName.Text = "First Name:";

            this.txtRegFirstName.Location = new System.Drawing.Point(300, 125);
            this.txtRegFirstName.Size = new System.Drawing.Size(180, 27);

            // Last Name
            this.lblRegLastName.AutoSize = true;
            this.lblRegLastName.Location = new System.Drawing.Point(500, 100);
            this.lblRegLastName.Size = new System.Drawing.Size(79, 20);
            this.lblRegLastName.Text = "Last Name:";

            this.txtRegLastName.Location = new System.Drawing.Point(500, 125);
            this.txtRegLastName.Size = new System.Drawing.Size(180, 27);

            // Email
            this.lblRegEmail.AutoSize = true;
            this.lblRegEmail.Location = new System.Drawing.Point(300, 165);
            this.lblRegEmail.Size = new System.Drawing.Size(49, 20);
            this.lblRegEmail.Text = "Email:";

            this.txtRegEmail.Location = new System.Drawing.Point(300, 190);
            this.txtRegEmail.Size = new System.Drawing.Size(380, 27);

            // Username
            this.lblRegUsername.AutoSize = true;
            this.lblRegUsername.Location = new System.Drawing.Point(300, 230);
            this.lblRegUsername.Size = new System.Drawing.Size(78, 20);
            this.lblRegUsername.Text = "Username:";

            this.txtRegUsername.Location = new System.Drawing.Point(300, 255);
            this.txtRegUsername.Size = new System.Drawing.Size(380, 27);

            // Password
            this.lblRegPassword.AutoSize = true;
            this.lblRegPassword.Location = new System.Drawing.Point(300, 295);
            this.lblRegPassword.Size = new System.Drawing.Size(73, 20);
            this.lblRegPassword.Text = "Password:";

            this.txtRegPassword.Location = new System.Drawing.Point(300, 320);
            this.txtRegPassword.Size = new System.Drawing.Size(380, 27);
            this.txtRegPassword.PasswordChar = '*';

            // Confirm Password
            this.lblRegConfirmPassword.AutoSize = true;
            this.lblRegConfirmPassword.Location = new System.Drawing.Point(300, 360);
            this.lblRegConfirmPassword.Size = new System.Drawing.Size(127, 20);
            this.lblRegConfirmPassword.Text = "Confirm Password:";

            this.txtRegConfirmPassword.Location = new System.Drawing.Point(300, 385);
            this.txtRegConfirmPassword.Size = new System.Drawing.Size(380, 27);
            this.txtRegConfirmPassword.PasswordChar = '*';

            // Date of Birth
            this.lblRegDOB.AutoSize = true;
            this.lblRegDOB.Location = new System.Drawing.Point(300, 425);
            this.lblRegDOB.Size = new System.Drawing.Size(100, 20);
            this.lblRegDOB.Text = "Date of Birth:";

            this.datePickerDOB.Format = DateTimePickerFormat.Short;
            this.datePickerDOB.Location = new System.Drawing.Point(300, 450);
            this.datePickerDOB.Size = new System.Drawing.Size(150, 27);
            this.datePickerDOB.MaxDate = DateTime.Today;
            this.datePickerDOB.Value = DateTime.Today.AddYears(-18);

            // Buttons
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(300, 500);
            this.btnRegister.Size = new System.Drawing.Size(180, 40);
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.btnBackToLogin.BackColor = System.Drawing.Color.Gray;
            this.btnBackToLogin.FlatStyle = FlatStyle.Flat;
            this.btnBackToLogin.ForeColor = System.Drawing.Color.White;
            this.btnBackToLogin.Location = new System.Drawing.Point(500, 500);
            this.btnBackToLogin.Size = new System.Drawing.Size(180, 40);
            this.btnBackToLogin.Text = "Back to Login";
            this.btnBackToLogin.UseVisualStyleBackColor = false;
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);

            this.lblRegError.AutoSize = true;
            this.lblRegError.ForeColor = System.Drawing.Color.Red;
            this.lblRegError.Location = new System.Drawing.Point(300, 560);
            this.lblRegError.Size = new System.Drawing.Size(0, 20);
            this.lblRegError.Visible = false;

            this.lblRegSuccess.AutoSize = true;
            this.lblRegSuccess.ForeColor = System.Drawing.Color.Green;
            this.lblRegSuccess.Location = new System.Drawing.Point(300, 560);
            this.lblRegSuccess.Size = new System.Drawing.Size(0, 20);
            this.lblRegSuccess.Visible = false;

            this.pnlRegister.Controls.Add(this.lblRegTitle);
            this.pnlRegister.Controls.Add(this.lblRegFirstName);
            this.pnlRegister.Controls.Add(this.txtRegFirstName);
            this.pnlRegister.Controls.Add(this.lblRegLastName);
            this.pnlRegister.Controls.Add(this.txtRegLastName);
            this.pnlRegister.Controls.Add(this.lblRegEmail);
            this.pnlRegister.Controls.Add(this.txtRegEmail);
            this.pnlRegister.Controls.Add(this.lblRegUsername);
            this.pnlRegister.Controls.Add(this.txtRegUsername);
            this.pnlRegister.Controls.Add(this.lblRegPassword);
            this.pnlRegister.Controls.Add(this.txtRegPassword);
            this.pnlRegister.Controls.Add(this.lblRegConfirmPassword);
            this.pnlRegister.Controls.Add(this.txtRegConfirmPassword);
            this.pnlRegister.Controls.Add(this.lblRegDOB);
            this.pnlRegister.Controls.Add(this.datePickerDOB);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.btnBackToLogin);
            this.pnlRegister.Controls.Add(this.lblRegError);
            this.pnlRegister.Controls.Add(this.lblRegSuccess);

            // ========== DASHBOARD PANEL ==========
            this.pnlDashboard.Location = new System.Drawing.Point(220, 0);
            this.pnlDashboard.Size = new System.Drawing.Size(980, 700);
            this.pnlDashboard.BackColor = System.Drawing.Color.White;
            this.pnlDashboard.Visible = false;

            this.lblDashTitle.AutoSize = true;
            this.lblDashTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDashTitle.Location = new System.Drawing.Point(30, 20);
            this.lblDashTitle.Size = new System.Drawing.Size(176, 46);
            this.lblDashTitle.Text = "Dashboard";

            // Income GroupBox
            this.grpIncome.Location = new System.Drawing.Point(30, 80);
            this.grpIncome.Size = new System.Drawing.Size(290, 120);
            this.grpIncome.Text = "Total Income";
            this.grpIncome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpIncome.BackColor = System.Drawing.Color.FromArgb(230, 255, 230);

            this.lblTotalIncome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalIncome.ForeColor = System.Drawing.Color.Green;
            this.lblTotalIncome.Location = new System.Drawing.Point(20, 50);
            this.lblTotalIncome.Size = new System.Drawing.Size(250, 40);
            this.lblTotalIncome.Text = "ETB 0.00";
            this.lblTotalIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.grpIncome.Controls.Add(this.lblTotalIncome);

            // Expense GroupBox
            this.grpExpense.Location = new System.Drawing.Point(340, 80);
            this.grpExpense.Size = new System.Drawing.Size(290, 120);
            this.grpExpense.Text = "Total Expenses";
            this.grpExpense.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpExpense.BackColor = System.Drawing.Color.FromArgb(255, 230, 230);

            this.lblTotalExpense.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalExpense.ForeColor = System.Drawing.Color.Red;
            this.lblTotalExpense.Location = new System.Drawing.Point(20, 50);
            this.lblTotalExpense.Size = new System.Drawing.Size(250, 40);
            this.lblTotalExpense.Text = "ETB 0.00";
            this.lblTotalExpense.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.grpExpense.Controls.Add(this.lblTotalExpense);

            // Balance GroupBox
            this.grpBalance.Location = new System.Drawing.Point(650, 80);
            this.grpBalance.Size = new System.Drawing.Size(290, 120);
            this.grpBalance.Text = "Balance";
            this.grpBalance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpBalance.BackColor = System.Drawing.Color.FromArgb(230, 240, 255);

            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBalance.Location = new System.Drawing.Point(20, 50);
            this.lblBalance.Size = new System.Drawing.Size(250, 40);
            this.lblBalance.Text = "ETB 0.00";
            this.lblBalance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.grpBalance.Controls.Add(this.lblBalance);

            // Recent Transactions GroupBox
            this.grpRecent.Location = new System.Drawing.Point(30, 220);
            this.grpRecent.Size = new System.Drawing.Size(910, 430);
            this.grpRecent.Text = "Recent Transactions";
            this.grpRecent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            this.dgvRecentTransactions.Location = new System.Drawing.Point(10, 40);
            this.dgvRecentTransactions.Size = new System.Drawing.Size(890, 380);
            this.SetupTransactionGrid(this.dgvRecentTransactions);

            this.btnRefreshDashboard.Location = new System.Drawing.Point(850, 10);
            this.btnRefreshDashboard.Size = new System.Drawing.Size(50, 30);
            this.btnRefreshDashboard.Text = "⟳";
            this.btnRefreshDashboard.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnRefreshDashboard.ForeColor = System.Drawing.Color.White;
            this.btnRefreshDashboard.FlatStyle = FlatStyle.Flat;
            this.btnRefreshDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);

            this.grpRecent.Controls.Add(this.dgvRecentTransactions);
            this.grpRecent.Controls.Add(this.btnRefreshDashboard);

            this.pnlDashboard.Controls.Add(this.lblDashTitle);
            this.pnlDashboard.Controls.Add(this.grpIncome);
            this.pnlDashboard.Controls.Add(this.grpExpense);
            this.pnlDashboard.Controls.Add(this.grpBalance);
            this.pnlDashboard.Controls.Add(this.grpRecent);

            // ========== TRANSACTIONS PANEL ==========
            this.pnlTransactions.Location = new System.Drawing.Point(220, 0);
            this.pnlTransactions.Size = new System.Drawing.Size(980, 700);
            this.pnlTransactions.BackColor = System.Drawing.Color.White;
            this.pnlTransactions.Visible = false;

            this.lblTransTitle.AutoSize = true;
            this.lblTransTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTransTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTransTitle.Size = new System.Drawing.Size(219, 46);
            this.lblTransTitle.Text = "Transactions";

            // Transactions DataGridView
            this.dgvTransactions.Location = new System.Drawing.Point(30, 80);
            this.dgvTransactions.Size = new System.Drawing.Size(600, 300);
            this.SetupTransactionGrid(this.dgvTransactions);

            // Transaction Form GroupBox
            this.grpTransForm.Location = new System.Drawing.Point(650, 80);
            this.grpTransForm.Size = new System.Drawing.Size(300, 400);
            this.grpTransForm.Text = "Add/Edit Transaction";
            this.grpTransForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblTransCategory.Location = new System.Drawing.Point(15, 30);
            this.lblTransCategory.Size = new System.Drawing.Size(80, 25);
            this.lblTransCategory.Text = "Category:";

            this.cmbTransCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTransCategory.Location = new System.Drawing.Point(15, 55);
            this.cmbTransCategory.Size = new System.Drawing.Size(270, 28);

            this.lblTransType.Location = new System.Drawing.Point(15, 95);
            this.lblTransType.Size = new System.Drawing.Size(80, 25);
            this.lblTransType.Text = "Type:";

            this.cmbTransType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTransType.Items.AddRange(new object[] { "Income", "Expense" });
            this.cmbTransType.Location = new System.Drawing.Point(15, 120);
            this.cmbTransType.Size = new System.Drawing.Size(270, 28);
            this.cmbTransType.SelectedIndexChanged += new System.EventHandler(this.cmbTransType_SelectedIndexChanged);

            this.lblTransAmount.Location = new System.Drawing.Point(15, 160);
            this.lblTransAmount.Size = new System.Drawing.Size(80, 25);
            this.lblTransAmount.Text = "Amount:";

            this.txtTransAmount.Location = new System.Drawing.Point(15, 185);
            this.txtTransAmount.Size = new System.Drawing.Size(270, 27);

            this.lblTransDate.Location = new System.Drawing.Point(15, 225);
            this.lblTransDate.Size = new System.Drawing.Size(80, 25);
            this.lblTransDate.Text = "Date:";

            this.datePickerTrans.Format = DateTimePickerFormat.Short;
            this.datePickerTrans.Location = new System.Drawing.Point(15, 250);
            this.datePickerTrans.Size = new System.Drawing.Size(150, 27);
            this.datePickerTrans.Value = DateTime.Today;

            this.btnAddTransaction.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAddTransaction.FlatStyle = FlatStyle.Flat;
            this.btnAddTransaction.ForeColor = System.Drawing.Color.White;
            this.btnAddTransaction.Location = new System.Drawing.Point(15, 290);
            this.btnAddTransaction.Size = new System.Drawing.Size(130, 35);
            this.btnAddTransaction.Text = "Add";
            this.btnAddTransaction.UseVisualStyleBackColor = false;
            this.btnAddTransaction.Click += new System.EventHandler(this.btnAddTransaction_Click);

            this.btnUpdateTransaction.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnUpdateTransaction.FlatStyle = FlatStyle.Flat;
            this.btnUpdateTransaction.ForeColor = System.Drawing.Color.White;
            this.btnUpdateTransaction.Location = new System.Drawing.Point(155, 290);
            this.btnUpdateTransaction.Size = new System.Drawing.Size(130, 35);
            this.btnUpdateTransaction.Text = "Update";
            this.btnUpdateTransaction.UseVisualStyleBackColor = false;
            this.btnUpdateTransaction.Click += new System.EventHandler(this.btnUpdateTransaction_Click);

            this.btnDeleteTransaction.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDeleteTransaction.FlatStyle = FlatStyle.Flat;
            this.btnDeleteTransaction.ForeColor = System.Drawing.Color.White;
            this.btnDeleteTransaction.Location = new System.Drawing.Point(15, 335);
            this.btnDeleteTransaction.Size = new System.Drawing.Size(130, 35);
            this.btnDeleteTransaction.Text = "Delete";
            this.btnDeleteTransaction.UseVisualStyleBackColor = false;
            this.btnDeleteTransaction.Click += new System.EventHandler(this.btnDeleteTransaction_Click);

            this.btnClearTransForm.BackColor = System.Drawing.Color.Gray;
            this.btnClearTransForm.FlatStyle = FlatStyle.Flat;
            this.btnClearTransForm.ForeColor = System.Drawing.Color.White;
            this.btnClearTransForm.Location = new System.Drawing.Point(155, 335);
            this.btnClearTransForm.Size = new System.Drawing.Size(130, 35);
            this.btnClearTransForm.Text = "Clear";
            this.btnClearTransForm.UseVisualStyleBackColor = false;
            this.btnClearTransForm.Click += new System.EventHandler(this.btnClearTransForm_Click);

            this.lblTransError.AutoSize = true;
            this.lblTransError.ForeColor = System.Drawing.Color.Red;
            this.lblTransError.Location = new System.Drawing.Point(15, 380);
            this.lblTransError.Size = new System.Drawing.Size(0, 20);
            this.lblTransError.Visible = false;

            this.grpTransForm.Controls.Add(this.lblTransCategory);
            this.grpTransForm.Controls.Add(this.cmbTransCategory);
            this.grpTransForm.Controls.Add(this.lblTransType);
            this.grpTransForm.Controls.Add(this.cmbTransType);
            this.grpTransForm.Controls.Add(this.lblTransAmount);
            this.grpTransForm.Controls.Add(this.txtTransAmount);
            this.grpTransForm.Controls.Add(this.lblTransDate);
            this.grpTransForm.Controls.Add(this.datePickerTrans);
            this.grpTransForm.Controls.Add(this.btnAddTransaction);
            this.grpTransForm.Controls.Add(this.btnUpdateTransaction);
            this.grpTransForm.Controls.Add(this.btnDeleteTransaction);
            this.grpTransForm.Controls.Add(this.btnClearTransForm);
            this.grpTransForm.Controls.Add(this.lblTransError);

            this.pnlTransactions.Controls.Add(this.lblTransTitle);
            this.pnlTransactions.Controls.Add(this.dgvTransactions);
            this.pnlTransactions.Controls.Add(this.grpTransForm);

            // ========== CATEGORIES PANEL ==========
            this.pnlCategories.Location = new System.Drawing.Point(220, 0);
            this.pnlCategories.Size = new System.Drawing.Size(980, 700);
            this.pnlCategories.BackColor = System.Drawing.Color.White;
            this.pnlCategories.Visible = false;

            this.lblCatTitle.AutoSize = true;
            this.lblCatTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblCatTitle.Location = new System.Drawing.Point(30, 20);
            this.lblCatTitle.Size = new System.Drawing.Size(173, 46);
            this.lblCatTitle.Text = "Categories";

            // Categories DataGridView
            this.dgvCategories.Location = new System.Drawing.Point(30, 80);
            this.dgvCategories.Size = new System.Drawing.Size(450, 300);
            this.SetupCategoriesGrid();

            // Category Form GroupBox
            this.grpCatForm.Location = new System.Drawing.Point(510, 80);
            this.grpCatForm.Size = new System.Drawing.Size(300, 250);
            this.grpCatForm.Text = "Add/Edit Category";
            this.grpCatForm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblCatName.Location = new System.Drawing.Point(15, 30);
            this.lblCatName.Size = new System.Drawing.Size(80, 25);
            this.lblCatName.Text = "Name:";

            this.txtCategoryName.Location = new System.Drawing.Point(15, 55);
            this.txtCategoryName.Size = new System.Drawing.Size(270, 27);

            this.lblCatType.Location = new System.Drawing.Point(15, 95);
            this.lblCatType.Size = new System.Drawing.Size(80, 25);
            this.lblCatType.Text = "Type:";

            this.cmbCategoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategoryType.Items.AddRange(new object[] { "Income", "Expense" });
            this.cmbCategoryType.Location = new System.Drawing.Point(15, 120);
            this.cmbCategoryType.Size = new System.Drawing.Size(270, 28);

            this.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAddCategory.FlatStyle = FlatStyle.Flat;
            this.btnAddCategory.ForeColor = System.Drawing.Color.White;
            this.btnAddCategory.Location = new System.Drawing.Point(15, 165);
            this.btnAddCategory.Size = new System.Drawing.Size(130, 35);
            this.btnAddCategory.Text = "Add";
            this.btnAddCategory.UseVisualStyleBackColor = false;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);

            this.btnUpdateCategory.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnUpdateCategory.FlatStyle = FlatStyle.Flat;
            this.btnUpdateCategory.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCategory.Location = new System.Drawing.Point(155, 165);
            this.btnUpdateCategory.Size = new System.Drawing.Size(130, 35);
            this.btnUpdateCategory.Text = "Update";
            this.btnUpdateCategory.UseVisualStyleBackColor = false;
            this.btnUpdateCategory.Click += new System.EventHandler(this.btnUpdateCategory_Click);

            this.btnDeleteCategory.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDeleteCategory.FlatStyle = FlatStyle.Flat;
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.Location = new System.Drawing.Point(15, 210);
            this.btnDeleteCategory.Size = new System.Drawing.Size(130, 35);
            this.btnDeleteCategory.Text = "Delete";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);

            this.btnClearCatForm.BackColor = System.Drawing.Color.Gray;
            this.btnClearCatForm.FlatStyle = FlatStyle.Flat;
            this.btnClearCatForm.ForeColor = System.Drawing.Color.White;
            this.btnClearCatForm.Location = new System.Drawing.Point(155, 210);
            this.btnClearCatForm.Size = new System.Drawing.Size(130, 35);
            this.btnClearCatForm.Text = "Clear";
            this.btnClearCatForm.UseVisualStyleBackColor = false;
            this.btnClearCatForm.Click += new System.EventHandler(this.btnClearCatForm_Click);

            this.lblCatError.AutoSize = true;
            this.lblCatError.ForeColor = System.Drawing.Color.Red;
            this.lblCatError.Location = new System.Drawing.Point(15, 255);
            this.lblCatError.Size = new System.Drawing.Size(0, 20);
            this.lblCatError.Visible = false;

            this.grpCatForm.Controls.Add(this.lblCatName);
            this.grpCatForm.Controls.Add(this.txtCategoryName);
            this.grpCatForm.Controls.Add(this.lblCatType);
            this.grpCatForm.Controls.Add(this.cmbCategoryType);
            this.grpCatForm.Controls.Add(this.btnAddCategory);
            this.grpCatForm.Controls.Add(this.btnUpdateCategory);
            this.grpCatForm.Controls.Add(this.btnDeleteCategory);
            this.grpCatForm.Controls.Add(this.btnClearCatForm);
            this.grpCatForm.Controls.Add(this.lblCatError);

            this.pnlCategories.Controls.Add(this.lblCatTitle);
            this.pnlCategories.Controls.Add(this.dgvCategories);
            this.pnlCategories.Controls.Add(this.grpCatForm);

            // ========== PROFILE PANEL ==========
            this.pnlProfile.Location = new System.Drawing.Point(220, 0);
            this.pnlProfile.Size = new System.Drawing.Size(980, 700);
            this.pnlProfile.BackColor = System.Drawing.Color.White;
            this.pnlProfile.Visible = false;

            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblProfileTitle.Location = new System.Drawing.Point(30, 20);
            this.lblProfileTitle.Size = new System.Drawing.Size(129, 46);
            this.lblProfileTitle.Text = "Profile";

            this.lblProfileFirstName.AutoSize = true;
            this.lblProfileFirstName.Location = new System.Drawing.Point(300, 100);
            this.lblProfileFirstName.Size = new System.Drawing.Size(80, 20);
            this.lblProfileFirstName.Text = "First Name:";

            this.txtProfileFirstName.Location = new System.Drawing.Point(300, 125);
            this.txtProfileFirstName.Size = new System.Drawing.Size(200, 27);

            this.lblProfileLastName.AutoSize = true;
            this.lblProfileLastName.Location = new System.Drawing.Point(300, 165);
            this.lblProfileLastName.Size = new System.Drawing.Size(79, 20);
            this.lblProfileLastName.Text = "Last Name:";

            this.txtProfileLastName.Location = new System.Drawing.Point(300, 190);
            this.txtProfileLastName.Size = new System.Drawing.Size(200, 27);

            this.lblProfileEmail.AutoSize = true;
            this.lblProfileEmail.Location = new System.Drawing.Point(300, 230);
            this.lblProfileEmail.Size = new System.Drawing.Size(49, 20);
            this.lblProfileEmail.Text = "Email:";

            this.txtProfileEmail.Location = new System.Drawing.Point(300, 255);
            this.txtProfileEmail.Size = new System.Drawing.Size(300, 27);

            this.lblProfileUsername.AutoSize = true;
            this.lblProfileUsername.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfileUsername.Location = new System.Drawing.Point(300, 295);
            this.lblProfileUsername.Size = new System.Drawing.Size(0, 23);

            this.lblProfileDOB.AutoSize = true;
            this.lblProfileDOB.Location = new System.Drawing.Point(300, 330);
            this.lblProfileDOB.Size = new System.Drawing.Size(100, 20);
            this.lblProfileDOB.Text = "Date of Birth:";

            this.datePickerProfileDOB.Format = DateTimePickerFormat.Short;
            this.datePickerProfileDOB.Location = new System.Drawing.Point(300, 355);
            this.datePickerProfileDOB.Size = new System.Drawing.Size(150, 27);

            this.btnUpdateProfile.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnUpdateProfile.FlatStyle = FlatStyle.Flat;
            this.btnUpdateProfile.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProfile.Location = new System.Drawing.Point(300, 410);
            this.btnUpdateProfile.Size = new System.Drawing.Size(130, 40);
            this.btnUpdateProfile.Text = "Save Changes";
            this.btnUpdateProfile.UseVisualStyleBackColor = false;
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);

            this.btnCancelProfile.BackColor = System.Drawing.Color.Gray;
            this.btnCancelProfile.FlatStyle = FlatStyle.Flat;
            this.btnCancelProfile.ForeColor = System.Drawing.Color.White;
            this.btnCancelProfile.Location = new System.Drawing.Point(440, 410);
            this.btnCancelProfile.Size = new System.Drawing.Size(130, 40);
            this.btnCancelProfile.Text = "Cancel";
            this.btnCancelProfile.UseVisualStyleBackColor = false;
            this.btnCancelProfile.Click += new System.EventHandler(this.btnCancelProfile_Click);

            this.lblProfileMsg.AutoSize = true;
            this.lblProfileMsg.Location = new System.Drawing.Point(300, 470);
            this.lblProfileMsg.Size = new System.Drawing.Size(0, 20);

            this.pnlProfile.Controls.Add(this.lblProfileTitle);
            this.pnlProfile.Controls.Add(this.lblProfileFirstName);
            this.pnlProfile.Controls.Add(this.txtProfileFirstName);
            this.pnlProfile.Controls.Add(this.lblProfileLastName);
            this.pnlProfile.Controls.Add(this.txtProfileLastName);
            this.pnlProfile.Controls.Add(this.lblProfileEmail);
            this.pnlProfile.Controls.Add(this.txtProfileEmail);
            this.pnlProfile.Controls.Add(this.lblProfileUsername);
            this.pnlProfile.Controls.Add(this.lblProfileDOB);
            this.pnlProfile.Controls.Add(this.datePickerProfileDOB);
            this.pnlProfile.Controls.Add(this.btnUpdateProfile);
            this.pnlProfile.Controls.Add(this.btnCancelProfile);
            this.pnlProfile.Controls.Add(this.lblProfileMsg);

            // ========== CHANGE PASSWORD PANEL ==========
            this.pnlChangePassword.Location = new System.Drawing.Point(220, 0);
            this.pnlChangePassword.Size = new System.Drawing.Size(980, 700);
            this.pnlChangePassword.BackColor = System.Drawing.Color.White;
            this.pnlChangePassword.Visible = false;

            this.lblChPwdTitle.AutoSize = true;
            this.lblChPwdTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblChPwdTitle.Location = new System.Drawing.Point(30, 20);
            this.lblChPwdTitle.Size = new System.Drawing.Size(256, 46);
            this.lblChPwdTitle.Text = "Change Password";

            this.lblOldPassword.AutoSize = true;
            this.lblOldPassword.Location = new System.Drawing.Point(350, 150);
            this.lblOldPassword.Size = new System.Drawing.Size(100, 20);
            this.lblOldPassword.Text = "Old Password:";

            this.txtOldPassword.Location = new System.Drawing.Point(350, 175);
            this.txtOldPassword.Size = new System.Drawing.Size(250, 27);
            this.txtOldPassword.PasswordChar = '*';

            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Location = new System.Drawing.Point(350, 215);
            this.lblNewPassword.Size = new System.Drawing.Size(106, 20);
            this.lblNewPassword.Text = "New Password:";

            this.txtNewPassword.Location = new System.Drawing.Point(350, 240);
            this.txtNewPassword.Size = new System.Drawing.Size(250, 27);
            this.txtNewPassword.PasswordChar = '*';

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(350, 280);
            this.lblConfirmPassword.Size = new System.Drawing.Size(127, 20);
            this.lblConfirmPassword.Text = "Confirm Password:";

            this.txtConfirmNewPassword.Location = new System.Drawing.Point(350, 305);
            this.txtConfirmNewPassword.Size = new System.Drawing.Size(250, 27);
            this.txtConfirmNewPassword.PasswordChar = '*';

            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnChangePassword.FlatStyle = FlatStyle.Flat;
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(350, 360);
            this.btnChangePassword.Size = new System.Drawing.Size(130, 40);
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);

            this.btnCancelPwd.BackColor = System.Drawing.Color.Gray;
            this.btnCancelPwd.FlatStyle = FlatStyle.Flat;
            this.btnCancelPwd.ForeColor = System.Drawing.Color.White;
            this.btnCancelPwd.Location = new System.Drawing.Point(490, 360);
            this.btnCancelPwd.Size = new System.Drawing.Size(110, 40);
            this.btnCancelPwd.Text = "Cancel";
            this.btnCancelPwd.UseVisualStyleBackColor = false;
            this.btnCancelPwd.Click += new System.EventHandler(this.btnCancelPwd_Click);

            this.lblPwdMsg.AutoSize = true;
            this.lblPwdMsg.Location = new System.Drawing.Point(350, 420);
            this.lblPwdMsg.Size = new System.Drawing.Size(0, 20);

            this.pnlChangePassword.Controls.Add(this.lblChPwdTitle);
            this.pnlChangePassword.Controls.Add(this.lblOldPassword);
            this.pnlChangePassword.Controls.Add(this.txtOldPassword);
            this.pnlChangePassword.Controls.Add(this.lblNewPassword);
            this.pnlChangePassword.Controls.Add(this.txtNewPassword);
            this.pnlChangePassword.Controls.Add(this.lblConfirmPassword);
            this.pnlChangePassword.Controls.Add(this.txtConfirmNewPassword);
            this.pnlChangePassword.Controls.Add(this.btnChangePassword);
            this.pnlChangePassword.Controls.Add(this.btnCancelPwd);
            this.pnlChangePassword.Controls.Add(this.lblPwdMsg);

            // ========== REPORTS PANEL ==========
            this.pnlReports.Location = new System.Drawing.Point(220, 0);
            this.pnlReports.Size = new System.Drawing.Size(980, 700);
            this.pnlReports.BackColor = System.Drawing.Color.White;
            this.pnlReports.Visible = false;

            this.lblReportsTitle.AutoSize = true;
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblReportsTitle.Location = new System.Drawing.Point(30, 20);
            this.lblReportsTitle.Size = new System.Drawing.Size(135, 46);
            this.lblReportsTitle.Text = "Reports";

            // Monthly Report GroupBox
            this.grpMonthlyReport.Location = new System.Drawing.Point(30, 80);
            this.grpMonthlyReport.Size = new System.Drawing.Size(450, 120);
            this.grpMonthlyReport.Text = "Generate Monthly Report";
            this.grpMonthlyReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.cmbReportMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbReportMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            this.cmbReportMonth.Location = new System.Drawing.Point(15, 30);
            this.cmbReportMonth.Size = new System.Drawing.Size(150, 28);
            this.cmbReportMonth.SelectedIndex = DateTime.Today.Month - 1;

            this.cmbReportYear.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = DateTime.Today.Year; i >= DateTime.Today.Year - 5; i--)
                this.cmbReportYear.Items.Add(i);
            this.cmbReportYear.Location = new System.Drawing.Point(180, 30);
            this.cmbReportYear.Size = new System.Drawing.Size(100, 28);
            this.cmbReportYear.SelectedIndex = 0;

            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnGenerateReport.FlatStyle = FlatStyle.Flat;
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(295, 30);
            this.btnGenerateReport.Size = new System.Drawing.Size(140, 30);
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);

            this.grpMonthlyReport.Controls.Add(this.cmbReportMonth);
            this.grpMonthlyReport.Controls.Add(this.cmbReportYear);
            this.grpMonthlyReport.Controls.Add(this.btnGenerateReport);

            // Date Range GroupBox
            this.grpDateRange.Location = new System.Drawing.Point(500, 80);
            this.grpDateRange.Size = new System.Drawing.Size(450, 120);
            this.grpDateRange.Text = "Summary by Date Range";
            this.grpDateRange.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.datePickerFrom.Format = DateTimePickerFormat.Short;
            this.datePickerFrom.Location = new System.Drawing.Point(15, 30);
            this.datePickerFrom.Size = new System.Drawing.Size(130, 27);
            this.datePickerFrom.Value = DateTime.Today.AddDays(-30);

            this.datePickerTo.Format = DateTimePickerFormat.Short;
            this.datePickerTo.Location = new System.Drawing.Point(160, 30);
            this.datePickerTo.Size = new System.Drawing.Size(130, 27);
            this.datePickerTo.Value = DateTime.Today;

            this.btnGetSummary.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnGetSummary.FlatStyle = FlatStyle.Flat;
            this.btnGetSummary.ForeColor = System.Drawing.Color.White;
            this.btnGetSummary.Location = new System.Drawing.Point(305, 30);
            this.btnGetSummary.Size = new System.Drawing.Size(130, 30);
            this.btnGetSummary.Text = "Get Summary";
            this.btnGetSummary.UseVisualStyleBackColor = false;
            this.btnGetSummary.Click += new System.EventHandler(this.btnGetSummary_Click);

            this.grpDateRange.Controls.Add(this.datePickerFrom);
            this.grpDateRange.Controls.Add(this.datePickerTo);
            this.grpDateRange.Controls.Add(this.btnGetSummary);

            // Summary Labels
            this.lblReportIncome.AutoSize = true;
            this.lblReportIncome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReportIncome.ForeColor = System.Drawing.Color.Green;
            this.lblReportIncome.Location = new System.Drawing.Point(30, 220);
            this.lblReportIncome.Size = new System.Drawing.Size(180, 25);
            this.lblReportIncome.Text = "Total Income: ETB 0.00";

            this.lblReportExpense.AutoSize = true;
            this.lblReportExpense.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReportExpense.ForeColor = System.Drawing.Color.Red;
            this.lblReportExpense.Location = new System.Drawing.Point(250, 220);
            this.lblReportExpense.Size = new System.Drawing.Size(192, 25);
            this.lblReportExpense.Text = "Total Expenses: ETB 0.00";

            this.lblReportBalance.AutoSize = true;
            this.lblReportBalance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReportBalance.Location = new System.Drawing.Point(480, 220);
            this.lblReportBalance.Size = new System.Drawing.Size(168, 25);
            this.lblReportBalance.Text = "Balance: ETB 0.00";

            // Report Details
            this.rtbReportDetails.Location = new System.Drawing.Point(30, 260);
            this.rtbReportDetails.Size = new System.Drawing.Size(450, 200);
            this.rtbReportDetails.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbReportDetails.ReadOnly = true;

            // Report History GroupBox
            this.grpReportHistory.Location = new System.Drawing.Point(500, 260);
            this.grpReportHistory.Size = new System.Drawing.Size(450, 400);
            this.grpReportHistory.Text = "Report History";
            this.grpReportHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.dgvReportHistory.Location = new System.Drawing.Point(10, 25);
            this.dgvReportHistory.Size = new System.Drawing.Size(430, 365);
            this.dgvReportHistory.AutoGenerateColumns = false;
            this.dgvReportHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportHistory.ReadOnly = true;
            this.dgvReportHistory.AllowUserToAddRows = false;
            this.dgvReportHistory.RowHeadersVisible = false;

            this.dgvReportHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "ReportId", Width = 50 });
            this.dgvReportHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Type", DataPropertyName = "Type", Width = 150 });
            this.dgvReportHistory.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Created", DataPropertyName = "CreatedAt", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" } });

            this.grpReportHistory.Controls.Add(this.dgvReportHistory);

            this.pnlReports.Controls.Add(this.lblReportsTitle);
            this.pnlReports.Controls.Add(this.grpMonthlyReport);
            this.pnlReports.Controls.Add(this.grpDateRange);
            this.pnlReports.Controls.Add(this.lblReportIncome);
            this.pnlReports.Controls.Add(this.lblReportExpense);
            this.pnlReports.Controls.Add(this.lblReportBalance);
            this.pnlReports.Controls.Add(this.rtbReportDetails);
            this.pnlReports.Controls.Add(this.grpReportHistory);

            // ========== FORM SETUP ==========
            this.Controls.Add(this.pnlNavigation);
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlRegister);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlTransactions);
            this.Controls.Add(this.pnlCategories);
            this.Controls.Add(this.pnlProfile);
            this.Controls.Add(this.pnlChangePassword);
            this.Controls.Add(this.pnlReports);

            // Set initial visibility
            this.pnlLogin.Visible = true;
            this.pnlRegister.Visible = false;
            this.pnlDashboard.Visible = false;
            this.pnlTransactions.Visible = false;
            this.pnlCategories.Visible = false;
            this.pnlProfile.Visible = false;
            this.pnlChangePassword.Visible = false;
            this.pnlReports.Visible = false;
            this.pnlNavigation.Visible = false;

            // Resume layouts
            this.pnlNavigation.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDashboard.PerformLayout();
            this.grpIncome.ResumeLayout(false);
            this.grpExpense.ResumeLayout(false);
            this.grpBalance.ResumeLayout(false);
            this.grpRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).EndInit();
            this.pnlTransactions.ResumeLayout(false);
            this.pnlTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.grpTransForm.ResumeLayout(false);
            this.grpTransForm.PerformLayout();
            this.pnlCategories.ResumeLayout(false);
            this.pnlCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.grpCatForm.ResumeLayout(false);
            this.grpCatForm.PerformLayout();
            this.pnlProfile.ResumeLayout(false);
            this.pnlProfile.PerformLayout();
            this.pnlChangePassword.ResumeLayout(false);
            this.pnlChangePassword.PerformLayout();
            this.pnlReports.ResumeLayout(false);
            this.pnlReports.PerformLayout();
            this.grpMonthlyReport.ResumeLayout(false);
            this.grpDateRange.ResumeLayout(false);
            this.grpReportHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportHistory)).EndInit();
            this.ResumeLayout(false);
        }

        private void StyleNavButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 11F);
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.Height = 50;
            btn.Dock = DockStyle.Top;
            btn.MouseEnter += (s, e) => btn.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            btn.MouseLeave += (s, e) => btn.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
        }

        private void SetupTransactionGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = System.Drawing.Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "TransactionId",
                Width = 60
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Date",
                DataPropertyName = "Date",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Category",
                DataPropertyName = "CategoryName",
                Width = 120
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Type",
                DataPropertyName = "Type",
                Width = 80
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Amount (ETB)",
                DataPropertyName = "Amount",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N2",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void SetupCategoriesGrid()
        {
            this.dgvCategories.AutoGenerateColumns = false;
            this.dgvCategories.Columns.Clear();
            this.dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.BorderStyle = BorderStyle.None;

            this.dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "CategoryId",
                Width = 50
            });
            this.dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Name",
                DataPropertyName = "Name",
                Width = 200
            });
            this.dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Type",
                DataPropertyName = "Type",
                Width = 100
            });
        }

        // Panel declarations
        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Panel pnlTransactions;
        private System.Windows.Forms.Panel pnlCategories;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Panel pnlChangePassword;
        private System.Windows.Forms.Panel pnlReports;

        // Navigation controls
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavTransactions;
        private System.Windows.Forms.Button btnNavCategories;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavProfile;
        private System.Windows.Forms.Button btnNavChangePassword;
        private System.Windows.Forms.Button btnNavLogout;

        // Login controls
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lblRegisterLink;
        private System.Windows.Forms.Label lblLoginError;

        // Register controls
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.TextBox txtRegFirstName;
        private System.Windows.Forms.TextBox txtRegLastName;
        private System.Windows.Forms.TextBox txtRegEmail;
        private System.Windows.Forms.TextBox txtRegUsername;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.TextBox txtRegConfirmPassword;
        private System.Windows.Forms.DateTimePicker datePickerDOB;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;
        private System.Windows.Forms.Label lblRegError;
        private System.Windows.Forms.Label lblRegSuccess;
        private System.Windows.Forms.Label lblRegFirstName;
        private System.Windows.Forms.Label lblRegLastName;
        private System.Windows.Forms.Label lblRegEmail;
        private System.Windows.Forms.Label lblRegUsername;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.Label lblRegConfirmPassword;
        private System.Windows.Forms.Label lblRegDOB;

        // Dashboard controls
        private System.Windows.Forms.Label lblDashTitle;
        private System.Windows.Forms.GroupBox grpIncome;
        private System.Windows.Forms.Label lblTotalIncome;
        private System.Windows.Forms.GroupBox grpExpense;
        private System.Windows.Forms.Label lblTotalExpense;
        private System.Windows.Forms.GroupBox grpBalance;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.GroupBox grpRecent;
        private System.Windows.Forms.DataGridView dgvRecentTransactions;
        private System.Windows.Forms.Button btnRefreshDashboard;

        // Transactions controls
        private System.Windows.Forms.Label lblTransTitle;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.GroupBox grpTransForm;
        private System.Windows.Forms.ComboBox cmbTransCategory;
        private System.Windows.Forms.ComboBox cmbTransType;
        private System.Windows.Forms.TextBox txtTransAmount;
        private System.Windows.Forms.DateTimePicker datePickerTrans;
        private System.Windows.Forms.Button btnAddTransaction;
        private System.Windows.Forms.Button btnUpdateTransaction;
        private System.Windows.Forms.Button btnDeleteTransaction;
        private System.Windows.Forms.Button btnClearTransForm;
        private System.Windows.Forms.Label lblTransCategory;
        private System.Windows.Forms.Label lblTransType;
        private System.Windows.Forms.Label lblTransAmount;
        private System.Windows.Forms.Label lblTransDate;
        private System.Windows.Forms.Label lblTransError;

        // Categories controls
        private System.Windows.Forms.Label lblCatTitle;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.GroupBox grpCatForm;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.ComboBox cmbCategoryType;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnUpdateCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.Button btnClearCatForm;
        private System.Windows.Forms.Label lblCatName;
        private System.Windows.Forms.Label lblCatType;
        private System.Windows.Forms.Label lblCatError;

        // Profile controls
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.TextBox txtProfileFirstName;
        private System.Windows.Forms.TextBox txtProfileLastName;
        private System.Windows.Forms.TextBox txtProfileEmail;
        private System.Windows.Forms.Label lblProfileUsername;
        private System.Windows.Forms.DateTimePicker datePickerProfileDOB;
        private System.Windows.Forms.Button btnUpdateProfile;
        private System.Windows.Forms.Button btnCancelProfile;
        private System.Windows.Forms.Label lblProfileMsg;
        private System.Windows.Forms.Label lblProfileFirstName;
        private System.Windows.Forms.Label lblProfileLastName;
        private System.Windows.Forms.Label lblProfileEmail;
        private System.Windows.Forms.Label lblProfileDOB;

        // Change Password controls
        private System.Windows.Forms.Label lblChPwdTitle;
        private System.Windows.Forms.TextBox txtOldPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmNewPassword;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnCancelPwd;
        private System.Windows.Forms.Label lblPwdMsg;
        private System.Windows.Forms.Label lblOldPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;

        // Reports controls
        private System.Windows.Forms.Label lblReportsTitle;
        private System.Windows.Forms.GroupBox grpMonthlyReport;
        private System.Windows.Forms.ComboBox cmbReportMonth;
        private System.Windows.Forms.ComboBox cmbReportYear;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.GroupBox grpDateRange;
        private System.Windows.Forms.DateTimePicker datePickerFrom;
        private System.Windows.Forms.DateTimePicker datePickerTo;
        private System.Windows.Forms.Button btnGetSummary;
        private System.Windows.Forms.Label lblReportIncome;
        private System.Windows.Forms.Label lblReportExpense;
        private System.Windows.Forms.Label lblReportBalance;
        private System.Windows.Forms.RichTextBox rtbReportDetails;
        private System.Windows.Forms.GroupBox grpReportHistory;
        private System.Windows.Forms.DataGridView dgvReportHistory;
    }
}