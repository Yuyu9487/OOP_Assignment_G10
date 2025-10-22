namespace OOP_Assignment_G10
{
    partial class SupervisorForm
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
            this.btn_view_student = new System.Windows.Forms.Button();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.Welcome = new System.Windows.Forms.Label();
            this.ShowStudent = new System.Windows.Forms.RichTextBox();
            this.sp_btnListStudent = new System.Windows.Forms.Button();
            this.ANS = new System.Windows.Forms.Label();
            this.Check_Assign = new System.Windows.Forms.Button();
            this.TextBox_Assign = new System.Windows.Forms.RichTextBox();
            this.sp_studentList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_studentList)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_view_student
            // 
            this.btn_view_student.Location = new System.Drawing.Point(664, 341);
            this.btn_view_student.Name = "btn_view_student";
            this.btn_view_student.Size = new System.Drawing.Size(149, 35);
            this.btn_view_student.TabIndex = 7;
            this.btn_view_student.Text = "View Student ";
            this.btn_view_student.UseVisualStyleBackColor = true;
            this.btn_view_student.Click += new System.EventHandler(this.btn_view_student_Click);
            // 
            // dgvStudents
            // 
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Location = new System.Drawing.Point(664, 59);
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.RowHeadersWidth = 51;
            this.dgvStudents.RowTemplate.Height = 24;
            this.dgvStudents.Size = new System.Drawing.Size(312, 276);
            this.dgvStudents.TabIndex = 8;
            this.dgvStudents.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellContentClick);
            // 
            // Welcome
            // 
            this.Welcome.AutoSize = true;
            this.Welcome.Location = new System.Drawing.Point(74, 201);
            this.Welcome.Name = "Welcome";
            this.Welcome.Size = new System.Drawing.Size(74, 16);
            this.Welcome.TabIndex = 9;
            this.Welcome.Text = "\'Welcome\' ";
            // 
            // ShowStudent
            // 
            this.ShowStudent.Location = new System.Drawing.Point(378, 59);
            this.ShowStudent.Name = "ShowStudent";
            this.ShowStudent.Size = new System.Drawing.Size(255, 202);
            this.ShowStudent.TabIndex = 10;
            this.ShowStudent.Text = "";
            // 
            // sp_btnListStudent
            // 
            this.sp_btnListStudent.Location = new System.Drawing.Point(279, 464);
            this.sp_btnListStudent.Name = "sp_btnListStudent";
            this.sp_btnListStudent.Size = new System.Drawing.Size(199, 35);
            this.sp_btnListStudent.TabIndex = 11;
            this.sp_btnListStudent.Text = "Check (Qualified Or not)";
            this.sp_btnListStudent.UseCompatibleTextRendering = true;
            this.sp_btnListStudent.UseVisualStyleBackColor = true;
            this.sp_btnListStudent.Click += new System.EventHandler(this.sp_btnListStudent_Click);
            // 
            // ANS
            // 
            this.ANS.AutoSize = true;
            this.ANS.Location = new System.Drawing.Point(39, 350);
            this.ANS.Name = "ANS";
            this.ANS.Size = new System.Drawing.Size(68, 16);
            this.ANS.TabIndex = 12;
            this.ANS.Text = "Accepted ";
            this.ANS.Click += new System.EventHandler(this.ANS_Click);
            // 
            // Check_Assign
            // 
            this.Check_Assign.Location = new System.Drawing.Point(164, 235);
            this.Check_Assign.Name = "Check_Assign";
            this.Check_Assign.Size = new System.Drawing.Size(199, 35);
            this.Check_Assign.TabIndex = 14;
            this.Check_Assign.Text = "Check (whether u are under me or not ) ";
            this.Check_Assign.UseCompatibleTextRendering = true;
            this.Check_Assign.UseVisualStyleBackColor = true;
            this.Check_Assign.Click += new System.EventHandler(this.Check_Assign_Click);
            // 
            // TextBox_Assign
            // 
            this.TextBox_Assign.Location = new System.Drawing.Point(164, 15);
            this.TextBox_Assign.Name = "TextBox_Assign";
            this.TextBox_Assign.Size = new System.Drawing.Size(197, 202);
            this.TextBox_Assign.TabIndex = 13;
            this.TextBox_Assign.Text = "";
            // 
            // sp_studentList
            // 
            this.sp_studentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sp_studentList.Location = new System.Drawing.Point(279, 308);
            this.sp_studentList.Name = "sp_studentList";
            this.sp_studentList.RowHeadersWidth = 51;
            this.sp_studentList.RowTemplate.Height = 24;
            this.sp_studentList.Size = new System.Drawing.Size(240, 150);
            this.sp_studentList.TabIndex = 15;
            // 
            // Supervisor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 543);
            this.Controls.Add(this.sp_studentList);
            this.Controls.Add(this.Check_Assign);
            this.Controls.Add(this.TextBox_Assign);
            this.Controls.Add(this.ANS);
            this.Controls.Add(this.sp_btnListStudent);
            this.Controls.Add(this.ShowStudent);
            this.Controls.Add(this.Welcome);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.btn_view_student);
            this.Name = "Supervisor";
            this.Text = "Supervisor";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_studentList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_view_student;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Label Welcome;
        private System.Windows.Forms.RichTextBox ShowStudent;
        private System.Windows.Forms.Button sp_btnListStudent;
        private System.Windows.Forms.Label ANS;
        private System.Windows.Forms.Button Check_Assign;
        private System.Windows.Forms.RichTextBox TextBox_Assign;
        private System.Windows.Forms.DataGridView sp_studentList;
    }
}