using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Income : UserControl
    {
        string connectionString = AppData.ConnectionString;

        // Giả sử lấy UserId từ phiên đăng nhập, hiện tại fix cứng là 1
        private int currentUserId = UserSession.UserId;

        // Lưu trữ ID khi click đúp để biết là đang muốn Sửa hay Thêm mới
        private int currentSelectedId = -1;

        public Income()
        {
            InitializeComponent();
            CreateReponsiveIncome();
        }

        private void CreateReponsiveIncome()
        {
            UIHelper.FormatMainDataGridView(dataGridViewIncomeDetail);
            LoadIncomeFromDatabase();
        }

        public void LoadIncomeFromDatabase()
        {
            // ĐÃ SỬA: Query JOIN giữa bảng cha Transactions và bảng con Incomes
            string query = @"
                SELECT t.Id, i.Source, t.Amount, t.Date 
                FROM Transactions t
                JOIN Incomes i ON t.Id = i.TransactionId
                WHERE t.UserId = @userId
                ORDER BY t.Date DESC";

            ExecuteDataLoad(query, cmd => cmd.Parameters.AddWithValue("@userId", currentUserId));
        }

        private void ExecuteDataLoad(string query, Action<SqlCommand> addParameters = null)
        {
            dataGridViewIncomeDetail.Rows.Clear();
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
                                string source = (reader["Source"] != DBNull.Value) ? reader["Source"].ToString() : "Unidentified";
                                decimal amount = (reader["Amount"] != DBNull.Value) ? Convert.ToDecimal(reader["Amount"]) : 0m;
                                string date = (reader["Date"] != DBNull.Value) ? Convert.ToDateTime(reader["Date"]).ToString("dd-MM-yyyy") : "Unidentified";

                                string displayAmount = UIHelper.CurrencyStringFormat(amount);

                                int rowIndex = dataGridViewIncomeDetail.Rows.Add(source, displayAmount, date);
                                DataGridViewRow newRow = dataGridViewIncomeDetail.Rows[rowIndex];

                                //Thêm tag ở dạng số khỏi chuẩn hóa dữ liệu qua lại
                                newRow.Cells[1].Tag = amount;
                                newRow.Tag = Id;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Loading Income");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Loading Income");
            }

            UpdateTotalAmountInTextBox();
        }    
        private void UpdateTotalAmountInTextBox()
        {
            decimal totalIncomeAmount = 0m;
            foreach (DataGridViewRow row in dataGridViewIncomeDetail.Rows)
            {
                if (row.IsNewRow) continue;
                totalIncomeAmount += Convert.ToDecimal(row.Cells[1].Tag);
            }
            textBoxTotalIncome.Text = UIHelper.CurrencyStringFormat(totalIncomeAmount);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string sourceInput = textBoxSourceInput.Text.Trim();
            if (string.IsNullOrEmpty(sourceInput) || !decimal.TryParse(textBoxAmountInput.Text, out decimal amount))
            {
                UIHelper.ShowWarnningMessageBox("Please fill all fields with valid numbers", "Input Error");
                return;
            }


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction(); // Bắt đầu giao dịch an toàn

                try
                {
                    if (currentSelectedId > 0)
                    {
                        // 1. Cập nhật bảng cha (Transactions)
                        string sqlParent = "UPDATE Transactions SET Amount=@amt, Date=@date, Description=@desc WHERE Id=@id";
                        using (SqlCommand cmd = new SqlCommand(sqlParent, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", currentSelectedId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@date", dateTimePickerInput.Value.Date);
                            cmd.Parameters.AddWithValue("@desc", "Nguồn thu từ " + sourceInput);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Cập nhật bảng con (Incomes)
                        string sqlChild = "UPDATE Incomes SET Source=@source WHERE TransactionId=@id";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", currentSelectedId);
                            cmd.Parameters.AddWithValue("@source", sourceInput);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show("Income updated successfully!");
                    }
                    else
                    {
                        // 1. Thêm bảng cha (Transactions) và lấy ID mới
                        string sqlParent = "INSERT INTO Transactions (UserId, Transaction_Type, Amount, Date, Description) OUTPUT INSERTED.Id VALUES (@uid, 'Income', @amt, @date, @desc)";
                        int newId;
                        using (SqlCommand cmd = new SqlCommand(sqlParent, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@uid", currentUserId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@date", dateTimePickerInput.Value.Date);
                            cmd.Parameters.AddWithValue("@desc", "Nguồn thu từ " + sourceInput);
                            newId = (int)cmd.ExecuteScalar();
                        }

                        // 2. Thêm bảng con (Incomes)
                        string sqlChild = "INSERT INTO Incomes (TransactionId, Source) VALUES (@id, @source)";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@source", sourceInput);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show("Income added successfully!");
                    }

                    currentSelectedId = -1; // Reset
                    LoadIncomeFromDatabase();
                    ClearInputs();
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                    UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Adding Income");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Adding Income");
                }
            }
        }

        private void dataGridViewIncomeDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewIncomeDetail.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            currentSelectedId = Convert.ToInt32(row.Tag);
            textBoxSourceInput.Text = row.Cells[0].Value?.ToString();
            textBoxAmountInput.Text = row.Cells[1].Tag?.ToString();
            if (DateTime.TryParseExact(row.Cells[2].Value?.ToString(), "dd-MM-yyyy", null, DateTimeStyles.None, out DateTime d))
                dateTimePickerInput.Value = d;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewIncomeDetail.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Delete this Income record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                int idToDelete = Convert.ToInt32(dataGridViewIncomeDetail.SelectedRows[0].Tag);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Nhờ luật CASCADE, chúng ta chỉ cần xóa dòng ở bảng CHA (Transactions)
                    // Dòng ở bảng CON (Incomes) sẽ tự động biến mất!
                    string sql = "DELETE FROM Transactions WHERE Id = @Id AND UserId = @uid";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idToDelete);
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadIncomeFromDatabase();
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Deleting Income");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Deleting Income");
            }
        }

        private void ClearInputs()
        {
            textBoxSourceInput.Clear();
            textBoxAmountInput.Clear();
            dateTimePickerInput.Value = DateTime.Now;
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void buttonViewAll_Click(object sender, EventArgs e)
        {
            LoadIncomeFromDatabase();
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

            // Query lọc theo UserId và khoảng thời gian (JOIN 2 bảng)
            string query = @"
                SELECT t.Id, i.Source, i.Amount, t.Date 
                FROM Transactions t
                JOIN Incomes i ON t.Id = i.TransactionId
                WHERE t.UserId = @userId AND t.Date BETWEEN @FromDate AND @ToDate
                ORDER BY t.Date DESC;";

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
            if (dataGridViewIncomeDetail.Rows.Count == 0)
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
                saveFileDialog.Title = "Save Income Report as CSV";
                saveFileDialog.FileName = "Income_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder csvContent = new StringBuilder();
                        // Lấy tên các cột
                        /*
                         * Bước 1 lấy các đối tượng cột trong dataGridView 
                         * Bước 2 ép các cột thành một mảng các đối tượng cột trên đám mây IEnumerable<DataGridViewColumn>
                         * Bước 3 Select nghĩa là lặp qua từng đối tượng trong IEnumerable<DataGridViewColumn> biến đổi nó từ một đối tượng cột thành string IEnumerable<String>
                         * Bước 4 cuối cùng biến nó thành một mảng string
                         * Lưu ý: biến đổi tên cột từ Name thành -> "Name" hoặc "Name" thành """Name""" do quy ước của CSV
                         */

                        string[] columnsName = dataGridViewIncomeDetail.Columns
                                              .Cast<DataGridViewColumn>()
                                              .Select(currentCol => "\"" + currentCol.HeaderText.Replace("\"", "\"\"") + "\"").ToArray();

                        // string Join đập mảng chuỗi ra nối thành chuỗi lớn và thêm dấu phẩy giữa các index
                        csvContent.AppendLine(string.Join(",", columnsName));

                        foreach (DataGridViewRow row in dataGridViewIncomeDetail.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string[] rowsValue = row.Cells
                                                    .Cast<DataGridViewCell>()
                                                    .Select(currentCell => "\"" + (currentCell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                                                    .ToArray();
                            csvContent.AppendLine(string.Join(",", rowsValue));
                        }

                        File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                        MessageBox.Show("Income CSV file saved successfully!",
                                        "Export Complete",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting CSV: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        public void RefreshData()
        {
            LoadIncomeFromDatabase();
        }
    }
}