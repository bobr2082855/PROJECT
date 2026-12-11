using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT
{
    public partial class LoginForm : Form
    {
        public static string CurrentUser = "";

        private bool isAdminStep = false;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if(!isAdminStep)
            {
                if (login.ToUpper() == "ADMIN")
                {
                    isAdminStep = true;
                    txtPassword.Visible = true;
                    labelPasswordHint.Visible = true;
                    txtPassword.Focus();
                    btnLogin.Text = "Подтвердить";
                    txtLogin.Enabled = false;
                }
                else
                {
                    CurrentUser = login;
                    MessageBox.Show($"Здравствуйте, {login}!");
                    Form1 mainForm = new Form1();
                    mainForm.Show();
                    this.Hide();
                }
            }
            else
            {
                if(txtPassword.Text == "1234")
                {
                    MessageBox.Show("Добро пожаловать, Администратор!");
                    CurrentUser = "ADMIN";
                    AdminForm admin = new AdminForm();
                    admin.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
