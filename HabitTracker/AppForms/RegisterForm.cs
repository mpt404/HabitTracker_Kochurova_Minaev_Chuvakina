using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HabitTracker.DadaBaze;
using HabitTracker.Models;

namespace HabitTracker.AppForms
{
    public partial class RegisterForm : Form
    {
        private DataBaseHelper db = new DataBaseHelper();
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = txtConfirm.Text.Trim();

            // Проверка все ли поля заполнены
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // логин не короче 3 символов
            if (username.Length < 3)
            {
                MessageBox.Show("Логин должен быть не короче 3 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Clear();
                txtUsername.Focus();
                return;
            }

            // пароль не короче 4 символов
            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не короче 4 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtConfirm.Clear();
                txtPassword.Focus();
                return;
            }

            // пароли совпадают
            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtConfirm.Clear();
                txtPassword.Focus();
                return;
            }

            // Регистрация
            bool success = db.RegisterUser(username, password);

            if (success)
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь войдите в систему.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();
                txtUsername.Focus();
            }
        }

        //enter в любом поле -> регистрация
        private void buttonCanel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnRegister.PerformClick();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnRegister.PerformClick();
        }

        private void txtConfirm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnRegister.PerformClick();
        }
    }
    
}
