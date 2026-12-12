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
            nameLabel = new Label();
            panel1 = new Panel();
            addRecordBtn = new Button();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // eraseAuthDataBtn
            // 
            eraseAuthDataBtn.Location = new Point(667, 13);
            eraseAuthDataBtn.Name = "eraseAuthDataBtn";
            eraseAuthDataBtn.Size = new Size(121, 22);
            eraseAuthDataBtn.TabIndex = 0;
            eraseAuthDataBtn.Text = "Выйти из аккаунта";
            eraseAuthDataBtn.UseVisualStyleBackColor = true;
            eraseAuthDataBtn.Click += EraseAuthDataBtn_Click;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameLabel.ForeColor = Color.White;
            nameLabel.Location = new Point(12, 9);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(226, 25);
            nameLabel.TabIndex = 2;
            nameLabel.Text = "Привет, пользователь!";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DodgerBlue;
            panel1.Controls.Add(addRecordBtn);
            panel1.Controls.Add(nameLabel);
            panel1.Controls.Add(eraseAuthDataBtn);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 46);
            panel1.TabIndex = 3;
            // 
            // addRecordBtn
            // 
            addRecordBtn.Location = new Point(294, 13);
            addRecordBtn.Name = "addRecordBtn";
            addRecordBtn.Size = new Size(183, 23);
            addRecordBtn.TabIndex = 3;
            addRecordBtn.Text = "Забронировать аудиторию";
            addRecordBtn.UseVisualStyleBackColor = true;
            addRecordBtn.Click += addRecordBtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 46);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 404);
            dataGridView1.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Резервация СибГУ";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button eraseAuthDataBtn;
        private Label nameLabel;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Button addRecordBtn;
    }
}