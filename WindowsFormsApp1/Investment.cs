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
    public partial class Investment : UserControl
    {
        string connectionString = AppData.ConnectionString;

        // Giả sử lấy UserId từ phiên đăng nhập, hiện tại fix cứng là 1
        private int currentUserId = UserSession.UserId;

        // Lưu trữ ID khi click đúp để biết là đang muốn Sửa hay Thêm mới
        private int currentSelectedId = -1;

        public Investment()
        {
            InitializeComponent();
            CreateReponsiveInvestment();
        }

        private void CreateReponsiveInvestment()
        {
            UIHelper.FormatMainDataGridView(dataGridViewInvestmentDetail);
            LoadInvestmentFromDatabase();
            UIHelper.FormatSupportDataGridView(dataGridViewCategories);
        }

        public void LoadInvestmentFromDatabase()
        {
            // ĐÃ SỬA: Query JOIN giữa bảng cha Transactions và bảng con Investments
            string query = @"
                SELECT t.Id, i.Asset, i.Purchase_price, t.Amount AS Amount_invested, i.Share_unit, t.Date 
                FROM Transactions t
                JOIN Investments i ON t.Id = i.TransactionId
                WHERE t.UserId = @userId
                ORDER BY t.Date DESC";

            ExecuteDataLoad(query, cmd => cmd.Parameters.AddWithValue("@userId", currentUserId));
        }

        private void ExecuteDataLoad(string query, Action<SqlCommand> addParameters = null)
        {
            dataGridViewInvestmentDetail.Rows.Clear();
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
                                string asset = (reader["Asset"] != DBNull.Value) ? reader["Asset"].ToString() : "Unidentified";
                                decimal purchasePrice = (reader["Purchase_price"] != DBNull.Value) ? Convert.ToDecimal(reader["Purchase_price"]) : 0m;
                                decimal amountInvested = (reader["Amount_invested"] != DBNull.Value) ? Convert.ToDecimal(reader["Amount_invested"]) : 0m;
                                decimal shareUnit = (reader["Share_unit"] != DBNull.Value) ? Convert.ToDecimal(reader["Share_unit"]) : 0m;
                                string date = (reader["Date"] != DBNull.Value) ? Convert.ToDateTime(reader["Date"]).ToString("dd-MM-yyyy") : "Unidentified";

                                string displayPurchasePrice = UIHelper.CurrencyStringFormat(purchasePrice);
                                string displayAmountInvested = UIHelper.CurrencyStringFormat(amountInvested);
                                string displaySharedUnit = shareUnit.ToString("N8"); // Hiện 4 chữ số thập phân cho đơn vị cổ phiếu/coin

                                int rowIndex = dataGridViewInvestmentDetail.Rows.Add(asset, displayPurchasePrice, displayAmountInvested, displaySharedUnit, date);
                                DataGridViewRow newRow = dataGridViewInvestmentDetail.Rows[rowIndex];

                                //Thêm tag ở dạng số khỏi chuẩn hóa dữ liệu qua lại
                                newRow.Cells[1].Tag = purchasePrice;
                                newRow.Cells[2].Tag = amountInvested;
                                newRow.Cells[3].Tag = shareUnit;
                                newRow.Tag = Id;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Loading Investment");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Loading Investment");
            }

            LoadCategoriesFormDetails();
            UpdateTotalAmountInTextBox();
        }

        private void LoadCategoriesFormDetails()
        {
            int sn = 1;
            dataGridViewCategories.Rows.Clear();
            var sharedUnitGroupByAsset = dataGridViewInvestmentDetail.Rows
                                        .Cast<DataGridViewRow>()
                                        .Where(currentRow => !currentRow.IsNewRow)
                                        .GroupBy(currentRow => currentRow.Cells[0].Value.ToString())
                                        .Select(currentAsset => new
                                        {
                                            asset = currentAsset.Key,
                                            totalSharedUnit = currentAsset.Sum(currentRowByAsset => Convert.ToDecimal(currentRowByAsset.Cells[3].Tag))
                                        })
                                        .OrderByDescending(currentAsset => currentAsset.totalSharedUnit)
                                        .ToList();

            foreach (var asset in sharedUnitGroupByAsset)
            {
                dataGridViewCategories.Rows.Add(sn.ToString(), asset.asset, asset.totalSharedUnit.ToString("N4"));
                sn++;
            }

        }

        private void UpdateTotalAmountInTextBox()
        {
            decimal totalInvestmentAmount = 0m;
            foreach (DataGridViewRow row in dataGridViewInvestmentDetail.Rows)
            {
                if (row.IsNewRow) continue;
                totalInvestmentAmount += Convert.ToDecimal(row.Cells[2].Tag);
            }
            textBoxTotalInvestment.Text = UIHelper.CurrencyStringFormat(totalInvestmentAmount);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string assetInput = textBoxAssetInput.Text.Trim();
            if (string.IsNullOrEmpty(assetInput) || !decimal.TryParse(textBoxPurchasePriceInput.Text, out decimal price) || !decimal.TryParse(textBoxAmountInvestedInput.Text, out decimal amount))
            {
                UIHelper.ShowWarnningMessageBox("Please fill all fields with valid numbers", "Input Error");
                return;
            }

            decimal shareUnit = price > 0 ? Math.Round(amount / price, 8) : 0;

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
                            cmd.Parameters.AddWithValue("@desc", "Đầu tư vào " + assetInput);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Cập nhật bảng con (Investments)
                        string sqlChild = "UPDATE Investments SET Asset=@asset, Purchase_price=@price, Share_unit=@unit WHERE TransactionId=@id";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", currentSelectedId);
                            cmd.Parameters.AddWithValue("@asset", assetInput);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@unit", shareUnit);
                            cmd.ExecuteNonQuery();
                        }
                        
                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show("Investment updated successfully!");
                    }
                    else
                    {
                        // 1. Thêm bảng cha (Transactions) và lấy ID mới
                        string sqlParent = "INSERT INTO Transactions (UserId, Transaction_Type, Amount, Date, Description) OUTPUT INSERTED.Id VALUES (@uid, 'Investment', @amt, @date, @desc)";
                        int newId;
                        using (SqlCommand cmd = new SqlCommand(sqlParent, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@uid", currentUserId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@date", dateTimePickerInput.Value.Date);
                            cmd.Parameters.AddWithValue("@desc", "Đầu tư vào " + assetInput);
                            newId = (int)cmd.ExecuteScalar();
                        }

                        // 2. Thêm bảng con (Investments)
                        string sqlChild = "INSERT INTO Investments (TransactionId, Asset, Purchase_price, Share_unit) VALUES (@id, @asset, @price, @unit)";
                        using (SqlCommand cmd = new SqlCommand(sqlChild, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@asset", assetInput);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@unit", shareUnit);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Lưu mọi thay đổi
                        MessageBox.Show("Investment added successfully!");
                    }
                    
                    currentSelectedId = -1; // Reset
                    LoadInvestmentFromDatabase();
                    ClearInputs();
                }
                catch (SqlException sqlEx)
                {
                    transaction.Rollback();
                    UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Updating Investment");
                }
                catch (Exception ex)
                {
                    UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Updating Investment");
                }
            }
        }

        private void dataGridViewInvestmentDetail_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridViewInvestmentDetail.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            currentSelectedId = Convert.ToInt32(row.Tag);
            textBoxAssetInput.Text = row.Cells[0].Value?.ToString();
            textBoxPurchasePriceInput.Text = row.Cells[1].Tag?.ToString();
            textBoxAmountInvestedInput.Text = row.Cells[2].Tag?.ToString();
            
            if (DateTime.TryParseExact(row.Cells[4].Value?.ToString(), "dd-MM-yyyy", null, DateTimeStyles.None, out DateTime d))
                dateTimePickerInput.Value = d;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewInvestmentDetail.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Delete this investment record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                int idToDelete = Convert.ToInt32(dataGridViewInvestmentDetail.SelectedRows[0].Tag);
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Nhờ luật CASCADE, chúng ta chỉ cần xóa dòng ở bảng CHA (Transactions)
                    // Dòng ở bảng CON (Investments) sẽ tự động biến mất!
                    string sql = "DELETE FROM Transactions WHERE Id = @Id AND UserId = @uid";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", idToDelete);
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadInvestmentFromDatabase();
            }
            catch (SqlException sqlEx)
            {
                UIHelper.ShowSqlException("Transaction Error: " + sqlEx.Message, "SQL Expection in Deleting Investment");
            }
            catch (Exception ex)
            {
                UIHelper.ShowSqlException("System Error: " + ex.Message, "System Expection in Deleting Investment");
            }
        }

        private void ClearInputs()
        {
            textBoxAssetInput.Clear();
            textBoxPurchasePriceInput.Clear();
            textBoxAmountInvestedInput.Clear();
            dateTimePickerInput.Value = DateTime.Now;
        }

        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void buttonViewAll_Click(object sender, EventArgs e)
        {
            LoadInvestmentFromDatabase();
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
                SELECT t.Id, i.Asset, i.Purchase_price, t.Amount AS Amount_invested, i.Share_unit, t.Date 
                FROM Transactions t
                JOIN Investments i ON t.Id = i.TransactionId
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
            if (dataGridViewInvestmentDetail.Rows.Count == 0)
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
                saveFileDialog.Title = "Save Investment Report as CSV";
                saveFileDialog.FileName = "Investment_Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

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

                        string[] columnsName = dataGridViewInvestmentDetail.Columns
                                              .Cast<DataGridViewColumn>()
                                              .Select(currentCol => "\"" + currentCol.HeaderText.Replace("\"", "\"\"") + "\"").ToArray();

                        // string Join đập mảng chuỗi ra nối thành chuỗi lớn và thêm dấu phẩy giữa các index
                        csvContent.AppendLine(string.Join(",", columnsName));

                        foreach (DataGridViewRow row in dataGridViewInvestmentDetail.Rows)
                        {
                            if (row.IsNewRow) continue;
                            string[] rowsValue = row.Cells
                                                    .Cast<DataGridViewCell>()
                                                    .Select(currentCell => "\"" + (currentCell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                                                    .ToArray();
                            csvContent.AppendLine(string.Join(",", rowsValue));
                        }

                        File.WriteAllText(saveFileDialog.FileName, csvContent.ToString(), Encoding.UTF8);
                        MessageBox.Show("Investment CSV file saved successfully!",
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
            LoadInvestmentFromDatabase();
        }
    }
}