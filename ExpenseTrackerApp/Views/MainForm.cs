using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Controllers;

namespace ExpenseTrackerApp
{
    public partial class MainForm : Form
    {
        // Session management - CORRECTED
        public static int LoggedInUserId = 0;
        public static string LoggedInUserName = "";  // ← Make sure this line exists

        public MainForm()
        {
            InitializeComponent();
            ShowPanel(pnlLogin);
            pnlNavigation.Visible = false;

            // Setup combo boxes
            LoadMonthsAndYears();
        }

        private void LoadMonthsAndYears()
        {
            // Load months for report
            if (cmbReportMonth.Items.Count == 0)
            {
                cmbReportMonth.Items.AddRange(new string[] {
                    "January", "February", "March", "April", "May", "June",
                    "July", "August", "September", "October", "November", "December"
                });
                cmbReportMonth.SelectedIndex = DateTime.Today.Month - 1;
            }

            // Load years for report
            if (cmbReportYear.Items.Count == 0)
            {
                for (int i = DateTime.Today.Year; i >= DateTime.Today.Year - 5; i--)
                {
                    cmbReportYear.Items.Add(i);
                }
                cmbReportYear.SelectedIndex = 0;
            }
        }

        private void ShowPanel(Panel panelToShow)
        {
            // Hide all panels
            pnlLogin.Visible = false;
            pnlRegister.Visible = false;
            pnlDashboard.Visible = false;
            pnlTransactions.Visible = false;
            pnlCategories.Visible = false;
            pnlProfile.Visible = false;
            pnlChangePassword.Visible = false;
            pnlReports.Visible = false;

            // Show only the requested panel
            panelToShow.Visible = true;
        }

        // ========== DASHBOARD METHODS ==========
        private void LoadDashboard()
        {
            if (LoggedInUserId == 0) return;

            decimal income = DashboardController.GetTotalIncome(LoggedInUserId);
            decimal expense = DashboardController.GetTotalExpense(LoggedInUserId);
            decimal balance = income - expense;

            lblTotalIncome.Text = "ETB " + income.ToString("N2");
            lblTotalExpense.Text = "ETB " + expense.ToString("N2");
            lblBalance.Text = "ETB " + balance.ToString("N2");
            lblBalance.ForeColor = balance >= 0 ? Color.Green : Color.Red;

            List<Transaction> recent = DashboardController.GetRecentTransactions(LoggedInUserId, 10);
            dgvRecentTransactions.DataSource = recent;
        }

        // ========== TRANSACTION METHODS ==========
        private void LoadTransactions()
        {
            if (LoggedInUserId == 0) return;

            List<Transaction> transactions = TransactionController.GetAllTransactions(LoggedInUserId);
            dgvTransactions.DataSource = transactions;
            LoadCategoriesIntoComboBox();
        }

        private void LoadCategoriesIntoComboBox()
        {
            if (LoggedInUserId == 0) return;

            List<Category> categories = CategoryController.GetAllCategories(LoggedInUserId);
            cmbTransCategory.DataSource = categories;
            cmbTransCategory.DisplayMember = "Name";
            cmbTransCategory.ValueMember = "CategoryId";

            // Also load income/expense specific categories when type changes
            cmbTransType_SelectedIndexChanged(null, null);
        }

        private void cmbTransType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LoggedInUserId == 0 || cmbTransType.SelectedItem == null) return;

            string type = cmbTransType.SelectedItem.ToString();
            List<Category> categories = CategoryController.GetCategoriesByType(LoggedInUserId, type);
            cmbTransCategory.DataSource = categories;
            cmbTransCategory.DisplayMember = "Name";
            cmbTransCategory.ValueMember = "CategoryId";
        }

        private void btnAddTransaction_Click(object sender, EventArgs e)
        {
            if (ValidateTransactionForm())
            {
                Transaction trans = new Transaction
                {
                    UserId = LoggedInUserId,
                    CategoryId = (int)cmbTransCategory.SelectedValue,
                    Amount = decimal.Parse(txtTransAmount.Text),
                    Date = datePickerTrans.Value,
                    Type = cmbTransType.SelectedItem.ToString()
                };

                if (TransactionController.AddTransaction(trans))
                {
                    ClearTransactionForm();
                    LoadTransactions();
                    LoadDashboard(); // Update dashboard if visible
                }
            }
        }

        private void btnUpdateTransaction_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateTransactionForm())
            {
                Transaction trans = new Transaction
                {
                    TransactionId = (int)dgvTransactions.SelectedRows[0].Cells["TransactionId"].Value,
                    UserId = LoggedInUserId,
                    CategoryId = (int)cmbTransCategory.SelectedValue,
                    Amount = decimal.Parse(txtTransAmount.Text),
                    Date = datePickerTrans.Value,
                    Type = cmbTransType.SelectedItem.ToString()
                };

                if (TransactionController.UpdateTransaction(trans))
                {
                    ClearTransactionForm();
                    LoadTransactions();
                    LoadDashboard();
                }
            }
        }

        private void btnDeleteTransaction_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int transactionId = (int)dgvTransactions.SelectedRows[0].Cells["TransactionId"].Value;
                if (TransactionController.DeleteTransaction(transactionId, LoggedInUserId))
                {
                    ClearTransactionForm();
                    LoadTransactions();
                    LoadDashboard();
                }
            }
        }

        private void btnClearTransForm_Click(object sender, EventArgs e)
        {
            ClearTransactionForm();
        }

        private void ClearTransactionForm()
        {
            txtTransAmount.Text = "";
            cmbTransType.SelectedIndex = -1;
            datePickerTrans.Value = DateTime.Today;
            lblTransError.Visible = false;
        }

        private bool ValidateTransactionForm()
        {
            if (cmbTransCategory.SelectedItem == null)
            {
                lblTransError.Text = "Please select a category.";
                lblTransError.Visible = true;
                return false;
            }

            if (!decimal.TryParse(txtTransAmount.Text, out decimal amount) || amount <= 0)
            {
                lblTransError.Text = "Please enter a valid amount greater than zero.";
                lblTransError.Visible = true;
                return false;
            }

            if (cmbTransType.SelectedItem == null)
            {
                lblTransError.Text = "Please select transaction type.";
                lblTransError.Visible = true;
                return false;
            }

            lblTransError.Visible = false;
            return true;
        }

        private void dgvTransactions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count > 0)
            {
                var row = dgvTransactions.SelectedRows[0];
                txtTransAmount.Text = row.Cells["Amount"].Value.ToString();
                cmbTransType.SelectedItem = row.Cells["Type"].Value.ToString();
                datePickerTrans.Value = (DateTime)row.Cells["Date"].Value;

                // Load categories and select the correct one
                LoadCategoriesIntoComboBox();
                int categoryId = (int)row.Cells["CategoryId"].Value;
                cmbTransCategory.SelectedValue = categoryId;
            }
        }

        // ========== CATEGORY METHODS ==========
        private void LoadCategories()
        {
            if (LoggedInUserId == 0) return;

            List<Category> categories = CategoryController.GetAllCategories(LoggedInUserId);
            dgvCategories.DataSource = categories;
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (ValidateCategoryForm())
            {
                Category cat = new Category
                {
                    UserId = LoggedInUserId,
                    Name = txtCategoryName.Text,
                    Type = cmbCategoryType.SelectedItem.ToString()
                };

                if (CategoryController.AddCategory(cat))
                {
                    ClearCategoryForm();
                    LoadCategories();
                    LoadCategoriesIntoComboBox(); // Update transaction form categories
                }
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ValidateCategoryForm())
            {
                Category cat = new Category
                {
                    CategoryId = (int)dgvCategories.SelectedRows[0].Cells["CategoryId"].Value,
                    UserId = LoggedInUserId,
                    Name = txtCategoryName.Text,
                    Type = cmbCategoryType.SelectedItem.ToString()
                };

                if (CategoryController.UpdateCategory(cat))
                {
                    ClearCategoryForm();
                    LoadCategories();
                    LoadCategoriesIntoComboBox();
                }
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this category? Transactions using this category will not be deleted but will lose category association.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int categoryId = (int)dgvCategories.SelectedRows[0].Cells["CategoryId"].Value;
                if (CategoryController.DeleteCategory(categoryId, LoggedInUserId))
                {
                    ClearCategoryForm();
                    LoadCategories();
                    LoadCategoriesIntoComboBox();
                }
            }
        }

        private void btnClearCatForm_Click(object sender, EventArgs e)
        {
            ClearCategoryForm();
        }

        private void ClearCategoryForm()
        {
            txtCategoryName.Text = "";
            cmbCategoryType.SelectedIndex = -1;
            lblCatError.Visible = false;
        }

        private bool ValidateCategoryForm()
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                lblCatError.Text = "Please enter a category name.";
                lblCatError.Visible = true;
                return false;
            }

            if (cmbCategoryType.SelectedItem == null)
            {
                lblCatError.Text = "Please select category type.";
                lblCatError.Visible = true;
                return false;
            }

            lblCatError.Visible = false;
            return true;
        }

        private void dgvCategories_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count > 0)
            {
                var row = dgvCategories.SelectedRows[0];
                txtCategoryName.Text = row.Cells["Name"].Value.ToString();
                cmbCategoryType.SelectedItem = row.Cells["Type"].Value.ToString();
            }
        }

        // ========== PROFILE METHODS ==========
        private void LoadProfile()
        {
            if (LoggedInUserId == 0) return;

            User user = ProfileController.GetProfile(LoggedInUserId);
            if (user != null)
            {
                txtProfileFirstName.Text = user.FirstName;
                txtProfileLastName.Text = user.LastName;
                txtProfileEmail.Text = user.Email;
                lblProfileUsername.Text = "Username: " + user.UserName;
                datePickerProfileDOB.Value = user.Age;
            }
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (ValidateProfileForm())
            {
                User user = new User
                {
                    UserId = LoggedInUserId,
                    FirstName = txtProfileFirstName.Text,
                    LastName = txtProfileLastName.Text,
                    Email = txtProfileEmail.Text,
                    Age = datePickerProfileDOB.Value
                };

                if (ProfileController.UpdateProfile(user))
                {
                    lblProfileMsg.Text = "Profile updated successfully!";
                    lblProfileMsg.ForeColor = Color.Green;
                    lblProfileMsg.Visible = true;

                    // Update welcome message
                    LoggedInUserName = user.FirstName + " " + user.LastName;
                    lblWelcome.Text = "Welcome, " + user.FirstName;
                }
            }
        }

        private void btnCancelProfile_Click(object sender, EventArgs e)
        {
            LoadProfile(); // Reload original values
            lblProfileMsg.Visible = false;
            ShowPanel(pnlDashboard);
        }

        private bool ValidateProfileForm()
        {
            if (string.IsNullOrWhiteSpace(txtProfileFirstName.Text))
            {
                lblProfileMsg.Text = "First name is required.";
                lblProfileMsg.ForeColor = Color.Red;
                lblProfileMsg.Visible = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProfileLastName.Text))
            {
                lblProfileMsg.Text = "Last name is required.";
                lblProfileMsg.ForeColor = Color.Red;
                lblProfileMsg.Visible = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProfileEmail.Text) || !txtProfileEmail.Text.Contains("@"))
            {
                lblProfileMsg.Text = "Valid email is required.";
                lblProfileMsg.ForeColor = Color.Red;
                lblProfileMsg.Visible = true;
                return false;
            }

            return true;
        }

        // ========== CHANGE PASSWORD METHODS ==========
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (ValidatePasswordForm())
            {
                bool result = AuthController.ChangePassword(
                    LoggedInUserId,
                    txtOldPassword.Text,
                    txtNewPassword.Text
                );

                if (result)
                {
                    txtOldPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmNewPassword.Text = "";
                    lblPwdMsg.Text = "Password changed successfully!";
                    lblPwdMsg.ForeColor = Color.Green;
                    lblPwdMsg.Visible = true;
                }
                else
                {
                    lblPwdMsg.Text = "Failed to change password. Check your old password.";
                    lblPwdMsg.ForeColor = Color.Red;
                    lblPwdMsg.Visible = true;
                }
            }
        }

        private void btnCancelPwd_Click(object sender, EventArgs e)
        {
            txtOldPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmNewPassword.Text = "";
            lblPwdMsg.Visible = false;
            ShowPanel(pnlDashboard);
        }

        private bool ValidatePasswordForm()
        {
            if (string.IsNullOrWhiteSpace(txtOldPassword.Text))
            {
                lblPwdMsg.Text = "Please enter your old password.";
                lblPwdMsg.ForeColor = Color.Red;
                lblPwdMsg.Visible = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text) || txtNewPassword.Text.Length < 6)
            {
                lblPwdMsg.Text = "New password must be at least 6 characters.";
                lblPwdMsg.ForeColor = Color.Red;
                lblPwdMsg.Visible = true;
                return false;
            }

            if (txtNewPassword.Text != txtConfirmNewPassword.Text)
            {
                lblPwdMsg.Text = "New passwords do not match.";
                lblPwdMsg.ForeColor = Color.Red;
                lblPwdMsg.Visible = true;
                return false;
            }

            return true;
        }

        // ========== REPORT METHODS ==========
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (LoggedInUserId == 0) return;

            int month = cmbReportMonth.SelectedIndex + 1;
            int year = (int)cmbReportYear.SelectedItem;

            Report report = ReportController.GetMonthlyReport(LoggedInUserId, month, year);
            if (report != null)
            {
                rtbReportDetails.Text = report.Data;
                LoadReportHistory();
            }
        }

        private void btnGetSummary_Click(object sender, EventArgs e)
        {
            if (LoggedInUserId == 0) return;

            ExpenseSummary summary = ReportController.GetSummaryByDateRange(
                LoggedInUserId,
                datePickerFrom.Value,
                datePickerTo.Value
            );

            lblReportIncome.Text = $"Total Income: ETB {summary.TotalIncome:N2}";
            lblReportExpense.Text = $"Total Expenses: ETB {summary.TotalExpense:N2}";
            lblReportBalance.Text = $"Balance: ETB {summary.Balance:N2}";

            if (summary.Balance >= 0)
                lblReportBalance.ForeColor = Color.Green;
            else
                lblReportBalance.ForeColor = Color.Red;
        }

        private void LoadReportHistory()
        {
            if (LoggedInUserId == 0) return;

            List<Report> reports = ReportController.GetAllReports(LoggedInUserId);
            dgvReportHistory.DataSource = reports;
        }

        // ========== NAVIGATION METHODS ==========
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
            ShowPanel(pnlDashboard);
        }

        private void btnNavTransactions_Click(object sender, EventArgs e)
        {
            LoadTransactions();
            ShowPanel(pnlTransactions);
        }

        private void btnNavCategories_Click(object sender, EventArgs e)
        {
            LoadCategories();
            ShowPanel(pnlCategories);
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            LoadProfile();
            ShowPanel(pnlProfile);
        }

        private void btnNavChangePassword_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlChangePassword);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            LoadReportHistory();
            ShowPanel(pnlReports);
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            AuthController.Logout();
            pnlNavigation.Visible = false;
            ShowPanel(pnlLogin);
            txtUsername.Text = "";
            txtPassword.Text = "";
            LoggedInUserId = 0;
            LoggedInUserName = "";
        }

        // ========== LOGIN/REGISTER METHODS ==========
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblLoginError.Text = "Please enter username and password.";
                lblLoginError.Visible = true;
                return;
            }

            User user = AuthController.Login(username, password);

            if (user != null)
            {
                LoggedInUserId = user.UserId;
                LoggedInUserName = user.FirstName + " " + user.LastName;
                lblWelcome.Text = "Welcome, " + user.FirstName;
                pnlNavigation.Visible = true;
                LoadDashboard();
                ShowPanel(pnlDashboard);
                lblLoginError.Visible = false;
            }
            else
            {
                lblLoginError.Text = "Invalid username or password.";
                lblLoginError.Visible = true;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate fields
            if (string.IsNullOrEmpty(txtRegFirstName.Text) ||
                string.IsNullOrEmpty(txtRegLastName.Text) ||
                string.IsNullOrEmpty(txtRegEmail.Text) ||
                string.IsNullOrEmpty(txtRegUsername.Text) ||
                string.IsNullOrEmpty(txtRegPassword.Text))
            {
                lblRegError.Text = "Please fill all fields.";
                lblRegError.Visible = true;
                lblRegSuccess.Visible = false;
                return;
            }

            if (txtRegPassword.Text != txtRegConfirmPassword.Text)
            {
                lblRegError.Text = "Passwords do not match.";
                lblRegError.Visible = true;
                lblRegSuccess.Visible = false;
                return;
            }

            if (txtRegPassword.Text.Length < 6)
            {
                lblRegError.Text = "Password must be at least 6 characters.";
                lblRegError.Visible = true;
                lblRegSuccess.Visible = false;
                return;
            }

            User newUser = new User
            {
                FirstName = txtRegFirstName.Text,
                LastName = txtRegLastName.Text,
                Email = txtRegEmail.Text,
                UserName = txtRegUsername.Text,
                Password = txtRegPassword.Text,
                Age = datePickerDOB.Value
            };

            if (AuthController.Register(newUser))
            {
                // Clear form
                txtRegFirstName.Text = txtRegLastName.Text = txtRegEmail.Text =
                txtRegUsername.Text = txtRegPassword.Text = txtRegConfirmPassword.Text = "";
                datePickerDOB.Value = DateTime.Today.AddYears(-18);

                lblRegSuccess.Text = "Registration successful! Please login.";
                lblRegSuccess.Visible = true;
                lblRegError.Visible = false;

                // Switch to login panel after 2 seconds
                // Switch to login panel after 2 seconds
                System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                timer.Interval = 2000;
                timer.Tick += (s, args) => {
                    timer.Stop();
                    ShowPanel(pnlLogin);
                };
                timer.Start();
            }
            else
            {
                lblRegError.Text = "Registration failed. Username may already exist.";
                lblRegError.Visible = true;
                lblRegSuccess.Visible = false;
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlLogin);
        }

        private void lblRegisterLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowPanel(pnlRegister);
        }
    }
}