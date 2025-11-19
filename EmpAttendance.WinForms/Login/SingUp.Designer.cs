namespace EmpAttendance.WinForms.Login
{
    partial class SingUp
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
            gbPassword = new GroupBox();
            label1 = new Label();
            tbPasswordConfirm = new TextBox();
            tbPassword = new TextBox();
            gbLogin = new GroupBox();
            tbLogin = new TextBox();
            bSendCheck = new Button();
            gbUsername = new GroupBox();
            tbUsername = new TextBox();
            gbEmail = new GroupBox();
            tbEmail = new TextBox();
            gbPassword.SuspendLayout();
            gbLogin.SuspendLayout();
            gbUsername.SuspendLayout();
            gbEmail.SuspendLayout();
            SuspendLayout();
            // 
            // gbPassword
            // 
            gbPassword.Controls.Add(label1);
            gbPassword.Controls.Add(tbPasswordConfirm);
            gbPassword.Controls.Add(tbPassword);
            gbPassword.Location = new Point(12, 166);
            gbPassword.Name = "gbPassword";
            gbPassword.Size = new Size(374, 93);
            gbPassword.TabIndex = 7;
            gbPassword.TabStop = false;
            gbPassword.Text = "Пароль *";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 46);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 6;
            label1.Text = "Подтвердите пароль";
            // 
            // tbPasswordConfirm
            // 
            tbPasswordConfirm.Location = new Point(6, 64);
            tbPasswordConfirm.Name = "tbPasswordConfirm";
            tbPasswordConfirm.PlaceholderText = "******";
            tbPasswordConfirm.Size = new Size(353, 23);
            tbPasswordConfirm.TabIndex = 5;
            tbPasswordConfirm.UseSystemPasswordChar = true;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(6, 20);
            tbPassword.Name = "tbPassword";
            tbPassword.PlaceholderText = "******";
            tbPassword.Size = new Size(353, 23);
            tbPassword.TabIndex = 4;
            tbPassword.UseSystemPasswordChar = true;
            // 
            // gbLogin
            // 
            gbLogin.Controls.Add(tbLogin);
            gbLogin.Location = new Point(12, 113);
            gbLogin.Name = "gbLogin";
            gbLogin.Size = new Size(374, 47);
            gbLogin.TabIndex = 8;
            gbLogin.TabStop = false;
            gbLogin.Text = "Логин *";
            // 
            // tbLogin
            // 
            tbLogin.Location = new Point(6, 18);
            tbLogin.Name = "tbLogin";
            tbLogin.PlaceholderText = "Login";
            tbLogin.Size = new Size(353, 23);
            tbLogin.TabIndex = 3;
            // 
            // bSendCheck
            // 
            bSendCheck.Location = new Point(18, 265);
            bSendCheck.Name = "bSendCheck";
            bSendCheck.Size = new Size(355, 23);
            bSendCheck.TabIndex = 9;
            bSendCheck.Text = "Отправить";
            bSendCheck.UseVisualStyleBackColor = true;
            bSendCheck.Click += bSendCheck_Click;
            // 
            // gbUsername
            // 
            gbUsername.Controls.Add(tbUsername);
            gbUsername.Location = new Point(12, 6);
            gbUsername.Name = "gbUsername";
            gbUsername.Size = new Size(374, 47);
            gbUsername.TabIndex = 10;
            gbUsername.TabStop = false;
            gbUsername.Text = "Имя пользователя *";
            // 
            // tbUsername
            // 
            tbUsername.Location = new Point(6, 18);
            tbUsername.Name = "tbUsername";
            tbUsername.PlaceholderText = "User";
            tbUsername.Size = new Size(353, 23);
            tbUsername.TabIndex = 4;
            // 
            // gbEmail
            // 
            gbEmail.Controls.Add(tbEmail);
            gbEmail.Location = new Point(12, 59);
            gbEmail.Name = "gbEmail";
            gbEmail.Size = new Size(374, 47);
            gbEmail.TabIndex = 11;
            gbEmail.TabStop = false;
            gbEmail.Text = "Почта *";
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(6, 18);
            tbEmail.Name = "tbEmail";
            tbEmail.PlaceholderText = "email@email.com";
            tbEmail.Size = new Size(353, 23);
            tbEmail.TabIndex = 4;
            // 
            // SingUp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(398, 300);
            Controls.Add(gbUsername);
            Controls.Add(gbEmail);
            Controls.Add(bSendCheck);
            Controls.Add(gbLogin);
            Controls.Add(gbPassword);
            Name = "SingUp";
            Text = "Зарегистрироваться";
            gbPassword.ResumeLayout(false);
            gbPassword.PerformLayout();
            gbLogin.ResumeLayout(false);
            gbLogin.PerformLayout();
            gbUsername.ResumeLayout(false);
            gbUsername.PerformLayout();
            gbEmail.ResumeLayout(false);
            gbEmail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbPassword;
        private TextBox tbPassword;
        private GroupBox gbLogin;
        private TextBox tbLogin;
        private Button bSendCheck;
        private GroupBox gbUsername;
        private TextBox tbUsername;
        private GroupBox gbEmail;
        private TextBox tbEmail;
        private Label label1;
        private TextBox tbPasswordConfirm;
    }
}