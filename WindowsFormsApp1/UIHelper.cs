using System.Data.SqlClient;
using System.Drawing;
using System.ServiceModel.Configuration;
using System.Windows.Forms;
using System.Globalization;
namespace WindowsFormsApp1
{
    internal class UIHelper
    {
        //Hiển thị tiền format việt nam
        static CultureInfo vietNamCulture;
        //làm việc với con trỏ grid nha
        public static void FormatMainDataGridView(DataGridView grid)
        {
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.GridColor = Color.LightGray;
            grid.BackgroundColor = Color.White;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
        }

        public static void FormatSupportDataGridView(DataGridView grid)
        {
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.GridColor = Color.LightGray;
            grid.BackgroundColor = Color.White;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;

        }

        public static void ShowNoDataMessage(DataGridView grid, string message)
        {
            //Làm trống bảng
            grid.Columns.Clear();
            grid.Rows.Clear();

            //Message dùng để định danh cột, Information là tên cột
            grid.Columns.Add("Message", "Information");
            grid.Columns["Message"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Rows.Add(message);
            grid.Rows[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
            grid.Rows[0].DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Italic);
        }

        public static void ShowDatabaseError(DataGridView grid, string SQLmessage)
        {
            MessageBox.Show($"Error loading transaction data: {SQLmessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            grid.DataSource = null;
            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.Columns.Add("Error", "Error");
            grid.Columns["Error"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Rows.Add($"Error loading data: {SQLmessage}");
            grid.Rows[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Rows[0].DefaultCellStyle.ForeColor = Color.Red;
        }   

        public static void ShowSqlException(string sqlExceptionMessage, string title) {
            MessageBox.Show(sqlExceptionMessage, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowSystemException(string exceptionMessage, string title)
        {
            MessageBox.Show(exceptionMessage, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static string CurrencyStringFormat(decimal amount)
        {
            vietNamCulture = new CultureInfo("vi-VN");

            return amount.ToString("C0", vietNamCulture);
        }

        public static void ShowWarnningMessageBox(string content, string tittle)
        {
            MessageBox.Show(content, tittle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
