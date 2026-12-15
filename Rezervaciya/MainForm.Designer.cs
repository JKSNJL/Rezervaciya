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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            nameLabel = new Label();
            panel1 = new Panel();
            logoutBtn = new Button();
            addRecordBtn = new Button();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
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
            panel1.Controls.Add(logoutBtn);
            panel1.Controls.Add(addRecordBtn);
            panel1.Controls.Add(nameLabel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 46);
            panel1.TabIndex = 3;
            // 
            // logoutBtn
            // 
            logoutBtn.BackColor = Color.DodgerBlue;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            logoutBtn.ForeColor = Color.White;
            logoutBtn.Location = new Point(625, 6);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(163, 34);
            logoutBtn.TabIndex = 4;
            logoutBtn.Text = "Выйти из аккаунта";
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click;
            // 
            // addRecordBtn
            // 
            addRecordBtn.BackColor = Color.DodgerBlue;
            addRecordBtn.BackgroundImageLayout = ImageLayout.None;
            addRecordBtn.FlatStyle = FlatStyle.Flat;
            addRecordBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            addRecordBtn.ForeColor = Color.White;
            addRecordBtn.Location = new Point(293, 8);
            addRecordBtn.Name = "addRecordBtn";
            addRecordBtn.Size = new Size(183, 30);
            addRecordBtn.TabIndex = 3;
            addRecordBtn.Text = "Забронировать";
            addRecordBtn.UseVisualStyleBackColor = false;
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
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Резервация СибГУ";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button logoutBtn;
        private Label nameLabel;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Button addRecordBtn;
    }
}