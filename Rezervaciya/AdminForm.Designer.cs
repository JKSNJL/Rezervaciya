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
            filterBuildingCB = new ComboBox();
            filterAuditoriumCB = new ComboBox();
            filterTimeSlotCB = new ComboBox();
            filterEquipmentCB = new ComboBox();
            filterUserCB = new ComboBox();
            filterDatePicker = new DateTimePicker();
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
            dataGridView1.Location = new Point(3, 65);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(786, 309);
            dataGridView1.TabIndex = 1;
            // 
            // filterBuildingCB
            // 
            filterBuildingCB.FormattingEnabled = true;
            filterBuildingCB.Location = new Point(285, 21);
            filterBuildingCB.Name = "filterBuildingCB";
            filterBuildingCB.Size = new Size(121, 25);
            filterBuildingCB.TabIndex = 2;
            // 
            // filterAuditoriumCB
            // 
            filterAuditoriumCB.FormattingEnabled = true;
            filterAuditoriumCB.Location = new Point(411, 21);
            filterAuditoriumCB.Name = "filterAuditoriumCB";
            filterAuditoriumCB.Size = new Size(121, 25);
            filterAuditoriumCB.TabIndex = 3;
            // 
            // filterTimeSlotCB
            // 
            filterTimeSlotCB.FormattingEnabled = true;
            filterTimeSlotCB.Location = new Point(158, 21);
            filterTimeSlotCB.Name = "filterTimeSlotCB";
            filterTimeSlotCB.Size = new Size(121, 25);
            filterTimeSlotCB.TabIndex = 4;
            // 
            // filterEquipmentCB
            // 
            filterEquipmentCB.FormattingEnabled = true;
            filterEquipmentCB.Location = new Point(538, 21);
            filterEquipmentCB.Name = "filterEquipmentCB";
            filterEquipmentCB.Size = new Size(121, 25);
            filterEquipmentCB.TabIndex = 5;
            // 
            // filterUserCB
            // 
            filterUserCB.FormattingEnabled = true;
            filterUserCB.Location = new Point(665, 21);
            filterUserCB.Name = "filterUserCB";
            filterUserCB.Size = new Size(121, 25);
            filterUserCB.TabIndex = 6;
            // 
            // filterDatePicker
            // 
            filterDatePicker.Checked = false;
            filterDatePicker.Location = new Point(6, 21);
            filterDatePicker.Name = "filterDatePicker";
            filterDatePicker.ShowCheckBox = true;
            filterDatePicker.Size = new Size(148, 25);
            filterDatePicker.TabIndex = 7;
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
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(filterUserCB);
            tabPage1.Controls.Add(filterAuditoriumCB);
            tabPage1.Controls.Add(filterEquipmentCB);
            tabPage1.Controls.Add(filterDatePicker);
            tabPage1.Controls.Add(filterTimeSlotCB);
            tabPage1.Controls.Add(filterBuildingCB);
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
            btnRegister.Size = new Size(131, 33);
            btnRegister.TabIndex = 2;
            btnRegister.Text = "Зарегистрировать";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += BtnRegister_Click;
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
        private ComboBox filterBuildingCB;
        private ComboBox filterAuditoriumCB;
        private ComboBox filterTimeSlotCB;
        private ComboBox filterEquipmentCB;
        private ComboBox filterUserCB;
        private DateTimePicker filterDatePicker;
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