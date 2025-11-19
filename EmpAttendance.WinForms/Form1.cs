using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using System.Xml.Linq;
using EmpAttendance.Domain.DTO.Attendance;
using EmpAttendance.Domain.DTO.Department;
using EmpAttendance.Domain.DTO.Worker;
using EmpAttendance.Domain.Entities;
using EmpAttendance.WinForms.Forms;
using Microsoft.VisualBasic;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.WebRequestMethods;

namespace EmpAttendance.WinForms


{
    public partial class Form1 : Form
    {

        HashSet<DateTime> publicHolidays = new HashSet<DateTime>
{
    new DateTime(2025, 1, 1), // Новый год
    new DateTime(2025, 1, 7), // Рождество
    new DateTime(2025, 2, 23), // День защитника Отечества
    new DateTime(2025, 3, 8), // Международный женский день
    new DateTime(2025, 5, 1), // Праздник весны и труда
    new DateTime(2025, 5, 9), // День Победы
    new DateTime(2025, 6, 12), // День России
    new DateTime(2025, 11, 4), // День народного единства

};
        private readonly HttpClient _httpClient = new HttpClient();
        public Form1()
        {

            InitializeComponent();
            _httpClient.BaseAddress = new Uri("https://localhost:7215/");
            treeViewNavigation.AfterSelect += treeViewNavigation_AfterSelect;
            treeViewNavigation.NodeMouseDoubleClick += treeViewNavigation_DoubleClick;
            dataGridViewAttendance.CellEndEdit += dataGridViewAttendance_CellEndEdit;
            treeViewNavigation.MouseUp += treeViewNavigation_MouseUp;
            // dataGridViewAttendance.CellContentClick += dataGridViewAttendance_CellContentClick;
        }


        private const string COL_TRANSFER = "colTransfer";
        private const string COL_DELETE = "colDelete";

        private void ConfigureAttendanceGrid()
        {
            if (dataGridViewAttendance.Columns["colTransfer"] is null)
                dataGridViewAttendance.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "colTransfer",
                    HeaderText = "Transfer",
                    Text = "✏️",
                    UseColumnTextForButtonValue = true,
                    Width = 80
                });

            if (dataGridViewAttendance.Columns["colDelete"] is null)
                dataGridViewAttendance.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "colDelete",
                    HeaderText = "Delete",
                    Text = "🗑",
                    UseColumnTextForButtonValue = true,
                    Width = 70
                });

            dataGridViewAttendance.CellContentClick += Grid_CellContentClick;



        }

        private async void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = (DataGridView)sender;
            var column = grid.Columns[e.ColumnIndex].Name;
            var row = grid.Rows[e.RowIndex];
            if (row.Tag == null)
            {
                return;
            }
            int workerId = (int)row.Tag;

            if (column == "colTransfer")
            {
                await ShowTransferDialogAsync(workerId, row);
                ReloadAttendanceForDepartment();
            }
            else if (column == "colDelete")
                try
                {
                    WorkerSoftDelete(workerId, e.RowIndex);
                }
                catch (Exception ex)
                {

                }
        }


        private void WorkerSoftDelete(int workerId, int rowIndex)
        {
            try
            {
                var dlg_res = MessageBox.Show("Удалить сотрудника?", "Подтверждение",
                               MessageBoxButtons.YesNo);
                if (dlg_res == DialogResult.Yes)
                {
                    WorkerSoftDeleteAsync(workerId, rowIndex);
                }
            }
            catch (Exception ex) { }
        }
        private async Task WorkerSoftDeleteAsync(int workerId, int rowIndex)
        {

            //
            var resp = await _httpClient.DeleteAsync($"api/worker/{workerId}");
            if (resp.IsSuccessStatusCode)
                dataGridViewAttendance.Rows.RemoveAt(rowIndex);
            else
                MessageBox.Show($"Ошибка: {await resp.Content.ReadAsStringAsync()}");

        }

        private async Task ShowTransferDialogAsync(int workerId, DataGridViewRow row)
        {
            int currentDeptId = (int)treeViewNavigation.SelectedNode.Tag;

            // получаем все департаменты JSON-ом
            var list = await _httpClient
                .GetFromJsonAsync<List<DepartmentResponseDto>>("api/department");

            using var dlg = new TransferWorkerForm(list!, currentDeptId);
            if (dlg.ShowDialog() != DialogResult.OK) return;

            int newDeptId = dlg.SelectedDepartment.Id;
            if (newDeptId == currentDeptId) return;

            var resp = await _httpClient
                .PutAsJsonAsync($"api/worker/{workerId}/department/{newDeptId}", (object?)null);

            if (resp.IsSuccessStatusCode) dataStatus.Items[0].Text = $"Работник перемещён перемещён в другой департамент";
            // row.Cells["DepartmentColumn"].Value = dlg.SelectedDepartment.Title;
            else
                MessageBox.Show($"Ошибка: {await resp.Content.ReadAsStringAsync()}");
        }



        private TreeNode CreateTreeNodeRecursive(DepartmentTreeDto dept)
        {
            var node = new TreeNode(dept.Title)
            {
                Tag = dept.Id
            };

            foreach (var child in dept.Children)
            {
                node.Nodes.Add(CreateTreeNodeRecursive(child));
            }

            return node;
        }
        private async Task LoadDepartmentAsync()
        {
            var tree = await _httpClient.GetFromJsonAsync<List<DepartmentTreeDto>>("api/department/tree");
            treeViewNavigation.Nodes.Clear();
            var main_node = new TreeNode("Главная");
            treeViewNavigation.Nodes.Add(main_node);

            foreach (var dept in tree)
            {

                var node = CreateTreeNodeRecursive(dept);
                main_node.Nodes.Add(node);
            }
        }

        private void treeViewNavigation_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selectedNode = e.Node;

            if (selectedNode != null)
            {
                if (selectedNode.Text == "Главная") { dataStatus.Items[0].Text = $"Выбрано: Главная"; return; }
                int selectedDepartmentId = (int)selectedNode.Tag;
                string selectedDepartmentTitle = selectedNode.Text;
                dataStatus.Items[0].Text = $"Выбрано: {selectedDepartmentTitle} (Id: {selectedDepartmentId})";
            }
        }

        private bool IsHoliday(int day)
        {
            int year = dateTimePicker1.Value.Year;
            int month = dateTimePicker1.Value.Month;
            var currentDate = new DateTime(year, month, day);
            bool isWeekend = (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday);
            bool isPublicHoliday = publicHolidays.Contains(currentDate.Date);

            return isWeekend || isPublicHoliday;
        }





        private async Task LoadAttendanceForDepartment(int departmentId)
        {

            double workHourOnDay = 0;
            double workHourOnHoliday = 0;
            double hourAllDay = 0;

            int diseaseCount = 0;
            int vocationCount = 0;
            int truancyCount = 0;
            int holidayCount = 0;

            int workDayCount = 0;
            int weekendCount = 0;
            int year = dateTimePicker1.Value.Year;
            int month = dateTimePicker1.Value.Month;

            dataGridViewAttendance.Columns.Clear();
            dataGridViewAttendance.Rows.Clear();

            dataGridViewAttendance.Columns.Add("WorkerName", "Имя");
            dataGridViewAttendance.Columns.Add("Position", "Должность");

            var workers = await _httpClient.GetFromJsonAsync<List<WorkerResponseDto>>($"api/worker/by-department?departmentId={departmentId}");

            int rowIndex = 0;

            DateTime selectedDate = dateTimePicker1.Value;
            int daysInMonth = DateTime.DaysInMonth(selectedDate.Year, selectedDate.Month);
            for (int dayIndex = 1; dayIndex <= daysInMonth; dayIndex++)
            {
                dataGridViewAttendance.Columns.Add($"Day{dayIndex}", dayIndex.ToString());
                dataGridViewAttendance.Columns[dayIndex + 1].Width = 30; // Так как первые два столбца не дни
            }
            foreach (var worker in workers)
            {
                dataGridViewAttendance.Rows.Add();


                dataGridViewAttendance.Rows[rowIndex].Cells[0].Value = worker.Name;
                dataGridViewAttendance.Rows[rowIndex].Cells[1].Value = worker.Position ?? ""; // если позиция может быть пустая

                dataGridViewAttendance.Rows[rowIndex].Tag = worker.Id;






                for (int dayIndex = 0; dayIndex < daysInMonth; dayIndex++)
                {
                    dataGridViewAttendance.Rows[rowIndex].Cells[2 + dayIndex].Value = "";
                    dataGridViewAttendance.Rows[rowIndex].Cells[2 + dayIndex].Style.BackColor = Color.White;
                    dataGridViewAttendance.Rows[rowIndex].Cells[2 + dayIndex].Tag = new AttendanceTableCellDto(dayIndex, "", 0, "", -1);
                }


                //for (int day = 1; day <= attendanceRows.DayValues.Count && i == 0; day++)
                //{

                //}


                rowIndex += 1;





            }
            int i = 0;
            foreach (var worker in workers)
            {
                var attendanceRows = await _httpClient.GetFromJsonAsync<AttendanceMonthlyRowDto>($"api/attendance/monthly?year={year}&month={month}&workerId={worker.Id}");

                var row = attendanceRows;


                for (int day = 1; day <= row.DayValues.Count; day++)
                {
                    dataGridViewAttendance.Rows[i].Cells[day + 1].Tag = row.DayValues[day - 1];
                    if (row.DayValues[day - 1].Mark == "Р" || row.DayValues[day - 1].Hours != 0)
                    {

                        dataGridViewAttendance.Rows[i].Cells[day + 1].Value = row.DayValues[day - 1].Hours;

                        var hourWork = row.DayValues[day - 1].Hours;
                        if (IsHoliday(row.DayValues[day - 1].Day))
                        {
                            workHourOnHoliday += hourWork;
                            weekendCount++;
                            dataGridViewAttendance.Rows[i].Cells[day + 1].Style.BackColor = ColorTranslator.FromHtml("#eff5b3");
                        }
                        else
                        {

                            workDayCount++;
                            workHourOnDay += hourWork;
                        }
                        hourAllDay += hourWork;
                        //holidayCount++;

                    }

                    else
                    {
                        var tmp = row.DayValues[day - 1].Mark;
                        dataGridViewAttendance.Rows[i].Cells[day + 1].Value = tmp;
                        dataGridViewAttendance.Rows[i].Cells[day + 1].Style.BackColor = ColorTranslator.FromHtml(row.DayValues[day - 1].ColorHex);
                        switch (tmp)
                        {
                            case "Б":

                                diseaseCount++;
                                break;
                            case "О":
                                vocationCount++;
                                break;
                            case "Н":
                                truancyCount++;
                                break;
                            case "В":
                            case "П":

                                holidayCount++;
                                break;
                        }

                    }



                }
                i += 1;

            }


            tbWorkHourOnDay.Text = workHourOnDay.ToString("0.#");
            tbWorkHourOnHoliday.Text = workHourOnHoliday.ToString("0.#");
            tbHourAllDay.Text = hourAllDay.ToString("0.#");

            tbDisease.Text = diseaseCount.ToString();
            tbVocation.Text = vocationCount.ToString();
            tbTruancy.Text = truancyCount.ToString();
            tbHoliday.Text = holidayCount.ToString();

            tbWorkDay.Text = workDayCount.ToString();
            tbResWork.Text = (workDayCount + weekendCount).ToString();
            tbWeekend.Text = weekendCount.ToString();
            ConfigureAttendanceGrid();
        }

        private void treeViewNavigation_DoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var selectedNode = e.Node;


            if (selectedNode != null)
            {
                if (selectedNode.Text == "Главная") { dataStatus.Items[0].Text = $"Выберите один из депортаментов"; return; }
                int selectedDepartmentId = (int)selectedNode.Tag;
                string selectedDepartmentTitle = selectedNode.Text;

                LoadAttendanceForDepartment(selectedDepartmentId);

            }
        }

        private void ReloadAttendanceForDepartment()
        {


            LoadAttendanceForDepartment((int)treeViewNavigation.SelectedNode.Tag);


        }

        private async Task<int> GetTypeAttendanceIdByCodeAsync(string code)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<int>($"api/attendance/by-code?code={code}");

                if (response != null)
                {
                    var id = response;
                    return id;
                }
                else
                {
                    MessageBox.Show($"Не удалось найти TypeAttendance для кода '{code}'");
                    return -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не существует такого кода обратитесь в справку '{code}'");
                return -1;
            }
        }

        private async void dataGridViewAttendance_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {


            if (e.ColumnIndex == 0 || e.ColumnIndex == 1)
            {
                // Получаем ID пользователя из первого столбца
                int userId = (int)dataGridViewAttendance.Rows[e.RowIndex].Tag;

                // Получаем текущее значение имени пользователя из второго столбца
                string currentName = (string)dataGridViewAttendance.Rows[e.RowIndex].Cells[1].Value;
                var positions = await _httpClient.GetFromJsonAsync<List<PositionDto>>("api/positions");
                var worker = await _httpClient.GetFromJsonAsync<WorkerResponseDtoID>($"api/worker/byid/{userId}");
                using var dlg = new AddChangePositionUsers(positions,
                    worker.Name, worker.Address, worker.EmploymentDate, worker.PositionId);
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    int posId;
                    if (dlg.SelectedPositionId is int readyId)
                        posId = readyId;                                  // используем готовую должность
                    else
                    {
                        // создаём новую должность
                        var dto_pos = new { title = dlg.NewPositionTitle, rateHour = dlg.NewPositionRate };
                        posId = await (await _httpClient.PostAsJsonAsync("api/positions", dto_pos))
                                      .Content.ReadFromJsonAsync<int>();
                    }

                    // создаём работника
                    var workerDto = new
                    {
                        Id = userId,
                        name = dlg.UserName,
                        address = dlg.UserAddress,
                        positionId = posId,
                        departmentId = (int)treeViewNavigation.SelectedNode.Tag,
                        employmentDate = dlg.EmploymentDate
                    };
                    await _httpClient.PutAsJsonAsync("api/worker", workerDto);
                }
                ReloadAttendanceForDepartment();
                return;
            }



            if (e.ColumnIndex < 2)
                return;

            var cell = dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.Tag is not AttendanceTableCellDto cellDto)
                // Добавление
                return;


            string newValue = cell.Value?.ToString() ?? "";

            // Получаем WorkerId
            int workerId = (int)dataGridViewAttendance.Rows[e.RowIndex].Tag;


            bool flag_create = true ? cellDto.AttendanceId == -1 : false;
            // Получаем дату
            int day = cellDto.Day;
            int year = dateTimePicker1.Value.Year;
            int month = dateTimePicker1.Value.Month;
            DateTime dateWork = new DateTime(year, month, day);

            // Разбираем HourWork и TypeAttendanceId
            double hourWork = 0;
            int typeAttendanceId = 1; // по умолчанию "рабочий день"


            if (newValue == null || newValue == "")
            {
                dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "";
                dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.White;
                dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag = new AttendanceTableCellDto(day, "", 0, "", -1);
                var dto2 = new AttendanceCreateDto(workerId, dateWork, hourWork, typeAttendanceId);
                DeleteSelectedAttendanceCell(dto2);
                return;
            }
            if (double.TryParse(newValue, out double parsedHours))
            {
                hourWork = parsedHours;
                if (hourWork > 24)
                {
                    MessageBox.Show($"В сутках 24 часа)");
                    dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = "";
                    dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.White;
                    dataGridViewAttendance.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag = new AttendanceTableCellDto(day, "", 0, "", -1);
                    var dto2 = new AttendanceCreateDto(workerId, dateWork, hourWork, typeAttendanceId);
                    DeleteSelectedAttendanceCell(dto2);
                    return;
                }
                typeAttendanceId = await GetTypeAttendanceIdByCodeAsync("Р");
            }
            else
            {
                hourWork = 0;
                typeAttendanceId = await GetTypeAttendanceIdByCodeAsync(newValue);

            }
            if (typeAttendanceId == -1)
            {
                ReloadAttendanceForDepartment();
                return;
            }


            // Собираем DTO
            var dto = new AttendanceCreateDto(workerId, dateWork, hourWork, typeAttendanceId);

            try
            {
                if (!flag_create)
                {
                    // Обновляем существующую запись
                    var response = await _httpClient.PutAsJsonAsync($"api/attendance", dto);

                    if (response.IsSuccessStatusCode)
                    {
                        //cell.Style.BackColor = Color.LightGreen;
                    }
                    else
                    {

                        MessageBox.Show($"Ошибка обновления: {response.StatusCode}");
                    }
                }
                else
                {
                    CreateAttendanceAsync(dto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
            ReloadAttendanceForDepartment();
        }

        private async Task<int?> CreateAttendanceAsync(AttendanceCreateDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/attendance/create", dto);
                return null;
                //if (response.IsSuccessStatusCode)
                //{
                //    var attendanceResponse = await response.Content.ReadFromJsonAsync<AttendanceResponseDto>();
                //    return attendanceResponse?.Id;
                //}
                //else
                //{
                //    MessageBox.Show($"Ошибка создания записи посещаемости: {response.StatusCode}");
                //    return null;
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании записи посещаемости: {ex.Message}");
                return null;
            }

        }

        private async void DeleteSelectedAttendanceCell(AttendanceCreateDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/attendance/delete", dto);

                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении записи посещаемости: {ex.Message}");
                return;
            }

        }

        private async Task<int?> CreateDepartmentAsync(string title, int? parentDepartmentId)
        {
            try
            {
                var dto = new DepartmentCreateDto(title, null);

                // 1. Создаём департамент
                var response = await _httpClient.PostAsJsonAsync("api/department", dto);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Ошибка создания департамента: {response.StatusCode}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                var newDepartmentId = await response.Content.ReadFromJsonAsync<int>();

                // 2. Если есть родитель (не "Главная") → создаём связь
                if (parentDepartmentId.HasValue)
                {
                    var linkDto = new DepartmentLinkCreateDto(newDepartmentId, parentDepartmentId.Value);

                    var linkResponse = await _httpClient.PostAsJsonAsync("api/department/departmentLinks", linkDto);

                    if (!linkResponse.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"Ошибка создания связи в DepartmentLinks: {linkResponse.StatusCode}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                }

                MessageBox.Show($"Департамент успешно создан (ID = {newDepartmentId})", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return newDepartmentId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании департамента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private async void add_dir_Click(object sender, EventArgs e)
        {
            string title = Interaction.InputBox("Введите название нового департамента:", "Добавление департамента", "");

            if (!string.IsNullOrWhiteSpace(title))
            {
                TreeNode selectedNode = treeViewNavigation.SelectedNode;
                int? parentDepartmentId = null;

                if (selectedNode != null && selectedNode.Text != "Главная")
                {
                    parentDepartmentId = (int)selectedNode.Tag;
                }

                await CreateDepartmentAsync(title, parentDepartmentId);

                // После добавления можно обновить дерево:
                await LoadDepartmentAsync();
            }


            // Определяем родителя

        }

        private void tbWorkDay_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDepartmentAsync();
            //LoadAttendanceGridAsync();

        }

        private async void DeleteDepartmentAsync(int id)
        {
            var response = await _httpClient.PostAsJsonAsync("api/department/delete", id);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Департамент успешно удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка удаления департамента: {errorMessage}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private async void bDelDir_Click(object sender, EventArgs e)
        {
            // Проверяем, выбран ли департамент в TreeView
            TreeNode selectedNode = treeViewNavigation.SelectedNode;

            if (selectedNode == null || selectedNode.Tag == null)
            {
                MessageBox.Show("Пожалуйста, выберите департамент для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int departmentId = (int)selectedNode.Tag;

            // Предупреждающее всплывающее окно
            var confirm = MessageBox.Show($"Вы действительно хотите удалить департамент \"{selectedNode.Text}\"?\n\n" +
                "Если у него есть поддепартаменты или сотрудники, он не будет удалён.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return; // пользователь отменил
            }

            // Отправляем запрос на удаление
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/department/delete", departmentId);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Департамент успешно удалён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // После удаления — перезагружаем дерево департаментов
                    await LoadDepartmentAsync();
                }
                else
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();

                    MessageBox.Show($"Ошибка удаления департамента:\n{errorMessage}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении департамента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeViewNavigation_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                TreeNode clickedNode = treeViewNavigation.GetNodeAt(e.X, e.Y);
                if (clickedNode != null)
                {
                    treeViewNavigation.SelectedNode = clickedNode;

                    // Показываем ContextMenu
                    contextMenuDepartments.Show(treeViewNavigation, e.Location);
                }
            }
        }

        private async void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = treeViewNavigation.SelectedNode;

            if (selectedNode == null || selectedNode.Tag == null)
            {
                MessageBox.Show("Пожалуйста, выберите департамент для переименования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int departmentId = (int)selectedNode.Tag;

            // Показываем InputBox
            string newTitle = Interaction.InputBox($"Введите новое название для департамента \"{selectedNode.Text}\":", "Переименование департамента", selectedNode.Text);

            if (string.IsNullOrWhiteSpace(newTitle))
            {
                // Пользователь отменил или ввёл пустое — ничего не делаем
                return;
            }

            // Отправляем запрос на изменение
            try
            {
                var dto = new DepartmentUpdateDto(departmentId, newTitle, null);

                var response = await _httpClient.PutAsJsonAsync("api/department/edit", dto);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Название департамента успешно обновлено.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем название в TreeView
                    selectedNode.Text = newTitle;
                }
                else
                {
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Ошибка при переименовании департамента:\n{errorMessage}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переименовании департамента: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void AddWorkerAsync()
        {

            var positions = await _httpClient.GetFromJsonAsync<List<PositionDto>>("api/positions");

            /* ---------- добавление ---------- */
            using var dlg = new AddChangePositionUsers(positions);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                int posId;
                if (dlg.SelectedPositionId is int readyId)
                    posId = readyId; // используем готовую должность
                else
                {
                    var dto = new { title = dlg.NewPositionTitle, rateHour = dlg.NewPositionRate };
                    posId = await (await _httpClient.PostAsJsonAsync("api/positions", dto))
                                  .Content.ReadFromJsonAsync<int>();
                }

                var workerDto = new
                {
                    name = dlg.UserName,
                    address = dlg.UserAddress,
                    positionId = posId,
                    departmentId = (int)treeViewNavigation.SelectedNode.Tag,
                    employmentDate = dlg.EmploymentDate
                };
                await _httpClient.PostAsJsonAsync("api/worker", workerDto);
                ReloadAttendanceForDepartment();
            }

        }

        private void add_worker_Click(object sender, EventArgs e)
        {
            if (treeViewNavigation.SelectedNode == null || treeViewNavigation.SelectedNode.Text == "Главная") { MessageBox.Show($"Выберите департамент"); return; }
            AddWorkerAsync();
        }

        private void typeAttendanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new TypeAttendanceForm(_httpClient);
            dlg.ShowDialog();
        }
    }

}




