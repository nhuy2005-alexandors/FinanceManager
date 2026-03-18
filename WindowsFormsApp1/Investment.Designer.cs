namespace WindowsFormsApp1
{
    partial class Investment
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
            this.groupBoxInvestmentDetails = new System.Windows.Forms.GroupBox();
            this.dataGridViewInvestmentDetail = new System.Windows.Forms.DataGridView();
            this.Asset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Purchase_price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount_invested = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Shared_unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxUpdateInvestment = new System.Windows.Forms.GroupBox();
            this.laDate = new System.Windows.Forms.Label();
            this.textBoxAssetInput = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dateTimePickerInput = new System.Windows.Forms.DateTimePicker();
            this.textBoxAmountInvestedInput = new System.Windows.Forms.TextBox();
            this.textBoxPurchasePriceInput = new System.Windows.Forms.TextBox();
            this.laAmoutInvested = new System.Windows.Forms.Label();
            this.laPurchasePrice = new System.Windows.Forms.Label();
            this.laAsset = new System.Windows.Forms.Label();
            this.groupBoxInvestCategories = new System.Windows.Forms.GroupBox();
            this.dataGridViewCategories = new System.Windows.Forms.DataGridView();
            this.reminder_SN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categories_Asset = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reminder_ShareUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.buttonViewAll = new System.Windows.Forms.Button();
            this.buttonExportData = new System.Windows.Forms.Button();
            this.textBoxTotalInvestment = new System.Windows.Forms.TextBox();
            this.laTotalInvestment = new System.Windows.Forms.Label();
            this.buttonViewPeriod = new System.Windows.Forms.Button();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerForm = new System.Windows.Forms.DateTimePicker();
            this.laToDate = new System.Windows.Forms.Label();
            this.laFormDate = new System.Windows.Forms.Label();
            this.groupBoxInvestmentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvestmentDetail)).BeginInit();
            this.groupBoxUpdateInvestment.SuspendLayout();
            this.groupBoxInvestCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategories)).BeginInit();
            this.groupBoxReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxInvestmentDetails
            // 
            this.groupBoxInvestmentDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.groupBoxInvestmentDetails.Controls.Add(this.dataGridViewInvestmentDetail);
            this.groupBoxInvestmentDetails.Location = new System.Drawing.Point(-9, 3);
            this.groupBoxInvestmentDetails.Name = "groupBoxInvestmentDetails";
            this.groupBoxInvestmentDetails.Size = new System.Drawing.Size(775, 512);
            this.groupBoxInvestmentDetails.TabIndex = 1;
            this.groupBoxInvestmentDetails.TabStop = false;
            this.groupBoxInvestmentDetails.Text = "Investment details";
            // 
            // dataGridViewInvestmentDetail
            // 
            this.dataGridViewInvestmentDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewInvestmentDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Asset,
            this.Purchase_price,
            this.Amount_invested,
            this.Shared_unit,
            this.Date});
            this.dataGridViewInvestmentDetail.Location = new System.Drawing.Point(23, 24);
            this.dataGridViewInvestmentDetail.Name = "dataGridViewInvestmentDetail";
            this.dataGridViewInvestmentDetail.RowHeadersWidth = 51;
            this.dataGridViewInvestmentDetail.RowTemplate.Height = 24;
            this.dataGridViewInvestmentDetail.Size = new System.Drawing.Size(746, 461);
            this.dataGridViewInvestmentDetail.TabIndex = 1;
            this.dataGridViewInvestmentDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewInvestmentDetail_CellDoubleClick);
            // 
            // Asset
            // 
            this.Asset.HeaderText = "Asset";
            this.Asset.MinimumWidth = 6;
            this.Asset.Name = "Asset";
            this.Asset.Width = 125;
            // 
            // Purchase_price
            // 
            this.Purchase_price.HeaderText = "Purchase_price";
            this.Purchase_price.MinimumWidth = 6;
            this.Purchase_price.Name = "Purchase_price";
            this.Purchase_price.Width = 125;
            // 
            // Amount_invested
            // 
            this.Amount_invested.HeaderText = "Amount_invested";
            this.Amount_invested.MinimumWidth = 6;
            this.Amount_invested.Name = "Amount_invested";
            this.Amount_invested.Width = 125;
            // 
            // Shared_unit
            // 
            this.Shared_unit.HeaderText = "Shared_unit";
            this.Shared_unit.MinimumWidth = 6;
            this.Shared_unit.Name = "Shared_unit";
            this.Shared_unit.Width = 125;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.Width = 125;
            // 
            // groupBoxUpdateInvestment
            // 
            this.groupBoxUpdateInvestment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxUpdateInvestment.Controls.Add(this.laDate);
            this.groupBoxUpdateInvestment.Controls.Add(this.textBoxAssetInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnExit);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnDelete);
            this.groupBoxUpdateInvestment.Controls.Add(this.btnAdd);
            this.groupBoxUpdateInvestment.Controls.Add(this.dateTimePickerInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.textBoxAmountInvestedInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.textBoxPurchasePriceInput);
            this.groupBoxUpdateInvestment.Controls.Add(this.laAmoutInvested);
            this.groupBoxUpdateInvestment.Controls.Add(this.laPurchasePrice);
            this.groupBoxUpdateInvestment.Controls.Add(this.laAsset);
            this.groupBoxUpdateInvestment.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxUpdateInvestment.Location = new System.Drawing.Point(3, 521);
            this.groupBoxUpdateInvestment.Name = "groupBoxUpdateInvestment";
            this.groupBoxUpdateInvestment.Size = new System.Drawing.Size(763, 260);
            this.groupBoxUpdateInvestment.TabIndex = 3;
            this.groupBoxUpdateInvestment.TabStop = false;
            this.groupBoxUpdateInvestment.Text = "Update Investment";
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
            // textBoxAssetInput
            // 
            this.textBoxAssetInput.Location = new System.Drawing.Point(210, 90);
            this.textBoxAssetInput.Name = "textBoxAssetInput";
            this.textBoxAssetInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxAssetInput.TabIndex = 13;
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
            // textBoxAmountInvestedInput
            // 
            this.textBoxAmountInvestedInput.Location = new System.Drawing.Point(210, 209);
            this.textBoxAmountInvestedInput.Name = "textBoxAmountInvestedInput";
            this.textBoxAmountInvestedInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxAmountInvestedInput.TabIndex = 6;
            // 
            // textBoxPurchasePriceInput
            // 
            this.textBoxPurchasePriceInput.Location = new System.Drawing.Point(210, 151);
            this.textBoxPurchasePriceInput.Name = "textBoxPurchasePriceInput";
            this.textBoxPurchasePriceInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxPurchasePriceInput.TabIndex = 5;
            // 
            // laAmoutInvested
            // 
            this.laAmoutInvested.AutoSize = true;
            this.laAmoutInvested.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laAmoutInvested.Location = new System.Drawing.Point(0, 209);
            this.laAmoutInvested.Name = "laAmoutInvested";
            this.laAmoutInvested.Size = new System.Drawing.Size(193, 31);
            this.laAmoutInvested.TabIndex = 2;
            this.laAmoutInvested.Text = "Amount Invested:";
            this.laAmoutInvested.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // laPurchasePrice
            // 
            this.laPurchasePrice.AutoSize = true;
            this.laPurchasePrice.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPurchasePrice.Location = new System.Drawing.Point(25, 151);
            this.laPurchasePrice.Name = "laPurchasePrice";
            this.laPurchasePrice.Size = new System.Drawing.Size(168, 31);
            this.laPurchasePrice.TabIndex = 1;
            this.laPurchasePrice.Text = "Purchase price:";
            this.laPurchasePrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // laAsset
            // 
            this.laAsset.AutoSize = true;
            this.laAsset.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laAsset.Location = new System.Drawing.Point(119, 90);
            this.laAsset.Name = "laAsset";
            this.laAsset.Size = new System.Drawing.Size(74, 31);
            this.laAsset.TabIndex = 0;
            this.laAsset.Text = "Asset:";
            this.laAsset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxInvestCategories
            // 
            this.groupBoxInvestCategories.Controls.Add(this.dataGridViewCategories);
            this.groupBoxInvestCategories.Location = new System.Drawing.Point(772, 3);
            this.groupBoxInvestCategories.Name = "groupBoxInvestCategories";
            this.groupBoxInvestCategories.Size = new System.Drawing.Size(350, 401);
            this.groupBoxInvestCategories.TabIndex = 4;
            this.groupBoxInvestCategories.TabStop = false;
            this.groupBoxInvestCategories.Text = "Investment categories";
            // 
            // dataGridViewCategories
            // 
            this.dataGridViewCategories.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dataGridViewCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.reminder_SN,
            this.categories_Asset,
            this.reminder_ShareUnit});
            this.dataGridViewCategories.Location = new System.Drawing.Point(13, 24);
            this.dataGridViewCategories.Name = "dataGridViewCategories";
            this.dataGridViewCategories.RowHeadersWidth = 51;
            this.dataGridViewCategories.RowTemplate.Height = 24;
            this.dataGridViewCategories.Size = new System.Drawing.Size(320, 356);
            this.dataGridViewCategories.TabIndex = 1;
            // 
            // reminder_SN
            // 
            this.reminder_SN.HeaderText = "SN";
            this.reminder_SN.MinimumWidth = 6;
            this.reminder_SN.Name = "reminder_SN";
            this.reminder_SN.Width = 125;
            // 
            // categories_Asset
            // 
            this.categories_Asset.HeaderText = "Asset";
            this.categories_Asset.MinimumWidth = 6;
            this.categories_Asset.Name = "categories_Asset";
            this.categories_Asset.Width = 125;
            // 
            // reminder_ShareUnit
            // 
            this.reminder_ShareUnit.HeaderText = "Shared Unit";
            this.reminder_ShareUnit.MinimumWidth = 6;
            this.reminder_ShareUnit.Name = "reminder_ShareUnit";
            this.reminder_ShareUnit.Width = 125;
            // 
            // groupBoxReport
            // 
            this.groupBoxReport.Controls.Add(this.buttonViewAll);
            this.groupBoxReport.Controls.Add(this.buttonExportData);
            this.groupBoxReport.Controls.Add(this.textBoxTotalInvestment);
            this.groupBoxReport.Controls.Add(this.laTotalInvestment);
            this.groupBoxReport.Controls.Add(this.buttonViewPeriod);
            this.groupBoxReport.Controls.Add(this.dateTimePickerTo);
            this.groupBoxReport.Controls.Add(this.dateTimePickerForm);
            this.groupBoxReport.Controls.Add(this.laToDate);
            this.groupBoxReport.Controls.Add(this.laFormDate);
            this.groupBoxReport.Location = new System.Drawing.Point(772, 410);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(350, 371);
            this.groupBoxReport.TabIndex = 5;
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
            // textBoxTotalInvestment
            // 
            this.textBoxTotalInvestment.Location = new System.Drawing.Point(129, 123);
            this.textBoxTotalInvestment.Multiline = true;
            this.textBoxTotalInvestment.Name = "textBoxTotalInvestment";
            this.textBoxTotalInvestment.Size = new System.Drawing.Size(204, 31);
            this.textBoxTotalInvestment.TabIndex = 20;
            // 
            // laTotalInvestment
            // 
            this.laTotalInvestment.AutoSize = true;
            this.laTotalInvestment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalInvestment.Location = new System.Drawing.Point(2, 128);
            this.laTotalInvestment.Name = "laTotalInvestment";
            this.laTotalInvestment.Size = new System.Drawing.Size(128, 20);
            this.laTotalInvestment.TabIndex = 18;
            this.laTotalInvestment.Text = "Total Investment";
            this.laTotalInvestment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // Investment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBoxReport);
            this.Controls.Add(this.groupBoxInvestCategories);
            this.Controls.Add(this.groupBoxUpdateInvestment);
            this.Controls.Add(this.groupBoxInvestmentDetails);
            this.Name = "Investment";
            this.Size = new System.Drawing.Size(1395, 840);
            this.groupBoxInvestmentDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewInvestmentDetail)).EndInit();
            this.groupBoxUpdateInvestment.ResumeLayout(false);
            this.groupBoxUpdateInvestment.PerformLayout();
            this.groupBoxInvestCategories.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCategories)).EndInit();
            this.groupBoxReport.ResumeLayout(false);
            this.groupBoxReport.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxInvestmentDetails;
        private System.Windows.Forms.GroupBox groupBoxUpdateInvestment;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DateTimePicker dateTimePickerInput;
        private System.Windows.Forms.TextBox textBoxAmountInvestedInput;
        private System.Windows.Forms.TextBox textBoxPurchasePriceInput;
        private System.Windows.Forms.Label laAmoutInvested;
        private System.Windows.Forms.Label laPurchasePrice;
        private System.Windows.Forms.Label laAsset;
        private System.Windows.Forms.GroupBox groupBoxInvestCategories;
        private System.Windows.Forms.DataGridView dataGridViewCategories;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.Windows.Forms.Button buttonViewAll;
        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.TextBox textBoxTotalInvestment;
        private System.Windows.Forms.Label laTotalInvestment;
        private System.Windows.Forms.Button buttonViewPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerForm;
        private System.Windows.Forms.Label laToDate;
        private System.Windows.Forms.Label laFormDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_SN;
        private System.Windows.Forms.DataGridViewTextBoxColumn categories_Asset;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_ShareUnit;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.TextBox textBoxAssetInput;
        private System.Windows.Forms.DataGridView dataGridViewInvestmentDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Asset;
        private System.Windows.Forms.DataGridViewTextBoxColumn Purchase_price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount_invested;
        private System.Windows.Forms.DataGridViewTextBoxColumn Shared_unit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
    }
}
