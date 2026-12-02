namespace Rezervaciya
{
    partial class MainForm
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
            eraseAuthDataBtn = new Button();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // eraseAuthDataBtn
            // 
            eraseAuthDataBtn.Location = new Point(713, 12);
            eraseAuthDataBtn.Name = "eraseAuthDataBtn";
            eraseAuthDataBtn.Size = new Size(75, 47);
            eraseAuthDataBtn.TabIndex = 0;
            eraseAuthDataBtn.Text = "Выйти из аккаунта";
            eraseAuthDataBtn.UseVisualStyleBackColor = true;
            eraseAuthDataBtn.Click += eraseAuthDataBtn_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(12, 12);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(eraseAuthDataBtn);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private Button eraseAuthDataBtn;
        private DateTimePicker dateTimePicker1;
    }
}