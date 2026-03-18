namespace WindowsFormsApp1
{
    partial class Budget
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxBudgetDetails = new System.Windows.Forms.GroupBox();
            this.dataGridViewBudgetDetail = new System.Windows.Forms.DataGridView();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Allocated_amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Month_year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxBudgetCategories = new System.Windows.Forms.GroupBox();
            this.dataGridViewCategories = new System.Windows.Forms.DataGridView();
            this.reminder_SN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categories_Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remaning = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxUpdateInvestment = new System.Windows.Forms.GroupBox();
            this.laDate = new System.Windows.Forms.Label();
            this.textBoxCategoryInput = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dateTimePickerInput = new System.Windows.Forms.DateTimePicker();
            this.textBoxAllocatedAmountInput = new System.Windows.Forms.TextBox();
            this.laAllocatedAmount = new System.Windows.Forms.Label();
            this.laCategory = new System.Windows.Forms.Label();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.buttonViewAll = new System.Windows.Forms.Button();
            this.buttonExportData = new System.Windows.Forms.Button();
            this.textBoxTotalBudget = new System.Windows.Forms.TextBox();
            this.laTotalBudget = new System.Windows.Forms.Label();
            this.buttonViewPeriod = new System.Windows.Forms.Button();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerForm = new System.Windows.Forms.DateTimePicker();
            this.laToDate = new System.Windows.Forms.Label();
            this.laFormDate = new System.Windows.Forms.Label();
            this.groupBoxBudgetDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBudgetDetail)).BeginInit();
            this.groupBoxBudgetCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategories)).BeginInit();
            this.groupBoxUpdateInvestment.SuspendLayout();
            this.groupBoxReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxBudgetDetails
            // 
            this.groupBoxBudgetDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.groupBoxBudgetDetails.Controls.Add(this.dataGridViewBudgetDetail);
            this.groupBoxBudgetDetails.Location = new System.Drawing.Point(3, 3);
            this.groupBoxBudgetDetails.Name = "groupBoxBudgetDetails";
            this.groupBoxBudgetDetails.Size = new System.Drawing.Size(775, 512);
            this.groupBoxBudgetDetails.TabIndex = 2;
            this.groupBoxBudgetDetails.TabStop = false;
            this.groupBoxBudgetDetails.Text = "Budget details";
            // 
            // dataGridViewBudgetDetail
            // 
            this.dataGridViewBudgetDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBudgetDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Category,
            this.Allocated_amount,
            this.Month_year});
            this.dataGridViewBudgetDetail.Location = new System.Drawing.Point(23, 24);
            this.dataGridViewBudgetDetail.Name = "dataGridViewBudgetDetail";
            this.dataGridViewBudgetDetail.RowHeadersWidth = 51;
            this.dataGridViewBudgetDetail.RowTemplate.Height = 24;
            this.dataGridViewBudgetDetail.Size = new System.Drawing.Size(746, 461);
            this.dataGridViewBudgetDetail.TabIndex = 1;
            this.dataGridViewBudgetDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBudgetDetail_CellDoubleClick);
            // 
            // Category
            // 
            this.Category.HeaderText = "Category";
            this.Category.MinimumWidth = 6;
            this.Category.Name = "Category";
            this.Category.Width = 125;
            // 
            // Allocated_amount
            // 
            this.Allocated_amount.HeaderText = "Allocated_amount";
            this.Allocated_amount.MinimumWidth = 6;
            this.Allocated_amount.Name = "Allocated_amount";
            this.Allocated_amount.Width = 125;
            // 
            // Month_year
            // 
            this.Month_year.HeaderText = "Month_year";
            this.Month_year.MinimumWidth = 6;
            this.Month_year.Name = "Month_year";
            this.Month_year.Width = 125;
            // 
            // groupBoxBudgetCategories
            // 
            this.groupBoxBudgetCategories.Controls.Add(this.dataGridViewCategories);
            this.groupBoxBudgetCategories.Location = new System.Drawing.Point(784, 3);
            this.groupBoxBudgetCategories.Name = "groupBoxBudgetCategories";
            this.groupBoxBudgetCategories.Size = new System.Drawing.Size(350, 401);
            this.groupBoxBudgetCategories.TabIndex = 5;
            this.groupBoxBudgetCategories.TabStop = false;
            this.groupBoxBudgetCategories.Text = "Investment categories";
            // 
            // dataGridViewCategories
            // 
            this.dataGridViewCategories.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dataGridViewCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.reminder_SN,
            this.categories_Category,
            this.Remaning});
            this.dataGridViewCategories.Location = new System.Drawing.Point(18, 24);
            this.dataGridViewCategories.Name = "dataGridViewCategories";
            this.dataGridViewCategories.RowHeadersWidth = 51;
            this.dataGridViewCategories.RowTemplate.Height = 24;
            this.dataGridViewCategories.Size = new System.Drawing.Size(332, 356);
            this.dataGridViewCategories.TabIndex = 1;
            // 
            // reminder_SN
            // 
            this.reminder_SN.HeaderText = "SN";
            this.reminder_SN.MinimumWidth = 6;
            this.reminder_SN.Name = "reminder_SN";
            this.reminder_SN.Width = 125;
            // 
            // categories_Category
            // 
            this.categories_Category.HeaderText = "Category";
            this.categories_Category.MinimumWidth = 6;
            this.categories_Category.Name = "categories_Category";
            this.categories_Category.Width = 125;
            // 
            // Remaning
            // 
            this.Remaning.HeaderText = "Remaining";
            this.Remaning.MinimumWidth = 6;
            this.Remaning.Name = "Remaning";
            this.Remaning.Width = 125;
            // 
            // groupBoxUpdateInvestment
            // 
            this.groupBoxUpdateInvestment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxUpdateInvestment.Controls.Add(this.laDate);
            this.groupBoxUpdateInvestment.Controls.Add(this.textBoxCategoryInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnExit);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnDelete);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnAdd);
            this.groupBoxUpdateInvestment.Controls.Add(this.dateTimePickerInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.textBoxAllocatedAmountInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.laAllocatedAmount);
            this.groupBoxUpdateInvestment.Controls.Add(this.laCategory);
            this.groupBoxUpdateInvestment.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxUpdateInvestment.Location = new System.Drawing.Point(3, 521);
            this.groupBoxUpdateInvestment.Name = "groupBoxUpdateInvestment";
            this.groupBoxUpdateInvestment.Size = new System.Drawing.Size(775, 260);
            this.groupBoxUpdateInvestment.TabIndex = 6;
            this.groupBoxUpdateInvestment.TabStop = false;
            this.groupBoxUpdateInvestment.Text = "Update Budget";
            // 
            // laDate
            // 
            this.laDate.AutoSize = true;
            this.laDate.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDate.Location = new System.Drawing.Point(119, 39);
            this.laDate.Name = "laDate";
            this.laDate.Size = new System.Drawing.Size(67, 31);
            this.laDate.TabIndex = 14;
            this.laDate.Text = "Date:";
            this.laDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxCategoryInput
            // 
            this.textBoxCategoryInput.Location = new System.Drawing.Point(210, 90);
            this.textBoxCategoryInput.Name = "textBoxCategoryInput";
            this.textBoxCategoryInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxCategoryInput.TabIndex = 13;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Wheat;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnExit.FlatAppearance.BorderSize = 3;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(563, 191);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(176, 56);
            this.btnExit.TabIndex = 12;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Wheat;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnDelete.FlatAppearance.BorderSize = 3;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(563, 117);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(176, 56);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Wheat;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnAdd.FlatAppearance.BorderSize = 3;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(563, 39);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(176, 53);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Add ";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dateTimePickerInput
            // 
            this.dateTimePickerInput.Location = new System.Drawing.Point(210, 39);
            this.dateTimePickerInput.Name = "dateTimePickerInput";
            this.dateTimePickerInput.Size = new System.Drawing.Size(331, 38);
            this.dateTimePickerInput.TabIndex = 8;
            // 
            // textBoxAllocatedAmountInput
            // 
            this.textBoxAllocatedAmountInput.Location = new System.Drawing.Point(210, 151);
            this.textBoxAllocatedAmountInput.Name = "textBoxAllocatedAmountInput";
            this.textBoxAllocatedAmountInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxAllocatedAmountInput.TabIndex = 5;
            // 
            // laAllocatedAmount
            // 
            this.laAllocatedAmount.AutoSize = true;
            this.laAllocatedAmount.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laAllocatedAmount.Location = new System.Drawing.Point(-8, 151);
            this.laAllocatedAmount.Name = "laAllocatedAmount";
            this.laAllocatedAmount.Size = new System.Drawing.Size(201, 31);
            this.laAllocatedAmount.TabIndex = 1;
            this.laAllocatedAmount.Text = "Allocated amount:";
            this.laAllocatedAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // laCategory
            // 
            this.laCategory.AutoSize = true;
            this.laCategory.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laCategory.Location = new System.Drawing.Point(82, 90);
            this.laCategory.Name = "laCategory";
            this.laCategory.Size = new System.Drawing.Size(111, 31);
            this.laCategory.TabIndex = 0;
            this.laCategory.Text = "Category:";
            this.laCategory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxReport
            // 
            this.groupBoxReport.Controls.Add(this.buttonViewAll);
            this.groupBoxReport.Controls.Add(this.buttonExportData);
            this.groupBoxReport.Controls.Add(this.textBoxTotalBudget);
            this.groupBoxReport.Controls.Add(this.laTotalBudget);
            this.groupBoxReport.Controls.Add(this.buttonViewPeriod);
            this.groupBoxReport.Controls.Add(this.dateTimePickerTo);
            this.groupBoxReport.Controls.Add(this.dateTimePickerForm);
            this.groupBoxReport.Controls.Add(this.laToDate);
            this.groupBoxReport.Controls.Add(this.laFormDate);
            this.groupBoxReport.Location = new System.Drawing.Point(784, 410);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(350, 371);
            this.groupBoxReport.TabIndex = 7;
            this.groupBoxReport.TabStop = false;
            this.groupBoxReport.Text = "Report";
            // 
            // buttonViewAll
            // 
            this.buttonViewAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonViewAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonViewAll.FlatAppearance.BorderSize = 3;
            this.buttonViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonViewAll.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewAll.Location = new System.Drawing.Point(176, 176);
            this.buttonViewAll.Name = "buttonViewAll";
            this.buttonViewAll.Size = new System.Drawing.Size(164, 41);
            this.buttonViewAll.TabIndex = 22;
            this.buttonViewAll.Text = "View All";
            this.buttonViewAll.UseVisualStyleBackColor = false;
            this.buttonViewAll.Click += new System.EventHandler(this.buttonViewAll_Click);
            // 
            // buttonExportData
            // 
            this.buttonExportData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonExportData.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonExportData.FlatAppearance.BorderSize = 3;
            this.buttonExportData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportData.Location = new System.Drawing.Point(6, 235);
            this.buttonExportData.Name = "buttonExportData";
            this.buttonExportData.Size = new System.Drawing.Size(334, 41);
            this.buttonExportData.TabIndex = 14;
            this.buttonExportData.Text = "Export Data";
            this.buttonExportData.UseVisualStyleBackColor = false;
            this.buttonExportData.Click += new System.EventHandler(this.buttonExportData_Click);
            // 
            // textBoxTotalBudget
            // 
            this.textBoxTotalBudget.Location = new System.Drawing.Point(129, 123);
            this.textBoxTotalBudget.Multiline = true;
            this.textBoxTotalBudget.Name = "textBoxTotalBudget";
            this.textBoxTotalBudget.Size = new System.Drawing.Size(204, 31);
            this.textBoxTotalBudget.TabIndex = 20;
            // 
            // laTotalBudget
            // 
            this.laTotalBudget.AutoSize = true;
            this.laTotalBudget.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalBudget.Location = new System.Drawing.Point(2, 128);
            this.laTotalBudget.Name = "laTotalBudget";
            this.laTotalBudget.Size = new System.Drawing.Size(99, 20);
            this.laTotalBudget.TabIndex = 18;
            this.laTotalBudget.Text = "Total Budget";
            this.laTotalBudget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonViewPeriod
            // 
            this.buttonViewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonViewPeriod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonViewPeriod.FlatAppearance.BorderSize = 3;
            this.buttonViewPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonViewPeriod.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewPeriod.Location = new System.Drawing.Point(6, 176);
            this.buttonViewPeriod.Name = "buttonViewPeriod";
            this.buttonViewPeriod.Size = new System.Drawing.Size(164, 41);
            this.buttonViewPeriod.TabIndex = 15;
            this.buttonViewPeriod.Text = "View Period";
            this.buttonViewPeriod.UseVisualStyleBackColor = false;
            this.buttonViewPeriod.Click += new System.EventHandler(this.buttonViewPeriod_Click);
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Location = new System.Drawing.Point(72, 81);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(261, 22);
            this.dateTimePickerTo.TabIndex = 16;
            // 
            // dateTimePickerForm
            // 
            this.dateTimePickerForm.Location = new System.Drawing.Point(72, 38);
            this.dateTimePickerForm.Name = "dateTimePickerForm";
            this.dateTimePickerForm.Size = new System.Drawing.Size(261, 22);
            this.dateTimePickerForm.TabIndex = 15;
            // 
            // laToDate
            // 
            this.laToDate.AutoSize = true;
            this.laToDate.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laToDate.Location = new System.Drawing.Point(12, 74);
            this.laToDate.Name = "laToDate";
            this.laToDate.Size = new System.Drawing.Size(37, 31);
            this.laToDate.TabIndex = 14;
            this.laToDate.Text = "To";
            this.laToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laFormDate
            // 
            this.laFormDate.AutoSize = true;
            this.laFormDate.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laFormDate.Location = new System.Drawing.Point(6, 29);
            this.laFormDate.Name = "laFormDate";
            this.laFormDate.Size = new System.Drawing.Size(66, 31);
            this.laFormDate.TabIndex = 13;
            this.laFormDate.Text = "From";
            this.laFormDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Budget
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxReport);
            this.Controls.Add(this.groupBoxUpdateInvestment);
            this.Controls.Add(this.groupBoxBudgetCategories);
            this.Controls.Add(this.groupBoxBudgetDetails);
            this.Name = "Budget";
            this.Size = new System.Drawing.Size(1769, 803);
            this.groupBoxBudgetDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBudgetDetail)).EndInit();
            this.groupBoxBudgetCategories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategories)).EndInit();
            this.groupBoxUpdateInvestment.ResumeLayout(false);
            this.groupBoxUpdateInvestment.PerformLayout();
            this.groupBoxReport.ResumeLayout(false);
            this.groupBoxReport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxBudgetDetails;
        private System.Windows.Forms.DataGridView dataGridViewBudgetDetail;
        private System.Windows.Forms.GroupBox groupBoxBudgetCategories;
        private System.Windows.Forms.DataGridView dataGridViewCategories;
        private System.Windows.Forms.GroupBox groupBoxUpdateInvestment;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.TextBox textBoxCategoryInput;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dateTimePickerInput;
        private System.Windows.Forms.TextBox textBoxAllocatedAmountInput;
        private System.Windows.Forms.Label laAllocatedAmount;
        private System.Windows.Forms.Label laCategory;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.Windows.Forms.Button buttonViewAll;
        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.TextBox textBoxTotalBudget;
        private System.Windows.Forms.Label laTotalBudget;
        private System.Windows.Forms.Button buttonViewPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerForm;
        private System.Windows.Forms.Label laToDate;
        private System.Windows.Forms.Label laFormDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Allocated_amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Month_year;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_SN;
        private System.Windows.Forms.DataGridViewTextBoxColumn categories_Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remaning;
    }
}
