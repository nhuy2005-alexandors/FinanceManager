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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both password and username", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = AppData.ConnectionString;
            //username và password là cột trong csdl, @Username và @Password là placeholder chờ nạp giá trị vào
            string query = "SELECT UserId, Username FROM Login where Username=@Username AND Password=@Password";

            try
            {
                //Tạo đối tượng kết nối và thử kết nối tới CSDL
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    //Tạo đối tượng command
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        //Nạp username và password từ input vào placeholder
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        SqlDataReader reader = command.ExecuteReader();
                        if(reader.Read())
                        {
                            this.Hide();
                            UserSession.UserId = Convert.ToInt32(reader["UserId"]);
                            UserSession.UserName = reader["Username"].ToString();
                            Form FrmMain = new FrmMain();
                            FrmMain.Show();
                        }
                        else
                        {
                            MessageBox.Show("Username or password wrong, please try again", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassWord.Clear();
                            txtUserName.Clear();
                            txtUserName.Focus();
                        }
                    }
                }
            }
            catch (SqlException exSQL)
            {
                MessageBox.Show($"SQL Error: {exSQL.Message}\n ErrorNumber: {exSQL.Number}", "DataBase Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đóng toàn bộ Application khi FrmLogin bị đóng bởi người dùng
        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(CloseReason.UserClosing == e.CloseReason)
            {
                Application.Exit();
            }
        }

        // Đóng toàn bộ application khi nhấn exit
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


    }
}
