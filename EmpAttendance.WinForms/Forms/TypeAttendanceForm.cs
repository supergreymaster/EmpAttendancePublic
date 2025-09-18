using EmpAttendance.Domain.DTO.TypeAttendance;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmpAttendance.WinForms.Forms
{
    public partial class TypeAttendanceForm : Form
    {
        private readonly HttpClient _http;

        public TypeAttendanceForm(HttpClient http)
        {
            InitializeComponent();
            _http = http;
        }

        private async void TypeAttendanceForm_Load(object sender, EventArgs e)
            => await BuildUiAsync();

        private async Task BuildUiAsync()
        {
            var list = await _http
                .GetFromJsonAsync<List<TypeAttendanceDto>>("api/attendance/typeattendance")
                ?? new();

            // Root-контейнер: прокручиваемая панель с TableLayout
            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(10)
            };
            panel.Controls.Add(table);
            Controls.Add(panel);

            var labelStyle = new Font(Font, FontStyle.Bold);
            // Генерация формы
            foreach (var item in list)
            {

                var lbl = new Label
                {
                    Text = item.Title,
                    AutoSize = true,
                    Font = labelStyle,
                    Margin = new Padding(3, 6, 3, 6)
                };


                var tb = new TextBox
                {
                    Text = item.Code,
                    ReadOnly = true,
                    Margin = new Padding(3, 3, 3, 3)
                };

                if (item.Code == "Р") {
                    tb.Text = "<Рабочии часы>";
                }

                if (!string.IsNullOrWhiteSpace(item.Notes))
                {
                    try
                    {
                        tb.BackColor = ColorTranslator.FromHtml(item.Notes);
                    }
                    catch { /* игнор — оставим стандартный цвет */ }
                }

                table.Controls.Add(lbl); // колонка 0
                table.Controls.Add(tb);  // колонка 1
            }
        }
    }
}
