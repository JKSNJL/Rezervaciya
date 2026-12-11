namespace Rezervaciya
{
    partial class RecordForm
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
            dateTimePicker1 = new DateTimePicker();
            buildingsLB = new ListBox();
            AuditoriumsLB = new ListBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(15, 32);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(140, 23);
            dateTimePicker1.TabIndex = 1;
            // 
            // buildingsLB
            // 
            buildingsLB.FormattingEnabled = true;
            buildingsLB.Location = new Point(161, 36);
            buildingsLB.Name = "buildingsLB";
            buildingsLB.Size = new Size(82, 19);
            buildingsLB.TabIndex = 2;
            // 
            // AuditoriumsLB
            // 
            AuditoriumsLB.FormattingEnabled = true;
            AuditoriumsLB.Location = new Point(249, 36);
            AuditoriumsLB.Name = "AuditoriumsLB";
            AuditoriumsLB.Size = new Size(82, 19);
            AuditoriumsLB.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 14);
            label2.Name = "label2";
            label2.Size = new Size(32, 15);
            label2.TabIndex = 5;
            label2.Text = "Дата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(161, 18);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 6;
            label3.Text = "Корпус";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(249, 18);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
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
            // RecordForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(AuditoriumsLB);
            Controls.Add(buildingsLB);
            Controls.Add(dateTimePicker1);
            Name = "RecordForm";
            Text = "Поиск аудитории";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private ListBox buildingsLB;
        private ListBox AuditoriumsLB;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
    }
}