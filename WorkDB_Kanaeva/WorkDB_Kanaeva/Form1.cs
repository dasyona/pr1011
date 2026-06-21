using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace WorkDB_Kanaeva
{
    public partial class Authorization_frm : Form
    {
        private const string _connectionString = @"Data Source=LAPTOP-I81JKE9J\SQLEXPRESS01;initial Catalog=SecurityDB_kanaeva;integrated Security=True";
        private DataTable table = new DataTable();

        public Authorization_frm()
        {
            InitializeComponent();
        }

        private void Authorization_frm_Load(object sender, EventArgs e)
        {
            TableUsers();
        }

        private void TableUsers()
        {
            string query = "SELECT [Id],[Login],[Password],[Count],[Date],[Active],[Role] FROM [dbo].[User_tbl]";
            try
            {
                table.Clear();
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        connection.Open();
                        adapter.Fill(table);
                    }
                }
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

       
        private void Register_btn_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(Log_Txt1.Text))
            {
                MessageBox.Show("Введите логин!");

                return;
            }

      
            if (string.IsNullOrWhiteSpace(Pass_Txt1.Text))
            {
                MessageBox.Show("Введите пароль!");
 
                return;
            }

            if (string.IsNullOrWhiteSpace(Confirm_Txt.Text))
            {
                MessageBox.Show("Подтвердите пароль!");

                return;
            }

            if (Pass_Txt1.Text != Confirm_Txt.Text)
            {
                MessageBox.Show("Пароли не совпадают!");
                Pass_Txt.Clear();
                Confirm_Txt.Clear();
                Pass_Txt.Focus();
                return;
            }

       
            AddUser(Log_Txt1.Text, Pass_Txt1.Text);
        }


        private void AddUser(string login, string password)
        {
            string checkQuery = "SELECT COUNT(*) FROM dbo.User_tbl WHERE Login = @login";

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                  
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@login", login);
                        int userCount = (int)checkCommand.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show($"Пользователь с логином '{login}' уже существует!");
                            Log_Txt1.Clear();
                     
                            return;
                        }
                    }

                   
                    string insertQuery = @"INSERT INTO dbo.User_tbl (Login, Password, Count, Date, Active, Role) 
                                  VALUES (@login, @password, 0, GETDATE(), 1, 'user')";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@login", login);
                        insertCommand.Parameters.AddWithValue("@password", password);

                        int rowsAffected = insertCommand.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Пользователь '{login}' успешно зарегистрирован!");

                       
                            Log_Txt1.Clear();
                            Pass_Txt1.Clear();
                            Confirm_Txt.Clear();

                         
                            TableUsers();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось добавить пользователя!");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
