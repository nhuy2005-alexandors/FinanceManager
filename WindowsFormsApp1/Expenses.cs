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
    public partial class Expenses : UserControl
    {
        string connectionString = AppData.ConnectionString;

        // Giả sử lấy UserId từ phiên đăng nhập, hiện tại fix cứng là 1
        private int currentUserId =  UserSession.UserId;

        // Lưu trữ ID khi click đúp để biết là đang muốn Sửa hay Thêm mới
        private int currentSelectedId = -1;

        public Expenses()
        {
            InitializeComponent();
            CreateReponsiveExpense();
        }

        private void CreateReponsiveExpense()
        {
            UIHelper.FormatMainDataGridView(dataGridViewExpenseDetail);
            LoadExpenseFromDatabase();
        }

        public void LoadExpenseFromDatabase()
        {
            // ĐÃ SỬA: Query JOIN giữa bảng cha Transactions và bảng con Expenses
            string query = @"
                SELECT t.Id, e.Category, t.Amount, e.Payment_method, t.Date 
                FROM Transactions t
                JOIN Expenses e ON t.Id = e.TransactionId
                WHERE t.UserId = @userId
                ORDER BY t.Date DESC";

            ExecuteDataLoad(query, cmd => cmd.Parameters.AddWithValue("@userId", currentUserId));
        }

        private void ExecuteDataLoad(string query, Action<SqlCommand> addParameters = null)
        {
            dataGridViewExpenseDetail.Rows.Clear();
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
                                decimal amount = (reader["Amount"] != DBNull.Value) ? Convert.ToDecimal(reader["Amount"]) : 0m;
                                string paymentMethod = (reader["Payment_method"] != DBNull.Value) ? reader["Payment_method"].ToString() : "Unidentified";
                                string date = (reader["Date"] != DBNull.Value) ? Convert.ToDateTime(reader["Date"]).ToString("dd-MM-yyyy") : "Unidentified";

                                string displayAmount = UIHelper.CurrencyStringFormat(amount);

                                int rowIndex = dataGridViewExpenseDetail.Rows.Add(category, displayAmount, paymentMethod, date);
                                DataGridViewRow newRow = dataGridViewExpenseDetail.Rows[rowIndex];

                                //Thêm tag ở dạng số khỏi chuẩn hóa dữ liệu qua lại
                                newRow.Cells[1].Tag = amount;
                                newRow.Tag = Id;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIHelper.ShowDatabaseError(dataGridViewExpenseDetail, ex.Message);
            }

            UpdateTotalAmountInTextBox();
        }
        private void UpdateTotalAmountInTextBox()
        {
                decimal totalExpenseAmount = 0m;
                foreach (DataGridViewRow row in dataGridViewExpenseDetail.Rows)
                {
                    if (row.IsNewRow) continue;
                    totalExpenseAmount += Convert.ToDecimal(row.Cells[1].Tag);
                }
                textBoxTotalExpense.Text = UIHelper.CurrencyStringFormat(totalExpenseAmount);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string categoryInput = comboBoxCategoryInput.Text.Trim();
            string paymentMethodInput = comboBoxPaymentMethodInput.Text.Trim();
            if (string.IsNullOrEmpty(categoryInput) || !decimal.TryParse(textBoxAmountInput.Text, out decimal amount))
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
                            cmd.Parameters.AddWithValue("@desc", "Khoảng chi cho " + categoryInput);
                            cmd.ExecuteNonQuery();
                        }

                        object budgetId;
                        string findBudget = @"SELECT Id
                                              FROM Budget
                                              WHERE Category=@Category AND UserId=@UserId";

                        using (SqlCommand cmd = new SqlCommand(findBudget, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Category", categoryInput);
                            cmd.Parameters.AddWithValue("@UserId", currentUserId);
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                budgetId = Convert.ToInt32(result);
                            }
                            else
                            {
                                budgetId = DBNull.Value;
                            }
                        }
                            // 2. Cập nhật bảng con (Expenses)
                        string sqlChild = "UPDATE Expenses SET BudgetId=@BudgetId, Category=@Category, Payment_method=@Payment_method WHERE TransactionId=@id";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", currentSelectedId);
                            cmd.Parameters.AddWithValue("@BudgetId", budgetId);
                            cmd.Parameters.AddWithValue("@Category", categoryInput);
                            cmd.Parameters.AddWithValue("@Payment_method", paymentMethodInput);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show($"Expense with Category: {categoryInput}, Amount: {amount}, Payment_method: {paymentMethodInput} updated successfully!");
                    }
                    else
                    {
                        // 1. Thêm bảng cha (Transactions) và lấy ID mới
                        string sqlParent = "INSERT INTO Transactions (UserId, Transaction_Type, Amount, Date, Description) OUTPUT INSERTED.Id VALUES (@uid, 'Expense', @amt, @date, @desc)";
                        int newId;
                        using (SqlCommand cmd = new SqlCommand(sqlParent, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@uid", currentUserId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@date", dateTimePickerInput.Value.Date);
                            cmd.Parameters.AddWithValue("@desc", "Khoảng chi cho " + categoryInput);
                            newId = (int)cmd.ExecuteScalar();
                        }


                        //Tìm budgetId của Expenses hiện tại
                        object budgetId;
                        string findBudget = @"SELECT Id
                                              FROM Budget
                                              WHERE Category=@Category AND UserId=@UserId";

                        using (SqlCommand cmd = new SqlCommand(findBudget, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Category", categoryInput);
                            cmd.Parameters.AddWithValue("@UserId", currentUserId);
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                budgetId = Convert.ToInt32(result);
                            }
                            else
                            {
                                budgetId = DBNull.Value;
                            }
                        }
                            // 2. Thêm bảng con (Expenses)
                        string sqlChild = "INSERT INTO Expenses (TransactionId, BudgetId, Category, Payment_method) VALUES (@id, @BudgetId, @Category, @Payment_method)";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@BudgetId", budgetId);
                            cmd.Parameters.AddWithValue("@Category", categoryInput );
                            cmd.Parameters.AddWithValue("@Payment_method", paymentMethodInput);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show($"Expense with Category: {categoryInput}, Amount: {amount}, Payment_method: {paymentMethodInput} added successfully!");
                    }

                    currentSelectedId = -1; // Reset
                    LoadExpenseFromDatabase();
                    ClearInputs();
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback(); // Nếu lỗi thì hủy bỏ toàn bộ, không để dữ liệu rác
                    UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Updating Expense");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Updating Expense");
                }
            }
        }

        private void dataGridViewExpenseDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewExpenseDetail.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            currentSelectedId = Convert.ToInt32(row.Tag);
            comboBoxCategoryInput.Text = row.Cells[0].Value?.ToString();
            textBoxAmountInput.Text = row.Cells[1].Tag?.ToString();
            comboBoxPaymentMethodInput.Text = row.Cells[2].Value?.ToString();
            if (DateTime.TryParseExact(row.Cells[3].Value?.ToString(), "dd-MM-yyyy", null, DateTimeStyles.None, out DateTime d))
                dateTimePickerInput.Value = d;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewExpenseDetail.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Delete this Expense record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            int idToDelete = Convert.ToInt32(dataGridViewExpenseDetail.SelectedRows[0].Tag);
            if (idToDelete < 0) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                //Xóa con trước cha sau
                try
                {
                    string delelteExpense = "DELETE FROM Expenses WHERE TransactionId=@TransactionId";
                    using (SqlCommand cmd = new SqlCommand(delelteExpense, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TransactionId", idToDelete);
                        cmd.ExecuteNonQuery();
                    }

                    //Xóa Transactions 
                    string deleteTransaction = "DELETE FROM Transactions WHERE Id=@Id AND UserId=@UserId";
                    using (SqlCommand cmd = new SqlCommand(deleteTransaction, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Id", idToDelete);
                        cmd.Parameters.AddWithValue("@UserId", currentUserId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Delete Expense ID:" + idToDelete + "Successfully", "DELETE");
                }

                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Deleting Expense");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Deleting Expense");
                }
            }
            LoadExpenseFromDatabase();
        }

        private void ClearInputs()
        {
            textBoxAmountInput.Clear();
            dateTimePickerInput.Value = DateTime.Now;
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void buttonViewAll_Click(object sender, EventArgs e)
        {
            LoadExpenseFromDatabase();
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
                SELECT e.Category, t.Amount, e.Payment_method, t.Date 
                FROM Transactions t
                JOIN Expenses e ON t.Id = e.TransactionId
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
            if (dataGridViewExpenseDetail.Rows.Count == 0)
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
                saveFileDialog.Title = "Save Expense Report as CSV";
                saveFileDialog.FileName = "Expense_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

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

                        string[] columnsName = dataGridViewExpenseDetail.Columns
                                              .Cast<DataGridViewColumn>()
                                              .Select(currentCol => "\"" + currentCol.HeaderText.Replace("\"", "\"\"") + "\"").ToArray();

                        // string Join đập mảng chuỗi ra nối thành chuỗi lớn và thêm dấu phẩy giữa các index
                        csvContent.AppendLine(string.Join(",", columnsName));

                        foreach (DataGridViewRow row in dataGridViewExpenseDetail.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string[] rowsValue = row.Cells
                                                    .Cast<DataGridViewCell>()
                                                    .Select(currentCell => "\"" + (currentCell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                                                    .ToArray();
                            csvContent.AppendLine(string.Join(",", rowsValue));
                        }

                        File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                        MessageBox.Show("Expense CSV file saved successfully!",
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
        private void comboBoxCategoryInput_DropDown(object sender, EventArgs e)
        {
            comboBoxCategoryInput.Items.Clear();
            string categoryQuery = "SELECT CATEGORY FROM Budget WHERE UserId=@UserId";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(categoryQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader["Category"] != DBNull.Value)
                        {
                            comboBoxCategoryInput.Items.Add(reader["Category"].ToString());
                        }
                    }
                }
            }
        }

        private void comboBoxPaymentMethodInput_DropDown(object sender, EventArgs e)
        {
            comboBoxPaymentMethodInput.Items.Clear();
            comboBoxPaymentMethodInput.Items.Add("Tiền mặt");
            comboBoxPaymentMethodInput.Items.Add("Ví điện tử");
            comboBoxPaymentMethodInput.Items.Add("Thẻ tín dụng");
            comboBoxPaymentMethodInput.Items.Add("Chuyển khoản");
        }

        public void RefreshData()
        {
            LoadExpenseFromDatabase();
        }
    }
}