using EmpAttendance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmpAttendance.WinForms
{

    public record PositionDto(int Id, string Title, decimal RateHour);
    public partial class AddChangePositionUsers : Form
    {

        public string UserName => tbName.Text.Trim();
        public string? UserAddress => string.IsNullOrWhiteSpace(tbAddress.Text) ? null : tbAddress.Text.Trim();
        public DateTime EmploymentDate => dtEmployment.Value.Date;

        public int? SelectedPositionId { get; private set; }   // если выбрана готовая должность
        public string? NewPositionTitle { get; private set; }   // если введена новая
        public decimal? NewPositionRate { get; private set; }

        private readonly List<PositionDto> _positions;
        public AddChangePositionUsers(IEnumerable<PositionDto> positions)
        {
            _positions = positions.ToList();
            InitializeComponent();
            BindEvents();
            FillPositions();
        }

        // Для Редактирование
        public AddChangePositionUsers(IEnumerable<PositionDto> positions,
                                     string name,
                                     string? address,
                                     DateTime employmentDate,
                                     int? positionId,
                                     string? customPosTitle = null,
                                     decimal? customRate = null)
           : this(positions)
        {
            tbName.Text = name;
            tbAddress.Text = address;
            dtEmployment.Value = employmentDate;

            if (positionId is not null)
                cbPos.SelectedValue = positionId;
            else
            {
                cbPos.Text = customPosTitle ?? "";
                tbRate.Text = customRate?.ToString("0.##") ?? "";
                tbRate.ReadOnly = false;
            }
        }
        private void BindEvents()
        {
            cbPos.TextChanged += cbPos_TextChanged;
            btnOK.Click += btnOK_Click;
        }
        private void FillPositions()
        {
            cbPos.DataSource = _positions;
            cbPos.DisplayMember = nameof(PositionDto.Title);
            cbPos.ValueMember = nameof(PositionDto.Id);
            cbPos.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cbPos.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        /* TextChanged проверяем, новая ли должность */
        private void cbPos_TextChanged(object? sender, EventArgs e)
        {
            bool isCustom = _positions.All(p =>
                !p.Title.Equals(cbPos.Text, StringComparison.OrdinalIgnoreCase));

            tbRate.ReadOnly = !isCustom;

            if (!isCustom)
            {
                var pos = _positions.First(p =>
                    p.Title.Equals(cbPos.Text, StringComparison.OrdinalIgnoreCase));
                tbRate.Text = pos.RateHour.ToString("0.##");
            }
            else
                tbRate.Clear();
        }

        /* кнопка ОК */
        private void btnOK_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbAddress.Text))
            {
                MessageBox.Show("Поле «Имя» и Адресс обязательно.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;   // не закрывать форму
                return;
            }

            var ready = _positions.FirstOrDefault(p =>
                p.Title.Equals(cbPos.Text, StringComparison.OrdinalIgnoreCase));

            if (ready is not null)                     // выбрана существующая
            {
                SelectedPositionId = ready.Id;
            }
            else                                       // введена новая
            {
                if (!decimal.TryParse(tbRate.Text, out var rate) || rate <= 0)
                {
                    MessageBox.Show("Введите корректную ставку новой должности.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                NewPositionTitle = cbPos.Text.Trim();
                NewPositionRate = rate;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
