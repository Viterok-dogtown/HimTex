using System;
using System.Data;
using System.Windows.Forms;
using HimTexApp.Data; 

namespace HimTexApp
{
    public partial class LoginForm : Form
    {
        DbHelper db = new DbHelper();
        public static int CurrentUserId = 0;
        public static string CurrentUserRole = "";

        public LoginForm()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = $"SELECT UserId, RoleId, LastName, FirstName, Surname FROM Users WHERE Login = '{login}'";

            try
            {
                DataTable result = db.GetData(query);

                if (result.Rows.Count > 0)
                {
                    string fio = $"{result.Rows[0]["LastName"]} {result.Rows[0]["FirstName"]} {result.Rows[0]["Surname"]}";
                    CurrentUserId = Convert.ToInt32(result.Rows[0]["UserId"]);
                    int roleId = Convert.ToInt32(result.Rows[0]["RoleId"]);
                    string roleName = "";
                    if (roleId == 1) roleName = "Администратор";
                    else if (roleId == 2) roleName = "Менеджер";
                    else roleName = "Клиент";

                    MessageBox.Show($"Вы вошли как: {roleName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm mainForm = new MainForm(CurrentUserId, roleName, fio);
                    mainForm.Show();
                    this.Hide(); 
                }
                else
                {
                    MessageBox.Show("Пользователь с таким логином не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}