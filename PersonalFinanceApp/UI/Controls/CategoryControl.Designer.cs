namespace PersonalFinanceApp.UI.Controls
{
    partial class CategoryControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tabCategories = new TabControl();
            tabPageIncome = new TabPage();
            flpIncome = new FlowLayoutPanel();
            pnlActionBarIncome = new Panel();
            btnDeleteCategoryIncome = new Button();
            btnEditCategoryIncome = new Button();
            btnAddCategoryIncome = new Button();
            tabPageExpense = new TabPage();
            flpExpense = new FlowLayoutPanel();
            pnlActionBarExpense = new Panel();
            btnDeleteCategoryExpense = new Button();
            btnEditCategoryExpense = new Button();
            btnAddCategoryExpense = new Button();
            tabPageRules = new TabPage();
            grdRules = new DataGridView();
            pnlActionBarRules = new Panel();
            btnAddRule = new Button();
            btnEditRule = new Button();
            btnDeleteRule = new Button();
            lblRulesHint = new Label();
            tabCategories.SuspendLayout();
            tabPageIncome.SuspendLayout();
            pnlActionBarIncome.SuspendLayout();
            tabPageExpense.SuspendLayout();
            pnlActionBarExpense.SuspendLayout();
            tabPageRules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdRules).BeginInit();
            pnlActionBarRules.SuspendLayout();
            SuspendLayout();
            // 
            // tabCategories
            // 
            tabCategories.Controls.Add(tabPageIncome);
            tabCategories.Controls.Add(tabPageExpense);
            tabCategories.Controls.Add(tabPageRules);
            tabCategories.Dock = DockStyle.Fill;
            tabCategories.Font = new Font("Segoe UI", 10F);
            tabCategories.Location = new Point(0, 0);
            tabCategories.Name = "tabCategories";
            tabCategories.SelectedIndex = 0;
            tabCategories.Size = new Size(1020, 646);
            tabCategories.TabIndex = 0;
            // 
            // tabPageIncome
            // 
            tabPageIncome.Controls.Add(flpIncome);
            tabPageIncome.Controls.Add(pnlActionBarIncome);
            tabPageIncome.Location = new Point(4, 32);
            tabPageIncome.Name = "tabPageIncome";
            tabPageIncome.Padding = new Padding(3);
            tabPageIncome.Size = new Size(1012, 610);
            tabPageIncome.TabIndex = 0;
            tabPageIncome.Text = "Thu nhập";
            // 
            // flpIncome
            // 
            flpIncome.AutoScroll = true;
            flpIncome.Dock = DockStyle.Fill;
            flpIncome.Location = new Point(3, 51);
            flpIncome.Name = "flpIncome";
            flpIncome.Padding = new Padding(10);
            flpIncome.Size = new Size(1006, 556);
            flpIncome.TabIndex = 1;
            // 
            // pnlActionBarIncome
            // 
            pnlActionBarIncome.Controls.Add(btnDeleteCategoryIncome);
            pnlActionBarIncome.Controls.Add(btnEditCategoryIncome);
            pnlActionBarIncome.Controls.Add(btnAddCategoryIncome);
            pnlActionBarIncome.Dock = DockStyle.Top;
            pnlActionBarIncome.Location = new Point(3, 3);
            pnlActionBarIncome.Name = "pnlActionBarIncome";
            pnlActionBarIncome.Size = new Size(1006, 48);
            pnlActionBarIncome.TabIndex = 0;
            // 
            // btnDeleteCategoryIncome
            // 
            btnDeleteCategoryIncome.Enabled = false;
            btnDeleteCategoryIncome.Location = new Point(182, 7);
            btnDeleteCategoryIncome.Name = "btnDeleteCategoryIncome";
            btnDeleteCategoryIncome.Size = new Size(80, 34);
            btnDeleteCategoryIncome.TabIndex = 2;
            btnDeleteCategoryIncome.Text = "✕ Xóa";
            // 
            // btnEditCategoryIncome
            // 
            btnEditCategoryIncome.Enabled = false;
            btnEditCategoryIncome.Location = new Point(96, 7);
            btnEditCategoryIncome.Name = "btnEditCategoryIncome";
            btnEditCategoryIncome.Size = new Size(80, 34);
            btnEditCategoryIncome.TabIndex = 1;
            btnEditCategoryIncome.Text = "✎ Sửa";
            // 
            // btnAddCategoryIncome
            // 
            btnAddCategoryIncome.Location = new Point(0, 7);
            btnAddCategoryIncome.Name = "btnAddCategoryIncome";
            btnAddCategoryIncome.Size = new Size(90, 34);
            btnAddCategoryIncome.TabIndex = 0;
            btnAddCategoryIncome.Text = "+ Thêm";
            // 
            // tabPageExpense
            // 
            tabPageExpense.Controls.Add(flpExpense);
            tabPageExpense.Controls.Add(pnlActionBarExpense);
            tabPageExpense.Location = new Point(4, 32);
            tabPageExpense.Name = "tabPageExpense";
            tabPageExpense.Padding = new Padding(3);
            tabPageExpense.Size = new Size(1012, 610);
            tabPageExpense.TabIndex = 1;
            tabPageExpense.Text = "Chi tiêu";
            // 
            // flpExpense
            // 
            flpExpense.AutoScroll = true;
            flpExpense.Dock = DockStyle.Fill;
            flpExpense.Location = new Point(3, 51);
            flpExpense.Name = "flpExpense";
            flpExpense.Padding = new Padding(10);
            flpExpense.Size = new Size(1006, 556);
            flpExpense.TabIndex = 1;
            // 
            // pnlActionBarExpense
            // 
            pnlActionBarExpense.Controls.Add(btnDeleteCategoryExpense);
            pnlActionBarExpense.Controls.Add(btnEditCategoryExpense);
            pnlActionBarExpense.Controls.Add(btnAddCategoryExpense);
            pnlActionBarExpense.Dock = DockStyle.Top;
            pnlActionBarExpense.Location = new Point(3, 3);
            pnlActionBarExpense.Name = "pnlActionBarExpense";
            pnlActionBarExpense.Size = new Size(1006, 48);
            pnlActionBarExpense.TabIndex = 0;
            // 
            // btnDeleteCategoryExpense
            // 
            btnDeleteCategoryExpense.Enabled = false;
            btnDeleteCategoryExpense.Location = new Point(182, 7);
            btnDeleteCategoryExpense.Name = "btnDeleteCategoryExpense";
            btnDeleteCategoryExpense.Size = new Size(80, 34);
            btnDeleteCategoryExpense.TabIndex = 2;
            btnDeleteCategoryExpense.Text = "✕ Xóa";
            // 
            // btnEditCategoryExpense
            // 
            btnEditCategoryExpense.Enabled = false;
            btnEditCategoryExpense.Location = new Point(96, 7);
            btnEditCategoryExpense.Name = "btnEditCategoryExpense";
            btnEditCategoryExpense.Size = new Size(80, 34);
            btnEditCategoryExpense.TabIndex = 1;
            btnEditCategoryExpense.Text = "✎ Sửa";
            // 
            // btnAddCategoryExpense
            // 
            btnAddCategoryExpense.Location = new Point(0, 7);
            btnAddCategoryExpense.Name = "btnAddCategoryExpense";
            btnAddCategoryExpense.Size = new Size(90, 34);
            btnAddCategoryExpense.TabIndex = 0;
            btnAddCategoryExpense.Text = "+ Thêm";
            // 
            // tabPageRules
            // 
            tabPageRules.Controls.Add(grdRules);
            tabPageRules.Controls.Add(pnlActionBarRules);
            tabPageRules.Location = new Point(4, 32);
            tabPageRules.Name = "tabPageRules";
            tabPageRules.Padding = new Padding(3);
            tabPageRules.Size = new Size(1012, 610);
            tabPageRules.TabIndex = 2;
            tabPageRules.Text = "🏷️ Quy tắc phân loại";
            tabPageRules.UseVisualStyleBackColor = true;
            // 
            // grdRules
            // 
            grdRules.AllowUserToAddRows = false;
            grdRules.AllowUserToDeleteRows = false;
            grdRules.AllowUserToResizeRows = false;
            grdRules.ColumnHeadersHeight = 36;
            grdRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grdRules.Dock = DockStyle.Fill;
            grdRules.Location = new Point(3, 51);
            grdRules.MultiSelect = false;
            grdRules.Name = "grdRules";
            grdRules.ReadOnly = true;
            grdRules.RowHeadersVisible = false;
            grdRules.RowHeadersWidth = 51;
            grdRules.RowTemplate.Height = 34;
            grdRules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdRules.Size = new Size(1006, 556);
            grdRules.TabIndex = 1;
            // 
            // pnlActionBarRules
            // 
            pnlActionBarRules.Controls.Add(btnAddRule);
            pnlActionBarRules.Controls.Add(btnEditRule);
            pnlActionBarRules.Controls.Add(btnDeleteRule);
            pnlActionBarRules.Controls.Add(lblRulesHint);
            pnlActionBarRules.Dock = DockStyle.Top;
            pnlActionBarRules.Location = new Point(3, 3);
            pnlActionBarRules.Name = "pnlActionBarRules";
            pnlActionBarRules.Size = new Size(1006, 48);
            pnlActionBarRules.TabIndex = 0;
            // 
            // btnAddRule
            //
            btnAddRule.Location = new Point(0, 7);
            btnAddRule.Name = "btnAddRule";
            btnAddRule.Size = new Size(144, 34);
            btnAddRule.TabIndex = 0;
            btnAddRule.Text = "+ Thêm quy tắc";
            //
            // btnEditRule
            //
            btnEditRule.Enabled = false;
            btnEditRule.Location = new Point(150, 7);
            btnEditRule.Name = "btnEditRule";
            btnEditRule.Size = new Size(80, 34);
            btnEditRule.TabIndex = 1;
            btnEditRule.Text = "✎ Sửa";
            //
            // btnDeleteRule
            //
            btnDeleteRule.Enabled = false;
            btnDeleteRule.Location = new Point(236, 7);
            btnDeleteRule.Name = "btnDeleteRule";
            btnDeleteRule.Size = new Size(80, 34);
            btnDeleteRule.TabIndex = 2;
            btnDeleteRule.Text = "✕ Xóa";
            //
            // lblRulesHint
            //
            lblRulesHint.AutoSize = true;
            lblRulesHint.Location = new Point(328, 15);
            lblRulesHint.Name = "lblRulesHint";
            lblRulesHint.Size = new Size(684, 23);
            lblRulesHint.TabIndex = 2;
            lblRulesHint.Text = "ℹ  Nhập từ khóa → khi thêm giao dịch có ghi chú khớp, danh mục được tự động gợi ý.";
            // 
            // CategoryControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabCategories);
            Font = new Font("Segoe UI", 9.5F);
            Name = "CategoryControl";
            Size = new Size(1020, 646);
            tabCategories.ResumeLayout(false);
            tabPageIncome.ResumeLayout(false);
            pnlActionBarIncome.ResumeLayout(false);
            tabPageExpense.ResumeLayout(false);
            pnlActionBarExpense.ResumeLayout(false);
            tabPageRules.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdRules).EndInit();
            pnlActionBarRules.ResumeLayout(false);
            pnlActionBarRules.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl       tabCategories;
        private TabPage          tabPageIncome;
        private FlowLayoutPanel  flpIncome;
        private Panel            pnlActionBarIncome;
        private Button           btnAddCategoryIncome;
        private Button           btnEditCategoryIncome;
        private Button           btnDeleteCategoryIncome;
        private TabPage          tabPageExpense;
        private FlowLayoutPanel  flpExpense;
        private Panel            pnlActionBarExpense;
        private Button           btnAddCategoryExpense;
        private Button           btnEditCategoryExpense;
        private Button           btnDeleteCategoryExpense;
        private TabPage          tabPageRules;
        private Panel            pnlActionBarRules;
        private Button           btnAddRule;
        private Button           btnEditRule;
        private Button           btnDeleteRule;
        private Label            lblRulesHint;
        private DataGridView     grdRules;
    }
}
