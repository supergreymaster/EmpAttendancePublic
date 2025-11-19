using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmpAttendance.Auth.Api.Contracts;

namespace EmpAttendance.WinForms.Login
{
    public partial class LoginForm : Form
    {
        //private static readonly HttpClient _http = new HttpClient
        //{
        //    BaseAddress = new Uri("https://localhost:7123/")
        //};

        public LoginForm()
        {
            InitializeComponent();
        }
        private void LLFogotPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        public static class AuthState
        {
            public static string AccessToken { get; set; }
            public static string RefreshToken { get; set; }
        }
        private async void bSendCheck_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new LoginRequest
                {
                    Login = tbLogin.Text.Trim(),
                    Password = tbPassword.Text
                };

                var resp = await AppServices.AuthHttp.PostAsJsonAsync("api/auth/login", dto);

                if (!resp.IsSuccessStatusCode)
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка авторизации: {resp.StatusCode}\n{err}");
                    return;
                }

                var tokens = await resp.Content.ReadFromJsonAsync<LoginResponse>();
                if (tokens == null || string.IsNullOrWhiteSpace(tokens.AccessToken))
                {
                    MessageBox.Show("Сервер вернул пустой токен.");
                    return;
                }

                // Сохраняем токены в памяти приложения (пример)
                AuthState.AccessToken = tokens.AccessToken;
                AuthState.RefreshToken = tokens.RefreshToken;

                AppServices.AuthHttp.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", AuthState.AccessToken);

                var info = JwtHelpers.Parse(tokens.AccessToken);
                AppServices.Auth.Roles = info.roles;
                AppServices.Auth.PrimaryRole = info.roles.FirstOrDefault();

                //MessageBox.Show("Вход выполнен!");
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка соединения с сервером: " + ex.Message);
            }
        }

        private async void bSingUp_Click(object sender, EventArgs e)
        {
            using (var singup = new SingUp())
            {
                var dlg = singup.ShowDialog();
                if (dlg != DialogResult.OK)
                    return;
            }
        }
    }


}





