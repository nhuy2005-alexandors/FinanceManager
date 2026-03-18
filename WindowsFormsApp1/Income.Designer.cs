namespace WindowsFormsApp1
{
    partial class Income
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
            this.groupBoxIncomeDetails = new System.Windows.Forms.GroupBox();
            this.dataGridViewIncomeDetail = new System.Windows.Forms.DataGridView();
            this.Source = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxUpdateIncome = new System.Windows.Forms.GroupBox();
            this.laDate = new System.Windows.Forms.Label();
            this.textBoxSourceInput = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dateTimePickerInput = new System.Windows.Forms.DateTimePicker();
            this.textBoxAmountInput = new System.Windows.Forms.TextBox();
            this.laPurchasePrice = new System.Windows.Forms.Label();
            this.laSource = new System.Windows.Forms.Label();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.buttonViewAll = new System.Windows.Forms.Button();
            this.buttonExportData = new System.Windows.Forms.Button();
            this.textBoxTotalIncome = new System.Windows.Forms.TextBox();
            this.laTotalIncome = new System.Windows.Forms.Label();
            this.buttonViewPeriod = new System.Windows.Forms.Button();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerForm = new System.Windows.Forms.DateTimePicker();
            this.laToDate = new System.Windows.Forms.Label();
            this.laFormDate = new System.Windows.Forms.Label();
            this.groupBoxIncomeDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncomeDetail)).BeginInit();
            this.groupBoxUpdateIncome.SuspendLayout();
            this.groupBoxReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxIncomeDetails
            // 
            this.groupBoxIncomeDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.groupBoxIncomeDetails.Controls.Add(this.dataGridViewIncomeDetail);
            this.groupBoxIncomeDetails.Location = new System.Drawing.Point(3, 15);
            this.groupBoxIncomeDetails.Name = "groupBoxIncomeDetails";
            this.groupBoxIncomeDetails.Size = new System.Drawing.Size(775, 512);
            this.groupBoxIncomeDetails.TabIndex = 2;
            this.groupBoxIncomeDetails.TabStop = false;
            this.groupBoxIncomeDetails.Text = "Income details";
            // 
            // dataGridViewIncomeDetail
            // 
            this.dataGridViewIncomeDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIncomeDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Source,
            this.Amount,
            this.Date});
            this.dataGridViewIncomeDetail.Location = new System.Drawing.Point(23, 24);
            this.dataGridViewIncomeDetail.Name = "dataGridViewIncomeDetail";
            this.dataGridViewIncomeDetail.RowHeadersWidth = 51;
            this.dataGridViewIncomeDetail.RowTemplate.Height = 24;
            this.dataGridViewIncomeDetail.Size = new System.Drawing.Size(746, 461);
            this.dataGridViewIncomeDetail.TabIndex = 1;
            this.dataGridViewIncomeDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewIncomeDetail_CellDoubleClick);
            // 
            // Source
            // 
            this.Source.HeaderText = "Source";
            this.Source.MinimumWidth = 6;
            this.Source.Name = "Source";
            this.Source.Width = 125;
            // 
            // Amount
            // 
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            this.Amount.Width = 125;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.Width = 125;
            // 
            // groupBoxUpdateIncome
            // 
            this.groupBoxUpdateIncome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxUpdateIncome.Controls.Add(this.laDate);
            this.groupBoxUpdateIncome.Controls.Add(this.textBoxSourceInput);
            this.groupBoxUpdateIncome.Controls.Add(this.btnExit);
            this.groupBoxUpdateIncome.Controls.Add(this.btnDelete);
            this.groupBoxUpdateIncome.Controls.Add(this.btnAdd);
            this.groupBoxUpdateIncome.Controls.Add(this.dateTimePickerInput);
            this.groupBoxUpdateIncome.Controls.Add(this.textBoxAmountInput);
            this.groupBoxUpdateIncome.Controls.Add(this.laPurchasePrice);
            this.groupBoxUpdateIncome.Controls.Add(this.laSource);
            this.groupBoxUpdateIncome.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxUpdateIncome.Location = new System.Drawing.Point(3, 533);
            this.groupBoxUpdateIncome.Name = "groupBoxUpdateIncome";
            this.groupBoxUpdateIncome.Size = new System.Drawing.Size(763, 260);
            this.groupBoxUpdateIncome.TabIndex = 4;
            this.groupBoxUpdateIncome.TabStop = false;
            this.groupBoxUpdateIncome.Text = "Update Income";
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
            // textBoxSourceInput
            // 
            this.textBoxSourceInput.Location = new System.Drawing.Point(210, 90);
            this.textBoxSourceInput.Name = "textBoxSourceInput";
            this.textBoxSourceInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxSourceInput.TabIndex = 13;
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
            this.laPurchasePrice.Location = new System.Drawing.Point(103, 151);
            this.laPurchasePrice.Name = "laPurchasePrice";
            this.laPurchasePrice.Size = new System.Drawing.Size(101, 31);
            this.laPurchasePrice.TabIndex = 1;
            this.laPurchasePrice.Text = "Amount:";
            this.laPurchasePrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // laSource
            // 
            this.laSource.AutoSize = true;
            this.laSource.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laSource.Location = new System.Drawing.Point(119, 90);
            this.laSource.Name = "laSource";
            this.laSource.Size = new System.Drawing.Size(88, 31);
            this.laSource.TabIndex = 0;
            this.laSource.Text = "Source:";
            this.laSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxReport
            // 
            this.groupBoxReport.Controls.Add(this.buttonViewAll);
            this.groupBoxReport.Controls.Add(this.buttonExportData);
            this.groupBoxReport.Controls.Add(this.textBoxTotalIncome);
            this.groupBoxReport.Controls.Add(this.laTotalIncome);
            this.groupBoxReport.Controls.Add(this.buttonViewPeriod);
            this.groupBoxReport.Controls.Add(this.dateTimePickerTo);
            this.groupBoxReport.Controls.Add(this.dateTimePickerForm);
            this.groupBoxReport.Controls.Add(this.laToDate);
            this.groupBoxReport.Controls.Add(this.laFormDate);
            this.groupBoxReport.Location = new System.Drawing.Point(798, 15);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(350, 500);
            this.groupBoxReport.TabIndex = 15;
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
            // textBoxTotalIncome
            // 
            this.textBoxTotalIncome.Location = new System.Drawing.Point(129, 123);
            this.textBoxTotalIncome.Multiline = true;
            this.textBoxTotalIncome.Name = "textBoxTotalIncome";
            this.textBoxTotalIncome.Size = new System.Drawing.Size(204, 44);
            this.textBoxTotalIncome.TabIndex = 20;
            // 
            // laTotalIncome
            // 
            this.laTotalIncome.AutoSize = true;
            this.laTotalIncome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalIncome.Location = new System.Drawing.Point(23, 138);
            this.laTotalIncome.Name = "laTotalIncome";
            this.laTotalIncome.Size = new System.Drawing.Size(100, 20);
            this.laTotalIncome.TabIndex = 18;
            this.laTotalIncome.Text = "Total Income";
            this.laTotalIncome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // Income
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxReport);
            this.Controls.Add(this.groupBoxUpdateIncome);
            this.Controls.Add(this.groupBoxIncomeDetails);
            this.Name = "Income";
            this.Size = new System.Drawing.Size(1472, 878);
            this.groupBoxIncomeDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncomeDetail)).EndInit();
            this.groupBoxUpdateIncome.ResumeLayout(false);
            this.groupBoxUpdateIncome.PerformLayout();
            this.groupBoxReport.ResumeLayout(false);
            this.groupBoxReport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxIncomeDetails;
        private System.Windows.Forms.DataGridView dataGridViewIncomeDetail;
        private System.Windows.Forms.GroupBox groupBoxUpdateIncome;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.TextBox textBoxSourceInput;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dateTimePickerInput;
        private System.Windows.Forms.TextBox textBoxAmountInput;
        private System.Windows.Forms.Label laPurchasePrice;
        private System.Windows.Forms.Label laSource;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.Windows.Forms.Button buttonViewAll;
        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.TextBox textBoxTotalIncome;
        private System.Windows.Forms.Label laTotalIncome;
        private System.Windows.Forms.Button buttonViewPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerForm;
        private System.Windows.Forms.Label laToDate;
        private System.Windows.Forms.Label laFormDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Source;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
    }
}
