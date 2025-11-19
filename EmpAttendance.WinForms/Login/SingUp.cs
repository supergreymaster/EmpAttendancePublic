using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmpAttendance.Auth.Api.Contracts;
using System.Net.Http.Json;
using System.Net.Sockets;

namespace EmpAttendance.WinForms.Login
{
    public partial class SingUp : Form
    {
        private static readonly Guid BaseRoles = new Guid("7FD6B0C3-1430-4FBC-9E43-996843C64D48"); // admin

        public SingUp()
        {
            InitializeComponent();
        }

        async private void bSendCheck_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields())return;
            if (tbPassword.Text != tbPasswordConfirm.Text) {
                MessageBox.Show(
                    "Пароли не совпадают",
                    "Неверный пароль",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            } else if (!tbEmail.Text.Contains("@")) {
                MessageBox.Show("Некорректная почта");
                return;
            }

            var check_login = new UserExistsRequest { 
                Email = tbEmail.Text,
                Login = tbLogin.Text,
            };

            try
            {
                var res_check_login = await AppServices.AuthHttp.PostAsJsonAsync("api/auth/user-exists", check_login);

                if (!res_check_login.IsSuccessStatusCode)
                {
                    var body = await res_check_login.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Ошибка проверки пользователя:\n{(int)res_check_login.StatusCode} {res_check_login.ReasonPhrase}\n\n{body}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                var data = await res_check_login.Content.ReadFromJsonAsync<UserExistsResponse>();

                if (data.LoginExists)
                {
                    MessageBox.Show("Такой логин уже занят.");
                    return;
                }
                if (data.EmailExists)
                {
                    MessageBox.Show("Такая почта уже используется.");
                    return;    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к серверу авторизации:\n" + ex.Message);
                return;
            }



            var req = new CreateUserRequest
            {
                Username = tbUsername.Text,
                Email = tbEmail.Text,
                Login = tbLogin.Text,
                Password = tbPassword.Text,
                RoleID = BaseRoles,
                CreateBy = "desktop" 
            };

            try
            {
                var resp = await AppServices.AuthHttp.PostAsJsonAsync("api/auth/create-user", req);

                if (!resp.IsSuccessStatusCode)
                {
                    // читаем текст ошибки с сервера (если он что-то вернул)
                    var body = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Ошибка при создании пользователя:\n" +
                        $"{(int)resp.StatusCode} {resp.ReasonPhrase}\n\n" +
                        $"{body}",
                        "Ошибка сервера",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    "Пользователь успешно создан.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (HttpRequestException ex) when (ex.InnerException is SocketException se)
            {
                MessageBox.Show(
                    "Не удалось подключиться к серверу авторизации.\n" +
                    $"{se.Message}",
                    "Ошибка соединения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Любая другая непредвиденная ошибка
                MessageBox.Show(
                    "Произошла непредвиденная ошибка при создании пользователя.\n\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            this.Close();
        }

        private bool ValidateRequiredFields()
        {
            var required = new (string Name, TextBox Box)[]
            {
        ("Имя пользователя", tbUsername),
        ("Email",            tbEmail),
        ("Логин",            tbLogin),
        ("Пароль",           tbPassword)
            };

            var empty = required
                .Where(f => string.IsNullOrWhiteSpace(f.Box.Text))
                .Select(f => f.Name)
                .ToList();

            if (empty.Any())
            {
                MessageBox.Show(
                    "Не заполнены поля:\n- " + string.Join("\n- ", empty),
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                // Можно подсветить первое пустое поле
                var firstEmpty = required.First(f => string.IsNullOrWhiteSpace(f.Box.Text)).Box;
                firstEmpty.Focus();

                return false;
            }

            return true;
        }
    }
}
