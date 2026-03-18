using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp1
{
    public partial class FrmMain : Form
    {   
        //Khai báo ở cấp class thì currentButton sẽ có giá trị là Uninitialized
        private Button currentButton;

        //Khai báo các biến UserControl
        private DashBoard dashBoard;
        private Saving saving;
        private Investment investment;
        private Budget budget;
        private Income income;
        private Expenses expenses;

        public FrmMain()
        {
            InitializeComponent();
            InitializeUserControls();
            MakeFormResponsive();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LoadPage("Dashboard");
            ActiveButton("Dashboard");
        }
        //Desgin các properties của form và khởi tạo sidebar
        private void MakeFormResponsive()
        {
            //Form properties
            this.Text = "Personal Finance Management";
            //Kích thước cơ bản của form "Restore"
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            //Kích thước nhỏ nhất không thể thu nhỏ lại nữa
            this.MinimumSize = new Size(900, 600);
            this.BackColor = Color.White;

            //Panel properties
            //Thanh Sidebar nằm dọc bên trái
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 220;
            panelSidebar.BackColor = Color.FromArgb(41, 41, 61);
            panelSidebar.Padding = new Padding(30);

            panelContent.Dock = DockStyle.Fill;
            panelContent.BackColor = Color.FromArgb(240, 240, 245);
            panelContent.Padding = new Padding(5);

            //Khởi tạo sidebar
            InitializeSidebar();
           
        }

        //Khởi tạo các usercontrol 
        private void InitializeUserControls()
        {
           this.dashBoard = new DashBoard();
           this.saving = new Saving();
           this.investment = new Investment();
           this.budget = new Budget();
           this.income = new Income();  
           this.expenses = new Expenses();
        }

        private void InitializeSidebar()
        {
            //Dọn các UI conponent hiện tại
            panelSidebar.Controls.Clear();

            //Khởi tạo label mới
            Label sidebarTitle = new Label();
            //Label properties
            sidebarTitle.Text = "FINANCE MANAGER";
            sidebarTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            sidebarTitle.ForeColor = Color.FromArgb(180, 180, 200);
            sidebarTitle.Dock = DockStyle.Top;
            sidebarTitle.Height = 50;
            sidebarTitle.TextAlign = ContentAlignment.MiddleLeft;
            sidebarTitle.Padding = new Padding(10, 0, 0, 0);
            //Nạp label vào panel
            panelSidebar.Padding = new Padding(0, 0, 0, 0);
            panelSidebar.Controls.Add(sidebarTitle);

            //Khởi tạo và nạp các button vào sidebar
            InitializeSidebarButton("💰 Expenses", "Expenses");
            InitializeSidebarButton("💵 Income", "Income");
            InitializeSidebarButton("📊 Budget", "Budget");
            InitializeSidebarButton("📈 Investment", "Investment");
            InitializeSidebarButton("🎯 Saving", "Saving");
            InitializeSidebarButton("🏠 Dashboard", "Dashboard");
        }

        private void InitializeSidebarButton(string buttonText, string pageName)
        {   
            //Khởi tạo button mới
            Button btn = new Button();
            //button properties
            btn.Text = buttonText;
            btn.Dock = DockStyle.Top;
            btn.Height = 50;
            //Chuyển button về hình mặt phẳng
            btn.FlatStyle = FlatStyle.Flat;
            //Xóa bỏ border
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(41, 41, 61);
            btn.ForeColor = Color.Gainsboro;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            //Căn text ở giữa theo chiều dọc và lệch về bên trái theo chiều ngang
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(5, 0, 0, 0);
            //Chừa khoảng nhỏ giữa các nút
            btn.Margin = new Padding(0, 1, 0, 1);
            //Chuyển con trỏ thành bàn tay khi rê vào
            btn.Cursor = Cursors.Hand;
            btn.Tag = pageName;

            //ArrowFuntion xử lí sự kiện
            //btnClick += là đăng kí sự kiện
            btn.Click += (s, e) =>
            {
                LoadPage(pageName);
                ActiveButton(pageName);
            };

            //Sự kiện rê chuột vào vùng của button nào thì highlight nhẹ
            btn.Enter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(60, 60, 85);
                btn.ForeColor = Color.White;
            };

            //Sự kiện rê chuột ra khỏi vùng của button thì trả về màu mặc định
            btn.Leave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(41, 41, 61);
                btn.ForeColor = Color.Gainsboro;
            };

            //nạp button vào sidebar
            panelSidebar.Controls.Add(btn);

        }

        private void LoadPage(String pageName)
        {
            UserControl userControl = null;
            switch(pageName)
            {
                case "Dashboard":
                    dashBoard.RefreshData();
                    userControl = dashBoard;
                    break;
                case "Saving":
                    saving.RefreshData();
                    userControl = saving;
                    break;
                case "Investment":
                    investment.RefreshData();
                    userControl = investment;
                    break;
                case "Budget":
                    budget.RefreshData();
                    userControl = budget;
                    break;
                case "Income":
                    income.RefreshData();
                    userControl = income;
                    break;
                case "Expenses":
                    expenses.RefreshData();
                    userControl = expenses;
                    break;
                default:
                    break;
            }

            if(userControl != null)
            {
                LoadControl(userControl);
            }
            else
            {
                MessageBox.Show("System Erroe due to incorrect parameter \"PageName\"", "Wrong parameter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadControl(UserControl userControl)
        {
            panelContent.SuspendLayout();
            panelContent.Controls.Clear();
            panelContent.Dock = DockStyle.Fill;
            panelContent.Controls.Add(userControl);
            panelContent.ResumeLayout();
        }

        private void ActiveButton(string pageName)
        {   
            //Nút khác null thì bỏ highlight đặc về mặc định
            if(currentButton != null)
            {
                currentButton.BackColor = Color.FromArgb(41, 41, 61);
                currentButton.ForeColor = Color.Gainsboro;
                currentButton.Font = new Font(currentButton.Font, FontStyle.Regular);
            }

            //Duyệt qua các control của panelSidebar
            foreach(Control control in panelSidebar.Controls)
            {
                if(control is Button btn && btn.Tag.ToString() == pageName)
                {
                    currentButton = btn;
                    btn.BackColor = Color.FromArgb(0, 150, 136);
                    btn.ForeColor = Color.Wheat;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                    break;
                }
            }
        }

        //Sự kiện thay đổi kích thước thì thay đổi kích cỡ các control linh hoạt
        private void FrmMain_SizeChanged(object sender, EventArgs e)
        {
            UpdateResponsiveLayout();
        }

        private void UpdateResponsiveLayout()
        {
            try
            {
                // Adjust layout based on form width
                if (this.Width < 1000)
                {
                    // Small screen layout
                    ApplySmallScreenLayout();
                }
                else if (this.Width < 1300)
                {
                    // Medium screen layout
                    ApplyMediumScreenLayout();
                }
                else
                {
                    // Large screen layout
                    ApplyLargeScreenLayout();
                }
            }
            catch (Exception ex)
            {
                // Safe fallback for layout errors
                Console.WriteLine($"Layout update error: {ex.Message}");
            }
        }

        private void ApplySmallScreenLayout()
        {
            // Compact sidebar for small screens
            panelSidebar.Width = 180;

            // Smaller fonts
            UpdateSidebarFonts(9);
        }

        private void ApplyMediumScreenLayout()
        {
            // Medium sidebar width
            panelSidebar.Width = 220;

            // Medium fonts
            UpdateSidebarFonts(10);
        }

        private void ApplyLargeScreenLayout()
        {
            // Larger sidebar width
            panelSidebar.Width = 240;

            // Normal fonts
            UpdateSidebarFonts(10);
        }

        private void UpdateSidebarFonts(int fontSize)
        {
            foreach (Control control in panelSidebar.Controls)
            {
                if (control is Button btn)
                {
                    btn.Font = new Font("Segoe UI", fontSize, btn.Font.Style);
                }
                else if (control is Label label)
                {
                    label.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
                }
            }
        }
    }
}
