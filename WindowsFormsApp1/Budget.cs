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
    public partial class Budget : UserControl
    {
        string connectionString = AppData.ConnectionString;

        // Giả sử lấy UserId từ phiên đăng nhập, hiện tại fix cứng là 1
        private int currentUserId = UserSession.UserId;

        // Lưu trữ ID khi click đúp để biết là đang muốn Sửa hay Thêm mới
        private int currentSelectedId = -1;

        public Budget()
        {
            InitializeComponent();
            CreateReponsiveBudget();
        }

        private void CreateReponsiveBudget()
        {
            UIHelper.FormatMainDataGridView(dataGridViewBudgetDetail);
            UIHelper.FormatSupportDataGridView(dataGridViewCategories);
            LoadBudgetFromDatabase();
        }

        public void LoadBudgetFromDatabase()
        {
            string query = @"
                SELECT Id, Category, Allocated_amount, Month_year
                FROM Budget
                WHERE UserId = @userId
                ORDER BY Month_year DESC";

            ExecuteDataLoad(query, cmd => cmd.Parameters.AddWithValue("@userId", currentUserId));
        }

        //Hàm chuyên load dữ liệu
        private void ExecuteDataLoad(string query, Action<SqlCommand> addParameters = null)
        {
            dataGridViewBudgetDetail.Rows.Clear();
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
                                string category = (reader["Category"] != DBNull.Value) ? reader["Category"].ToString() : "Unidentified";
                                decimal allocatedAmount = (reader["Allocated_amount"] != DBNull.Value) ? Convert.ToDecimal(reader["Allocated_amount"]) : 0m;
                                string monthYear = (reader["Month_year"] != DBNull.Value) ? Convert.ToDateTime(reader["Month_year"]).ToString("yyyy-MM-dd") : "Unidentified";

                                string displayAllocatedAmount = UIHelper.CurrencyStringFormat(allocatedAmount);
                                int rowIndex = dataGridViewBudgetDetail.Rows.Add(category, displayAllocatedAmount, monthYear);
                                DataGridViewRow newRow = dataGridViewBudgetDetail.Rows[rowIndex];

                                //Thêm tag ở dạng số khỏi chuẩn hóa dữ liệu qua lại
                                newRow.Cells[1].Tag = allocatedAmount;
                                newRow.Tag = Id;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Loading Budget");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Loading Budget");
            }

            LoadRemainingBudgetFormDetails();
            UpdateTotalAmountInTextBox();
        }

        private void LoadRemainingBudgetFormDetails()
        {
            dataGridViewCategories.Rows.Clear();
            string query = @"
                            Select b.Category, b.Allocated_amount, ISNULL(SUM(t.Amount), 0) AS Total_spent
                            FROM Budget b 
                            LEFT JOIN Expenses e ON b.Id = e.BudgetId
                            LEFT JOIN Transactions t ON e.TransactionId = t.Id
                            WHERE b.userId = @userId
                            GROUP BY b.Category, b.Allocated_amount";
            int sn = 1;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string category = reader["Category"].ToString();
                                decimal allocatedAmount = Convert.ToDecimal(reader["Allocated_amount"]);
                                decimal totalSpent = Convert.ToDecimal(reader["Total_spent"]);

                                string displayRemaining = UIHelper.CurrencyStringFormat(allocatedAmount - totalSpent);
                                dataGridViewCategories.Rows.Add(sn.ToString(), category, displayRemaining);
                                sn++;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Loading Remaining Budget");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Loading Remaining Budget");
            }
        }

        private void UpdateTotalAmountInTextBox()
        {
                decimal totalBudgetAmount = 0m;
                foreach (DataGridViewRow row in dataGridViewBudgetDetail.Rows)
                {
                    if (row.IsNewRow) continue;
                    totalBudgetAmount += Convert.ToDecimal(row.Cells[1].Tag);
                }
                textBoxTotalBudget.Text = UIHelper.CurrencyStringFormat(totalBudgetAmount);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string categoryInput = textBoxCategoryInput.Text.Trim();
            if (string.IsNullOrEmpty(categoryInput) || !decimal.TryParse(textBoxAllocatedAmountInput.Text, out decimal allocatedAmount))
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
                        string sqlChild = "UPDATE Budget SET Category=@Category, Allocated_amount=@Allocated_amount WHERE Id=@Id";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", currentSelectedId);
                            cmd.Parameters.AddWithValue("@Category", categoryInput);
                            cmd.Parameters.AddWithValue("@Allocated_amount", allocatedAmount);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show($"Budget with category: {categoryInput}, allocatedAmount: {allocatedAmount}  updated successfully!");
                    }
                    else
                    {
                        

                        // 2. Thêm bảng con (Budgets)
                        string sqlChild = "INSERT INTO Budget (UserId, Category, Allocated_amount, Month_year) VALUES (@UserId, @Category, @Allocated_amount, @Month_year)";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserId", currentUserId);
                            cmd.Parameters.AddWithValue("@Category", categoryInput);
                            cmd.Parameters.AddWithValue("@Allocated_amount", allocatedAmount);
                            cmd.Parameters.AddWithValue("@Month_year", dateTimePickerInput.Value.Date);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show($"Budget with category: {categoryInput}, allocatedAmount: {allocatedAmount}, date: {dateTimePickerInput.Value.Date} added successfully!");
                    }

                    currentSelectedId = -1; // Reset
                    LoadBudgetFromDatabase();
                    ClearInputs();
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                    UIHelper.ShowSqlException("Transaction Error" + sqlEx.Message, "SQL Exception in Adding Budget");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowSystemException(ex.Message, "System Exception in Adding Budget");
                }
            }
        }

        private void dataGridViewBudgetDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewBudgetDetail.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            currentSelectedId = Convert.ToInt32(row.Tag);
            textBoxCategoryInput.Text = row.Cells[0].Value?.ToString();
            textBoxAllocatedAmountInput.Text = row.Cells[1].Tag?.ToString();

            if (DateTime.TryParseExact(row.Cells[2].Value?.ToString(), "dd-MM-yyyy", null, DateTimeStyles.None, out DateTime d))
                dateTimePickerInput.Value = d;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBudgetDetail.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Delete this Budget record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM Budget WHERE Id = @Id AND UserId = @uid";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", currentSelectedId);
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadBudgetFromDatabase();
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error" + sqlEx.Message, "SQL Exception in Deleting Budget");
            }catch (Exception ex)
            {
                UIHelper.ShowSystemException("Error" + ex.Message, "System Exception in Deleting Budget");
            }
        }

        private void ClearInputs()
        {
            textBoxCategoryInput.Clear();
            textBoxAllocatedAmountInput.Clear();
            dateTimePickerInput.Value = DateTime.Now;
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void buttonViewAll_Click(object sender, EventArgs e)
        {
            LoadBudgetFromDatabase();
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
                SELECT Id, Category, Allocated_amount, Month_year
                FROM Budget
                WHERE UserId = @userId AND Month_year BETWEEN @FromDate AND @ToDate
                ORDER BY Month_year DESC;";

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
            if (dataGridViewBudgetDetail.Rows.Count == 0)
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
                saveFileDialog.Title = "Save Budget Report as CSV";
                saveFileDialog.FileName = "Budget_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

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

                        string[] columnsName = dataGridViewBudgetDetail.Columns
                                              .Cast<DataGridViewColumn>()
                                              .Select(currentCol => "\"" + currentCol.HeaderText.Replace("\"", "\"\"") + "\"").ToArray();

                        // string Join đập mảng chuỗi ra nối thành chuỗi lớn và thêm dấu phẩy giữa các index
                        csvContent.AppendLine(string.Join(",", columnsName));

                        foreach (DataGridViewRow row in dataGridViewBudgetDetail.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string[] rowsValue = row.Cells
                                                    .Cast<DataGridViewCell>()
                                                    .Select(currentCell => "\"" + (currentCell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                                                    .ToArray();
                            csvContent.AppendLine(string.Join(",", rowsValue));
                        }

                        File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                        MessageBox.Show("Budget CSV file saved successfully!",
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
            LoadBudgetFromDatabase();
        }
    }
}