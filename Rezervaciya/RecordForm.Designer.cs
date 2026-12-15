namespace Rezervaciya
{
    partial class RecordForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dateTimePicker1 = new DateTimePicker();
            buildingsCB = new ComboBox();
            auditoriumsCB = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            equipmentCB = new ComboBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dateTimePicker1.Location = new Point(15, 32);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(140, 23);
            dateTimePicker1.TabIndex = 1;
            // 
            // buildingsCB
            // 
            buildingsCB.DropDownStyle = ComboBoxStyle.DropDownList;
            buildingsCB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buildingsCB.FormattingEnabled = true;
            buildingsCB.Location = new Point(161, 32);
            buildingsCB.Name = "buildingsCB";
            buildingsCB.Size = new Size(140, 23);
            buildingsCB.TabIndex = 2;
            // 
            // auditoriumsCB
            // 
            auditoriumsCB.DropDownStyle = ComboBoxStyle.DropDownList;
            auditoriumsCB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            auditoriumsCB.FormattingEnabled = true;
            auditoriumsCB.Location = new Point(307, 32);
            auditoriumsCB.Name = "auditoriumsCB";
            auditoriumsCB.Size = new Size(140, 23);
            auditoriumsCB.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(15, 14);
            label2.Name = "label2";
            label2.Size = new Size(33, 15);
            label2.TabIndex = 5;
            label2.Text = "Дата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(161, 14);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 6;
            label3.Text = "Корпус";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(307, 14);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 7;
            label4.Text = "Кабинет";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(15, 61);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(773, 377);
            dataGridView1.TabIndex = 8;
            // 
            // equipmentCB
            // 
            equipmentCB.DropDownStyle = ComboBoxStyle.DropDownList;
            equipmentCB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            equipmentCB.FormattingEnabled = true;
            equipmentCB.Location = new Point(453, 32);
            equipmentCB.Name = "equipmentCB";
            equipmentCB.Size = new Size(140, 23);
            equipmentCB.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(453, 14);
            label5.Name = "label5";
            label5.Size = new Size(91, 15);
            label5.TabIndex = 10;
            label5.Text = "Оборудование";
            // 
            // RecordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(equipmentCB);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(auditoriumsCB);
            Controls.Add(buildingsCB);
            Controls.Add(dateTimePicker1);
            Name = "RecordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Поиск аудитории";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox buildingsCB;
        private System.Windows.Forms.ComboBox auditoriumsCB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dataGridView1;
        private ComboBox equipmentCB;
        private Label label5;
    }
}