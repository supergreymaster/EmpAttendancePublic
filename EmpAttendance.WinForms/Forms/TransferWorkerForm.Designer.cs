namespace EmpAttendance.WinForms
{
    partial class TransferWorkerForm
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
            cmbFrom = new ComboBox();
            cmbTo = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            btnOk = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // cmbFrom
            // 
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(12, 34);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(121, 23);
            cmbFrom.TabIndex = 0;
            // 
            // cmbTo
            // 
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(215, 33);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(121, 23);
            cmbTo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 2;
            label1.Text = "Из:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(139, 37);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 3;
            label2.Text = "----------->";
            // 
            // btnOk
            // 
            btnOk.Location = new Point(12, 63);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 4;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(215, 9);
            label3.Name = "label3";
            label3.Size = new Size(17, 15);
            label3.TabIndex = 5;
            label3.Text = "В:";
            // 
            // TransferWorkerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 112);
            Controls.Add(label3);
            Controls.Add(btnOk);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbTo);
            Controls.Add(cmbFrom);
            Name = "TransferWorkerForm";
            Text = "Смена департамента";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Label label1;
        private Label label2;
        private Button btnOk;
        private Label label3;
    }
}