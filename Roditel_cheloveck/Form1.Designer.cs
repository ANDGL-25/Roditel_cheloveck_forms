namespace Roditel_cheloveck
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label_Employee = new System.Windows.Forms.Label();
            this.textBox_fio = new System.Windows.Forms.TextBox();
            this.button_add = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.textBox_Salary_manager = new System.Windows.Forms.TextBox();
            this.textBox_Time = new System.Windows.Forms.TextBox();
            this.dateTimePicker_data_rozhd = new System.Windows.Forms.DateTimePicker();
            this.label_Salary = new System.Windows.Forms.Label();
            this.textBox_Salary = new System.Windows.Forms.TextBox();
            this.label_time = new System.Windows.Forms.Label();
            this.label_Salary_manager = new System.Windows.Forms.Label();
            this.radioButton_Employee = new System.Windows.Forms.RadioButton();
            this.radioButton_Manager = new System.Windows.Forms.RadioButton();
            this.dateTimePicker_nanimanie = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_Employee
            // 
            this.label_Employee.AutoSize = true;
            this.label_Employee.Location = new System.Drawing.Point(9, 9);
            this.label_Employee.Name = "label_Employee";
            this.label_Employee.Size = new System.Drawing.Size(64, 16);
            this.label_Employee.TabIndex = 1;
            this.label_Employee.Text = "Рабочий";
            // 
            // textBox_fio
            // 
            this.textBox_fio.Location = new System.Drawing.Point(9, 37);
            this.textBox_fio.Name = "textBox_fio";
            this.textBox_fio.Size = new System.Drawing.Size(100, 22);
            this.textBox_fio.TabIndex = 2;
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(321, 336);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(97, 41);
            this.button_add.TabIndex = 3;
            this.button_add.Text = "Добавить в лист";
            this.button_add.UseVisualStyleBackColor = true;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(376, 32);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(1069, 180);
            this.listBox1.TabIndex = 6;
            // 
            // textBox_Salary_manager
            // 
            this.textBox_Salary_manager.Location = new System.Drawing.Point(137, 13);
            this.textBox_Salary_manager.Name = "textBox_Salary_manager";
            this.textBox_Salary_manager.Size = new System.Drawing.Size(100, 22);
            this.textBox_Salary_manager.TabIndex = 8;
            // 
            // textBox_Time
            // 
            this.textBox_Time.Location = new System.Drawing.Point(137, 52);
            this.textBox_Time.Name = "textBox_Time";
            this.textBox_Time.Size = new System.Drawing.Size(100, 22);
            this.textBox_Time.TabIndex = 9;
            // 
            // dateTimePicker_data_rozhd
            // 
            this.dateTimePicker_data_rozhd.Location = new System.Drawing.Point(170, 69);
            this.dateTimePicker_data_rozhd.Name = "dateTimePicker_data_rozhd";
            this.dateTimePicker_data_rozhd.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker_data_rozhd.TabIndex = 13;
            // 
            // label_Salary
            // 
            this.label_Salary.AutoSize = true;
            this.label_Salary.Location = new System.Drawing.Point(6, 197);
            this.label_Salary.Name = "label_Salary";
            this.label_Salary.Size = new System.Drawing.Size(128, 16);
            this.label_Salary.TabIndex = 7;
            this.label_Salary.Text = "Заработная плата";
            // 
            // textBox_Salary
            // 
            this.textBox_Salary.Location = new System.Drawing.Point(9, 233);
            this.textBox_Salary.Name = "textBox_Salary";
            this.textBox_Salary.Size = new System.Drawing.Size(100, 22);
            this.textBox_Salary.TabIndex = 5;
            // 
            // label_time
            // 
            this.label_time.AutoSize = true;
            this.label_time.Location = new System.Drawing.Point(3, 52);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(129, 16);
            this.label_time.TabIndex = 17;
            this.label_time.Text = "Отработано часов";
            // 
            // label_Salary_manager
            // 
            this.label_Salary_manager.AutoSize = true;
            this.label_Salary_manager.Location = new System.Drawing.Point(3, 13);
            this.label_Salary_manager.Name = "label_Salary_manager";
            this.label_Salary_manager.Size = new System.Drawing.Size(111, 16);
            this.label_Salary_manager.TabIndex = 18;
            this.label_Salary_manager.Text = "Стоимость часа";
            // 
            // radioButton_Employee
            // 
            this.radioButton_Employee.AutoSize = true;
            this.radioButton_Employee.Checked = true;
            this.radioButton_Employee.Location = new System.Drawing.Point(9, 131);
            this.radioButton_Employee.Name = "radioButton_Employee";
            this.radioButton_Employee.Size = new System.Drawing.Size(99, 20);
            this.radioButton_Employee.TabIndex = 17;
            this.radioButton_Employee.TabStop = true;
            this.radioButton_Employee.Text = "Сотрудник";
            this.radioButton_Employee.UseVisualStyleBackColor = true;
            this.radioButton_Employee.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton_Manager
            // 
            this.radioButton_Manager.AutoSize = true;
            this.radioButton_Manager.Location = new System.Drawing.Point(9, 159);
            this.radioButton_Manager.Name = "radioButton_Manager";
            this.radioButton_Manager.Size = new System.Drawing.Size(96, 20);
            this.radioButton_Manager.TabIndex = 18;
            this.radioButton_Manager.Text = "Менеджер";
            this.radioButton_Manager.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker_nanimanie
            // 
            this.dateTimePicker_nanimanie.Location = new System.Drawing.Point(170, 159);
            this.dateTimePicker_nanimanie.Name = "dateTimePicker_nanimanie";
            this.dateTimePicker_nanimanie.Size = new System.Drawing.Size(200, 22);
            this.dateTimePicker_nanimanie.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(206, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 16);
            this.label3.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(206, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 16);
            this.label4.TabIndex = 21;
            this.label4.Text = "Дата найма";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label_Salary_manager);
            this.panel1.Controls.Add(this.label_time);
            this.panel1.Controls.Add(this.textBox_Salary_manager);
            this.panel1.Controls.Add(this.textBox_Time);
            this.panel1.Enabled = false;
            this.panel1.Location = new System.Drawing.Point(12, 284);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(261, 121);
            this.panel1.TabIndex = 22;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(206, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 16);
            this.label2.TabIndex = 23;
            this.label2.Text = "День рождения";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1457, 515);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dateTimePicker_nanimanie);
            this.Controls.Add(this.radioButton_Manager);
            this.Controls.Add(this.radioButton_Employee);
            this.Controls.Add(this.dateTimePicker_data_rozhd);
            this.Controls.Add(this.label_Salary);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.textBox_Salary);
            this.Controls.Add(this.button_add);
            this.Controls.Add(this.textBox_fio);
            this.Controls.Add(this.label_Employee);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label_Employee;
        private System.Windows.Forms.TextBox textBox_fio;
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox textBox_Salary_manager;
        private System.Windows.Forms.TextBox textBox_Time;
        private System.Windows.Forms.DateTimePicker dateTimePicker_data_rozhd;
        private System.Windows.Forms.Label label_Salary;
        private System.Windows.Forms.TextBox textBox_Salary;
        private System.Windows.Forms.Label label_Salary_manager;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.RadioButton radioButton_Employee;
        private System.Windows.Forms.RadioButton radioButton_Manager;
        private System.Windows.Forms.DateTimePicker dateTimePicker_nanimanie;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
    }
}

