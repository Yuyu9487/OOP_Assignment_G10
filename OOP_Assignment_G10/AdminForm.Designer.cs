namespace OOP_Assignment_G10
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
            this.admin_lblUserID = new System.Windows.Forms.Label();
            this.admin_txtUserID = new System.Windows.Forms.TextBox();
            this.admin_btnSearchUser = new System.Windows.Forms.Button();
            this.admin_usersList = new System.Windows.Forms.DataGridView();
            this.admin_panel_menu = new System.Windows.Forms.Panel();
            this.admin_panel_buttons = new System.Windows.Forms.Panel();
            this.admin_btn_exit = new System.Windows.Forms.Button();
            this.admin_btnOpenStudentPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenUserPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenProfile = new System.Windows.Forms.Button();
            this.admin_pb_menu = new System.Windows.Forms.PictureBox();
            this.admin_btn_hideMenu = new System.Windows.Forms.Button();
            this.admin_panel_User = new System.Windows.Forms.Panel();
            this.admin_panel_Student = new System.Windows.Forms.Panel();
            this.admin_lbl_student = new System.Windows.Forms.Label();
            this.admin_studentList = new System.Windows.Forms.DataGridView();
            this.admin_btn_DeleteStudent = new System.Windows.Forms.Button();
            this.admin_btn_DeleteUser = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.admin_usersList)).BeginInit();
            this.admin_panel_menu.SuspendLayout();
            this.admin_panel_buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).BeginInit();
            this.admin_panel_User.SuspendLayout();
            this.admin_panel_Student.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_studentList)).BeginInit();
            this.SuspendLayout();
            // 
            // admin_lblUserID
            // 
            this.admin_lblUserID.AutoSize = true;
            this.admin_lblUserID.Location = new System.Drawing.Point(3, 8);
            this.admin_lblUserID.Name = "admin_lblUserID";
            this.admin_lblUserID.Size = new System.Drawing.Size(58, 16);
            this.admin_lblUserID.TabIndex = 0;
            this.admin_lblUserID.Text = "User ID :";
            // 
            // admin_txtUserID
            // 
            this.admin_txtUserID.Location = new System.Drawing.Point(80, 5);
            this.admin_txtUserID.Name = "admin_txtUserID";
            this.admin_txtUserID.Size = new System.Drawing.Size(146, 22);
            this.admin_txtUserID.TabIndex = 1;
            // 
            // admin_btnSearchUser
            // 
            this.admin_btnSearchUser.Location = new System.Drawing.Point(232, 5);
            this.admin_btnSearchUser.Name = "admin_btnSearchUser";
            this.admin_btnSearchUser.Size = new System.Drawing.Size(75, 23);
            this.admin_btnSearchUser.TabIndex = 3;
            this.admin_btnSearchUser.Text = "Search";
            this.admin_btnSearchUser.UseVisualStyleBackColor = true;
            this.admin_btnSearchUser.Click += new System.EventHandler(this.admin_btnSearchUser_Click);
            // 
            // admin_usersList
            // 
            this.admin_usersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.admin_usersList.Location = new System.Drawing.Point(6, 51);
            this.admin_usersList.Name = "admin_usersList";
            this.admin_usersList.RowHeadersWidth = 51;
            this.admin_usersList.RowTemplate.Height = 24;
            this.admin_usersList.Size = new System.Drawing.Size(615, 349);
            this.admin_usersList.TabIndex = 4;
            // 
            // admin_panel_menu
            // 
            this.admin_panel_menu.BackColor = System.Drawing.Color.DarkGray;
            this.admin_panel_menu.Controls.Add(this.admin_panel_buttons);
            this.admin_panel_menu.Controls.Add(this.admin_pb_menu);
            this.admin_panel_menu.Controls.Add(this.admin_btn_hideMenu);
            this.admin_panel_menu.Location = new System.Drawing.Point(0, 0);
            this.admin_panel_menu.Name = "admin_panel_menu";
            this.admin_panel_menu.Size = new System.Drawing.Size(167, 466);
            this.admin_panel_menu.TabIndex = 5;
            // 
            // admin_panel_buttons
            // 
            this.admin_panel_buttons.BackColor = System.Drawing.Color.White;
            this.admin_panel_buttons.Controls.Add(this.admin_btn_exit);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenStudentPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenUserPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenProfile);
            this.admin_panel_buttons.Location = new System.Drawing.Point(17, 155);
            this.admin_panel_buttons.Margin = new System.Windows.Forms.Padding(2);
            this.admin_panel_buttons.Name = "admin_panel_buttons";
            this.admin_panel_buttons.Size = new System.Drawing.Size(133, 282);
            this.admin_panel_buttons.TabIndex = 3;
            // 
            // admin_btn_exit
            // 
            this.admin_btn_exit.Location = new System.Drawing.Point(17, 239);
            this.admin_btn_exit.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btn_exit.Name = "admin_btn_exit";
            this.admin_btn_exit.Size = new System.Drawing.Size(100, 32);
            this.admin_btn_exit.TabIndex = 3;
            this.admin_btn_exit.Text = "Log Out";
            this.admin_btn_exit.UseVisualStyleBackColor = true;
            this.admin_btn_exit.Click += new System.EventHandler(this.admin_btn_exit_Click);
            // 
            // admin_btnOpenStudentPanel
            // 
            this.admin_btnOpenStudentPanel.Location = new System.Drawing.Point(17, 81);
            this.admin_btnOpenStudentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnOpenStudentPanel.Name = "admin_btnOpenStudentPanel";
            this.admin_btnOpenStudentPanel.Size = new System.Drawing.Size(100, 32);
            this.admin_btnOpenStudentPanel.TabIndex = 2;
            this.admin_btnOpenStudentPanel.Text = "Student";
            this.admin_btnOpenStudentPanel.UseVisualStyleBackColor = true;
            // 
            // admin_btnOpenUserPanel
            // 
            this.admin_btnOpenUserPanel.Location = new System.Drawing.Point(17, 45);
            this.admin_btnOpenUserPanel.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnOpenUserPanel.Name = "admin_btnOpenUserPanel";
            this.admin_btnOpenUserPanel.Size = new System.Drawing.Size(100, 32);
            this.admin_btnOpenUserPanel.TabIndex = 1;
            this.admin_btnOpenUserPanel.Text = "User";
            this.admin_btnOpenUserPanel.UseVisualStyleBackColor = true;
            this.admin_btnOpenUserPanel.Click += new System.EventHandler(this.admin_btnOpenUserPanel_Click);
            // 
            // admin_btnOpenProfile
            // 
            this.admin_btnOpenProfile.Location = new System.Drawing.Point(17, 10);
            this.admin_btnOpenProfile.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnOpenProfile.Name = "admin_btnOpenProfile";
            this.admin_btnOpenProfile.Size = new System.Drawing.Size(100, 32);
            this.admin_btnOpenProfile.TabIndex = 0;
            this.admin_btnOpenProfile.Text = "Profile";
            this.admin_btnOpenProfile.UseVisualStyleBackColor = true;
            this.admin_btnOpenProfile.Click += new System.EventHandler(this.admin_btnOpenProfile_Click);
            // 
            // admin_pb_menu
            // 
            this.admin_pb_menu.Image = global::OOP_Assignment_G10.Properties.Resources.logo;
            this.admin_pb_menu.Location = new System.Drawing.Point(33, 32);
            this.admin_pb_menu.Margin = new System.Windows.Forms.Padding(2);
            this.admin_pb_menu.Name = "admin_pb_menu";
            this.admin_pb_menu.Size = new System.Drawing.Size(100, 96);
            this.admin_pb_menu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.admin_pb_menu.TabIndex = 0;
            this.admin_pb_menu.TabStop = false;
            // 
            // admin_btn_hideMenu
            // 
            this.admin_btn_hideMenu.Location = new System.Drawing.Point(131, 4);
            this.admin_btn_hideMenu.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btn_hideMenu.Name = "admin_btn_hideMenu";
            this.admin_btn_hideMenu.Size = new System.Drawing.Size(33, 32);
            this.admin_btn_hideMenu.TabIndex = 2;
            this.admin_btn_hideMenu.Text = "X";
            this.admin_btn_hideMenu.UseVisualStyleBackColor = true;
            // 
            // admin_panel_User
            // 
            this.admin_panel_User.Controls.Add(this.admin_btn_DeleteUser);
            this.admin_panel_User.Controls.Add(this.admin_usersList);
            this.admin_panel_User.Controls.Add(this.admin_lblUserID);
            this.admin_panel_User.Controls.Add(this.admin_btnSearchUser);
            this.admin_panel_User.Controls.Add(this.admin_txtUserID);
            this.admin_panel_User.Location = new System.Drawing.Point(173, 4);
            this.admin_panel_User.Name = "admin_panel_User";
            this.admin_panel_User.Size = new System.Drawing.Size(624, 443);
            this.admin_panel_User.TabIndex = 6;
            // 
            // admin_panel_Student
            // 
            this.admin_panel_Student.Controls.Add(this.admin_btn_DeleteStudent);
            this.admin_panel_Student.Controls.Add(this.admin_lbl_student);
            this.admin_panel_Student.Controls.Add(this.admin_studentList);
            this.admin_panel_Student.Location = new System.Drawing.Point(803, 4);
            this.admin_panel_Student.Name = "admin_panel_Student";
            this.admin_panel_Student.Size = new System.Drawing.Size(624, 443);
            this.admin_panel_Student.TabIndex = 7;
            // 
            // admin_lbl_student
            // 
            this.admin_lbl_student.AutoSize = true;
            this.admin_lbl_student.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_lbl_student.Location = new System.Drawing.Point(13, 8);
            this.admin_lbl_student.Name = "admin_lbl_student";
            this.admin_lbl_student.Size = new System.Drawing.Size(127, 25);
            this.admin_lbl_student.TabIndex = 6;
            this.admin_lbl_student.Text = "Student List";
            // 
            // admin_studentList
            // 
            this.admin_studentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.admin_studentList.Location = new System.Drawing.Point(6, 56);
            this.admin_studentList.Name = "admin_studentList";
            this.admin_studentList.RowHeadersWidth = 51;
            this.admin_studentList.RowTemplate.Height = 24;
            this.admin_studentList.Size = new System.Drawing.Size(615, 306);
            this.admin_studentList.TabIndex = 5;
            // 
            // admin_btn_DeleteStudent
            // 
            this.admin_btn_DeleteStudent.Location = new System.Drawing.Point(516, 390);
            this.admin_btn_DeleteStudent.Name = "admin_btn_DeleteStudent";
            this.admin_btn_DeleteStudent.Size = new System.Drawing.Size(84, 27);
            this.admin_btn_DeleteStudent.TabIndex = 7;
            this.admin_btn_DeleteStudent.Text = "Delete";
            this.admin_btn_DeleteStudent.UseVisualStyleBackColor = true;
            this.admin_btn_DeleteStudent.Click += new System.EventHandler(this.admin_btn_DeleteStudent_Click);
            // 
            // admin_btn_DeleteUser
            // 
            this.admin_btn_DeleteUser.Location = new System.Drawing.Point(528, 406);
            this.admin_btn_DeleteUser.Name = "admin_btn_DeleteUser";
            this.admin_btn_DeleteUser.Size = new System.Drawing.Size(84, 27);
            this.admin_btn_DeleteUser.TabIndex = 8;
            this.admin_btn_DeleteUser.Text = "Delete";
            this.admin_btn_DeleteUser.UseVisualStyleBackColor = true;
            this.admin_btn_DeleteUser.Click += new System.EventHandler(this.admin_btn_DeleteUser_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 450);
            this.Controls.Add(this.admin_panel_Student);
            this.Controls.Add(this.admin_panel_menu);
            this.Controls.Add(this.admin_panel_User);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.admin_usersList)).EndInit();
            this.admin_panel_menu.ResumeLayout(false);
            this.admin_panel_buttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).EndInit();
            this.admin_panel_User.ResumeLayout(false);
            this.admin_panel_User.PerformLayout();
            this.admin_panel_Student.ResumeLayout(false);
            this.admin_panel_Student.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_studentList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label admin_lblUserID;
        private System.Windows.Forms.TextBox admin_txtUserID;
        private System.Windows.Forms.Button admin_btnSearchUser;
        private System.Windows.Forms.DataGridView admin_usersList;
        private System.Windows.Forms.Panel admin_panel_menu;
        private System.Windows.Forms.Panel admin_panel_buttons;
        private System.Windows.Forms.Button admin_btn_exit;
        private System.Windows.Forms.Button admin_btnOpenStudentPanel;
        private System.Windows.Forms.Button admin_btnOpenUserPanel;
        private System.Windows.Forms.Button admin_btnOpenProfile;
        private System.Windows.Forms.PictureBox admin_pb_menu;
        private System.Windows.Forms.Button admin_btn_hideMenu;
        private System.Windows.Forms.Panel admin_panel_User;
        private System.Windows.Forms.Panel admin_panel_Student;
        private System.Windows.Forms.DataGridView admin_studentList;
        private System.Windows.Forms.Label admin_lbl_student;
        private System.Windows.Forms.Button admin_btn_DeleteStudent;
        private System.Windows.Forms.Button admin_btn_DeleteUser;
    }
}