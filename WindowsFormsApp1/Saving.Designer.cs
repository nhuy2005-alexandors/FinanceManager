namespace WindowsFormsApp1
{
    partial class Saving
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBoxSavingReminder = new System.Windows.Forms.GroupBox();
            this.dataGridViewReminder = new System.Windows.Forms.DataGridView();
            this.reminder_SN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reminder_goal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.reminder_Progress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBoxUpdateSaving = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDeleteSaving = new System.Windows.Forms.Button();
            this.btnAddSaving = new System.Windows.Forms.Button();
            this.dateTimePickerInput = new System.Windows.Forms.DateTimePicker();
            this.textBoxSavingInput = new System.Windows.Forms.TextBox();
            this.textBoxTargetInput = new System.Windows.Forms.TextBox();
            this.textBoxGoalInput = new System.Windows.Forms.TextBox();
            this.laSaved = new System.Windows.Forms.Label();
            this.laTarget = new System.Windows.Forms.Label();
            this.laGoal = new System.Windows.Forms.Label();
            this.laDate = new System.Windows.Forms.Label();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.groupBoxReport = new System.Windows.Forms.GroupBox();
            this.buttonViewAll = new System.Windows.Forms.Button();
            this.textBoxTotalTarget = new System.Windows.Forms.TextBox();
            this.buttonExportData = new System.Windows.Forms.Button();
            this.textBoxTotalSaving = new System.Windows.Forms.TextBox();
            this.laTotalTarget = new System.Windows.Forms.Label();
            this.laTotalSaving = new System.Windows.Forms.Label();
            this.buttonViewPeriod = new System.Windows.Forms.Button();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerForm = new System.Windows.Forms.DateTimePicker();
            this.laToDate = new System.Windows.Forms.Label();
            this.laFormDate = new System.Windows.Forms.Label();
            this.backgroundWorker3 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker4 = new System.ComponentModel.BackgroundWorker();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip3 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.dataGridViewSavingDetail = new System.Windows.Forms.DataGridView();
            this.Goal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Target = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Saved = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Progress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chartSavingProgress = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxSavingDetails = new System.Windows.Forms.GroupBox();
            this.groupBoxSavingReminder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReminder)).BeginInit();
            this.groupBoxUpdateSaving.SuspendLayout();
            this.groupBoxReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSavingDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSavingProgress)).BeginInit();
            this.groupBoxSavingDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // groupBoxSavingReminder
            // 
            this.groupBoxSavingReminder.Controls.Add(this.dataGridViewReminder);
            this.groupBoxSavingReminder.Controls.Add(this.label1);
            this.groupBoxSavingReminder.Location = new System.Drawing.Point(741, 3);
            this.groupBoxSavingReminder.Name = "groupBoxSavingReminder";
            this.groupBoxSavingReminder.Size = new System.Drawing.Size(350, 325);
            this.groupBoxSavingReminder.TabIndex = 1;
            this.groupBoxSavingReminder.TabStop = false;
            this.groupBoxSavingReminder.Text = "Saving reminder";
            // 
            // dataGridViewReminder
            // 
            this.dataGridViewReminder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReminder.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.reminder_SN,
            this.reminder_goal,
            this.reminder_Progress});
            this.dataGridViewReminder.Location = new System.Drawing.Point(18, 52);
            this.dataGridViewReminder.Name = "dataGridViewReminder";
            this.dataGridViewReminder.RowHeadersWidth = 51;
            this.dataGridViewReminder.RowTemplate.Height = 24;
            this.dataGridViewReminder.Size = new System.Drawing.Size(315, 259);
            this.dataGridViewReminder.TabIndex = 1;
            // 
            // reminder_SN
            // 
            this.reminder_SN.HeaderText = "SN";
            this.reminder_SN.MinimumWidth = 6;
            this.reminder_SN.Name = "reminder_SN";
            this.reminder_SN.Width = 125;
            // 
            // reminder_goal
            // 
            this.reminder_goal.HeaderText = "Goal";
            this.reminder_goal.MinimumWidth = 6;
            this.reminder_goal.Name = "reminder_goal";
            this.reminder_goal.Width = 125;
            // 
            // reminder_Progress
            // 
            this.reminder_Progress.HeaderText = "Progress";
            this.reminder_Progress.MinimumWidth = 6;
            this.reminder_Progress.Name = "reminder_Progress";
            this.reminder_Progress.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Need to improve (below 20%)";
            // 
            // groupBoxUpdateSaving
            // 
            this.groupBoxUpdateSaving.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxUpdateSaving.Controls.Add(this.btnExit);
            this.groupBoxUpdateSaving.Controls.Add(this.btnDeleteSaving);
            this.groupBoxUpdateSaving.Controls.Add(this.btnAddSaving);
            this.groupBoxUpdateSaving.Controls.Add(this.dateTimePickerInput);
            this.groupBoxUpdateSaving.Controls.Add(this.textBoxSavingInput);
            this.groupBoxUpdateSaving.Controls.Add(this.textBoxTargetInput);
            this.groupBoxUpdateSaving.Controls.Add(this.textBoxGoalInput);
            this.groupBoxUpdateSaving.Controls.Add(this.laSaved);
            this.groupBoxUpdateSaving.Controls.Add(this.laTarget);
            this.groupBoxUpdateSaving.Controls.Add(this.laGoal);
            this.groupBoxUpdateSaving.Controls.Add(this.laDate);
            this.groupBoxUpdateSaving.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxUpdateSaving.Location = new System.Drawing.Point(3, 564);
            this.groupBoxUpdateSaving.Name = "groupBoxUpdateSaving";
            this.groupBoxUpdateSaving.Size = new System.Drawing.Size(732, 217);
            this.groupBoxUpdateSaving.TabIndex = 2;
            this.groupBoxUpdateSaving.TabStop = false;
            this.groupBoxUpdateSaving.Text = "Update Saving";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Wheat;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnExit.FlatAppearance.BorderSize = 3;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(516, 147);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(176, 56);
            this.btnExit.TabIndex = 12;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnDeleteSaving
            // 
            this.btnDeleteSaving.BackColor = System.Drawing.Color.Wheat;
            this.btnDeleteSaving.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnDeleteSaving.FlatAppearance.BorderSize = 3;
            this.btnDeleteSaving.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSaving.Location = new System.Drawing.Point(516, 81);
            this.btnDeleteSaving.Name = "btnDeleteSaving";
            this.btnDeleteSaving.Size = new System.Drawing.Size(176, 56);
            this.btnDeleteSaving.TabIndex = 11;
            this.btnDeleteSaving.Text = "Delete Saving";
            this.btnDeleteSaving.UseVisualStyleBackColor = false;
            this.btnDeleteSaving.Click += new System.EventHandler(this.btnDeleteSaving_Click);
            // 
            // btnAddSaving
            // 
            this.btnAddSaving.BackColor = System.Drawing.Color.Wheat;
            this.btnAddSaving.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.btnAddSaving.FlatAppearance.BorderSize = 3;
            this.btnAddSaving.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSaving.Location = new System.Drawing.Point(516, 22);
            this.btnAddSaving.Name = "btnAddSaving";
            this.btnAddSaving.Size = new System.Drawing.Size(176, 53);
            this.btnAddSaving.TabIndex = 10;
            this.btnAddSaving.Text = "Add Saving";
            this.btnAddSaving.UseVisualStyleBackColor = false;
            this.btnAddSaving.Click += new System.EventHandler(this.btnAddSaving_Click);
            // 
            // dateTimePickerInput
            // 
            this.dateTimePickerInput.Location = new System.Drawing.Point(139, 27);
            this.dateTimePickerInput.Name = "dateTimePickerInput";
            this.dateTimePickerInput.Size = new System.Drawing.Size(331, 38);
            this.dateTimePickerInput.TabIndex = 8;
            // 
            // textBoxSavingInput
            // 
            this.textBoxSavingInput.Location = new System.Drawing.Point(139, 157);
            this.textBoxSavingInput.Name = "textBoxSavingInput";
            this.textBoxSavingInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxSavingInput.TabIndex = 7;
            // 
            // textBoxTargetInput
            // 
            this.textBoxTargetInput.Location = new System.Drawing.Point(139, 113);
            this.textBoxTargetInput.Name = "textBoxTargetInput";
            this.textBoxTargetInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxTargetInput.TabIndex = 6;
            // 
            // textBoxGoalInput
            // 
            this.textBoxGoalInput.Location = new System.Drawing.Point(139, 69);
            this.textBoxGoalInput.Name = "textBoxGoalInput";
            this.textBoxGoalInput.Size = new System.Drawing.Size(331, 38);
            this.textBoxGoalInput.TabIndex = 5;
            // 
            // laSaved
            // 
            this.laSaved.AutoSize = true;
            this.laSaved.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laSaved.Location = new System.Drawing.Point(53, 157);
            this.laSaved.Name = "laSaved";
            this.laSaved.Size = new System.Drawing.Size(80, 31);
            this.laSaved.TabIndex = 3;
            this.laSaved.Text = "Saved:";
            this.laSaved.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laTarget
            // 
            this.laTarget.AutoSize = true;
            this.laTarget.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTarget.Location = new System.Drawing.Point(51, 116);
            this.laTarget.Name = "laTarget";
            this.laTarget.Size = new System.Drawing.Size(82, 31);
            this.laTarget.TabIndex = 2;
            this.laTarget.Text = "Target:";
            this.laTarget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laGoal
            // 
            this.laGoal.AutoSize = true;
            this.laGoal.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laGoal.Location = new System.Drawing.Point(67, 72);
            this.laGoal.Name = "laGoal";
            this.laGoal.Size = new System.Drawing.Size(66, 31);
            this.laGoal.TabIndex = 1;
            this.laGoal.Text = "Goal:";
            this.laGoal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laDate
            // 
            this.laDate.AutoSize = true;
            this.laDate.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDate.Location = new System.Drawing.Point(71, 33);
            this.laDate.Name = "laDate";
            this.laDate.Size = new System.Drawing.Size(62, 31);
            this.laDate.TabIndex = 0;
            this.laDate.Text = "Date";
            this.laDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxReport
            // 
            this.groupBoxReport.Controls.Add(this.buttonViewAll);
            this.groupBoxReport.Controls.Add(this.textBoxTotalTarget);
            this.groupBoxReport.Controls.Add(this.buttonExportData);
            this.groupBoxReport.Controls.Add(this.textBoxTotalSaving);
            this.groupBoxReport.Controls.Add(this.laTotalTarget);
            this.groupBoxReport.Controls.Add(this.laTotalSaving);
            this.groupBoxReport.Controls.Add(this.buttonViewPeriod);
            this.groupBoxReport.Controls.Add(this.dateTimePickerTo);
            this.groupBoxReport.Controls.Add(this.dateTimePickerForm);
            this.groupBoxReport.Controls.Add(this.laToDate);
            this.groupBoxReport.Controls.Add(this.laFormDate);
            this.groupBoxReport.Location = new System.Drawing.Point(741, 359);
            this.groupBoxReport.Name = "groupBoxReport";
            this.groupBoxReport.Size = new System.Drawing.Size(350, 347);
            this.groupBoxReport.TabIndex = 3;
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
            this.buttonViewAll.Location = new System.Drawing.Point(176, 227);
            this.buttonViewAll.Name = "buttonViewAll";
            this.buttonViewAll.Size = new System.Drawing.Size(164, 41);
            this.buttonViewAll.TabIndex = 22;
            this.buttonViewAll.Text = "View All";
            this.buttonViewAll.UseVisualStyleBackColor = false;
            this.buttonViewAll.Click += new System.EventHandler(this.buttonViewAll_Click);
            // 
            // textBoxTotalTarget
            // 
            this.textBoxTotalTarget.Location = new System.Drawing.Point(129, 176);
            this.textBoxTotalTarget.Name = "textBoxTotalTarget";
            this.textBoxTotalTarget.Size = new System.Drawing.Size(204, 22);
            this.textBoxTotalTarget.TabIndex = 21;
            // 
            // buttonExportData
            // 
            this.buttonExportData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.buttonExportData.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonExportData.FlatAppearance.BorderSize = 3;
            this.buttonExportData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonExportData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonExportData.Location = new System.Drawing.Point(6, 288);
            this.buttonExportData.Name = "buttonExportData";
            this.buttonExportData.Size = new System.Drawing.Size(334, 41);
            this.buttonExportData.TabIndex = 14;
            this.buttonExportData.Text = "Export Data";
            this.buttonExportData.UseVisualStyleBackColor = false;
            this.buttonExportData.Click += new System.EventHandler(this.buttonExportData_Click);
            // 
            // textBoxTotalSaving
            // 
            this.textBoxTotalSaving.Location = new System.Drawing.Point(129, 132);
            this.textBoxTotalSaving.Name = "textBoxTotalSaving";
            this.textBoxTotalSaving.Size = new System.Drawing.Size(204, 22);
            this.textBoxTotalSaving.TabIndex = 20;
            // 
            // laTotalTarget
            // 
            this.laTotalTarget.AutoSize = true;
            this.laTotalTarget.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalTarget.Location = new System.Drawing.Point(9, 176);
            this.laTotalTarget.Name = "laTotalTarget";
            this.laTotalTarget.Size = new System.Drawing.Size(98, 23);
            this.laTotalTarget.TabIndex = 19;
            this.laTotalTarget.Text = "Total Target";
            this.laTotalTarget.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // laTotalSaving
            // 
            this.laTotalSaving.AutoSize = true;
            this.laTotalSaving.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTotalSaving.Location = new System.Drawing.Point(9, 132);
            this.laTotalSaving.Name = "laTotalSaving";
            this.laTotalSaving.Size = new System.Drawing.Size(101, 23);
            this.laTotalSaving.TabIndex = 18;
            this.laTotalSaving.Text = "Total Saving";
            this.laTotalSaving.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonViewPeriod
            // 
            this.buttonViewPeriod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonViewPeriod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.buttonViewPeriod.FlatAppearance.BorderSize = 3;
            this.buttonViewPeriod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonViewPeriod.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonViewPeriod.Location = new System.Drawing.Point(6, 227);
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
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuStrip3
            // 
            this.contextMenuStrip3.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip3.Name = "contextMenuStrip3";
            this.contextMenuStrip3.Size = new System.Drawing.Size(61, 4);
            // 
            // dataGridViewSavingDetail
            // 
            this.dataGridViewSavingDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSavingDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Goal,
            this.Target,
            this.Saved,
            this.Progress,
            this.Date});
            this.dataGridViewSavingDetail.Location = new System.Drawing.Point(29, 18);
            this.dataGridViewSavingDetail.Name = "dataGridViewSavingDetail";
            this.dataGridViewSavingDetail.RowHeadersWidth = 51;
            this.dataGridViewSavingDetail.RowTemplate.Height = 24;
            this.dataGridViewSavingDetail.Size = new System.Drawing.Size(630, 202);
            this.dataGridViewSavingDetail.TabIndex = 1;
            this.dataGridViewSavingDetail.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSavingDetail_CellDoubleClick);
            // 
            // Goal
            // 
            this.Goal.HeaderText = "Goal";
            this.Goal.MinimumWidth = 6;
            this.Goal.Name = "Goal";
            this.Goal.Width = 125;
            // 
            // Target
            // 
            this.Target.ContextMenuStrip = this.contextMenuStrip1;
            this.Target.HeaderText = "Target";
            this.Target.MinimumWidth = 6;
            this.Target.Name = "Target";
            this.Target.Width = 125;
            // 
            // Saved
            // 
            this.Saved.HeaderText = "Saved";
            this.Saved.MinimumWidth = 6;
            this.Saved.Name = "Saved";
            this.Saved.Width = 125;
            // 
            // Progress
            // 
            this.Progress.HeaderText = "Progress";
            this.Progress.MinimumWidth = 6;
            this.Progress.Name = "Progress";
            this.Progress.Width = 125;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.Width = 125;
            // 
            // chartSavingProgress
            // 
            this.chartSavingProgress.Anchor = System.Windows.Forms.AnchorStyles.Top;
            chartArea1.Name = "ChartArea1";
            this.chartSavingProgress.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartSavingProgress.Legends.Add(legend1);
            this.chartSavingProgress.Location = new System.Drawing.Point(29, 226);
            this.chartSavingProgress.Name = "chartSavingProgress";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartSavingProgress.Series.Add(series1);
            this.chartSavingProgress.Size = new System.Drawing.Size(630, 309);
            this.chartSavingProgress.TabIndex = 2;
            this.chartSavingProgress.Text = "chartSavingProgress";
            // 
            // groupBoxSavingDetails
            // 
            this.groupBoxSavingDetails.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.groupBoxSavingDetails.Controls.Add(this.chartSavingProgress);
            this.groupBoxSavingDetails.Controls.Add(this.dataGridViewSavingDetail);
            this.groupBoxSavingDetails.Location = new System.Drawing.Point(3, 3);
            this.groupBoxSavingDetails.Name = "groupBoxSavingDetails";
            this.groupBoxSavingDetails.Size = new System.Drawing.Size(732, 555);
            this.groupBoxSavingDetails.TabIndex = 0;
            this.groupBoxSavingDetails.TabStop = false;
            this.groupBoxSavingDetails.Text = "Saving details";
            // 
            // Saving
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.Controls.Add(this.groupBoxUpdateSaving);
            this.Controls.Add(this.groupBoxReport);
            this.Controls.Add(this.groupBoxSavingReminder);
            this.Controls.Add(this.groupBoxSavingDetails);
            this.Name = "Saving";
            this.Size = new System.Drawing.Size(1787, 1024);
            this.groupBoxSavingReminder.ResumeLayout(false);
            this.groupBoxSavingReminder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReminder)).EndInit();
            this.groupBoxUpdateSaving.ResumeLayout(false);
            this.groupBoxUpdateSaving.PerformLayout();
            this.groupBoxReport.ResumeLayout(false);
            this.groupBoxReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSavingDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSavingProgress)).EndInit();
            this.groupBoxSavingDetails.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBoxSavingReminder;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox groupBoxUpdateSaving;
        private System.Windows.Forms.TextBox textBoxSavingInput;
        private System.Windows.Forms.TextBox textBoxTargetInput;
        private System.Windows.Forms.TextBox textBoxGoalInput;
        private System.Windows.Forms.Label laSaved;
        private System.Windows.Forms.Label laTarget;
        private System.Windows.Forms.Label laGoal;
        private System.Windows.Forms.Label laDate;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DateTimePicker dateTimePickerInput;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDeleteSaving;
        private System.Windows.Forms.Button btnAddSaving;
        private System.Windows.Forms.DataGridView dataGridViewReminder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_SN;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_goal;
        private System.Windows.Forms.DataGridViewTextBoxColumn reminder_Progress;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.GroupBox groupBoxReport;
        private System.ComponentModel.BackgroundWorker backgroundWorker3;
        private System.ComponentModel.BackgroundWorker backgroundWorker4;
        private System.Windows.Forms.Label laToDate;
        private System.Windows.Forms.Label laFormDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.DateTimePicker dateTimePickerForm;
        private System.Windows.Forms.Button buttonExportData;
        private System.Windows.Forms.TextBox textBoxTotalTarget;
        private System.Windows.Forms.TextBox textBoxTotalSaving;
        private System.Windows.Forms.Label laTotalTarget;
        private System.Windows.Forms.Label laTotalSaving;
        private System.Windows.Forms.Button buttonViewPeriod;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip3;
        private System.Windows.Forms.Button buttonViewAll;
        private System.Windows.Forms.DataGridView dataGridViewSavingDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Goal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Target;
        private System.Windows.Forms.DataGridViewTextBoxColumn Saved;
        private System.Windows.Forms.DataGridViewTextBoxColumn Progress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSavingProgress;
        private System.Windows.Forms.GroupBox groupBoxSavingDetails;
    }
}
