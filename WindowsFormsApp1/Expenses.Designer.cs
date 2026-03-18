namespace WindowsFormsApp1
{
    partial class Expenses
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
            this.groupBoxExpenseDetails = new System.Windows.Forms.GroupBox();
            this.dataGridViewExpenseDetail = new System.Windows.Forms.DataGridView();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Payment_method = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxUpdateExpense = new System.Windows.Forms.GroupBox();
            this.comboBoxPaymentMethodInput = new System.Windows.Forms.ComboBox();
            this.comboBoxCategoryInput = new System.Windows.Forms.ComboBox();
            this.laPaymentMethod = new System.Windows.Forms.Label();
            this.laDate = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dateTimePickerInput = new System.Windows.Forms.DateTimePicker();
            this.textBoxAmountInput = new System.Windows.Forms.TextBox();
            this.laPurchasePrice = new System.Windows.Forms.Label();
            this.laCategory = new System.Windows.Forms.Label();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.buttonViewAll = new System.Windows.Forms.Button();
            this.buttonExportData = new System.Windows.Forms.Button();
            this.textBoxTotalExpense = new System.Windows.Forms.TextBox();
            this.laTotalExpense = new System.Windows.Forms.Label();
            this.buttonViewPeriod = new System.Windows.Forms.Button();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerForm = new System.Windows.Forms.DateTimePicker();
            this.laToDate = new System.Windows.Forms.Label();
            this.laFormDate = new System.Windows.Forms.Label();
            this.groupBoxExpenseDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpenseDetail)).BeginInit();
            this.groupBoxUpdateExpense.SuspendLayout();
            this.groupBoxReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxExpenseDetails
            // 
            this.groupBoxExpenseDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.groupBoxExpenseDetails.Controls.Add(this.dataGridViewExpenseDetail);
            this.groupBoxExpenseDetails.Location = new System.Drawing.Point(3, 3);
            this.groupBoxExpenseDetails.Name = "groupBoxExpenseDetails";
            this.groupBoxExpenseDetails.Size = new System.Drawing.Size(775, 512);
            this.groupBoxExpenseDetails.TabIndex = 3;
            this.groupBoxExpenseDetails.TabStop = false;
            this.groupBoxExpenseDetails.Text = "Expense details";
            // 
            // dataGridViewExpenseDetail
            // 
            this.dataGridViewExpenseDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewExpenseDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Category,
            this.Amount,
            this.Payment_method,
            this.Date});
            this.dataGridViewExpenseDetail.Location = new System.Drawing.Point(23, 24);
            this.dataGridViewExpenseDetail.Name = "dataGridViewExpenseDetail";
            this.dataGridViewExpenseDetail.RowHeadersWidth = 51;
            this.dataGridViewExpenseDetail.RowTemplate.Height = 24;
            this.dataGridViewExpenseDetail.Size = new System.Drawing.Size(746, 461);
            this.dataGridViewExpenseDetail.TabIndex = 1;
            this.dataGridViewExpenseDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewExpenseDetail_CellDoubleClick);
            // 
            // Category
            // 
            this.Category.HeaderText = "Category";
            this.Category.MinimumWidth = 6;
            this.Category.Name = "Category";
            this.Category.Width = 125;
            // 
            // Amount
            // 
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            this.Amount.Width = 125;
            // 
            // Payment_method
            // 
            this.Payment_method.HeaderText = "Payment_method";
            this.Payment_method.MinimumWidth = 6;
            this.Payment_method.Name = "Payment_method";
            this.Payment_method.Width = 125;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.Width = 125;
            // 
            // groupBoxUpdateExpense
            // 
            this.groupBoxUpdateExpense.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxUpdateExpense.Controls.Add(this.comboBoxPaymentMethodInput);
            this.groupBoxUpdateExpense.Controls.Add(this.comboBoxCategoryInput);
            this.groupBoxUpdateExpense.Controls.Add(this.laPaymentMethod);
            this.groupBoxUpdateExpense.Controls.Add(this.laDate);
            this.groupBoxUpdateExpense.Controls.Add(this.btnExit);
            this.groupBoxUpdateExpense.Controls.Add(this.btnDelete);
            this.groupBoxUpdateExpense.Controls.Add(this.btnAdd);
            this.groupBoxUpdateExpense.Controls.Add(this.dateTimePickerInput);
            this.groupBoxUpdateExpense.Controls.Add(this.textBoxAmountInput);
            this.groupBoxUpdateExpense.Controls.Add(this.laPurchasePrice);
            this.groupBoxUpdateExpense.Controls.Add(this.laCategory);
            this.groupBoxUpdateExpense.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxUpdateExpense.Location = new System.Drawing.Point(3, 528);
            this.groupBoxUpdateExpense.Name = "groupBoxUpdateExpense";
            this.groupBoxUpdateExpense.Size = new System.Drawing.Size(775, 260);
            this.groupBoxUpdateExpense.TabIndex = 5;
            this.groupBoxUpdateExpense.TabStop = false;
            this.groupBoxUpdateExpense.Text = "Update Expense";
            // 
            // comboBoxPaymentMethodInput
            // 
            this.comboBoxPaymentMethodInput.FormattingEnabled = true;
            this.comboBoxPaymentMethodInput.Location = new System.Drawing.Point(210, 206);
            this.comboBoxPaymentMethodInput.Name = "comboBoxPaymentMethodInput";
            this.comboBoxPaymentMethodInput.Size = new System.Drawing.Size(331, 39);
            this.comboBoxPaymentMethodInput.TabIndex = 18;
            this.comboBoxPaymentMethodInput.DropDown += new System.EventHandler(this.comboBoxPaymentMethodInput_DropDown);
            // 
            // comboBoxCategoryInput
            // 
            this.comboBoxCategoryInput.FormattingEnabled = true;
            this.comboBoxCategoryInput.Location = new System.Drawing.Point(210, 93);
            this.comboBoxCategoryInput.Name = "comboBoxCategoryInput";
            this.comboBoxCategoryInput.Size = new System.Drawing.Size(331, 39);
            this.comboBoxCategoryInput.TabIndex = 17;
            this.comboBoxCategoryInput.DropDown += new System.EventHandler(this.comboBoxCategoryInput_DropDown);
            // 
            // laPaymentMethod
            // 
            this.laPaymentMethod.AutoSize = true;
            this.laPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPaymentMethod.Location = new System.Drawing.Point(11, 209);
            this.laPaymentMethod.Name = "laPaymentMethod";
            this.laPaymentMethod.Size = new System.Drawing.Size(193, 31);
            this.laPaymentMethod.TabIndex = 16;
            this.laPaymentMethod.Text = "Payment method:";
            this.laPaymentMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laDate
            // 
            this.laDate.AutoSize = true;
            this.laDate.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDate.Location = new System.Drawing.Point(137, 39);
            this.laDate.Name = "laDate";
            this.laDate.Size = new System.Drawing.Size(67, 31);
            this.laDate.TabIndex = 14;
            this.laDate.Text = "Date:";
            this.laDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // textBoxAmountInput
            // 
            this.textBoxAmountInput.Location = new System.Drawing.Point(210, 151);
            this.textBoxAmountInput.Name = "textBoxAmountInput";
            this.textBoxAmountInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxAmountInput.TabIndex = 5;
            // 
            // laPurchasePrice
            // 
            this.laPurchasePrice.AutoSize = true;
            this.laPurchasePrice.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPurchasePrice.Location = new System.Drawing.Point(103, 154);
            this.laPurchasePrice.Name = "laPurchasePrice";
            this.laPurchasePrice.Size = new System.Drawing.Size(101, 31);
            this.laPurchasePrice.TabIndex = 1;
            this.laPurchasePrice.Text = "Amount:";
            this.laPurchasePrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // laCategory
            // 
            this.laCategory.AutoSize = true;
            this.laCategory.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laCategory.Location = new System.Drawing.Point(93, 93);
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
            this.groupBoxReport.Controls.Add(this.textBoxTotalExpense);
            this.groupBoxReport.Controls.Add(this.laTotalExpense);
            this.groupBoxReport.Controls.Add(this.buttonViewPeriod);
            this.groupBoxReport.Controls.Add(this.dateTimePickerTo);
            this.groupBoxReport.Controls.Add(this.dateTimePickerForm);
            this.groupBoxReport.Controls.Add(this.laToDate);
            this.groupBoxReport.Controls.Add(this.laFormDate);
            this.groupBoxReport.Location = new System.Drawing.Point(796, 15);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(350, 500);
            this.groupBoxReport.TabIndex = 16;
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
            this.buttonViewAll.Location = new System.Drawing.Point(180, 364);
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
            this.buttonExportData.Location = new System.Drawing.Point(12, 426);
            this.buttonExportData.Name = "buttonExportData";
            this.buttonExportData.Size = new System.Drawing.Size(334, 41);
            this.buttonExportData.TabIndex = 14;
            this.buttonExportData.Text = "Export Data";
            this.buttonExportData.UseVisualStyleBackColor = false;
            this.buttonExportData.Click += new System.EventHandler(this.buttonExportData_Click);
            // 
            // textBoxTotalExpense
            // 
            this.textBoxTotalExpense.Location = new System.Drawing.Point(129, 123);
            this.textBoxTotalExpense.Multiline = true;
            this.textBoxTotalExpense.Name = "textBoxTotalExpense";
            this.textBoxTotalExpense.Size = new System.Drawing.Size(204, 44);
            this.textBoxTotalExpense.TabIndex = 20;
            // 
            // laTotalExpense
            // 
            this.laTotalExpense.AutoSize = true;
            this.laTotalExpense.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalExpense.Location = new System.Drawing.Point(23, 138);
            this.laTotalExpense.Name = "laTotalExpense";
            this.laTotalExpense.Size = new System.Drawing.Size(105, 20);
            this.laTotalExpense.TabIndex = 18;
            this.laTotalExpense.Text = "Total Expense";
            this.laTotalExpense.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonViewPeriod
            // 
            this.buttonViewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonViewPeriod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonViewPeriod.FlatAppearance.BorderSize = 3;
            this.buttonViewPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonViewPeriod.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewPeriod.Location = new System.Drawing.Point(12, 364);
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
            // Expenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxReport);
            this.Controls.Add(this.groupBoxUpdateExpense);
            this.Controls.Add(this.groupBoxExpenseDetails);
            this.Name = "Expenses";
            this.Size = new System.Drawing.Size(1537, 791);
            this.groupBoxExpenseDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewExpenseDetail)).EndInit();
            this.groupBoxUpdateExpense.ResumeLayout(false);
            this.groupBoxUpdateExpense.PerformLayout();
            this.groupBoxReport.ResumeLayout(false);
            this.groupBoxReport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxExpenseDetails;
        private System.Windows.Forms.DataGridView dataGridViewExpenseDetail;
        private System.Windows.Forms.GroupBox groupBoxUpdateExpense;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dateTimePickerInput;
        private System.Windows.Forms.TextBox textBoxAmountInput;
        private System.Windows.Forms.Label laPurchasePrice;
        private System.Windows.Forms.Label laCategory;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.Windows.Forms.Button buttonViewAll;
        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.TextBox textBoxTotalExpense;
        private System.Windows.Forms.Label laTotalExpense;
        private System.Windows.Forms.Button buttonViewPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerForm;
        private System.Windows.Forms.Label laToDate;
        private System.Windows.Forms.Label laFormDate;
        private System.Windows.Forms.Label laPaymentMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Payment_method;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.ComboBox comboBoxCategoryInput;
        private System.Windows.Forms.ComboBox comboBoxPaymentMethodInput;
    }
}
