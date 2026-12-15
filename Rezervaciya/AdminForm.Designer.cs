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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            logoutBtn = new Button();
            dataGridView1 = new DataGridView();
            buildingCB = new ComboBox();
            auditoriumCB = new ComboBox();
            timeSlotCB = new ComboBox();
            equipmentCB = new ComboBox();
            userCB = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            addRecordBtn = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            requestsGrid = new DataGridView();
            tabPage3 = new TabPage();
            panel1 = new Panel();
            panel2 = new Panel();
            label3 = new Label();
            txtLogin = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            label1 = new Label();
            btnRegister = new Button();
            panel3 = new Panel();
            nameLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)requestsGrid).BeginInit();
            tabPage3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // logoutBtn
            // 
            logoutBtn.BackColor = Color.DodgerBlue;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            logoutBtn.ForeColor = Color.White;
            logoutBtn.Location = new Point(633, 6);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(163, 34);
            logoutBtn.TabIndex = 0;
            logoutBtn.Text = "Выйти из аккаунта";
            logoutBtn.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(3, 84);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(786, 290);
            dataGridView1.TabIndex = 1;
            // 
            // buildingCB
            // 
            buildingCB.FormattingEnabled = true;
            buildingCB.Location = new Point(397, 53);
            buildingCB.Name = "buildingCB";
            buildingCB.Size = new Size(121, 25);
            buildingCB.TabIndex = 2;
            // 
            // auditoriumCB
            // 
            auditoriumCB.FormattingEnabled = true;
            auditoriumCB.Location = new Point(144, 53);
            auditoriumCB.Name = "auditoriumCB";
            auditoriumCB.Size = new Size(121, 25);
            auditoriumCB.TabIndex = 3;
            // 
            // timeSlotCB
            // 
            timeSlotCB.FormattingEnabled = true;
            timeSlotCB.Location = new Point(271, 53);
            timeSlotCB.Name = "timeSlotCB";
            timeSlotCB.Size = new Size(121, 25);
            timeSlotCB.TabIndex = 4;
            // 
            // equipmentCB
            // 
            equipmentCB.FormattingEnabled = true;
            equipmentCB.Location = new Point(524, 53);
            equipmentCB.Name = "equipmentCB";
            equipmentCB.Size = new Size(121, 25);
            equipmentCB.TabIndex = 5;
            // 
            // userCB
            // 
            userCB.FormattingEnabled = true;
            userCB.Location = new Point(651, 53);
            userCB.Name = "userCB";
            userCB.Size = new Size(121, 25);
            userCB.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(17, 53);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(121, 25);
            dateTimePicker1.TabIndex = 7;
            // 
            // addRecordBtn
            // 
            addRecordBtn.Location = new Point(17, 17);
            addRecordBtn.Name = "addRecordBtn";
            addRecordBtn.Size = new Size(133, 30);
            addRecordBtn.TabIndex = 8;
            addRecordBtn.Text = "Добавить запись";
            addRecordBtn.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Bottom;
            tabControl1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tabControl1.Location = new Point(0, 43);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 407);
            tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(addRecordBtn);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(userCB);
            tabPage1.Controls.Add(auditoriumCB);
            tabPage1.Controls.Add(equipmentCB);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(timeSlotCB);
            tabPage1.Controls.Add(buildingCB);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 377);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Записи";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(requestsGrid);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 377);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Запросы";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // requestsGrid
            // 
            requestsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            requestsGrid.Dock = DockStyle.Fill;
            requestsGrid.Location = new Point(3, 3);
            requestsGrid.Name = "requestsGrid";
            requestsGrid.Size = new Size(786, 371);
            requestsGrid.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.Gainsboro;
            tabPage3.Controls.Add(panel1);
            tabPage3.Location = new Point(4, 26);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(792, 377);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Регистрация";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(txtLogin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRegister);
            panel1.Location = new Point(216, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(337, 240);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DodgerBlue;
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(337, 60);
            panel2.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.White;
            label3.Location = new Point(18, 20);
            label3.Name = "label3";
            label3.Size = new Size(298, 21);
            label3.TabIndex = 5;
            label3.Text = "Регистрация аккаунта пользователя";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(123, 97);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(162, 25);
            txtLogin.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 129);
            label2.Name = "label2";
            label2.Size = new Size(55, 17);
            label2.TabIndex = 4;
            label2.Text = "Пароль";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(123, 126);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(162, 25);
            txtPassword.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 100);
            label1.Name = "label1";
            label1.Size = new Size(46, 17);
            label1.TabIndex = 3;
            label1.Text = "Логин";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(100, 177);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(131, 23);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Зарегистрировать";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DodgerBlue;
            panel3.Controls.Add(nameLabel);
            panel3.Controls.Add(logoutBtn);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(800, 46);
            panel3.TabIndex = 10;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            nameLabel.ForeColor = Color.White;
            nameLabel.Location = new Point(12, 9);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(242, 25);
            nameLabel.TabIndex = 2;
            nameLabel.Text = "Панель администратора";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(tabControl1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)requestsGrid).EndInit();
            tabPage3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button logoutBtn;
        private DataGridView dataGridView1;
        private ComboBox buildingCB;
        private ComboBox auditoriumCB;
        private ComboBox timeSlotCB;
        private ComboBox equipmentCB;
        private ComboBox userCB;
        private DateTimePicker dateTimePicker1;
        private Button addRecordBtn;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView requestsGrid;
        private TabPage tabPage3;
        private Button btnRegister;
        private TextBox txtPassword;
        private TextBox txtLogin;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label nameLabel;
    }
}