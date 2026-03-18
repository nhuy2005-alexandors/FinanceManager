using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp1
{
    public partial class Saving : UserControl
    {
        string connectionString = AppData.ConnectionString;
        // Giả sử lấy UserId từ phiên đăng nhập, hiện tại fix cứng là 1
        private int currentUserId = UserSession.UserId;

        public Saving()
        {
            InitializeComponent();
            CreateReponsiveSaving();
        }

        private void CreateReponsiveSaving()
        {
            UIHelper.FormatMainDataGridView(dataGridViewSavingDetail);
            LoadSavingFromDatabase();
            UIHelper.FormatSupportDataGridView(dataGridViewReminder);
        }

        public void LoadSavingFromDatabase()
        {
            // Thêm UserId vào điều kiện lọc để chỉ lấy dữ liệu của người dùng hiện tại
            string query = @"SELECT Id, Goal, Target, Saved, Deadline FROM Saving WHERE UserId = @userId";
            ExecuteDataLoad(query, cmd => {
                cmd.Parameters.AddWithValue("@userId", currentUserId);
            });
        }

        private void ExecuteDataLoad(string query, Action<SqlCommand> addParameters = null)
        {
            dataGridViewSavingDetail.Rows.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        addParameters?.Invoke(cmd);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal Id = (reader["Id"] != DBNull.Value) ? Convert.ToDecimal(reader["Id"]) : 0;
                                string goal = (reader["Goal"] != DBNull.Value) ? reader["Goal"].ToString() : "Unidentified";
                                decimal target = (reader["Target"] != DBNull.Value) ? Convert.ToDecimal(reader["Target"]) : 0m;
                                decimal saved = (reader["Saved"] != DBNull.Value) ? Convert.ToDecimal(reader["Saved"]) : 0m;

                                //P2 là định dạng phần trăm cho chuỗi với 2 số lẻ thập phân
                                string progress = target > 0 ? (saved / target).ToString("P2") : "0%";
                                string date = (reader["Deadline"] != DBNull.Value) ? Convert.ToDateTime(reader["Deadline"]).ToString("dd-MM-yyyy") : "Unidentified";

                                string displayTarget = UIHelper.CurrencyStringFormat(target);
                                string displaySaved = UIHelper.CurrencyStringFormat(saved);
                                int rowIndex = dataGridViewSavingDetail.Rows.Add(goal, displayTarget, displaySaved, progress, date);
                                DataGridViewRow newRow = dataGridViewSavingDetail.Rows[rowIndex];

                                //Thêm tag ở dạng số khỏi chuẩn hóa dữ liệu qua lại
                                newRow.Cells[1].Tag = target;
                                newRow.Cells[2].Tag = saved;
                                newRow.Tag = Id;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Loading Saving");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Loading Saving");
            }

            CreateSavingProgressChart();
            LoadReminderFormDetails();
            UpdateTotalAmountInTextBox();
        }

        private void CreateSavingProgressChart()
        {
            //Xóa các control cơ bản của kéo thả
            chartSavingProgress.Titles.Clear();
            chartSavingProgress.ChartAreas.Clear();
            chartSavingProgress.Series.Clear();

            // Nếu không có dữ liệu thì không vẽ để tránh lỗi
            if (dataGridViewSavingDetail.Rows.Count == 0) return;

            //Tạo area: vùng hiển thị biểu đồ
            ChartArea mainArea = new ChartArea("Main Area");
            chartSavingProgress.ChartAreas.Add(mainArea);

            //thụt vào lề trái 5 ăn qua 85, thụt lề trên xuống 5 ăn xuống 85 (%)
            mainArea.Position = new ElementPosition(5, 5, 85, 85);
            //mainArea.BackColor = Color.Black;

            //Vùng nằm trong area để Series vẽ
            mainArea.InnerPlotPosition = new ElementPosition(10, 10, 80, 80);

            //Chỉnh sửa trục X, Y của area
            mainArea.AxisX.Title = "Goals";

            //Buộc tất cả các cột phải hiện thị
            mainArea.AxisX.Interval = 1;

            //Ẩn đi lưới chia các cột
            mainArea.AxisX.MajorGrid.Enabled = false;
            //area.AxisX.LabelStyle.Angle = -45; // Uncomment if you want angled labels

            mainArea.AxisY.Title = "Progress (%)";
            mainArea.AxisY.Minimum = 0;
            mainArea.AxisY.Maximum = 100;
            mainArea.AxisY.Interval = 20;

            //hiển thị các lưới ngang theo interval = 20
            mainArea.AxisY.MajorGrid.Enabled = true;
            mainArea.AxisY.MajorGrid.LineColor = Color.LightGray;

            //Cách vẽ biểu đồ
            chartSavingProgress.Series.Add(new Series
            {
                //Tên đường vẽ, có thể thêm nhiều đường khác qua adđ
                Name = "GoalProgress",
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "{0}%",
                BorderWidth = 1,
                BorderColor = Color.DarkBlue,

                //Các cột chỉ chiếm 80% vùng chứa nó, nếu 100% sẽ dính sát nhau do các vùng chứa đã sát nhau
                ["PointWidth"] = "0.8"
            });

            var point = chartSavingProgress.Series["GoalProgress"].Points;
            foreach (DataGridViewRow row in dataGridViewSavingDetail.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                //Nếu Value không null Value? -> ToString không thì thành "No Goal" ??
                string goal = row.Cells[0].Value?.ToString() ?? "No Goal";

                //Chuyển progress toString để bỏ kí tự "%" vì cần kiểu decimal để vẽ
                string progressText = row.Cells[3].Value?.ToString() ?? "0";
                if (progressText.Contains("%")) progressText = progressText.Replace("%", "");

                if (double.TryParse(progressText, out double progressValue))
                {
                    point.AddXY(goal, progressValue);
                }
                else
                {
                    point.AddXY(goal, 0);
                }
            }

            //Tô màu cho từng điểm trên cột theo độ cao cột
            foreach (DataPoint pt in point)
            {
                //Giá trị cột y đầu tiên vì biểu đồ cột chỉ cần một giá trị
                double v = pt.YValues[0];
                pt.Color = v > 90 ? Color.LimeGreen : v < 50 ? Color.IndianRed : Color.Gold;
            }

            chartSavingProgress.Titles.Add(new Title(
                "Financial Goal Progress",
                Docking.Top,
                new Font("Arial", 14, FontStyle.Bold),
                Color.Black)
            );
        }

        private void LoadReminderFormDetails()
        {
            int sn = 1;
            dataGridViewReminder.Rows.Clear();
            foreach (DataGridViewRow row in dataGridViewSavingDetail.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string goal = row.Cells[0].Value?.ToString() ?? "Unidentified";
                string progressText = row.Cells[3].Value?.ToString() ?? "0";
                if (progressText.Contains("%")) progressText = progressText.Replace("%", "");

                if (double.TryParse(progressText, out double progressValue))
                {
                    if (progressValue < 20)
                    {
                        dataGridViewReminder.Rows.Add(sn, goal, progressValue);
                        sn++;
                    }
                }
                else
                {
                    Console.WriteLine($"Invalid progress value: {progressValue} at row {sn}");
                }
            }
        }

        private void UpdateTotalAmountInTextBox()
        {
            {
                decimal totalTargetAmount1 = 0m;
                decimal totalSavingAmount = 0m;
                foreach (DataGridViewRow row in dataGridViewSavingDetail.Rows)
                {
                    if (row.IsNewRow) continue; // Skip the new row placeholder
                    totalTargetAmount1 += Convert.ToDecimal(row.Cells[1].Tag);
                    totalSavingAmount += Convert.ToDecimal(row.Cells[2].Tag);
                }

                // Display the total in your TextBox
                textBoxTotalSaving.Text = UIHelper.CurrencyStringFormat(totalSavingAmount);
                textBoxTotalTarget.Text = UIHelper.CurrencyStringFormat(totalTargetAmount1);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void RefreshData()
        {
            LoadSavingFromDatabase();
        }

        private void buttonViewAll_Click(object sender, EventArgs e)
        {
            LoadSavingFromDatabase();
        }

        private void buttonViewPeriod_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTimePickerForm.Value.Date;
            DateTime toDate = dateTimePickerTo.Value.Date;

            // Validate date range
            if (fromDate > toDate)
            {
                MessageBox.Show("The 'From' date cannot be after the 'To' date.",
                                "Invalid Date Range",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Thêm điều kiện lọc theo UserId để bảo mật dữ liệu
            string query = @"
                SELECT Id, Goal, Target, Saved, Deadline
                FROM Saving
                WHERE UserId = @userId AND TRY_CONVERT(date, Deadline) BETWEEN @FromDate AND @ToDate
                ORDER BY TRY_CONVERT(date, Deadline) DESC;";

            ExecuteDataLoad(query, cmd =>
            {
                cmd.Parameters.AddWithValue("@userId", currentUserId);
                cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = toDate;
            });
        }

        private void buttonExportData_Click(object sender, EventArgs e)
        {
            // If no data, warn user
            if (dataGridViewSavingDetail.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.",
                                "Export to CSV",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            // Let user choose where to save file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
                saveFileDialog.Title = "Save Report as CSV";
                saveFileDialog.FileName = "Saving_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder csvContent = new StringBuilder();
                        //Lấy tên các cột
                        /*
                         * Bước 1 lấy các đối tượng cột trong dataGridView 
                         * Bước 2 ép các cột thành một mảng các đối tượng cột trên đám mây IEnumerable<DataGridViewColumn>
                         * Bước 3 Select nghĩa là lặp qua từng đối tượng trong IEnumerable<DataGridViewColumn> biến đổi nó từ một đối tượng cột thành string IEnumerable<String>
                         * Bước 4 cuối cùng biến nó thành một mảng string
                         * Lưu ý: biến đổi tên cột từ Name thành -> "Name" hoặc "Name" thành """Name""" do quy ước của CSV
                         */

                        string[] columnsName = dataGridViewSavingDetail.Columns
                                              .Cast<DataGridViewColumn>()
                                              .Select(currentCol => "\"" + currentCol.HeaderText.Replace("\"", "\"\"") + "\"").ToArray();

                        //string Join đập mảng chuỗi ra nối thành chuỗi lớn và thêm dấu phẩy giữa các index
                        csvContent.AppendLine(string.Join(",", columnsName));

                        foreach (DataGridViewRow row in dataGridViewSavingDetail.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string[] rowsValue = row.Cells
                                                    .Cast<DataGridViewCell>()
                                                    .Select(currentCell => "\"" + (currentCell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                                                    .ToArray();
                            csvContent.AppendLine(string.Join(",", rowsValue));
                        }

                        File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                        MessageBox.Show("CSV file saved successfully:\n" + saveFileDialog.FileName,
                                        "Export Complete",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting CSV: " + ex.Message,
                                        "Export Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnAddSaving_Click(object sender, EventArgs e)
        {
            string dateInput = dateTimePickerInput.Value.ToString("yyyy-MM-dd");
            string goalInput = textBoxGoalInput.Text.Trim();
            string targetInput = textBoxTargetInput.Text.Trim();
            string savedInput = textBoxSavingInput.Text.Trim();

            //Xác thực input
            if (String.IsNullOrEmpty(goalInput) || String.IsNullOrEmpty(targetInput) || String.IsNullOrEmpty(savedInput))
            {
                UIHelper.ShowWarnningMessageBox("Please fill all field", "Field missing");
                return;
            }

            if (!double.TryParse(targetInput, out double targetAmout) || !double.TryParse(savedInput, out double savedAmout))
            {
                UIHelper.ShowWarnningMessageBox("Invalid Input: please enter numberic value", "Invalid input");
                return;
            }
            else if (targetAmout <= 0 || savedAmout <= 0)
            {
                UIHelper.ShowWarnningMessageBox("Invalid Input: value can not less than 0!!", "Invalid Input");
                return;
            }

            //Kiểm tra Goal có tồn tại cho đúng UserId này chưa
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Sử dụng IF EXISTS để gom luồng Update và Insert vào làm một cho sạch code
                    string sqlQuery = @"
                        IF EXISTS (SELECT 1 FROM Saving WHERE Goal = @Goal AND UserId = @UserId)
                        BEGIN
                            UPDATE Saving 
                            SET Target = @Target, Saved = @Saved, Deadline = @Deadline 
                            WHERE Goal = @Goal AND UserId = @UserId
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Saving (UserId, Goal, Target, Saved, Deadline) 
                            VALUES (@UserId, @Goal, @Target, @Saved, @Deadline)
                        END";

                    using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", currentUserId);
                        cmd.Parameters.AddWithValue("@Goal", goalInput);
                        cmd.Parameters.AddWithValue("@Target", targetAmout);
                        cmd.Parameters.AddWithValue("@Saved", savedAmout);
                        cmd.Parameters.AddWithValue("@Deadline", dateInput);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Successfully saved saving goal!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                // Dọn dẹp input sau khi thêm/sửa thành công
                textBoxGoalInput.Clear();
                textBoxTargetInput.Clear();
                textBoxSavingInput.Clear();
                dateTimePickerInput.Value = DateTime.Now;
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Updating Expense");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Updating Expense");
            }

            LoadSavingFromDatabase();
        }

        private void btnDeleteSaving_Click(object sender, EventArgs e)
        {
            // 1️⃣ Check if a row is selected
            if (dataGridViewSavingDetail.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Confirm deletion
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the selected data?",
                "Confirm Deletion",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.OK) return;

            try
            {
                // 3️⃣ Get the selected row
                DataGridViewRow selectedRow = dataGridViewSavingDetail.SelectedRows[0];

                // 4️⃣ Retrieve the Id from the Tag property
                if (selectedRow.Tag == null)
                {
                    MessageBox.Show("Cannot determine the record to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idToDelete = Convert.ToInt32(selectedRow.Tag);

                // 5️⃣ Delete from database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM Saving WHERE Id = @Id AND UserId = @userId";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idToDelete);
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            // 6️⃣ Remove row from DataGridView
                            LoadSavingFromDatabase();
                            MessageBox.Show("Record deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No record found to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Deleting Saving");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Deleting Saving");
            }
        }

        private void dataGridViewSavingDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                UIHelper.ShowWarnningMessageBox("Invalid row", "Invalid row");
                return;
            }


            //Lấy dữ liệu từ row được double click
            DataGridViewRow row = dataGridViewSavingDetail.Rows[e.RowIndex];

            if (row.IsNewRow)
            {
                return;
            }

            string rowGoal = row.Cells[0].Value?.ToString() ?? "";
            string rowTarget = row.Cells[1].Tag?.ToString() ?? "0"; //lấy số giấu trong tag
            string rowSaved = row.Cells[2].Tag?.ToString() ?? "0";

            DateTime rowDate = DateTime.Now;
            string dateString = row.Cells[4].Value?.ToString();
            DateTime.TryParseExact(dateString, "dd-MM-yyyy", null, DateTimeStyles.None, out rowDate);

            textBoxGoalInput.Text = rowGoal;
            textBoxTargetInput.Text = rowTarget;
            textBoxSavingInput.Text = rowSaved;
            dateTimePickerInput.Value = rowDate;
        }
    }
}