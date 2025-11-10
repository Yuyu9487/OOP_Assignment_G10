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
            this.admin_usersList = new System.Windows.Forms.DataGridView();
            this.admin_panel_menu = new System.Windows.Forms.Panel();
            this.admin_panel_buttons = new System.Windows.Forms.Panel();
            this.admin_btnExit = new System.Windows.Forms.Button();
            this.admin_btnOpenStudentPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenUserPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenProfile = new System.Windows.Forms.Button();
            this.admin_pb_menu = new System.Windows.Forms.PictureBox();
            this.admin_btnHideMenu = new System.Windows.Forms.Button();
            this.admin_panel_User = new System.Windows.Forms.Panel();
            this.admin_cmbUserRole = new System.Windows.Forms.ComboBox();
            this.admin_btnDeleteUser = new System.Windows.Forms.Button();
            this.admin_panelStudentProfile = new System.Windows.Forms.Panel();
            this.admin_btnDeleteStudent = new System.Windows.Forms.Button();
            this.admin_lblStudent = new System.Windows.Forms.Label();
            this.admin_txtUserName = new System.Windows.Forms.TextBox();
            this.admin_lblUserName = new System.Windows.Forms.Label();
            this.admin_btnSearch = new System.Windows.Forms.Button();
            this.admin_lblStudentName = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.admin_txtStudentEmail = new System.Windows.Forms.TextBox();
            this.admin_lblStudentEmail = new System.Windows.Forms.Label();
            this.admin_txtStudentContact = new System.Windows.Forms.TextBox();
            this.admin_lblStudentContact = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.admin_usersList)).BeginInit();
            this.admin_panel_menu.SuspendLayout();
            this.admin_panel_buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).BeginInit();
            this.admin_panel_User.SuspendLayout();
            this.admin_panelStudentProfile.SuspendLayout();
            this.SuspendLayout();
            // 
            // admin_usersList
            // 
            this.admin_usersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.admin_usersList.Location = new System.Drawing.Point(6, 39);
            this.admin_usersList.Name = "admin_usersList";
            this.admin_usersList.RowHeadersWidth = 51;
            this.admin_usersList.RowTemplate.Height = 24;
            this.admin_usersList.Size = new System.Drawing.Size(615, 361);
            this.admin_usersList.TabIndex = 4;
            // 
            // admin_panel_menu
            // 
            this.admin_panel_menu.BackColor = System.Drawing.Color.DarkGray;
            this.admin_panel_menu.Controls.Add(this.admin_panel_buttons);
            this.admin_panel_menu.Controls.Add(this.admin_pb_menu);
            this.admin_panel_menu.Controls.Add(this.admin_btnHideMenu);
            this.admin_panel_menu.Location = new System.Drawing.Point(0, 0);
            this.admin_panel_menu.Name = "admin_panel_menu";
            this.admin_panel_menu.Size = new System.Drawing.Size(167, 466);
            this.admin_panel_menu.TabIndex = 5;
            // 
            // admin_panel_buttons
            // 
            this.admin_panel_buttons.BackColor = System.Drawing.Color.White;
            this.admin_panel_buttons.Controls.Add(this.admin_btnExit);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenStudentPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenUserPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenProfile);
            this.admin_panel_buttons.Location = new System.Drawing.Point(17, 155);
            this.admin_panel_buttons.Margin = new System.Windows.Forms.Padding(2);
            this.admin_panel_buttons.Name = "admin_panel_buttons";
            this.admin_panel_buttons.Size = new System.Drawing.Size(133, 282);
            this.admin_panel_buttons.TabIndex = 3;
            // 
            // admin_btnExit
            // 
            this.admin_btnExit.Location = new System.Drawing.Point(17, 239);
            this.admin_btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnExit.Name = "admin_btnExit";
            this.admin_btnExit.Size = new System.Drawing.Size(100, 32);
            this.admin_btnExit.TabIndex = 3;
            this.admin_btnExit.Text = "Log Out";
            this.admin_btnExit.UseVisualStyleBackColor = true;
            this.admin_btnExit.Click += new System.EventHandler(this.admin_btnExit_Click);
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
            // admin_btnHideMenu
            // 
            this.admin_btnHideMenu.Location = new System.Drawing.Point(131, 4);
            this.admin_btnHideMenu.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnHideMenu.Name = "admin_btnHideMenu";
            this.admin_btnHideMenu.Size = new System.Drawing.Size(33, 32);
            this.admin_btnHideMenu.TabIndex = 2;
            this.admin_btnHideMenu.Text = "X";
            this.admin_btnHideMenu.UseVisualStyleBackColor = true;
            // 
            // admin_panel_User
            // 
            this.admin_panel_User.Controls.Add(this.admin_btnSearch);
            this.admin_panel_User.Controls.Add(this.admin_lblUserName);
            this.admin_panel_User.Controls.Add(this.admin_txtUserName);
            this.admin_panel_User.Controls.Add(this.admin_cmbUserRole);
            this.admin_panel_User.Controls.Add(this.admin_btnDeleteUser);
            this.admin_panel_User.Controls.Add(this.admin_usersList);
            this.admin_panel_User.Location = new System.Drawing.Point(173, 4);
            this.admin_panel_User.Name = "admin_panel_User";
            this.admin_panel_User.Size = new System.Drawing.Size(624, 443);
            this.admin_panel_User.TabIndex = 6;
            // 
            // admin_cmbUserRole
            // 
            this.admin_cmbUserRole.FormattingEnabled = true;
            this.admin_cmbUserRole.Items.AddRange(new object[] {
            "Student",
            "Supervisor",
            "Human Resource",
            "Admin"});
            this.admin_cmbUserRole.Location = new System.Drawing.Point(6, 9);
            this.admin_cmbUserRole.Name = "admin_cmbUserRole";
            this.admin_cmbUserRole.Size = new System.Drawing.Size(157, 24);
            this.admin_cmbUserRole.TabIndex = 9;
            this.admin_cmbUserRole.Text = "Chose Role";
            this.admin_cmbUserRole.SelectedIndexChanged += new System.EventHandler(this.admin_cmbUserRole_SelectedIndexChanged);
            // 
            // admin_btnDeleteUser
            // 
            this.admin_btnDeleteUser.Location = new System.Drawing.Point(528, 406);
            this.admin_btnDeleteUser.Name = "admin_btnDeleteUser";
            this.admin_btnDeleteUser.Size = new System.Drawing.Size(84, 27);
            this.admin_btnDeleteUser.TabIndex = 8;
            this.admin_btnDeleteUser.Text = "Delete";
            this.admin_btnDeleteUser.UseVisualStyleBackColor = true;
            this.admin_btnDeleteUser.Click += new System.EventHandler(this.admin_btn_DeleteUser_Click);
            // 
            // admin_panelStudentProfile
            // 
            this.admin_panelStudentProfile.Controls.Add(this.admin_txtStudentContact);
            this.admin_panelStudentProfile.Controls.Add(this.admin_lblStudentContact);
            this.admin_panelStudentProfile.Controls.Add(this.admin_txtStudentEmail);
            this.admin_panelStudentProfile.Controls.Add(this.admin_lblStudentEmail);
            this.admin_panelStudentProfile.Controls.Add(this.textBox1);
            this.admin_panelStudentProfile.Controls.Add(this.admin_lblStudentName);
            this.admin_panelStudentProfile.Controls.Add(this.admin_btnDeleteStudent);
            this.admin_panelStudentProfile.Controls.Add(this.admin_lblStudent);
            this.admin_panelStudentProfile.Location = new System.Drawing.Point(803, 4);
            this.admin_panelStudentProfile.Name = "admin_panelStudentProfile";
            this.admin_panelStudentProfile.Size = new System.Drawing.Size(624, 443);
            this.admin_panelStudentProfile.TabIndex = 7;
            // 
            // admin_btnDeleteStudent
            // 
            this.admin_btnDeleteStudent.Location = new System.Drawing.Point(516, 390);
            this.admin_btnDeleteStudent.Name = "admin_btnDeleteStudent";
            this.admin_btnDeleteStudent.Size = new System.Drawing.Size(84, 27);
            this.admin_btnDeleteStudent.TabIndex = 7;
            this.admin_btnDeleteStudent.Text = "Delete";
            this.admin_btnDeleteStudent.UseVisualStyleBackColor = true;
            this.admin_btnDeleteStudent.Click += new System.EventHandler(this.admin_btn_DeleteStudent_Click);
            // 
            // admin_lblStudent
            // 
            this.admin_lblStudent.AutoSize = true;
            this.admin_lblStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin_lblStudent.Location = new System.Drawing.Point(13, 8);
            this.admin_lblStudent.Name = "admin_lblStudent";
            this.admin_lblStudent.Size = new System.Drawing.Size(154, 25);
            this.admin_lblStudent.TabIndex = 6;
            this.admin_lblStudent.Text = "Student Profile";
            // 
            // admin_txtUserName
            // 
            this.admin_txtUserName.Location = new System.Drawing.Point(275, 10);
            this.admin_txtUserName.Name = "admin_txtUserName";
            this.admin_txtUserName.Size = new System.Drawing.Size(172, 22);
            this.admin_txtUserName.TabIndex = 10;
            // 
            // admin_lblUserName
            // 
            this.admin_lblUserName.AutoSize = true;
            this.admin_lblUserName.Location = new System.Drawing.Point(212, 12);
            this.admin_lblUserName.Name = "admin_lblUserName";
            this.admin_lblUserName.Size = new System.Drawing.Size(47, 16);
            this.admin_lblUserName.TabIndex = 11;
            this.admin_lblUserName.Text = "Name:";
            // 
            // admin_btnSearch
            // 
            this.admin_btnSearch.Location = new System.Drawing.Point(503, 6);
            this.admin_btnSearch.Name = "admin_btnSearch";
            this.admin_btnSearch.Size = new System.Drawing.Size(109, 27);
            this.admin_btnSearch.TabIndex = 12;
            this.admin_btnSearch.Text = "Search";
            this.admin_btnSearch.UseVisualStyleBackColor = true;
            this.admin_btnSearch.Click += new System.EventHandler(this.admin_btnSearch_Click);
            // 
            // admin_lblStudentName
            // 
            this.admin_lblStudentName.AutoSize = true;
            this.admin_lblStudentName.Location = new System.Drawing.Point(12, 44);
            this.admin_lblStudentName.Name = "admin_lblStudentName";
            this.admin_lblStudentName.Size = new System.Drawing.Size(47, 16);
            this.admin_lblStudentName.TabIndex = 8;
            this.admin_lblStudentName.Text = "Name:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(88, 41);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(172, 22);
            this.textBox1.TabIndex = 13;
            // 
            // admin_txtStudentEmail
            // 
            this.admin_txtStudentEmail.Location = new System.Drawing.Point(88, 69);
            this.admin_txtStudentEmail.Name = "admin_txtStudentEmail";
            this.admin_txtStudentEmail.ReadOnly = true;
            this.admin_txtStudentEmail.Size = new System.Drawing.Size(172, 22);
            this.admin_txtStudentEmail.TabIndex = 15;
            // 
            // admin_lblStudentEmail
            // 
            this.admin_lblStudentEmail.AutoSize = true;
            this.admin_lblStudentEmail.Location = new System.Drawing.Point(12, 72);
            this.admin_lblStudentEmail.Name = "admin_lblStudentEmail";
            this.admin_lblStudentEmail.Size = new System.Drawing.Size(44, 16);
            this.admin_lblStudentEmail.TabIndex = 14;
            this.admin_lblStudentEmail.Text = "Email:";
            // 
            // admin_txtStudentContact
            // 
            this.admin_txtStudentContact.Location = new System.Drawing.Point(88, 97);
            this.admin_txtStudentContact.Name = "admin_txtStudentContact";
            this.admin_txtStudentContact.ReadOnly = true;
            this.admin_txtStudentContact.Size = new System.Drawing.Size(172, 22);
            this.admin_txtStudentContact.TabIndex = 17;
            // 
            // admin_lblStudentContact
            // 
            this.admin_lblStudentContact.AutoSize = true;
            this.admin_lblStudentContact.Location = new System.Drawing.Point(12, 100);
            this.admin_lblStudentContact.Name = "admin_lblStudentContact";
            this.admin_lblStudentContact.Size = new System.Drawing.Size(55, 16);
            this.admin_lblStudentContact.TabIndex = 16;
            this.admin_lblStudentContact.Text = "Contact:";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 450);
            this.Controls.Add(this.admin_panelStudentProfile);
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
            this.admin_panelStudentProfile.ResumeLayout(false);
            this.admin_panelStudentProfile.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView admin_usersList;
        private System.Windows.Forms.Panel admin_panel_menu;
        private System.Windows.Forms.Panel admin_panel_buttons;
        private System.Windows.Forms.Button admin_btnExit;
        private System.Windows.Forms.Button admin_btnOpenStudentPanel;
        private System.Windows.Forms.Button admin_btnOpenUserPanel;
        private System.Windows.Forms.Button admin_btnOpenProfile;
        private System.Windows.Forms.PictureBox admin_pb_menu;
        private System.Windows.Forms.Button admin_btnHideMenu;
        private System.Windows.Forms.Panel admin_panel_User;
        private System.Windows.Forms.Panel admin_panelStudentProfile;
        private System.Windows.Forms.Label admin_lblStudent;
        private System.Windows.Forms.Button admin_btnDeleteStudent;
        private System.Windows.Forms.Button admin_btnDeleteUser;
        private System.Windows.Forms.ComboBox admin_cmbUserRole;
        private System.Windows.Forms.Button admin_btnSearch;
        private System.Windows.Forms.Label admin_lblUserName;
        private System.Windows.Forms.TextBox admin_txtUserName;
        private System.Windows.Forms.Label admin_lblStudentName;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox admin_txtStudentContact;
        private System.Windows.Forms.Label admin_lblStudentContact;
        private System.Windows.Forms.TextBox admin_txtStudentEmail;
        private System.Windows.Forms.Label admin_lblStudentEmail;
    }
}