using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class DashBoard : UserControl
    {
        //Khung tổng để layout các panel khác lên
        TableLayoutPanel mainPanel;
        //Panel chứa các card thống kê
        FlowLayoutPanel cardsFlowPanel;
        //Panel chứa DataGrid
        Panel contentPanel;
        //Datagrid
        DataGridView transactionsGrid;
        //content header 
        Label transactionsHeader;

        //Định danh cột để tránh gõ sai
        private const string COL_TYPE = "Transaction_Type";

        //Local var để load lại
        private Label laInvest;
        private Label laIncome;
        private Label laExpense;
        private Label laSaving;

        private string connectionString = AppData.ConnectionString;
        // Giả sử lấy UserId từ phiên đăng nhập
        private int currentUserId = UserSession.UserId;

        public DashBoard()
        {
            InitializeComponent();
            CreateResponsiveDashboard();
            LoadTransactionsData();
        }

        //Tùy chỉnh Usercontrol và 
        private void CreateResponsiveDashboard()
        {
            //Usercontrol properties
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.Padding = new Padding(20);
            this.Dock = DockStyle.Fill;


            //Khởi tạo đồng thời chỉnh properties kiểu .NET tương đương mainLayout.Dock = DockStyle.Fill.....
            mainPanel = new TableLayoutPanel
            {
                //Layout fill toàn màn hình
                Dock = DockStyle.Fill,
                //Bố cục 1 cột 3 hàng
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10)
            };

            //Hàng thứ nhất là Header 80px
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            //Hàng thứ hai là FlowCard 150px
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));  // Summary Cards
            //Hàng thứ ba là content gồm DataGrid và Header của nó chiếm phần còn lại
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Content Area

            CreateHeaderPanel(mainPanel);
            CreateSummaryCardsPanel(mainPanel);
            CreateContentArea(mainPanel);

            this.Controls.Add(mainPanel);
        }
        private void CreateHeaderPanel(TableLayoutPanel parent)
        {
            //Label properties
            Label header = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 76),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            //Tạo panel chứa cái label vừa tạo
            Panel headerPanel = new Panel { Dock = DockStyle.Fill };
            //Nạp header vào headerLabel
            headerPanel.Controls.Add(header);
            //Nạp headerLabel vào hàng đầu của tablePanel
            parent.Controls.Add(headerPanel, 0, 0);
        }

        private void CreateSummaryCardsPanel(TableLayoutPanel parent)
        {
            //Tạo panel chứa các card
            cardsFlowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                Padding = new Padding(10)
            };

            //Card titles
            string[] titles = { "Total Investment", "Monthly Income", "Monthly Expenses", "Savings Rate" };

            string savingsRate = GetAverageProgress();
            decimal totalinvestment = GetTotalInvestment();
            decimal monthlyIncome = GetCurrentMonthIncome();
            decimal monthlyExpense = GetCurrentMonthExpense();

            string[] values = {
                UIHelper.CurrencyStringFormat(totalinvestment),
                UIHelper.CurrencyStringFormat(monthlyIncome),
                UIHelper.CurrencyStringFormat(monthlyExpense),
                savingsRate
            };

            Color[] colors = {
                Color.FromArgb(0, 150, 136),
                Color.FromArgb(76, 175, 80),
                Color.FromArgb(244, 67, 54),
                Color.FromArgb(156, 39, 176)
            };

            cardsFlowPanel.Controls.Add(CreateSummaryCard("Total Investment", values[0], colors[0], out laInvest));
            cardsFlowPanel.Controls.Add(CreateSummaryCard("Total Income", values[1], colors[1], out laIncome));
            cardsFlowPanel.Controls.Add(CreateSummaryCard("Total Expenses", values[2], colors[2], out laExpense));
            cardsFlowPanel.Controls.Add(CreateSummaryCard("Average Saving", values[3], colors[3], out laSaving));

            //Nạp FlowCardPanel vào hàng thứ 2 của tablePanel
            parent.Controls.Add(cardsFlowPanel, 0, 1);
        }

        private string GetAverageProgress()
        {
            // Query lấy tiến độ tiết kiệm theo UserId - Dùng NULLIF và ISNULL để tránh lỗi chia cho 0 hoặc dữ liệu trống
            string query = @"
                SELECT ISNULL((SUM(CAST(Saved AS DECIMAL(18,2))) / NULLIF(SUM(CAST(Target AS DECIMAL(18,2))), 0)) * 100, 0) 
                FROM Saving
                WHERE UserId = @userId";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userId", currentUserId);
                    connection.Open();
                    //Phòng execute ra null
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value) return "0.00%";
                    return Math.Round(Convert.ToDecimal(result), 2).ToString() + "%";
                }
            }
            catch (SqlException ex)
            {
                UIHelper.ShowSqlException(ex.Message, "SQL Exception in Dashboard");
                return "0.00%";
            }
            catch (Exception ex)
            {
                UIHelper.ShowSystemException(ex.Message, "System Exception in Dashboard");
                return "0.00%";
            }
        }

        private decimal GetTotalInvestment()
        {
            // Join Transactions với Investments để lấy tổng tiền đầu tư của User - Thêm ISNULL để tránh trả về NULL
            string query = @"
                    SELECT ISNULL(SUM(t.Amount), 0) 
                    FROM Transactions t
                    JOIN Investments i ON t.Id = i.TransactionId 
                    WHERE t.UserId = @userId";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@userId", currentUserId);
                connection.Open();
                //phòng execute ra null
                object result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
            }
        }

        private decimal GetCurrentMonthIncome()
        {
            // Lấy tổng thu nhập trong tháng hiện tại từ bảng Transactions - Thêm ISNULL
            string query = @"
                SELECT ISNULL(SUM(Amount), 0) 
                FROM Transactions
                WHERE UserId = @userId 
                AND Transaction_Type = 'Income'
                AND MONTH(Date) = MONTH(GETDATE())
                AND YEAR(Date) = YEAR(GETDATE())";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@userId", currentUserId);
                connection.Open();
                //Phòng execute ra null
                object result = command.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
            }
        }

        private decimal GetCurrentMonthExpense()
        {
            // Lấy tổng chi tiêu trong tháng hiện tại từ bảng Transactions - Thêm ISNULL
            string query = @"
                SELECT ISNULL(SUM(Amount), 0) 
                FROM Transactions
                WHERE UserId = @userId 
                AND Transaction_Type = 'Expense'
                AND MONTH(Date) = MONTH(GETDATE())
                AND YEAR(Date) = YEAR(GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@userId", currentUserId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return (result == null || result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
            }
        }

        private Panel CreateSummaryCard(String title, string value, Color color, out Label valueLabel)
        {
            //Khởi tạo panel và properties
            Panel card = new Panel
            {
                Size = new Size(220, 120),
                Margin = new Padding(5),
                BackColor = color,
                Padding = new Padding(15),
                Cursor = Cursors.Hand
            };

            //Sự kiện làm tối hóa màu hiện tại khi rê chuột vào
            card.MouseEnter += (s, e) => { card.BackColor = ControlPaint.Dark(color, 0.1f); };
            //Sự kiện trả lại màu khi rê chuột ra
            card.MouseLeave += (s, e) => { card.BackColor = color; };

            //Khởi tạo label và properties
            Label titleLabel = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(15, 15)
            };

            valueLabel = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 45)
            };

            //Nạp các label vào thẻ
            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            return card;
        }

        private void CreateContentArea(TableLayoutPanel parent)
        {
            //Khởi tạo Panel chứa DataGrid và header của nó
            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            //Khởi tạo header
            transactionsHeader = new Label
            {
                Text = "Recent Transactions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 76),
                Location = new Point(20, 20),
                Size = new Size(300, 30),
                AutoSize = true
            };

            //Tạo DataGrid
            CreateTransactionsGrid();
            //Nạp vào Panel
            contentPanel.Controls.Add(transactionsHeader);
            contentPanel.Controls.Add(transactionsGrid);
            //Nạp Panel vào tablePanel
            parent.Controls.Add(contentPanel, 0, 2);
        }

        private void CreateTransactionsGrid()
        {
            //Khởi tạo DataGrid và chỉnh properties
            transactionsGrid = new DataGridView
            {
                //Tính từ góc trên bên trái của phần content
                Location = new Point(20, 60),
                Size = new Size(800, 400),
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 10),
                //Bỏ cột mặc định của giao diện nằm ở ngoài cùng bên trái
                RowHeadersVisible = false,
                //Select nguyên hàng thay vì một cell
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                //Không cho chọn nhiều dòng cùng lúc
                MultiSelect = false,
                //Chỉ cho phép đọc
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                //Đóng đinh bảng vào vùng content chứa nó khiến nó co giãn
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            //Chỉnh properties cho bảng
            transactionsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 51, 76);
            transactionsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            transactionsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            transactionsGrid.ColumnHeadersHeight = 40;
            transactionsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            transactionsGrid.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(33, 150, 243);
            transactionsGrid.RowsDefaultCellStyle.SelectionForeColor = Color.White;

            //Thêm cột cho datagrid
            transactionsGrid.Columns.Add(COL_TYPE, "Transaction Type");
            transactionsGrid.Columns.Add("Amount", "Amount");
            transactionsGrid.Columns.Add("Date", "Date");
            transactionsGrid.Columns.Add("Description", "Description");
            transactionsGrid.Columns["Date"].Width = 250;
            transactionsGrid.Columns["Description"].Width = 400;
            transactionsGrid.Columns[COL_TYPE].Width = 250;
            transactionsGrid.Columns["Amount"].Width = 250;
            //Căn phải text cho tiền
            transactionsGrid.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //Đăng kí sự kiện tô màu chữ
            //Khi mới khởi tạo/Chưa click màu theo Type, khi được chọn -> màu trắng
            transactionsGrid.RowPrePaint += (s, e) =>
            {
                //Dòng hợp lệ và BẢO VỆ: Nếu bảng bị UIHelper xóa cột hoặc user mới chưa có cột thì thoát
                if (e.RowIndex >= 0 && e.RowIndex < transactionsGrid.Rows.Count && transactionsGrid.Columns.Contains(COL_TYPE))
                {
                    var row = transactionsGrid.Rows[e.RowIndex];
                    if (row.Cells[COL_TYPE]?.Value != null)
                    {
                        string type = row.Cells[COL_TYPE].Value.ToString();
                        if (type == "Income")
                        {
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(76, 175, 80);
                            row.DefaultCellStyle.SelectionForeColor = Color.White;
                        }
                        else if (type == "Expense")
                        {
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(244, 67, 54);
                            row.DefaultCellStyle.SelectionForeColor = Color.White;
                        }
                        else if (type == "Investment") // Bổ sung màu cho đầu tư
                        {
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 150, 136);
                            row.DefaultCellStyle.SelectionForeColor = Color.White;
                        }
                    }
                }
            };
        }

        private void LoadTransactionsData()
        {
            try
            {   //Lấy dữ liệu từ CSDL vào data table
                GetUnifiedTransactionData();
                //Nếu không có dữ liệu
                if (transactionsGrid.RowCount == 0)
                {
                    //Dữ liệu rỗng
                    UIHelper.ShowNoDataMessage(transactionsGrid, "No Transactions in the current month.");
                }
            }
            catch (SqlException exSQL)
            {
                //Lấy dữ liệu thất bại
                UIHelper.ShowDatabaseError(transactionsGrid, exSQL.Message);
            }
        }

        private void GetUnifiedTransactionData()
        {
            //Xóa các dòng cũ
            transactionsGrid.Rows.Clear();

            // Query Gộp tất cả dữ liệu từ Transactions sang các bảng con tương ứng bằng LEFT JOIN
            // COALESCE sẽ nhặt giá trị đầu tiên không NULL để hiển thị vào cột Category
            string unifiedQuery = @"
                SELECT 
                    Transaction_Type,
                    Amount,
                    Date,
                    Description
                FROM Transactions
                WHERE UserId = @userId
                  AND MONTH(Date) = MONTH(GETDATE())
                  AND YEAR(Date) = YEAR(GETDATE())";

            //Khởi tạo đối tượng kết nối và bắt đầu kết nối tới csdl
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                //mở
                conn.Open();

                //Khởi tạo đối tượng để command
                using (SqlCommand cmd = new SqlCommand(unifiedQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", currentUserId);

                    //Khởi tạo đối tượng reader = command thực thi đọc
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string type = reader["Transaction_Type"].ToString();
                            decimal amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0;
                            DateTime transDate = reader["Date"] != DBNull.Value ? Convert.ToDateTime(reader["Date"]) : DateTime.MinValue;
                            string desc = reader["Description"].ToString();

                            transactionsGrid.Rows.Add(
                                type,
                                amount,
                                transDate,
                                desc
                            );
                        }
                    }
                }
            }
        }

        public void RefreshSummaryData()
        {
            // Kiểm tra null cho label trước khi cập nhật (phòng hờ)
            if (laInvest != null) laInvest.Text = UIHelper.CurrencyStringFormat(GetTotalInvestment());
            if (laIncome != null) laIncome.Text = UIHelper.CurrencyStringFormat(GetCurrentMonthIncome());
            if (laExpense != null) laExpense.Text = UIHelper.CurrencyStringFormat(GetCurrentMonthExpense());
            if (laSaving != null) laSaving.Text = (GetAverageProgress());
        }
        public void RefreshData()
        {
            LoadTransactionsData();
            RefreshSummaryData();
        }
    }
}