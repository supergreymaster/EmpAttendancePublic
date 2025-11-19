namespace EmpAttendance.WinForms.Forms
{
    partial class AdminForms
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelNav = new Panel();
            panelMain = new Panel();
            bStatic = new Button();
            bGen = new Button();
            bRoot = new Button();
            bLMS = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            panelNav.SuspendLayout();
            panelMain.SuspendLayout();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // panelNav
            // 
            panelNav.Controls.Add(bLMS);
            panelNav.Controls.Add(bRoot);
            panelNav.Controls.Add(bGen);
            panelNav.Controls.Add(bStatic);
            panelNav.Location = new Point(12, 12);
            panelNav.Name = "panelNav";
            panelNav.Size = new Size(180, 426);
            panelNav.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(tabControl1);
            panelMain.Location = new Point(198, 12);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(590, 426);
            panelMain.TabIndex = 1;
            // 
            // bStatic
            // 
            bStatic.Location = new Point(14, 21);
            bStatic.Name = "bStatic";
            bStatic.Size = new Size(151, 74);
            bStatic.TabIndex = 0;
            bStatic.Text = "Статистика по пользователям";
            bStatic.UseVisualStyleBackColor = true;
            // 
            // bGen
            // 
            bGen.Location = new Point(14, 111);
            bGen.Name = "bGen";
            bGen.Size = new Size(151, 74);
            bGen.TabIndex = 1;
            bGen.Text = "Генерация данных";
            bGen.UseVisualStyleBackColor = true;
            // 
            // bRoot
            // 
            bRoot.Location = new Point(14, 200);
            bRoot.Name = "bRoot";
            bRoot.Size = new Size(151, 74);
            bRoot.TabIndex = 2;
            bRoot.Text = "Права доступа";
            bRoot.UseVisualStyleBackColor = true;
            // 
            // bLMS
            // 
            bLMS.Location = new Point(14, 297);
            bLMS.Name = "bLMS";
            bLMS.Size = new Size(151, 74);
            bLMS.TabIndex = 3;
            bLMS.Text = "Личный кабинет";
            bLMS.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(3, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(584, 420);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(576, 392);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(576, 392);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // AdminForms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelMain);
            Controls.Add(panelNav);
            Name = "AdminForms";
            Text = "AdminForms";
            panelNav.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNav;
        private Panel panelMain;
        private Button bLMS;
        private Button bRoot;
        private Button bGen;
        private Button bStatic;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
    }
}