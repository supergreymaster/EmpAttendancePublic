using System.Diagnostics;
using System.Net;
using System.Xml.Linq;

namespace EmpAttendance.WinForms
{
    partial class AddChangePositionUsers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox tbAddress;
        private System.Windows.Forms.Label lblPos;
        private System.Windows.Forms.ComboBox cbPos;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox tbRate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtEmployment;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;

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
            components = new System.ComponentModel.Container();
            lblName = new Label();
            tbName = new TextBox();
            lblAddress = new Label();
            tbAddress = new TextBox();
            lblPos = new Label();
            cbPos = new ComboBox();
            lblRate = new Label();
            tbRate = new TextBox();
            lblDate = new Label();
            dtEmployment = new DateTimePicker();
            btnOK = new Button();
            btnCancel = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 15);
            lblName.Name = "lblName";
            lblName.Size = new Size(34, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Имя:";
            // 
            // tbName
            // 
            tbName.Location = new Point(120, 12);
            tbName.Name = "tbName";
            tbName.Size = new Size(250, 23);
            tbName.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(12, 50);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(43, 15);
            lblAddress.TabIndex = 2;
            lblAddress.Text = "Адрес:";
            // 
            // tbAddress
            // 
            tbAddress.Location = new Point(120, 47);
            tbAddress.Name = "tbAddress";
            tbAddress.Size = new Size(250, 23);
            tbAddress.TabIndex = 3;
            // 
            // lblPos
            // 
            lblPos.AutoSize = true;
            lblPos.Location = new Point(12, 85);
            lblPos.Name = "lblPos";
            lblPos.Size = new Size(72, 15);
            lblPos.TabIndex = 4;
            lblPos.Text = "Должность:";
            // 
            // cbPos
            // 
            cbPos.Location = new Point(120, 82);
            cbPos.Name = "cbPos";
            cbPos.Size = new Size(250, 23);
            cbPos.TabIndex = 5;
            cbPos.TextChanged += cbPos_TextChanged;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Location = new Point(12, 120);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(71, 15);
            lblRate.TabIndex = 6;
            lblRate.Text = "Ставка, ₽/ч:";
            // 
            // tbRate
            // 
            tbRate.Location = new Point(120, 117);
            tbRate.Name = "tbRate";
            tbRate.ReadOnly = true;
            tbRate.Size = new Size(100, 23);
            tbRate.TabIndex = 7;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(12, 155);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(80, 15);
            lblDate.TabIndex = 8;
            lblDate.Text = "Дата приёма:";
            // 
            // dtEmployment
            // 
            dtEmployment.Format = DateTimePickerFormat.Short;
            dtEmployment.Location = new Point(120, 152);
            dtEmployment.Name = "dtEmployment";
            dtEmployment.Size = new Size(110, 23);
            dtEmployment.TabIndex = 9;
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(214, 195);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 25);
            btnOK.TabIndex = 10;
            btnOK.Text = "OK";
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(295, 195);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 25);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // AddChangePositionUsers
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 232);
            Controls.Add(lblName);
            Controls.Add(tbName);
            Controls.Add(lblAddress);
            Controls.Add(tbAddress);
            Controls.Add(lblPos);
            Controls.Add(cbPos);
            Controls.Add(lblRate);
            Controls.Add(tbRate);
            Controls.Add(lblDate);
            Controls.Add(dtEmployment);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddChangePositionUsers";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Сотрудник";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
    }
}