namespace Rezervaciya
{
    partial class AdminForm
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
            EraseAuthDataBtn = new Button();
            SuspendLayout();
            // 
            // EraseAuthDataBtn
            // 
            EraseAuthDataBtn.Location = new Point(696, 12);
            EraseAuthDataBtn.Name = "EraseAuthDataBtn";
            EraseAuthDataBtn.Size = new Size(92, 42);
            EraseAuthDataBtn.TabIndex = 0;
            EraseAuthDataBtn.Text = "button1";
            EraseAuthDataBtn.UseVisualStyleBackColor = true;
            EraseAuthDataBtn.Click += EraseAuthDataBtn_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(EraseAuthDataBtn);
            Name = "AdminForm";
            Text = "AdminForm";
            ResumeLayout(false);
        }

        #endregion

        private Button EraseAuthDataBtn;
    }
}