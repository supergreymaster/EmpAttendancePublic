namespace EmpAttendance.WinForms.Login
{
    partial class LoginForm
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
            cbRemembered = new CheckBox();
            bSendCheck = new Button();
            LLFogotPass = new LinkLabel();
            tbPassword = new TextBox();
            tbLogin = new TextBox();
            gbLogin = new GroupBox();
            gbPassword = new GroupBox();
            bSingUp = new Button();
            gbLogin.SuspendLayout();
            gbPassword.SuspendLayout();
            SuspendLayout();
            // 
            // cbRemembered
            // 
            cbRemembered.AutoSize = true;
            cbRemembered.Location = new Point(29, 120);
            cbRemembered.Name = "cbRemembered";
            cbRemembered.Size = new Size(118, 19);
            cbRemembered.TabIndex = 0;
            cbRemembered.Text = "Запомнить меня";
            cbRemembered.UseVisualStyleBackColor = true;
            cbRemembered.Visible = false;
            // 
            // bSendCheck
            // 
            bSendCheck.Location = new Point(29, 175);
            bSendCheck.Name = "bSendCheck";
            bSendCheck.Size = new Size(179, 23);
            bSendCheck.TabIndex = 1;
            bSendCheck.Text = "Войти";
            bSendCheck.UseVisualStyleBackColor = true;
            bSendCheck.Click += bSendCheck_Click;
            // 
            // LLFogotPass
            // 
            LLFogotPass.AutoSize = true;
            LLFogotPass.Location = new Point(29, 142);
            LLFogotPass.Name = "LLFogotPass";
            LLFogotPass.Size = new Size(98, 15);
            LLFogotPass.TabIndex = 2;
            LLFogotPass.TabStop = true;
            LLFogotPass.Text = "Забыли пароль?";
            LLFogotPass.Visible = false;
            LLFogotPass.LinkClicked += LLFogotPass_LinkClicked;
            // 
            // tbPassword
            // 
            tbPassword.Location = new Point(6, 20);
            tbPassword.Name = "tbPassword";
            tbPassword.PlaceholderText = "******";
            tbPassword.Size = new Size(353, 23);
            tbPassword.TabIndex = 3;
            // 
            // tbLogin
            // 
            tbLogin.Location = new Point(6, 18);
            tbLogin.Name = "tbLogin";
            tbLogin.PlaceholderText = "Login";
            tbLogin.Size = new Size(353, 23);
            tbLogin.TabIndex = 4;
            // 
            // gbLogin
            // 
            gbLogin.Controls.Add(tbLogin);
            gbLogin.Location = new Point(23, 12);
            gbLogin.Name = "gbLogin";
            gbLogin.Size = new Size(374, 47);
            gbLogin.TabIndex = 5;
            gbLogin.TabStop = false;
            gbLogin.Text = "Логин";
            // 
            // gbPassword
            // 
            gbPassword.Controls.Add(tbPassword);
            gbPassword.Location = new Point(23, 65);
            gbPassword.Name = "gbPassword";
            gbPassword.Size = new Size(374, 49);
            gbPassword.TabIndex = 6;
            gbPassword.TabStop = false;
            gbPassword.Text = "Пароль";
            // 
            // bSingUp
            // 
            bSingUp.Location = new Point(218, 175);
            bSingUp.Name = "bSingUp";
            bSingUp.Size = new Size(179, 23);
            bSingUp.TabIndex = 7;
            bSingUp.Text = "Зарегистрироваться";
            bSingUp.UseVisualStyleBackColor = true;
            bSingUp.Click += bSingUp_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(430, 210);
            Controls.Add(bSingUp);
            Controls.Add(gbPassword);
            Controls.Add(gbLogin);
            Controls.Add(LLFogotPass);
            Controls.Add(bSendCheck);
            Controls.Add(cbRemembered);
            Name = "LoginForm";
            Text = "Вход";
            gbLogin.ResumeLayout(false);
            gbLogin.PerformLayout();
            gbPassword.ResumeLayout(false);
            gbPassword.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox cbRemembered;
        private Button bSendCheck;
        private LinkLabel LLFogotPass;
        private TextBox tbPassword;
        private TextBox tbLogin;
        private GroupBox gbLogin;
        private GroupBox gbPassword;
        private Button bSingUp;
    }
}