
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace SpendSmart
{
    public partial class FrmDashboard : Form
    {
        private Panel sidebar;
        private Panel mainPanel;
        private Label lblStatus;

        // Expense entry controls
        private TextBox txtDescription;
        private TextBox txtAmount;
        private ComboBox cmbCategory;
        private DateTimePicker dtpExpenseDate;
        private Button btnAddExpense;
        private Button btnDeleteExpense;

        // Search and filter controls
        private TextBox txtSearch;
        private ComboBox cmbFilterCategory;
        private ComboBox cmbSort;

        // Expense table
        private DataGridView dgvExpenses;

        // Dashboard summary labels
        private Label lblTotalExpenses;
        private Label lblMonthlyExpenses;
        private Label lblTransactionCount;

        // Monthly budget controls
        private TextBox txtMonthlyBudget;
        private Button btnSetBudget;
        private Label lblBudgetAmount;
        private Label lblRemainingBudget;
        private Label lblBudgetPercentage;
        private Panel pnlBudgetProgress;
        private Panel pnlBudgetProgressFill;

        // Reports controls
        private Panel reportsPanel;
        private ComboBox cmbReportMonth;
        private Label lblReportTotal;
        private Label lblTopCategory;
        private DataGridView dgvCategoryReport;
        private Panel pnlMonthlyChart;
        private Label lblReportStatus;

        // Categories controls
        private Panel categoriesPanel;
        private ListBox lstCategories;
        private TextBox txtNewCategory;
        private TextBox txtRenameCategory;
        private Label lblCategoryStatus;
        private Label lblCategoryDetails;
        private DataGridView dgvCategorySummary;

        private Button btnAddCategory;
        private Button btnRenameCategory;
        private Button btnDeleteCategory;

        // Monthly budget value
        private decimal monthlyBudget = 0;

        // Expense collection
        private readonly List<Expense> expenses =
            new List<Expense>();

        // Default categories
        private readonly List<string> categories =
            new List<string>
            {
                "Food",
                "Transport",
                "Shopping",
                "Bills",
                "Entertainment",
                "Education",
                "Health",
                "Other"
            };

        // JSON storage location
        private readonly string filePath = Path.Combine(
            Application.LocalUserAppDataPath,
            "expenses.json");

        private readonly Color navy =
            Color.FromArgb(20, 32, 55);

        private readonly Color blue =
            Color.FromArgb(37, 99, 235);

        private readonly Color background =
            Color.FromArgb(245, 247, 251);

        private readonly Color textDark =
            Color.FromArgb(30, 41, 59);

        private readonly Color textMuted =
            Color.FromArgb(120, 130, 145);

        public FrmDashboard()
        {
            InitializeDashboard();
            LoadExpenses();
        }

        // INITIALISE APPLICATION

        private void InitializeDashboard()
        {
            Text = "SpendSmart | Personal Finance";
            Size = new Size(1200, 780);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 10);

            CreateSidebar();
            CreateMainContent();
        }

        // SIDEBAR

        private void CreateSidebar()
        {
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = navy
            };

            Label lblLogo = new Label
            {
                Text = "SpendSmart",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 25),
                AutoSize = true
            };

            Label lblTagline = new Label
            {
                Text = "PERSONAL FINANCE",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(28, 72),
                AutoSize = true
            };

            Label lblMenu = new Label
            {
                Text = "MAIN MENU",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(25, 145),
                AutoSize = true
            };

            CreateNavigationItem("Dashboard", "▦", 185, true);
            CreateNavigationItem("Expenses", "↗", 240, false);
            CreateNavigationItem("Categories", "▤", 295, false);
            CreateNavigationItem("Reports", "▥", 350, false);

            Panel bottomPanel = new Panel
            {
                Location = new Point(15, 650),
                Size = new Size(220, 65),
                BackColor = Color.FromArgb(35, 49, 75)
            };

            Label lblFooter = new Label
            {
                Text = "SpendSmart v1.0\nManage your money wisely.",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 9),
                Location = new Point(12, 13),
                AutoSize = true
            };

            bottomPanel.Controls.Add(lblFooter);

            sidebar.Controls.Add(lblLogo);
            sidebar.Controls.Add(lblTagline);
            sidebar.Controls.Add(lblMenu);
            sidebar.Controls.Add(bottomPanel);

            Controls.Add(sidebar);
        }

        private void CreateNavigationItem(
            string title, string symbol, int y, bool selected)
        {
            Panel item = new Panel
            {
                Location = new Point(15, y),
                Size = new Size(220, 43),
                BackColor = selected ? blue : navy,
                Cursor = Cursors.Hand,
                Tag = title
            };

            Label lblSymbol = new Label
            {
                Text = symbol,
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.White,
                Location = new Point(15, 7),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font(
                    "Segoe UI",
                    10,
                    selected ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.White,
                Location = new Point(48, 11),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            item.Controls.Add(lblSymbol);
            item.Controls.Add(lblTitle);

            item.Click += NavigationItem_Click;
            lblSymbol.Click += NavigationItem_Click;
            lblTitle.Click += NavigationItem_Click;

            sidebar.Controls.Add(item);
        }

        // NAVIGATION

        private void NavigationItem_Click(
            object sender, EventArgs e)
        {
            Control clickedControl = sender as Control;

            if (clickedControl == null)
                return;

            string selectedPage =
                clickedControl.Tag?.ToString();

            if (selectedPage == null &&
                clickedControl.Parent != null)
            {
                selectedPage =
                    clickedControl.Parent.Tag?.ToString();
            }

            if (selectedPage == "Reports")
            {
                ShowReports();
            }
            else if (selectedPage == "Categories")
            {
                ShowCategories();
            }
            else if (selectedPage == "Dashboard" ||
                     selectedPage == "Expenses")
            {
                ShowDashboard();
            }
        }

        private void ShowDashboard()
        {
            reportsPanel.Visible = false;
            categoriesPanel.Visible = false;

            foreach (Control control in mainPanel.Controls)
            {
                if (control != reportsPanel &&
                    control != categoriesPanel)
                {
                    control.Visible = true;
                }
            }

            ShowStatus("Dashboard overview.", false);
        }

        private void ShowReports()
        {
            foreach (Control control in mainPanel.Controls)
            {
                control.Visible = control == reportsPanel;
            }

            reportsPanel.Visible = true;
            reportsPanel.BringToFront();

            RefreshReports();
        }

        private void ShowCategories()
        {
            foreach (Control control in mainPanel.Controls)
            {
                control.Visible = control == categoriesPanel;
            }

            categoriesPanel.Visible = true;
            categoriesPanel.BringToFront();

            RefreshCategoryPage();

            lblCategoryStatus.Text =
                "Manage your spending categories below.";

            lblCategoryStatus.ForeColor = textMuted;
        }

        // MAIN DASHBOARD

        private void CreateMainContent()
        {
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = background,
                AutoScroll = true,
                Padding = new Padding(30, 25, 30, 20)
            };

            Label lblWelcome = new Label
            {
                Text = "Good day!",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Here's an overview of your spending.",
                Font = new Font("Segoe UI", 10),
                ForeColor = textMuted,
                Location = new Point(34, 85),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = DateTime.Now.ToString(
                    "dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textMuted,
                Location = new Point(650, 45),
                AutoSize = true
            };

            mainPanel.Controls.Add(lblWelcome);
            mainPanel.Controls.Add(lblSubtitle);
            mainPanel.Controls.Add(lblDate);

            mainPanel.Controls.Add(CreateSummaryCard(
                "TOTAL EXPENSES",
                "R 0.00",
                "Your overall spending",
                30,
                Color.FromArgb(37, 99, 235),
                out lblTotalExpenses));

            mainPanel.Controls.Add(CreateSummaryCard(
                "THIS MONTH",
                "R 0.00",
                "Your monthly spending",
                322,
                Color.FromArgb(16, 185, 129),
                out lblMonthlyExpenses));

            mainPanel.Controls.Add(CreateSummaryCard(
                "TRANSACTIONS",
                "0",
                "Expenses recorded",
                614,
                Color.FromArgb(245, 158, 11),
                out lblTransactionCount));

            CreateExpenseEntryPanel();
            CreateRecentExpensesPanel();
            CreateBudgetPanel();

            lblStatus = new Label
            {
                Text = "Welcome to SpendSmart.",
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted,
                Location = new Point(32, 920),
                AutoSize = true
            };

            mainPanel.Controls.Add(lblStatus);

            CreateReportsPanel();
            CreateCategoriesPanel();

            Controls.Add(mainPanel);
            mainPanel.BringToFront();
        }

        // EXPENSE ENTRY

        private void CreateExpenseEntryPanel()
        {
            Panel entryPanel = new Panel
            {
                Location = new Point(30, 340),
                Size = new Size(850, 155),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblHeading = new Label
            {
                Text = "Add New Expense",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 12),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = "Description",
                Location = new Point(20, 55),
                AutoSize = true,
                ForeColor = textMuted
            };

            txtDescription = new TextBox
            {
                Location = new Point(20, 80),
                Size = new Size(150, 30),
                Font = new Font("Segoe UI", 9)
            };

            Label lblAmount = new Label
            {
                Text = "Amount (R)",
                Location = new Point(185, 55),
                AutoSize = true,
                ForeColor = textMuted
            };

            txtAmount = new TextBox
            {
                Location = new Point(185, 80),
                Size = new Size(105, 30),
                Font = new Font("Segoe UI", 9)
            };

            Label lblCategory = new Label
            {
                Text = "Category",
                Location = new Point(305, 55),
                AutoSize = true,
                ForeColor = textMuted
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(305, 80),
                Size = new Size(130, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            RefreshCategoryControls();

            Label lblDate = new Label
            {
                Text = "Date",
                Location = new Point(450, 55),
                AutoSize = true,
                ForeColor = textMuted
            };

            dtpExpenseDate = new DateTimePicker
            {
                Location = new Point(450, 80),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9)
            };

            btnAddExpense = new Button
            {
                Text = "Add Expense",
                Location = new Point(620, 78),
                Size = new Size(125, 35),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAddExpense.FlatAppearance.BorderSize = 0;
            btnAddExpense.Click += BtnAddExpense_Click;

            entryPanel.Controls.Add(lblHeading);
            entryPanel.Controls.Add(lblDescription);
            entryPanel.Controls.Add(txtDescription);
            entryPanel.Controls.Add(lblAmount);
            entryPanel.Controls.Add(txtAmount);
            entryPanel.Controls.Add(lblCategory);
            entryPanel.Controls.Add(cmbCategory);
            entryPanel.Controls.Add(lblDate);
            entryPanel.Controls.Add(dtpExpenseDate);
            entryPanel.Controls.Add(btnAddExpense);

            mainPanel.Controls.Add(entryPanel);
        }

        // RECENT EXPENSES

        private void CreateRecentExpensesPanel()
        {
            Panel recentPanel = new Panel
            {
                Location = new Point(30, 520),
                Size = new Size(850, 185),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblRecent = new Label
            {
                Text = "Recent Expenses",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(22, 12),
                AutoSize = true
            };

            Label lblRecentSubtitle = new Label
            {
                Text = "Search, filter and manage your expenses.",
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted,
                Location = new Point(24, 45),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(20, 72),
                Size = new Size(175, 27),
                Font = new Font("Segoe UI", 9)
            };

            txtSearch.TextChanged += FilterExpenses;

            cmbFilterCategory = new ComboBox
            {
                Location = new Point(205, 72),
                Size = new Size(145, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            RefreshCategoryControls();

            cmbFilterCategory.SelectedIndexChanged += FilterExpenses;

            cmbSort = new ComboBox
            {
                Location = new Point(360, 72),
                Size = new Size(145, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbSort.Items.AddRange(new object[]
            {
                "Newest First",
                "Oldest First"
            });

            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += FilterExpenses;

            Button btnClearFilters = new Button
            {
                Text = "Clear Filters",
                Location = new Point(515, 70),
                Size = new Size(105, 30),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = textDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnClearFilters.FlatAppearance.BorderSize = 0;
            btnClearFilters.Click += BtnClearFilters_Click;

            btnDeleteExpense = new Button
            {
                Text = "Delete Selected",
                Location = new Point(680, 15),
                Size = new Size(145, 32),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnDeleteExpense.FlatAppearance.BorderSize = 0;
            btnDeleteExpense.Click += BtnDeleteExpense_Click;

            dgvExpenses = new DataGridView
            {
                Location = new Point(20, 105),
                Size = new Size(808, 65),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(235, 238, 243)
            };

            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 251);

            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor =
                textDark;

            dgvExpenses.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvExpenses.ColumnHeadersHeight = 30;

            dgvExpenses.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvExpenses.DefaultCellStyle.ForeColor = textDark;

            dgvExpenses.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvExpenses.DefaultCellStyle.SelectionForeColor =
                textDark;

            dgvExpenses.RowTemplate.Height = 25;

            dgvExpenses.Columns.Add("Date", "DATE");
            dgvExpenses.Columns.Add("Description", "DESCRIPTION");
            dgvExpenses.Columns.Add("Category", "CATEGORY");
            dgvExpenses.Columns.Add("Amount", "AMOUNT");

            recentPanel.Controls.Add(lblRecent);
            recentPanel.Controls.Add(lblRecentSubtitle);
            recentPanel.Controls.Add(txtSearch);
            recentPanel.Controls.Add(cmbFilterCategory);
            recentPanel.Controls.Add(cmbSort);
            recentPanel.Controls.Add(btnClearFilters);
            recentPanel.Controls.Add(btnDeleteExpense);
            recentPanel.Controls.Add(dgvExpenses);

            mainPanel.Controls.Add(recentPanel);
        }

        // SUMMARY CARDS

        private Panel CreateSummaryCard(
            string heading,
            string value,
            string description,
            int x,
            Color accent,
            out Label valueLabel)
        {
            Panel card = new Panel
            {
                Location = new Point(x, 135),
                Size = new Size(270, 165),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel accentLine = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(270, 5),
                BackColor = accent
            };

            Label lblHeading = new Label
            {
                Text = heading,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textMuted,
                Location = new Point(20, 25),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(18, 62),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted,
                Location = new Point(20, 125),
                AutoSize = true
            };

            card.Controls.Add(accentLine);
            card.Controls.Add(lblHeading);
            card.Controls.Add(valueLabel);
            card.Controls.Add(lblDescription);

            return card;
        }

        // MONTHLY BUDGET

        private void CreateBudgetPanel()
        {
            Panel budgetPanel = new Panel
            {
                Location = new Point(30, 710),
                Size = new Size(850, 190),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblHeading = new Label
            {
                Text = "Monthly Budget",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 12),
                AutoSize = true
            };

            Label lblBudgetInput = new Label
            {
                Text = "Set your monthly budget (R)",
                Location = new Point(20, 55),
                ForeColor = textMuted,
                AutoSize = true
            };

            txtMonthlyBudget = new TextBox
            {
                Location = new Point(20, 80),
                Size = new Size(160, 30),
                Font = new Font("Segoe UI", 10)
            };

            btnSetBudget = new Button
            {
                Text = "Set Budget",
                Location = new Point(195, 78),
                Size = new Size(110, 35),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnSetBudget.FlatAppearance.BorderSize = 0;
            btnSetBudget.Click += BtnSetBudget_Click;

            lblBudgetAmount = new Label
            {
                Text = "Monthly Budget: R 0.00",
                Location = new Point(330, 55),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textDark
            };

            lblRemainingBudget = new Label
            {
                Text = "Remaining: R 0.00",
                Location = new Point(330, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 145, 90)
            };

            lblBudgetPercentage = new Label
            {
                Text = "0% used",
                Location = new Point(20, 135),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textMuted
            };

            pnlBudgetProgress = new Panel
            {
                Location = new Point(110, 135),
                Size = new Size(700, 15),
                BackColor = Color.FromArgb(226, 232, 240)
            };

            pnlBudgetProgressFill = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(0, 15),
                BackColor = Color.FromArgb(16, 185, 129)
            };

            pnlBudgetProgress.Controls.Add(pnlBudgetProgressFill);

            budgetPanel.Controls.Add(lblHeading);
            budgetPanel.Controls.Add(lblBudgetInput);
            budgetPanel.Controls.Add(txtMonthlyBudget);
            budgetPanel.Controls.Add(btnSetBudget);
            budgetPanel.Controls.Add(lblBudgetAmount);
            budgetPanel.Controls.Add(lblRemainingBudget);
            budgetPanel.Controls.Add(lblBudgetPercentage);
            budgetPanel.Controls.Add(pnlBudgetProgress);

            mainPanel.Controls.Add(budgetPanel);
        }

        private void BtnSetBudget_Click(object sender, EventArgs e)
        {
            decimal budget;

            bool validBudget = decimal.TryParse(
                txtMonthlyBudget.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out budget);

            if (!validBudget)
            {
                validBudget = decimal.TryParse(
                    txtMonthlyBudget.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out budget);
            }

            if (!validBudget || budget <= 0)
            {
                ShowStatus(
                    "Please enter a valid monthly budget greater than zero.",
                    true);

                txtMonthlyBudget.Focus();
                return;
            }

            decimal previousBudget = monthlyBudget;
            monthlyBudget = budget;

            UpdateBudgetDisplay();
            txtMonthlyBudget.Clear();

            if (SaveExpenses())
            {
                ShowStatus(
                    "Your monthly budget has been saved successfully.",
                    false);
            }
            else
            {
                monthlyBudget = previousBudget;
                UpdateBudgetDisplay();
            }
        }

        private void UpdateBudgetDisplay()
        {
            if (lblBudgetAmount == null)
                return;

            CultureInfo saCulture =
                CultureInfo.GetCultureInfo("en-ZA");

            decimal monthlySpending = expenses
                .Where(expense =>
                    expense.Date.Month == DateTime.Today.Month &&
                    expense.Date.Year == DateTime.Today.Year)
                .Sum(expense => expense.Amount);

            decimal remainingBudget =
                monthlyBudget - monthlySpending;

            lblBudgetAmount.Text =
                "Monthly Budget: " +
                monthlyBudget.ToString("C2", saCulture);

            lblRemainingBudget.Text =
                "Remaining: " +
                remainingBudget.ToString("C2", saCulture);

            if (monthlyBudget <= 0)
            {
                lblBudgetPercentage.Text = "No budget set";
                pnlBudgetProgressFill.Width = 0;
                lblRemainingBudget.ForeColor = textMuted;
                return;
            }

            decimal percentage =
                (monthlySpending / monthlyBudget) * 100;

            lblBudgetPercentage.Text =
                percentage.ToString("0.0") + "% used";

            int progressWidth = (int)Math.Min(
                100,
                Math.Max(0, percentage));

            pnlBudgetProgressFill.Width =
                (pnlBudgetProgress.Width * progressWidth) / 100;

            if (percentage >= 100)
            {
                pnlBudgetProgressFill.BackColor =
                    Color.FromArgb(220, 38, 38);

                lblRemainingBudget.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
            else if (percentage >= 80)
            {
                pnlBudgetProgressFill.BackColor =
                    Color.FromArgb(245, 158, 11);

                lblRemainingBudget.ForeColor =
                    Color.FromArgb(245, 158, 11);
            }
            else
            {
                pnlBudgetProgressFill.BackColor =
                    Color.FromArgb(16, 185, 129);

                lblRemainingBudget.ForeColor =
                    Color.FromArgb(16, 145, 90);
            }
        }

        // ADD EXPENSE

        private void BtnAddExpense_Click(object sender, EventArgs e)
        {
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                ShowStatus(
                    "Please enter an expense description.",
                    true);

                txtDescription.Focus();
                return;
            }

            decimal amount;

            bool validAmount =
                decimal.TryParse(
                    txtAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out amount)
                ||
                decimal.TryParse(
                    txtAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out amount);

            if (!validAmount || amount <= 0)
            {
                ShowStatus(
                    "Please enter a valid amount greater than zero.",
                    true);

                txtAmount.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                ShowStatus("Please select a category.", true);
                return;
            }

            Expense newExpense = new Expense
            {
                Description = description,
                Amount = amount,
                Category = cmbCategory.SelectedItem.ToString(),
                Date = dtpExpenseDate.Value.Date
            };

            expenses.Add(newExpense);

            RefreshExpenseTable();
            UpdateDashboardTotals();

            txtDescription.Clear();
            txtAmount.Clear();
            cmbCategory.SelectedIndex = 0;
            dtpExpenseDate.Value = DateTime.Today;

            if (SaveExpenses())
            {
                ShowStatus(
                    "Expense added and saved successfully.",
                    false);
            }
            else
            {
                expenses.Remove(newExpense);
                RefreshExpenseTable();
                UpdateDashboardTotals();
            }

            txtDescription.Focus();
        }

        // DELETE EXPENSE

        private void BtnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                ShowStatus(
                    "Please select an expense to delete.",
                    true);

                return;
            }

            DataGridViewRow selectedRow =
                dgvExpenses.SelectedRows[0];

            Expense selectedExpense =
                selectedRow.Tag as Expense;

            if (selectedExpense == null)
            {
                ShowStatus(
                    "Unable to identify the selected expense.",
                    true);

                return;
            }

            expenses.Remove(selectedExpense);

            RefreshExpenseTable();
            UpdateDashboardTotals();

            if (SaveExpenses())
            {
                ShowStatus(
                    "Selected expense deleted successfully.",
                    false);
            }
            else
            {
                expenses.Add(selectedExpense);
                RefreshExpenseTable();
                UpdateDashboardTotals();
            }
        }

        // FILTER EXPENSES

        private void FilterExpenses(object sender, EventArgs e)
        {
            RefreshExpenseTable();
        }

        private void RefreshExpenseTable()
        {
            if (dgvExpenses == null)
                return;

            string searchText = txtSearch.Text.Trim();

            string selectedCategory =
                cmbFilterCategory.SelectedItem?.ToString()
                ?? "All Categories";

            IEnumerable<Expense> filteredExpenses = expenses;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredExpenses = filteredExpenses.Where(expense =>
                    expense.Description.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (selectedCategory != "All Categories")
            {
                filteredExpenses = filteredExpenses.Where(expense =>
                    expense.Category == selectedCategory);
            }

            if (cmbSort.SelectedItem?.ToString() == "Oldest First")
            {
                filteredExpenses = filteredExpenses.OrderBy(
                    expense => expense.Date);
            }
            else
            {
                filteredExpenses = filteredExpenses.OrderByDescending(
                    expense => expense.Date);
            }

            dgvExpenses.Rows.Clear();

            foreach (Expense expense in filteredExpenses)
            {
                AddExpenseToTable(expense);
            }
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;

            RefreshExpenseTable();

            ShowStatus(
                "All expense filters have been cleared.",
                false);
        }

        private void AddExpenseToTable(Expense expense)
        {
            int rowIndex = dgvExpenses.Rows.Add(
                expense.Date.ToString("dd/MM/yyyy"),
                expense.Description,
                expense.Category,
                expense.Amount.ToString(
                    "C2",
                    CultureInfo.GetCultureInfo("en-ZA"))
            );

            dgvExpenses.Rows[rowIndex].Tag = expense;
        }

        // UPDATE DASHBOARD TOTALS

        private void UpdateDashboardTotals()
        {
            decimal totalExpenses = 0;
            decimal monthlyExpenses = 0;

            foreach (Expense expense in expenses)
            {
                totalExpenses += expense.Amount;

                if (expense.Date.Month == DateTime.Today.Month &&
                    expense.Date.Year == DateTime.Today.Year)
                {
                    monthlyExpenses += expense.Amount;
                }
            }

            CultureInfo saCulture =
                CultureInfo.GetCultureInfo("en-ZA");

            lblTotalExpenses.Text =
                totalExpenses.ToString("C2", saCulture);

            lblMonthlyExpenses.Text =
                monthlyExpenses.ToString("C2", saCulture);

            lblTransactionCount.Text =
                expenses.Count.ToString();

            UpdateBudgetDisplay();
            RefreshReports();
            RefreshCategorySummary();
        }

        // CATEGORIES MODULE

        private void CreateCategoriesPanel()
        {
            categoriesPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(900, 1000),
                BackColor = background,
                AutoScroll = true,
                Visible = false
            };

            Label lblHeading = new Label
            {
                Text = "Manage Categories",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Organise your expenses and understand where your money goes.",
                Font = new Font("Segoe UI", 10),
                ForeColor = textMuted,
                Location = new Point(34, 85),
                AutoSize = true
            };

            // CATEGORY MANAGEMENT PANEL

            Panel managementPanel = new Panel
            {
                Location = new Point(35, 140),
                Size = new Size(805, 340),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblManageHeading = new Label
            {
                Text = "Category Management",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblListHeading = new Label
            {
                Text = "Your Categories",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textMuted,
                Location = new Point(20, 60),
                AutoSize = true
            };

            lstCategories = new ListBox
            {
                Location = new Point(20, 85),
                Size = new Size(260, 210),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                IntegralHeight = false
            };

            lstCategories.SelectedIndexChanged +=
                LstCategories_SelectedIndexChanged;

            Label lblAddHeading = new Label
            {
                Text = "Add a New Category",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(315, 60),
                AutoSize = true
            };

            txtNewCategory = new TextBox
            {
                Location = new Point(315, 88),
                Size = new Size(250, 30),
                Font = new Font("Segoe UI", 10)
            };

            btnAddCategory = new Button
            {
                Text = "Add Category",
                Location = new Point(580, 85),
                Size = new Size(190, 35),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.Click += BtnAddCategory_Click;

            Label lblRenameHeading = new Label
            {
                Text = "Rename Selected Category",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(315, 145),
                AutoSize = true
            };

            txtRenameCategory = new TextBox
            {
                Location = new Point(315, 173),
                Size = new Size(250, 30),
                Font = new Font("Segoe UI", 10)
            };

            btnRenameCategory = new Button
            {
                Text = "Rename Category",
                Location = new Point(580, 170),
                Size = new Size(190, 35),
                BackColor = Color.FromArgb(16, 145, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnRenameCategory.FlatAppearance.BorderSize = 0;
            btnRenameCategory.Click += BtnRenameCategory_Click;

            btnDeleteCategory = new Button
            {
                Text = "Delete Selected Category",
                Location = new Point(315, 230),
                Size = new Size(455, 35),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnDeleteCategory.FlatAppearance.BorderSize = 0;
            btnDeleteCategory.Click += BtnDeleteCategory_Click;

            lblCategoryStatus = new Label
            {
                Text = "Select a category to view or manage it.",
                Location = new Point(315, 285),
                Size = new Size(455, 35),
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted
            };

            managementPanel.Controls.Add(lblManageHeading);
            managementPanel.Controls.Add(lblListHeading);
            managementPanel.Controls.Add(lstCategories);
            managementPanel.Controls.Add(lblAddHeading);
            managementPanel.Controls.Add(txtNewCategory);
            managementPanel.Controls.Add(btnAddCategory);
            managementPanel.Controls.Add(lblRenameHeading);
            managementPanel.Controls.Add(txtRenameCategory);
            managementPanel.Controls.Add(btnRenameCategory);
            managementPanel.Controls.Add(btnDeleteCategory);
            managementPanel.Controls.Add(lblCategoryStatus);

            // CATEGORY SPENDING SUMMARY PANEL

            Panel summaryPanel = new Panel
            {
                Location = new Point(35, 510),
                Size = new Size(805, 350),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSummaryHeading = new Label
            {
                Text = "Category Spending Summary",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 15),
                AutoSize = true
            };

            lblCategoryDetails = new Label
            {
                Text = "Select a category to see its spending details.",
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted,
                Location = new Point(22, 50),
                AutoSize = true
            };

            dgvCategorySummary = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(765, 240),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(235, 238, 243)
            };

            dgvCategorySummary.Columns.Add(
                "Category", "CATEGORY");

            dgvCategorySummary.Columns.Add(
                "Transactions", "TRANSACTIONS");

            dgvCategorySummary.Columns.Add(
                "Total", "TOTAL SPENT");

            dgvCategorySummary.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 251);

            dgvCategorySummary.ColumnHeadersDefaultCellStyle.ForeColor =
                textDark;

            dgvCategorySummary.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvCategorySummary.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvCategorySummary.DefaultCellStyle.ForeColor =
                textDark;

            dgvCategorySummary.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvCategorySummary.DefaultCellStyle.SelectionForeColor =
                textDark;

            dgvCategorySummary.RowTemplate.Height = 28;

            summaryPanel.Controls.Add(lblSummaryHeading);
            summaryPanel.Controls.Add(lblCategoryDetails);
            summaryPanel.Controls.Add(dgvCategorySummary);

            categoriesPanel.Controls.Add(lblHeading);
            categoriesPanel.Controls.Add(lblSubtitle);
            categoriesPanel.Controls.Add(managementPanel);
            categoriesPanel.Controls.Add(summaryPanel);

            mainPanel.Controls.Add(categoriesPanel);

            RefreshCategoryPage();
        }

        // REFRESH CATEGORY DROPDOWNS

        private void RefreshCategoryControls()
        {
            if (cmbCategory != null)
            {
                string previousSelection =
                    cmbCategory.SelectedItem?.ToString();

                cmbCategory.Items.Clear();

                foreach (string category in categories)
                {
                    cmbCategory.Items.Add(category);
                }

                int selectedIndex =
                    categories.FindIndex(category =>
                        string.Equals(
                            category,
                            previousSelection,
                            StringComparison.OrdinalIgnoreCase));

                cmbCategory.SelectedIndex =
                    selectedIndex >= 0 ? selectedIndex :
                    categories.Count > 0 ? 0 : -1;
            }

            if (cmbFilterCategory != null)
            {
                string previousFilter =
                    cmbFilterCategory.SelectedItem?.ToString();

                cmbFilterCategory.Items.Clear();
                cmbFilterCategory.Items.Add("All Categories");

                foreach (string category in categories)
                {
                    cmbFilterCategory.Items.Add(category);
                }

                int selectedIndex = 0;

                if (!string.IsNullOrWhiteSpace(previousFilter))
                {
                    for (int i = 0;
                        i < cmbFilterCategory.Items.Count;
                        i++)
                    {
                        if (string.Equals(
                            cmbFilterCategory.Items[i].ToString(),
                            previousFilter,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            selectedIndex = i;
                            break;
                        }
                    }
                }

                cmbFilterCategory.SelectedIndex = selectedIndex;
            }
        }

        // REFRESH CATEGORY PAGE

        private void RefreshCategoryPage()
        {
            if (lstCategories == null)
                return;

            string previousSelection =
                lstCategories.SelectedItem?.ToString();

            lstCategories.Items.Clear();

            foreach (string category in categories)
            {
                lstCategories.Items.Add(category);
            }

            if (!string.IsNullOrWhiteSpace(previousSelection))
            {
                int index = categories.FindIndex(category =>
                    string.Equals(
                        category,
                        previousSelection,
                        StringComparison.OrdinalIgnoreCase));

                if (index >= 0)
                {
                    lstCategories.SelectedIndex = index;
                }
                else if (lstCategories.Items.Count > 0)
                {
                    lstCategories.SelectedIndex = 0;
                }
            }
            else if (lstCategories.Items.Count > 0)
            {
                lstCategories.SelectedIndex = 0;
            }

            RefreshCategoryControls();
            RefreshCategorySummary();
        }

        // ADD CATEGORY

        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            string newCategory = txtNewCategory.Text.Trim();

            if (string.IsNullOrWhiteSpace(newCategory))
            {
                SetCategoryStatus(
                    "Please enter a category name.",
                    true);

                txtNewCategory.Focus();
                return;
            }

            if (newCategory.Contains("\n") ||
                newCategory.Contains("\r"))
            {
                SetCategoryStatus(
                    "Category names cannot contain line breaks.",
                    true);

                return;
            }

            bool alreadyExists = categories.Any(category =>
                string.Equals(
                    category,
                    newCategory,
                    StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                SetCategoryStatus(
                    "That category already exists.",
                    true);

                txtNewCategory.Focus();
                return;
            }

            categories.Add(newCategory);

            RefreshCategoryPage();

            if (SaveExpenses())
            {
                txtNewCategory.Clear();

                SetCategoryStatus(
                    "Category added and saved successfully.",
                    false);
            }
            else
            {
                categories.Remove(newCategory);
                RefreshCategoryPage();
            }
        }

        // RENAME CATEGORY

        private void BtnRenameCategory_Click(
            object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem == null)
            {
                SetCategoryStatus(
                    "Please select a category to rename.",
                    true);

                return;
            }

            string oldName =
                lstCategories.SelectedItem.ToString();

            string newName = txtRenameCategory.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                SetCategoryStatus(
                    "Enter the new category name.",
                    true);

                txtRenameCategory.Focus();
                return;
            }

            if (newName.Contains("\n") ||
                newName.Contains("\r"))
            {
                SetCategoryStatus(
                    "Category names cannot contain line breaks.",
                    true);

                return;
            }

            bool alreadyExists = categories.Any(category =>
                !string.Equals(
                    category,
                    oldName,
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    category,
                    newName,
                    StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                SetCategoryStatus(
                    "A category with that name already exists.",
                    true);

                return;
            }

            if (string.Equals(
                oldName,
                newName,
                StringComparison.Ordinal))
            {
                SetCategoryStatus(
                    "The category name has not changed.",
                    true);

                return;
            }

            // Keep existing expenses linked to the renamed category.
            foreach (Expense expense in expenses)
            {
                if (string.Equals(
                    expense.Category,
                    oldName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    expense.Category = newName;
                }
            }

            int categoryIndex = categories.FindIndex(category =>
                string.Equals(
                    category,
                    oldName,
                    StringComparison.OrdinalIgnoreCase));

            categories[categoryIndex] = newName;

            RefreshCategoryPage();
            RefreshExpenseTable();
            UpdateDashboardTotals();

            if (SaveExpenses())
            {
                txtRenameCategory.Clear();

                SetCategoryStatus(
                    "Category renamed successfully. Existing expenses were updated.",
                    false);
            }
            else
            {
                categories[categoryIndex] = oldName;

                foreach (Expense expense in expenses)
                {
                    if (string.Equals(
                        expense.Category,
                        newName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        expense.Category = oldName;
                    }
                }

                RefreshCategoryPage();
                RefreshExpenseTable();
                UpdateDashboardTotals();
            }
        }

        // DELETE CATEGORY

        private void BtnDeleteCategory_Click(
            object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem == null)
            {
                SetCategoryStatus(
                    "Please select a category to delete.",
                    true);

                return;
            }

            string selectedCategory =
                lstCategories.SelectedItem.ToString();

            int expenseCount = expenses.Count(expense =>
                string.Equals(
                    expense.Category,
                    selectedCategory,
                    StringComparison.OrdinalIgnoreCase));

            if (expenseCount > 0)
            {
                SetCategoryStatus(
                    "This category has recorded expenses and cannot be deleted. Rename it instead if needed.",
                    true);

                return;
            }

            categories.RemoveAll(category =>
                string.Equals(
                    category,
                    selectedCategory,
                    StringComparison.OrdinalIgnoreCase));

            RefreshCategoryPage();

            if (SaveExpenses())
            {
                SetCategoryStatus(
                    "Category deleted successfully.",
                    false);
            }
            else
            {
                categories.Add(selectedCategory);
                RefreshCategoryPage();
            }
        }

        // CATEGORY SELECTION

        private void LstCategories_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem == null)
                return;

            string selectedCategory =
                lstCategories.SelectedItem.ToString();

            txtRenameCategory.Text = selectedCategory;

            UpdateSelectedCategoryDetails(selectedCategory);
        }

        private void UpdateSelectedCategoryDetails(string category)
        {
            if (lblCategoryDetails == null)
                return;

            List<Expense> matchingExpenses = expenses
                .Where(expense =>
                    string.Equals(
                        expense.Category,
                        category,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            decimal total = matchingExpenses.Sum(
                expense => expense.Amount);

            lblCategoryDetails.Text =
                category + " | " +
                matchingExpenses.Count + " transaction(s) | " +
                total.ToString(
                    "C2",
                    CultureInfo.GetCultureInfo("en-ZA")) +
                " spent";
        }

        // CATEGORY SPENDING SUMMARY

        private void RefreshCategorySummary()
        {
            if (dgvCategorySummary == null)
                return;

            dgvCategorySummary.Rows.Clear();

            CultureInfo saCulture =
                CultureInfo.GetCultureInfo("en-ZA");

            foreach (string category in categories)
            {
                List<Expense> matchingExpenses = expenses
                    .Where(expense =>
                        string.Equals(
                            expense.Category,
                            category,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                decimal total = matchingExpenses.Sum(
                    expense => expense.Amount);

                dgvCategorySummary.Rows.Add(
                    category,
                    matchingExpenses.Count,
                    total.ToString("C2", saCulture));
            }

            if (lstCategories != null &&
                lstCategories.SelectedItem != null)
            {
                UpdateSelectedCategoryDetails(
                    lstCategories.SelectedItem.ToString());
            }
            else if (lblCategoryDetails != null)
            {
                lblCategoryDetails.Text =
                    "Select a category to see its spending details.";
            }
        }

        private void SetCategoryStatus(
            string message, bool isError)
        {
            if (lblCategoryStatus == null)
                return;

            lblCategoryStatus.Text = message;

            lblCategoryStatus.ForeColor = isError
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(16, 145, 90);
        }

        // REPORTS MODULE

        private void CreateReportsPanel()
        {
            reportsPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(900, 1000),
                BackColor = background,
                AutoScroll = true,
                Visible = false
            };

            Label lblHeading = new Label
            {
                Text = "Financial Reports",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Understand your spending habits and track your money.",
                Font = new Font("Segoe UI", 10),
                ForeColor = textMuted,
                Location = new Point(34, 85),
                AutoSize = true
            };

            Label lblMonth = new Label
            {
                Text = "Select reporting month",
                Location = new Point(35, 135),
                AutoSize = true,
                ForeColor = textMuted
            };

            cmbReportMonth = new ComboBox
            {
                Location = new Point(35, 160),
                Size = new Size(200, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            for (int i = 0; i < 12; i++)
            {
                DateTime month = DateTime.Today.AddMonths(-i);

                cmbReportMonth.Items.Add(
                    month.ToString("MMMM yyyy"));
            }

            cmbReportMonth.SelectedIndex = 0;

            cmbReportMonth.SelectedIndexChanged +=
                (sender, e) => RefreshReports();

            Button btnExportReport = new Button
            {
                Text = "Export CSV",
                Location = new Point(255, 158),
                Size = new Size(140, 35),
                BackColor = blue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnExportReport.FlatAppearance.BorderSize = 0;
            btnExportReport.Click += BtnExportReport_Click;

            // MONTHLY SPENDING CARD

            Panel totalCard = new Panel
            {
                Location = new Point(35, 215),
                Size = new Size(390, 135),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTotalHeading = new Label
            {
                Text = "TOTAL SPENDING",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textMuted,
                Location = new Point(20, 20),
                AutoSize = true
            };

            lblReportTotal = new Label
            {
                Text = "R 0.00",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = blue,
                Location = new Point(20, 55),
                AutoSize = true
            };

            totalCard.Controls.Add(lblTotalHeading);
            totalCard.Controls.Add(lblReportTotal);

            // HIGHEST SPENDING CATEGORY CARD

            Panel categoryCard = new Panel
            {
                Location = new Point(450, 215),
                Size = new Size(390, 135),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTopHeading = new Label
            {
                Text = "HIGHEST SPENDING CATEGORY",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = textMuted,
                Location = new Point(20, 20),
                AutoSize = true
            };

            lblTopCategory = new Label
            {
                Text = "No spending recorded",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 60),
                AutoSize = true
            };

            categoryCard.Controls.Add(lblTopHeading);
            categoryCard.Controls.Add(lblTopCategory);

            // CATEGORY BREAKDOWN

            Panel breakdownPanel = new Panel
            {
                Location = new Point(35, 375),
                Size = new Size(805, 240),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblBreakdown = new Label
            {
                Text = "Spending by Category",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 15),
                AutoSize = true
            };

            dgvCategoryReport = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(765, 165),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(235, 238, 243)
            };

            dgvCategoryReport.Columns.Add(
                "Category", "CATEGORY");

            dgvCategoryReport.Columns.Add(
                "Amount", "TOTAL SPENT");

            dgvCategoryReport.Columns.Add(
                "Percentage", "PERCENTAGE");

            dgvCategoryReport.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 251);

            dgvCategoryReport.ColumnHeadersDefaultCellStyle.ForeColor =
                textDark;

            dgvCategoryReport.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvCategoryReport.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvCategoryReport.DefaultCellStyle.ForeColor =
                textDark;

            dgvCategoryReport.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvCategoryReport.DefaultCellStyle.SelectionForeColor =
                textDark;

            breakdownPanel.Controls.Add(lblBreakdown);
            breakdownPanel.Controls.Add(dgvCategoryReport);

            // SIX-MONTH COMPARISON CHART

            Panel chartPanel = new Panel
            {
                Location = new Point(35, 640),
                Size = new Size(805, 280),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblChartHeading = new Label
            {
                Text = "Six-Month Spending Comparison",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = textDark,
                Location = new Point(20, 15),
                AutoSize = true
            };

            pnlMonthlyChart = new Panel
            {
                Location = new Point(20, 55),
                Size = new Size(765, 205),
                BackColor = Color.White
            };

            pnlMonthlyChart.Paint += MonthlyChart_Paint;

            lblReportStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = textMuted,
                Location = new Point(35, 940),
                AutoSize = true
            };

            chartPanel.Controls.Add(lblChartHeading);
            chartPanel.Controls.Add(pnlMonthlyChart);

            reportsPanel.Controls.Add(lblHeading);
            reportsPanel.Controls.Add(lblSubtitle);
            reportsPanel.Controls.Add(lblMonth);
            reportsPanel.Controls.Add(cmbReportMonth);
            reportsPanel.Controls.Add(btnExportReport);
            reportsPanel.Controls.Add(totalCard);
            reportsPanel.Controls.Add(categoryCard);
            reportsPanel.Controls.Add(breakdownPanel);
            reportsPanel.Controls.Add(chartPanel);
            reportsPanel.Controls.Add(lblReportStatus);

            mainPanel.Controls.Add(reportsPanel);
        }

        // REFRESH REPORT DATA

        private void RefreshReports()
        {
            if (cmbReportMonth == null ||
                dgvCategoryReport == null ||
                lblReportTotal == null ||
                lblTopCategory == null ||
                cmbReportMonth.SelectedIndex < 0)
            {
                return;
            }

            DateTime selectedMonth =
                DateTime.Today.AddMonths(
                    -cmbReportMonth.SelectedIndex);

            List<Expense> monthlyExpenses = expenses
                .Where(expense =>
                    expense.Date.Month == selectedMonth.Month &&
                    expense.Date.Year == selectedMonth.Year)
                .ToList();

            decimal total = monthlyExpenses.Sum(
                expense => expense.Amount);

            CultureInfo saCulture =
                CultureInfo.GetCultureInfo("en-ZA");

            lblReportTotal.Text =
                total.ToString("C2", saCulture);

            dgvCategoryReport.Rows.Clear();

            var categoryTotals = monthlyExpenses
                .GroupBy(expense => expense.Category)
                .Select(group => new
                {
                    Category = group.Key,
                    Amount = group.Sum(
                        expense => expense.Amount)
                })
                .OrderByDescending(item => item.Amount)
                .ToList();

            if (categoryTotals.Count > 0)
            {
                lblTopCategory.Text =
                    categoryTotals.First().Category;
            }
            else
            {
                lblTopCategory.Text =
                    "No spending recorded";
            }

            foreach (var category in categoryTotals)
            {
                decimal percentage = total > 0
                    ? (category.Amount / total) * 100
                    : 0;

                dgvCategoryReport.Rows.Add(
                    category.Category,
                    category.Amount.ToString("C2", saCulture),
                    percentage.ToString("0.0") + "%"
                );
            }

            if (pnlMonthlyChart != null)
            {
                pnlMonthlyChart.Invalidate();
            }
        }

        // DRAW SIX-MONTH CHART

        private void MonthlyChart_Paint(
            object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.Clear(Color.White);

            List<decimal> monthlyTotals =
                new List<decimal>();

            List<string> monthNames =
                new List<string>();

            for (int i = 5; i >= 0; i--)
            {
                DateTime month =
                    DateTime.Today.AddMonths(-i);

                decimal total = expenses
                    .Where(expense =>
                        expense.Date.Month == month.Month &&
                        expense.Date.Year == month.Year)
                    .Sum(expense => expense.Amount);

                monthlyTotals.Add(total);
                monthNames.Add(month.ToString("MMM"));
            }

            decimal maximum = monthlyTotals.Max();

            if (maximum == 0)
            {
                using (Font emptyFont =
                    new Font("Segoe UI", 10))
                {
                    graphics.DrawString(
                        "Add expenses to see your monthly spending comparison.",
                        emptyFont,
                        Brushes.Gray,
                        new PointF(120, 85));
                }

                return;
            }

            int chartHeight = 135;
            int barWidth = 65;
            int spacing = 45;
            int startX = 35;
            int baseline = 165;

            using (Font valueFont =
                new Font("Segoe UI", 8))
            using (Font monthFont =
                new Font("Segoe UI", 9, FontStyle.Bold))
            using (SolidBrush barBrush =
                new SolidBrush(blue))
            using (Pen linePen =
                new Pen(Color.FromArgb(220, 226, 235), 1))
            {
                graphics.DrawLine(
                    linePen,
                    15,
                    baseline,
                    pnlMonthlyChart.Width - 15,
                    baseline);

                for (int i = 0;
                    i < monthlyTotals.Count;
                    i++)
                {
                    int barHeight = (int)(
                        (monthlyTotals[i] / maximum) *
                        chartHeight);

                    int x = startX +
                        i * (barWidth + spacing);

                    int y = baseline - barHeight;

                    graphics.FillRectangle(
                        barBrush,
                        x,
                        y,
                        barWidth,
                        barHeight);

                    string amountText =
                        monthlyTotals[i].ToString(
                            "C0",
                            CultureInfo.GetCultureInfo("en-ZA"));

                    SizeF amountSize =
                        graphics.MeasureString(
                            amountText,
                            valueFont);

                    graphics.DrawString(
                        amountText,
                        valueFont,
                        Brushes.DimGray,
                        x + (barWidth - amountSize.Width) / 2,
                        Math.Max(0, y - 20));

                    graphics.DrawString(
                        monthNames[i],
                        monthFont,
                        Brushes.Black,
                        x + 12,
                        baseline + 8);
                }
            }
        }

        // EXPORT REPORT TO CSV

        private void BtnExportReport_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (cmbReportMonth.SelectedIndex < 0)
                {
                    lblReportStatus.Text =
                        "Please select a reporting month.";

                    lblReportStatus.ForeColor =
                        Color.FromArgb(220, 38, 38);

                    return;
                }

                DateTime selectedMonth =
                    DateTime.Today.AddMonths(
                        -cmbReportMonth.SelectedIndex);

                List<Expense> monthlyExpenses = expenses
                    .Where(expense =>
                        expense.Date.Month == selectedMonth.Month &&
                        expense.Date.Year == selectedMonth.Year)
                    .ToList();

                decimal monthlyTotal = monthlyExpenses
                    .Sum(expense => expense.Amount);

                var categoryTotals = monthlyExpenses
                    .GroupBy(expense => expense.Category)
                    .Select(group => new
                    {
                        Category = group.Key,
                        Amount = group.Sum(
                            expense => expense.Amount)
                    })
                    .OrderByDescending(item => item.Amount)
                    .ToList();

                string highestCategory =
                    categoryTotals.Count > 0
                        ? categoryTotals.First().Category
                        : "No spending recorded";

                StringBuilder csv = new StringBuilder();

                csv.AppendLine("SPENDSMART FINANCIAL REPORT");

                csv.AppendLine(
                    "Reporting Month," +
                    EscapeCsv(selectedMonth.ToString("MMMM yyyy")));

                csv.AppendLine(
                    "Monthly Total (ZAR)," +
                    monthlyTotal.ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));

                csv.AppendLine(
                    "Highest Spending Category," +
                    EscapeCsv(highestCategory));

                csv.AppendLine();

                csv.AppendLine("CATEGORY BREAKDOWN");

                csv.AppendLine(
                    "Category,Total Spent (ZAR),Percentage");

                foreach (var category in categoryTotals)
                {
                    decimal percentage = monthlyTotal > 0
                        ? (category.Amount / monthlyTotal) * 100
                        : 0;

                    csv.AppendLine(
                        EscapeCsv(category.Category) + "," +
                        category.Amount.ToString(
                            "0.00",
                            CultureInfo.InvariantCulture) + "," +
                        percentage.ToString(
                            "0.0",
                            CultureInfo.InvariantCulture) + "%"
                    );
                }

                csv.AppendLine();

                csv.AppendLine("ALL RECORDED EXPENSES");

                csv.AppendLine(
                    "Date,Description,Category,Amount (ZAR)");

                foreach (Expense expense in expenses
                    .OrderByDescending(item => item.Date))
                {
                    csv.AppendLine(
                        expense.Date.ToString("yyyy-MM-dd") + "," +
                        EscapeCsv(expense.Description) + "," +
                        EscapeCsv(expense.Category) + "," +
                        expense.Amount.ToString(
                            "0.00",
                            CultureInfo.InvariantCulture)
                    );
                }

                string exportFolder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "SpendSmart Reports");

                Directory.CreateDirectory(exportFolder);

                string fileName =
                    "SpendSmart_Report_" +
                    selectedMonth.ToString("yyyy_MM") +
                    "_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                    ".csv";

                string exportPath = Path.Combine(
                    exportFolder,
                    fileName);

                File.WriteAllText(
                    exportPath,
                    csv.ToString(),
                    new UTF8Encoding(true));

                lblReportStatus.Text =
                    "Report exported successfully: " + exportPath;

                lblReportStatus.ForeColor =
                    Color.FromArgb(16, 145, 90);
            }
            catch (Exception)
            {
                lblReportStatus.Text =
                    "Export failed. Check your Documents folder permissions.";

                lblReportStatus.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
        }

        private string EscapeCsv(string value)
        {
            if (value == null)
                return "";

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        // SAVE APPLICATION DATA

        private bool SaveExpenses()
        {
            try
            {
                string directory =
                    Path.GetDirectoryName(filePath);

                Directory.CreateDirectory(directory);

                SpendSmartData data = new SpendSmartData
                {
                    Expenses = expenses,
                    MonthlyBudget = monthlyBudget,
                    Categories = categories
                };

                string json = JsonSerializer.Serialize(
                    data,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(filePath, json);

                return true;
            }
            catch (Exception)
            {
                ShowStatus(
                    "Your data could not be saved.",
                    true);

                return false;
            }
        }

        // LOAD APPLICATION DATA

        private void LoadExpenses()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    RefreshCategoryPage();

                    ShowStatus(
                        "Welcome to SpendSmart. Add your first expense.",
                        false);

                    return;
                }

                string json = File.ReadAllText(filePath);

                using JsonDocument document =
                    JsonDocument.Parse(json);

                if (document.RootElement.ValueKind ==
                    JsonValueKind.Array)
                {
                    // Support the older expenses-only JSON format.
                    List<Expense> savedExpenses =
                        JsonSerializer.Deserialize<List<Expense>>(json);

                    if (savedExpenses != null)
                    {
                        expenses.Clear();
                        expenses.AddRange(savedExpenses);
                    }
                }
                else if (document.RootElement.ValueKind ==
                    JsonValueKind.Object)
                {
                    SpendSmartData savedData =
                        JsonSerializer.Deserialize<SpendSmartData>(json);

                    if (savedData != null)
                    {
                        expenses.Clear();

                        if (savedData.Expenses != null)
                        {
                            expenses.AddRange(savedData.Expenses);
                        }

                        monthlyBudget = savedData.MonthlyBudget;

                        // Load saved categories when available.
                        if (savedData.Categories != null &&
                            savedData.Categories.Count > 0)
                        {
                            categories.Clear();

                            foreach (string category in
                                savedData.Categories)
                            {
                                if (!string.IsNullOrWhiteSpace(category) &&
                                    !categories.Any(existing =>
                                        string.Equals(
                                            existing,
                                            category.Trim(),
                                            StringComparison.OrdinalIgnoreCase)))
                                {
                                    categories.Add(category.Trim());
                                }
                            }
                        }
                    }
                }
                else
                {
                    ShowStatus(
                        "Saved data format is not recognized.",
                        true);

                    return;
                }

                // Preserve categories used by older saved expenses.
                foreach (Expense expense in expenses)
                {
                    if (expense == null ||
                        string.IsNullOrWhiteSpace(expense.Category))
                    {
                        continue;
                    }

                    string expenseCategory =
                        expense.Category.Trim();

                    if (!categories.Any(category =>
                        string.Equals(
                            category,
                            expenseCategory,
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        categories.Add(expenseCategory);
                    }
                }

                RefreshCategoryPage();
                RefreshExpenseTable();
                UpdateDashboardTotals();

                ShowStatus(
                    "Your saved expenses, budget and categories have been loaded.",
                    false);
            }
            catch (Exception)
            {
                ShowStatus(
                    "Unable to load saved data. Check your data file.",
                    true);
            }
        }

        // DISPLAY INLINE FEEDBACK

        private void ShowStatus(string message, bool isError)
        {
            if (lblStatus == null)
                return;

            lblStatus.Text = message;

            lblStatus.ForeColor = isError
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(16, 145, 90);
        }

        // EXPENSE MODEL

        public class Expense
        {
            public string Description { get; set; }
            public decimal Amount { get; set; }
            public string Category { get; set; }
            public DateTime Date { get; set; }
        }

        // APPLICATION DATA MODEL

        public class SpendSmartData
        {
            public List<Expense> Expenses { get; set; } =
                new List<Expense>();

            public decimal MonthlyBudget { get; set; }

            public List<string> Categories { get; set; } =
                new List<string>();
        }
    }
}
