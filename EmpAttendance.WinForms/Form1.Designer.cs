namespace EmpAttendance.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            treeViewNavigation = new TreeView();
            dataGridViewAttendance = new DataGridView();
            tbWorkDay = new TextBox();
            panelSitebar = new Panel();
            panelSitebarButton = new Panel();
            add_worker = new Button();
            dateTimePicker1 = new DateTimePicker();
            bDelDir = new Button();
            bAddDir = new Button();
            gbWorkDays = new GroupBox();
            panelWorkDay = new Panel();
            label1 = new Label();
            panelWeekend = new Panel();
            tbWeekend = new TextBox();
            label2 = new Label();
            panelResultWork = new Panel();
            tbResWork = new TextBox();
            label3 = new Label();
            gbNoWorkDays = new GroupBox();
            panelDisease = new Panel();
            tbDisease = new TextBox();
            label5 = new Label();
            panelVocation = new Panel();
            tbVocation = new TextBox();
            label4 = new Label();
            panelTruancy = new Panel();
            tbTruancy = new TextBox();
            label7 = new Label();
            panelHoliday = new Panel();
            tbHoliday = new TextBox();
            label6 = new Label();
            panelWork = new Panel();
            gbWorkHours = new GroupBox();
            panelWorkHourOnDay = new Panel();
            tbWorkHourOnDay = new TextBox();
            label10 = new Label();
            panelWorkHourOnHoliday = new Panel();
            tbWorkHourOnHoliday = new TextBox();
            label9 = new Label();
            panelHourAllDay = new Panel();
            tbHourAllDay = new TextBox();
            label8 = new Label();
            dataStatus = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            helpToolStripMenuItem = new ToolStripMenuItem();
            typeAttendanceToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttendance).BeginInit();
            panelSitebar.SuspendLayout();
            panelSitebarButton.SuspendLayout();
            gbWorkDays.SuspendLayout();
            panelWorkDay.SuspendLayout();
            panelWeekend.SuspendLayout();
            panelResultWork.SuspendLayout();
            gbNoWorkDays.SuspendLayout();
            panelDisease.SuspendLayout();
            panelVocation.SuspendLayout();
            panelTruancy.SuspendLayout();
            panelHoliday.SuspendLayout();
            panelWork.SuspendLayout();
            gbWorkHours.SuspendLayout();
            panelWorkHourOnDay.SuspendLayout();
            panelWorkHourOnHoliday.SuspendLayout();
            panelHourAllDay.SuspendLayout();
            dataStatus.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // treeViewNavigation
            // 
            treeViewNavigation.Dock = DockStyle.Fill;
            treeViewNavigation.Location = new Point(0, 0);
            treeViewNavigation.Name = "treeViewNavigation";
            treeViewNavigation.Size = new Size(309, 423);
            treeViewNavigation.TabIndex = 0;
            // 
            // dataGridViewAttendance
            // 
            dataGridViewAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAttendance.Location = new Point(327, 37);
            dataGridViewAttendance.Name = "dataGridViewAttendance";
            dataGridViewAttendance.Size = new Size(898, 422);
            dataGridViewAttendance.TabIndex = 1;
            // 
            // tbWorkDay
            // 
            tbWorkDay.Dock = DockStyle.Right;
            tbWorkDay.Location = new Point(180, 0);
            tbWorkDay.Name = "tbWorkDay";
            tbWorkDay.Size = new Size(92, 23);
            tbWorkDay.TabIndex = 2;
            tbWorkDay.TextChanged += tbWorkDay_TextChanged;
            // 
            // panelSitebar
            // 
            panelSitebar.Controls.Add(panelSitebarButton);
            panelSitebar.Controls.Add(treeViewNavigation);
            panelSitebar.Location = new Point(12, 37);
            panelSitebar.Name = "panelSitebar";
            panelSitebar.Size = new Size(309, 423);
            panelSitebar.TabIndex = 5;
            // 
            // panelSitebarButton
            // 
            panelSitebarButton.Controls.Add(add_worker);
            panelSitebarButton.Controls.Add(dateTimePicker1);
            panelSitebarButton.Controls.Add(bDelDir);
            panelSitebarButton.Controls.Add(bAddDir);
            panelSitebarButton.Dock = DockStyle.Bottom;
            panelSitebarButton.Location = new Point(0, 380);
            panelSitebarButton.Name = "panelSitebarButton";
            panelSitebarButton.Size = new Size(309, 43);
            panelSitebarButton.TabIndex = 2;
            // 
            // add_worker
            // 
            add_worker.Dock = DockStyle.Bottom;
            add_worker.Location = new Point(150, 20);
            add_worker.Name = "add_worker";
            add_worker.Size = new Size(159, 23);
            add_worker.TabIndex = 4;
            add_worker.Text = "Добавить работника";
            add_worker.UseVisualStyleBackColor = true;
            add_worker.Click += add_worker_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Dock = DockStyle.Fill;
            dateTimePicker1.Location = new Point(150, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(159, 23);
            dateTimePicker1.TabIndex = 3;
            // 
            // bDelDir
            // 
            bDelDir.Dock = DockStyle.Left;
            bDelDir.Location = new Point(75, 0);
            bDelDir.Name = "bDelDir";
            bDelDir.Size = new Size(75, 43);
            bDelDir.TabIndex = 2;
            bDelDir.Text = "Удалить";
            bDelDir.UseVisualStyleBackColor = true;
            bDelDir.Click += bDelDir_Click;
            // 
            // bAddDir
            // 
            bAddDir.Dock = DockStyle.Left;
            bAddDir.Location = new Point(0, 0);
            bAddDir.Name = "bAddDir";
            bAddDir.Size = new Size(75, 43);
            bAddDir.TabIndex = 1;
            bAddDir.Text = "Добавить";
            bAddDir.UseVisualStyleBackColor = true;
            bAddDir.Click += add_dir_Click;
            // 
            // gbWorkDays
            // 
            gbWorkDays.Controls.Add(panelWorkDay);
            gbWorkDays.Controls.Add(panelWeekend);
            gbWorkDays.Controls.Add(panelResultWork);
            gbWorkDays.Dock = DockStyle.Left;
            gbWorkDays.Location = new Point(0, 0);
            gbWorkDays.Name = "gbWorkDays";
            gbWorkDays.Padding = new Padding(10, 60, 10, 10);
            gbWorkDays.Size = new Size(292, 155);
            gbWorkDays.TabIndex = 6;
            gbWorkDays.TabStop = false;
            gbWorkDays.Text = "Рабочие дни";
            // 
            // panelWorkDay
            // 
            panelWorkDay.Controls.Add(tbWorkDay);
            panelWorkDay.Controls.Add(label1);
            panelWorkDay.Dock = DockStyle.Bottom;
            panelWorkDay.Location = new Point(10, 34);
            panelWorkDay.Name = "panelWorkDay";
            panelWorkDay.Size = new Size(272, 40);
            panelWorkDay.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 3;
            label1.Text = "Рабочие дни:";
            // 
            // panelWeekend
            // 
            panelWeekend.Controls.Add(tbWeekend);
            panelWeekend.Controls.Add(label2);
            panelWeekend.Dock = DockStyle.Bottom;
            panelWeekend.Location = new Point(10, 74);
            panelWeekend.Name = "panelWeekend";
            panelWeekend.Size = new Size(272, 35);
            panelWeekend.TabIndex = 10;
            // 
            // tbWeekend
            // 
            tbWeekend.Dock = DockStyle.Right;
            tbWeekend.Location = new Point(180, 0);
            tbWeekend.Name = "tbWeekend";
            tbWeekend.Size = new Size(92, 23);
            tbWeekend.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Left;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 3;
            label2.Text = "Выходные дни:";
            // 
            // panelResultWork
            // 
            panelResultWork.Controls.Add(tbResWork);
            panelResultWork.Controls.Add(label3);
            panelResultWork.Dock = DockStyle.Bottom;
            panelResultWork.Location = new Point(10, 109);
            panelResultWork.Name = "panelResultWork";
            panelResultWork.Size = new Size(272, 36);
            panelResultWork.TabIndex = 11;
            // 
            // tbResWork
            // 
            tbResWork.Dock = DockStyle.Right;
            tbResWork.Location = new Point(180, 0);
            tbResWork.Name = "tbResWork";
            tbResWork.Size = new Size(92, 23);
            tbResWork.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Left;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 3;
            label3.Text = "Итого дней:";
            // 
            // gbNoWorkDays
            // 
            gbNoWorkDays.Controls.Add(panelDisease);
            gbNoWorkDays.Controls.Add(panelVocation);
            gbNoWorkDays.Controls.Add(panelTruancy);
            gbNoWorkDays.Controls.Add(panelHoliday);
            gbNoWorkDays.Dock = DockStyle.Left;
            gbNoWorkDays.Location = new Point(292, 0);
            gbNoWorkDays.Name = "gbNoWorkDays";
            gbNoWorkDays.Size = new Size(355, 155);
            gbNoWorkDays.TabIndex = 7;
            gbNoWorkDays.TabStop = false;
            gbNoWorkDays.Text = "Отсутствие на работе";
            // 
            // panelDisease
            // 
            panelDisease.Controls.Add(tbDisease);
            panelDisease.Controls.Add(label5);
            panelDisease.Dock = DockStyle.Bottom;
            panelDisease.Location = new Point(3, 22);
            panelDisease.Name = "panelDisease";
            panelDisease.Size = new Size(349, 32);
            panelDisease.TabIndex = 11;
            // 
            // tbDisease
            // 
            tbDisease.Dock = DockStyle.Right;
            tbDisease.Location = new Point(251, 0);
            tbDisease.Name = "tbDisease";
            tbDisease.Size = new Size(98, 23);
            tbDisease.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Left;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 3;
            label5.Text = "Болезни: ";
            // 
            // panelVocation
            // 
            panelVocation.Controls.Add(tbVocation);
            panelVocation.Controls.Add(label4);
            panelVocation.Dock = DockStyle.Bottom;
            panelVocation.Location = new Point(3, 54);
            panelVocation.Name = "panelVocation";
            panelVocation.Size = new Size(349, 32);
            panelVocation.TabIndex = 10;
            // 
            // tbVocation
            // 
            tbVocation.Dock = DockStyle.Right;
            tbVocation.Location = new Point(251, 0);
            tbVocation.Name = "tbVocation";
            tbVocation.Size = new Size(98, 23);
            tbVocation.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Left;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(59, 20);
            label4.TabIndex = 3;
            label4.Text = "Отпуск:";
            // 
            // panelTruancy
            // 
            panelTruancy.Controls.Add(tbTruancy);
            panelTruancy.Controls.Add(label7);
            panelTruancy.Dock = DockStyle.Bottom;
            panelTruancy.Location = new Point(3, 86);
            panelTruancy.Name = "panelTruancy";
            panelTruancy.Size = new Size(349, 35);
            panelTruancy.TabIndex = 13;
            // 
            // tbTruancy
            // 
            tbTruancy.Dock = DockStyle.Right;
            tbTruancy.Location = new Point(251, 0);
            tbTruancy.Name = "tbTruancy";
            tbTruancy.Size = new Size(98, 23);
            tbTruancy.TabIndex = 2;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Left;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 3;
            label7.Text = "Прогул: ";
            // 
            // panelHoliday
            // 
            panelHoliday.Controls.Add(tbHoliday);
            panelHoliday.Controls.Add(label6);
            panelHoliday.Dock = DockStyle.Bottom;
            panelHoliday.Location = new Point(3, 121);
            panelHoliday.Name = "panelHoliday";
            panelHoliday.Size = new Size(349, 31);
            panelHoliday.TabIndex = 12;
            // 
            // tbHoliday
            // 
            tbHoliday.Dock = DockStyle.Right;
            tbHoliday.Location = new Point(251, 0);
            tbHoliday.Name = "tbHoliday";
            tbHoliday.Size = new Size(98, 23);
            tbHoliday.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Left;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(145, 20);
            label6.TabIndex = 3;
            label6.Text = "Выходные и празд.:";
            // 
            // panelWork
            // 
            panelWork.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelWork.Controls.Add(gbWorkHours);
            panelWork.Controls.Add(gbNoWorkDays);
            panelWork.Controls.Add(gbWorkDays);
            panelWork.Location = new Point(327, 465);
            panelWork.Name = "panelWork";
            panelWork.Size = new Size(898, 155);
            panelWork.TabIndex = 8;
            // 
            // gbWorkHours
            // 
            gbWorkHours.Controls.Add(panelWorkHourOnDay);
            gbWorkHours.Controls.Add(panelWorkHourOnHoliday);
            gbWorkHours.Controls.Add(panelHourAllDay);
            gbWorkHours.Dock = DockStyle.Right;
            gbWorkHours.Location = new Point(656, 0);
            gbWorkHours.Name = "gbWorkHours";
            gbWorkHours.Size = new Size(242, 155);
            gbWorkHours.TabIndex = 9;
            gbWorkHours.TabStop = false;
            gbWorkHours.Text = "Отработанные часы";
            // 
            // panelWorkHourOnDay
            // 
            panelWorkHourOnDay.Controls.Add(tbWorkHourOnDay);
            panelWorkHourOnDay.Controls.Add(label10);
            panelWorkHourOnDay.Dock = DockStyle.Bottom;
            panelWorkHourOnDay.Location = new Point(3, 54);
            panelWorkHourOnDay.Name = "panelWorkHourOnDay";
            panelWorkHourOnDay.Size = new Size(236, 34);
            panelWorkHourOnDay.TabIndex = 14;
            // 
            // tbWorkHourOnDay
            // 
            tbWorkHourOnDay.Dock = DockStyle.Right;
            tbWorkHourOnDay.Location = new Point(138, 0);
            tbWorkHourOnDay.Name = "tbWorkHourOnDay";
            tbWorkHourOnDay.Size = new Size(98, 23);
            tbWorkHourOnDay.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Left;
            label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.Location = new Point(0, 0);
            label10.Name = "label10";
            label10.Size = new Size(114, 20);
            label10.TabIndex = 3;
            label10.Text = "в рабочие дни:";
            // 
            // panelWorkHourOnHoliday
            // 
            panelWorkHourOnHoliday.Controls.Add(tbWorkHourOnHoliday);
            panelWorkHourOnHoliday.Controls.Add(label9);
            panelWorkHourOnHoliday.Dock = DockStyle.Bottom;
            panelWorkHourOnHoliday.Location = new Point(3, 88);
            panelWorkHourOnHoliday.Name = "panelWorkHourOnHoliday";
            panelWorkHourOnHoliday.Size = new Size(236, 32);
            panelWorkHourOnHoliday.TabIndex = 13;
            // 
            // tbWorkHourOnHoliday
            // 
            tbWorkHourOnHoliday.Dock = DockStyle.Right;
            tbWorkHourOnHoliday.Location = new Point(138, 0);
            tbWorkHourOnHoliday.Name = "tbWorkHourOnHoliday";
            tbWorkHourOnHoliday.Size = new Size(98, 23);
            tbWorkHourOnHoliday.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Left;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(125, 20);
            label9.TabIndex = 3;
            label9.Text = "в выходные дни:";
            // 
            // panelHourAllDay
            // 
            panelHourAllDay.Controls.Add(tbHourAllDay);
            panelHourAllDay.Controls.Add(label8);
            panelHourAllDay.Dock = DockStyle.Bottom;
            panelHourAllDay.Location = new Point(3, 120);
            panelHourAllDay.Name = "panelHourAllDay";
            panelHourAllDay.Size = new Size(236, 32);
            panelHourAllDay.TabIndex = 12;
            // 
            // tbHourAllDay
            // 
            tbHourAllDay.Dock = DockStyle.Right;
            tbHourAllDay.Location = new Point(138, 0);
            tbHourAllDay.Name = "tbHourAllDay";
            tbHourAllDay.Size = new Size(98, 23);
            tbHourAllDay.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Left;
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(51, 20);
            label8.TabIndex = 3;
            label8.Text = "Всего:";
            // 
            // dataStatus
            // 
            dataStatus.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            dataStatus.Location = new Point(0, 636);
            dataStatus.Name = "dataStatus";
            dataStatus.Size = new Size(1237, 22);
            dataStatus.TabIndex = 9;
            dataStatus.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 17);
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1237, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { typeAttendanceToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(68, 20);
            helpToolStripMenuItem.Text = "Помощь";
            // 
            // typeAttendanceToolStripMenuItem
            // 
            typeAttendanceToolStripMenuItem.Name = "typeAttendanceToolStripMenuItem";
            typeAttendanceToolStripMenuItem.Size = new Size(189, 22);
            typeAttendanceToolStripMenuItem.Text = "Типы посещаемости";
            typeAttendanceToolStripMenuItem.Click += typeAttendanceToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1237, 658);
            Controls.Add(dataStatus);
            Controls.Add(menuStrip1);
            Controls.Add(panelWork);
            Controls.Add(panelSitebar);
            Controls.Add(dataGridViewAttendance);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1253, 629);
            Name = "Form1";
            Text = "Учет посещаемости сотрудников";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttendance).EndInit();
            panelSitebar.ResumeLayout(false);
            panelSitebarButton.ResumeLayout(false);
            gbWorkDays.ResumeLayout(false);
            panelWorkDay.ResumeLayout(false);
            panelWorkDay.PerformLayout();
            panelWeekend.ResumeLayout(false);
            panelWeekend.PerformLayout();
            panelResultWork.ResumeLayout(false);
            panelResultWork.PerformLayout();
            gbNoWorkDays.ResumeLayout(false);
            panelDisease.ResumeLayout(false);
            panelDisease.PerformLayout();
            panelVocation.ResumeLayout(false);
            panelVocation.PerformLayout();
            panelTruancy.ResumeLayout(false);
            panelTruancy.PerformLayout();
            panelHoliday.ResumeLayout(false);
            panelHoliday.PerformLayout();
            panelWork.ResumeLayout(false);
            gbWorkHours.ResumeLayout(false);
            panelWorkHourOnDay.ResumeLayout(false);
            panelWorkHourOnDay.PerformLayout();
            panelWorkHourOnHoliday.ResumeLayout(false);
            panelWorkHourOnHoliday.PerformLayout();
            panelHourAllDay.ResumeLayout(false);
            panelHourAllDay.PerformLayout();
            dataStatus.ResumeLayout(false);
            dataStatus.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView treeViewNavigation;
        private DataGridView dataGridViewAttendance;
        private TextBox tbWorkDay;
        private Panel panelSitebar;
        private Button bAddDir;
        private Panel panelSitebarButton;
        private Button bDelDir;
        private GroupBox gbWorkDays;
        private GroupBox gbNoWorkDays;
        private Panel panelWork;
        private GroupBox gbWorkHours;
        private Panel panelWorkDay;
        private ContextMenuStrip contextMenuStrip1;
        private Label label1;
        private Panel panelWeekend;
        private TextBox tbWeekend;
        private Label label2;
        private Panel panelResultWork;
        private TextBox tbResWork;
        private Label label3;
        private Panel panelDisease;
        private TextBox tbDisease;
        private Label label5;
        private Panel panelVocation;
        private TextBox tbVocation;
        private Label label4;
        private Panel panelTruancy;
        private TextBox tbTruancy;
        private Label label7;
        private Panel panelHoliday;
        private TextBox tbHoliday;
        private Label label6;
        private Panel panelWorkHourOnDay;
        private TextBox tbWorkHourOnDay;
        private Label label10;
        private Panel panelWorkHourOnHoliday;
        private TextBox tbWorkHourOnHoliday;
        private Label label9;
        private Panel panelHourAllDay;
        private TextBox tbHourAllDay;
        private Label label8;
        private StatusStrip dataStatus;
        private ToolStripStatusLabel labelInfo;
        private DateTimePicker dateTimePicker1;
        private ContextMenuStrip contextMenuDepartments;
        private ToolStripMenuItem ToolStripMenuItem;
        private Button add_worker;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem typeAttendanceToolStripMenuItem;
    }
}
