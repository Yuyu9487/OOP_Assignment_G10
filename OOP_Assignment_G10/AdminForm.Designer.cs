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
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.admin_panel_menu = new System.Windows.Forms.Panel();
            this.admin_panel_buttons = new System.Windows.Forms.Panel();
            this.admin_btnExit = new System.Windows.Forms.Button();
            this.admin_btnOpenCompanyPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenUserPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenProfile = new System.Windows.Forms.Button();
            this.admin_pb_menu = new System.Windows.Forms.PictureBox();
            this.admin_btnHideMenu = new System.Windows.Forms.Button();
            this.admin_panel_User = new System.Windows.Forms.Panel();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnUserSearch = new System.Windows.Forms.Button();
            this.lblUserNameFilter = new System.Windows.Forms.Label();
            this.txtUserNameFilter = new System.Windows.Forms.TextBox();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.admin_panelStudentProfile = new System.Windows.Forms.Panel();
            this.btnStudent_ChangePassword = new System.Windows.Forms.Button();
            this.btnStudentProfileReset = new System.Windows.Forms.Button();
            this.btnStudentChangeJob = new System.Windows.Forms.Button();
            this.btnStudentChangeSupervisor = new System.Windows.Forms.Button();
            this.btnStudentDelete = new System.Windows.Forms.Button();
            this.btnStudentProfileSave = new System.Windows.Forms.Button();
            this.grpStudent_Supervisor = new System.Windows.Forms.GroupBox();
            this.txtStudent_SupervisorContact = new System.Windows.Forms.TextBox();
            this.lblStudent_SupervisorContact = new System.Windows.Forms.Label();
            this.txtStudent_SupervisorEmail = new System.Windows.Forms.TextBox();
            this.lblStudent_SupervisorEmail = new System.Windows.Forms.Label();
            this.txtStudent_SupervisorName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtStudent_SupervisorID = new System.Windows.Forms.TextBox();
            this.lblStudent_SupervisorID = new System.Windows.Forms.Label();
            this.grpStudent_Job = new System.Windows.Forms.GroupBox();
            this.txtStudent_JobCompanyName = new System.Windows.Forms.TextBox();
            this.lblStudent_JobCompanyName = new System.Windows.Forms.Label();
            this.txtStudent_JobEndDate = new System.Windows.Forms.TextBox();
            this.lblStudent_JobEndDate = new System.Windows.Forms.Label();
            this.txtStudent_JobStartDate = new System.Windows.Forms.TextBox();
            this.lblStudent_JobStartDate = new System.Windows.Forms.Label();
            this.txtStudent_JobSalary = new System.Windows.Forms.TextBox();
            this.lblStudent_JobSalary = new System.Windows.Forms.Label();
            this.txtStudent_JobName = new System.Windows.Forms.TextBox();
            this.lblStudent_JobName = new System.Windows.Forms.Label();
            this.txtStudent_JobID = new System.Windows.Forms.TextBox();
            this.lblStudent_JobID = new System.Windows.Forms.Label();
            this.txtStudentUserID = new System.Windows.Forms.TextBox();
            this.lblStudentID = new System.Windows.Forms.Label();
            this.txtStudentContact = new System.Windows.Forms.TextBox();
            this.lblStudentContact = new System.Windows.Forms.Label();
            this.txtStudentEmail = new System.Windows.Forms.TextBox();
            this.lblStudentEmail = new System.Windows.Forms.Label();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.btnStudentClose = new System.Windows.Forms.Button();
            this.lblStudentProfile = new System.Windows.Forms.Label();
            this.admin_panel_Company = new System.Windows.Forms.Panel();
            this.btnEditCompany = new System.Windows.Forms.Button();
            this.btnCompanySearch = new System.Windows.Forms.Button();
            this.lblCompanyNameFilter = new System.Windows.Forms.Label();
            this.txtCompanyNameFilter = new System.Windows.Forms.TextBox();
            this.cmbCompanyLocation = new System.Windows.Forms.ComboBox();
            this.btnDeleteCompany = new System.Windows.Forms.Button();
            this.dgvCompanies = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.admin_panel_menu.SuspendLayout();
            this.admin_panel_buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).BeginInit();
            this.admin_panel_User.SuspendLayout();
            this.admin_panelStudentProfile.SuspendLayout();
            this.grpStudent_Supervisor.SuspendLayout();
            this.grpStudent_Job.SuspendLayout();
            this.admin_panel_Company.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(6, 39);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(615, 361);
            this.dgvUsers.TabIndex = 4;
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
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenCompanyPanel);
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
            // admin_btnOpenCompanyPanel
            // 
            this.admin_btnOpenCompanyPanel.Location = new System.Drawing.Point(17, 81);
            this.admin_btnOpenCompanyPanel.Margin = new System.Windows.Forms.Padding(2);
            this.admin_btnOpenCompanyPanel.Name = "admin_btnOpenCompanyPanel";
            this.admin_btnOpenCompanyPanel.Size = new System.Drawing.Size(100, 32);
            this.admin_btnOpenCompanyPanel.TabIndex = 2;
            this.admin_btnOpenCompanyPanel.Text = "Company";
            this.admin_btnOpenCompanyPanel.UseVisualStyleBackColor = true;
            this.admin_btnOpenCompanyPanel.Click += new System.EventHandler(this.admin_btnOpenCompanyPanel_Click);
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
            this.admin_panel_User.Controls.Add(this.btnEditUser);
            this.admin_panel_User.Controls.Add(this.btnUserSearch);
            this.admin_panel_User.Controls.Add(this.lblUserNameFilter);
            this.admin_panel_User.Controls.Add(this.txtUserNameFilter);
            this.admin_panel_User.Controls.Add(this.cmbUserRole);
            this.admin_panel_User.Controls.Add(this.btnDeleteUser);
            this.admin_panel_User.Controls.Add(this.dgvUsers);
            this.admin_panel_User.Location = new System.Drawing.Point(173, 4);
            this.admin_panel_User.Name = "admin_panel_User";
            this.admin_panel_User.Size = new System.Drawing.Size(624, 443);
            this.admin_panel_User.TabIndex = 6;
            this.admin_panel_User.Visible = false;
            // 
            // btnEditUser
            // 
            this.btnEditUser.Location = new System.Drawing.Point(6, 407);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(84, 27);
            this.btnEditUser.TabIndex = 13;
            this.btnEditUser.Text = "Edit";
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new System.EventHandler(this.btnUserList_EditUser_Click);
            // 
            // btnUserSearch
            // 
            this.btnUserSearch.Location = new System.Drawing.Point(503, 6);
            this.btnUserSearch.Name = "btnUserSearch";
            this.btnUserSearch.Size = new System.Drawing.Size(109, 27);
            this.btnUserSearch.TabIndex = 12;
            this.btnUserSearch.Text = "Search";
            this.btnUserSearch.UseVisualStyleBackColor = true;
            this.btnUserSearch.Click += new System.EventHandler(this.btnUserSearch_Click);
            // 
            // lblUserNameFilter
            // 
            this.lblUserNameFilter.AutoSize = true;
            this.lblUserNameFilter.Location = new System.Drawing.Point(212, 12);
            this.lblUserNameFilter.Name = "lblUserNameFilter";
            this.lblUserNameFilter.Size = new System.Drawing.Size(47, 16);
            this.lblUserNameFilter.TabIndex = 11;
            this.lblUserNameFilter.Text = "Name:";
            // 
            // txtUserNameFilter
            // 
            this.txtUserNameFilter.Location = new System.Drawing.Point(275, 10);
            this.txtUserNameFilter.Name = "txtUserNameFilter";
            this.txtUserNameFilter.Size = new System.Drawing.Size(172, 22);
            this.txtUserNameFilter.TabIndex = 10;
            // 
            // cmbUserRole
            // 
            this.cmbUserRole.FormattingEnabled = true;
            this.cmbUserRole.Items.AddRange(new object[] {
            "All",
            "Student",
            "Supervisor",
            "Human Resource",
            "Admin"});
            this.cmbUserRole.Location = new System.Drawing.Point(6, 9);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(157, 24);
            this.cmbUserRole.TabIndex = 9;
            this.cmbUserRole.Text = "Chose Role";
            this.cmbUserRole.SelectedIndexChanged += new System.EventHandler(this.cmbUserRole_SelectedIndexChanged);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Location = new System.Drawing.Point(528, 406);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteUser.TabIndex = 8;
            this.btnDeleteUser.Text = "Delete";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btn_DeleteUser_Click);
            // 
            // admin_panelStudentProfile
            // 
            this.admin_panelStudentProfile.Controls.Add(this.btnStudent_ChangePassword);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentProfileReset);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentChangeJob);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentChangeSupervisor);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentDelete);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentProfileSave);
            this.admin_panelStudentProfile.Controls.Add(this.grpStudent_Supervisor);
            this.admin_panelStudentProfile.Controls.Add(this.grpStudent_Job);
            this.admin_panelStudentProfile.Controls.Add(this.txtStudentUserID);
            this.admin_panelStudentProfile.Controls.Add(this.lblStudentID);
            this.admin_panelStudentProfile.Controls.Add(this.txtStudentContact);
            this.admin_panelStudentProfile.Controls.Add(this.lblStudentContact);
            this.admin_panelStudentProfile.Controls.Add(this.txtStudentEmail);
            this.admin_panelStudentProfile.Controls.Add(this.lblStudentEmail);
            this.admin_panelStudentProfile.Controls.Add(this.txtStudentName);
            this.admin_panelStudentProfile.Controls.Add(this.lblStudentName);
            this.admin_panelStudentProfile.Controls.Add(this.btnStudentClose);
            this.admin_panelStudentProfile.Controls.Add(this.lblStudentProfile);
            this.admin_panelStudentProfile.Location = new System.Drawing.Point(803, 4);
            this.admin_panelStudentProfile.Name = "admin_panelStudentProfile";
            this.admin_panelStudentProfile.Size = new System.Drawing.Size(624, 443);
            this.admin_panelStudentProfile.TabIndex = 7;
            this.admin_panelStudentProfile.Visible = false;
            // 
            // btnStudent_ChangePassword
            // 
            this.btnStudent_ChangePassword.Location = new System.Drawing.Point(347, 141);
            this.btnStudent_ChangePassword.Name = "btnStudent_ChangePassword";
            this.btnStudent_ChangePassword.Size = new System.Drawing.Size(149, 27);
            this.btnStudent_ChangePassword.TabIndex = 34;
            this.btnStudent_ChangePassword.Text = "Change Password";
            this.btnStudent_ChangePassword.UseVisualStyleBackColor = true;
            this.btnStudent_ChangePassword.Click += new System.EventHandler(this.btnStudent_ChangePassword_Click);
            // 
            // btnStudentProfileReset
            // 
            this.btnStudentProfileReset.Location = new System.Drawing.Point(102, 406);
            this.btnStudentProfileReset.Name = "btnStudentProfileReset";
            this.btnStudentProfileReset.Size = new System.Drawing.Size(84, 27);
            this.btnStudentProfileReset.TabIndex = 33;
            this.btnStudentProfileReset.Text = "Reset";
            this.btnStudentProfileReset.UseVisualStyleBackColor = true;
            this.btnStudentProfileReset.Click += new System.EventHandler(this.btnStudentProfileReset_Click);
            // 
            // btnStudentChangeJob
            // 
            this.btnStudentChangeJob.Location = new System.Drawing.Point(18, 141);
            this.btnStudentChangeJob.Name = "btnStudentChangeJob";
            this.btnStudentChangeJob.Size = new System.Drawing.Size(149, 27);
            this.btnStudentChangeJob.TabIndex = 32;
            this.btnStudentChangeJob.Text = "Change Job";
            this.btnStudentChangeJob.UseVisualStyleBackColor = true;
            this.btnStudentChangeJob.Click += new System.EventHandler(this.btnStudentChangeJob_Click);
            // 
            // btnStudentChangeSupervisor
            // 
            this.btnStudentChangeSupervisor.Location = new System.Drawing.Point(182, 141);
            this.btnStudentChangeSupervisor.Name = "btnStudentChangeSupervisor";
            this.btnStudentChangeSupervisor.Size = new System.Drawing.Size(149, 27);
            this.btnStudentChangeSupervisor.TabIndex = 31;
            this.btnStudentChangeSupervisor.Text = "Change Supervisor";
            this.btnStudentChangeSupervisor.UseVisualStyleBackColor = true;
            // 
            // btnStudentDelete
            // 
            this.btnStudentDelete.ForeColor = System.Drawing.Color.Red;
            this.btnStudentDelete.Location = new System.Drawing.Point(516, 407);
            this.btnStudentDelete.Name = "btnStudentDelete";
            this.btnStudentDelete.Size = new System.Drawing.Size(84, 27);
            this.btnStudentDelete.TabIndex = 30;
            this.btnStudentDelete.Text = "Delete";
            this.btnStudentDelete.UseVisualStyleBackColor = true;
            // 
            // btnStudentProfileSave
            // 
            this.btnStudentProfileSave.Location = new System.Drawing.Point(12, 406);
            this.btnStudentProfileSave.Name = "btnStudentProfileSave";
            this.btnStudentProfileSave.Size = new System.Drawing.Size(84, 27);
            this.btnStudentProfileSave.TabIndex = 13;
            this.btnStudentProfileSave.Text = "Save";
            this.btnStudentProfileSave.UseVisualStyleBackColor = true;
            this.btnStudentProfileSave.Click += new System.EventHandler(this.btnStudentProfileSave_Click);
            // 
            // grpStudent_Supervisor
            // 
            this.grpStudent_Supervisor.Controls.Add(this.txtStudent_SupervisorContact);
            this.grpStudent_Supervisor.Controls.Add(this.lblStudent_SupervisorContact);
            this.grpStudent_Supervisor.Controls.Add(this.txtStudent_SupervisorEmail);
            this.grpStudent_Supervisor.Controls.Add(this.lblStudent_SupervisorEmail);
            this.grpStudent_Supervisor.Controls.Add(this.txtStudent_SupervisorName);
            this.grpStudent_Supervisor.Controls.Add(this.label4);
            this.grpStudent_Supervisor.Controls.Add(this.txtStudent_SupervisorID);
            this.grpStudent_Supervisor.Controls.Add(this.lblStudent_SupervisorID);
            this.grpStudent_Supervisor.Location = new System.Drawing.Point(12, 302);
            this.grpStudent_Supervisor.Name = "grpStudent_Supervisor";
            this.grpStudent_Supervisor.Size = new System.Drawing.Size(588, 86);
            this.grpStudent_Supervisor.TabIndex = 29;
            this.grpStudent_Supervisor.TabStop = false;
            this.grpStudent_Supervisor.Text = "Supervisor";
            // 
            // txtStudent_SupervisorContact
            // 
            this.txtStudent_SupervisorContact.Location = new System.Drawing.Point(385, 49);
            this.txtStudent_SupervisorContact.Name = "txtStudent_SupervisorContact";
            this.txtStudent_SupervisorContact.ReadOnly = true;
            this.txtStudent_SupervisorContact.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_SupervisorContact.TabIndex = 28;
            // 
            // lblStudent_SupervisorContact
            // 
            this.lblStudent_SupervisorContact.AutoSize = true;
            this.lblStudent_SupervisorContact.Location = new System.Drawing.Point(304, 55);
            this.lblStudent_SupervisorContact.Name = "lblStudent_SupervisorContact";
            this.lblStudent_SupervisorContact.Size = new System.Drawing.Size(55, 16);
            this.lblStudent_SupervisorContact.TabIndex = 27;
            this.lblStudent_SupervisorContact.Text = "Contact:";
            // 
            // txtStudent_SupervisorEmail
            // 
            this.txtStudent_SupervisorEmail.Location = new System.Drawing.Point(385, 21);
            this.txtStudent_SupervisorEmail.Name = "txtStudent_SupervisorEmail";
            this.txtStudent_SupervisorEmail.ReadOnly = true;
            this.txtStudent_SupervisorEmail.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_SupervisorEmail.TabIndex = 26;
            // 
            // lblStudent_SupervisorEmail
            // 
            this.lblStudent_SupervisorEmail.AutoSize = true;
            this.lblStudent_SupervisorEmail.Location = new System.Drawing.Point(304, 24);
            this.lblStudent_SupervisorEmail.Name = "lblStudent_SupervisorEmail";
            this.lblStudent_SupervisorEmail.Size = new System.Drawing.Size(44, 16);
            this.lblStudent_SupervisorEmail.TabIndex = 25;
            this.lblStudent_SupervisorEmail.Text = "Email:";
            // 
            // txtStudent_SupervisorName
            // 
            this.txtStudent_SupervisorName.Location = new System.Drawing.Point(80, 49);
            this.txtStudent_SupervisorName.Name = "txtStudent_SupervisorName";
            this.txtStudent_SupervisorName.ReadOnly = true;
            this.txtStudent_SupervisorName.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_SupervisorName.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 21;
            this.label4.Text = "Name:";
            // 
            // txtStudent_SupervisorID
            // 
            this.txtStudent_SupervisorID.Location = new System.Drawing.Point(80, 21);
            this.txtStudent_SupervisorID.Name = "txtStudent_SupervisorID";
            this.txtStudent_SupervisorID.ReadOnly = true;
            this.txtStudent_SupervisorID.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_SupervisorID.TabIndex = 21;
            // 
            // lblStudent_SupervisorID
            // 
            this.lblStudent_SupervisorID.AutoSize = true;
            this.lblStudent_SupervisorID.Location = new System.Drawing.Point(6, 27);
            this.lblStudent_SupervisorID.Name = "lblStudent_SupervisorID";
            this.lblStudent_SupervisorID.Size = new System.Drawing.Size(23, 16);
            this.lblStudent_SupervisorID.TabIndex = 21;
            this.lblStudent_SupervisorID.Text = "ID:";
            // 
            // grpStudent_Job
            // 
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobCompanyName);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobCompanyName);
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobEndDate);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobEndDate);
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobStartDate);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobStartDate);
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobSalary);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobSalary);
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobName);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobName);
            this.grpStudent_Job.Controls.Add(this.txtStudent_JobID);
            this.grpStudent_Job.Controls.Add(this.lblStudent_JobID);
            this.grpStudent_Job.Location = new System.Drawing.Point(12, 174);
            this.grpStudent_Job.Name = "grpStudent_Job";
            this.grpStudent_Job.Size = new System.Drawing.Size(588, 122);
            this.grpStudent_Job.TabIndex = 20;
            this.grpStudent_Job.TabStop = false;
            this.grpStudent_Job.Text = "Job";
            // 
            // txtStudent_JobCompanyName
            // 
            this.txtStudent_JobCompanyName.Location = new System.Drawing.Point(385, 21);
            this.txtStudent_JobCompanyName.Name = "txtStudent_JobCompanyName";
            this.txtStudent_JobCompanyName.ReadOnly = true;
            this.txtStudent_JobCompanyName.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobCompanyName.TabIndex = 30;
            // 
            // lblStudent_JobCompanyName
            // 
            this.lblStudent_JobCompanyName.AutoSize = true;
            this.lblStudent_JobCompanyName.Location = new System.Drawing.Point(304, 24);
            this.lblStudent_JobCompanyName.Name = "lblStudent_JobCompanyName";
            this.lblStudent_JobCompanyName.Size = new System.Drawing.Size(68, 16);
            this.lblStudent_JobCompanyName.TabIndex = 29;
            this.lblStudent_JobCompanyName.Text = "Company:";
            // 
            // txtStudent_JobEndDate
            // 
            this.txtStudent_JobEndDate.Location = new System.Drawing.Point(385, 77);
            this.txtStudent_JobEndDate.Name = "txtStudent_JobEndDate";
            this.txtStudent_JobEndDate.ReadOnly = true;
            this.txtStudent_JobEndDate.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobEndDate.TabIndex = 28;
            // 
            // lblStudent_JobEndDate
            // 
            this.lblStudent_JobEndDate.AutoSize = true;
            this.lblStudent_JobEndDate.Location = new System.Drawing.Point(304, 83);
            this.lblStudent_JobEndDate.Name = "lblStudent_JobEndDate";
            this.lblStudent_JobEndDate.Size = new System.Drawing.Size(66, 16);
            this.lblStudent_JobEndDate.TabIndex = 27;
            this.lblStudent_JobEndDate.Text = "End Date:";
            // 
            // txtStudent_JobStartDate
            // 
            this.txtStudent_JobStartDate.Location = new System.Drawing.Point(385, 49);
            this.txtStudent_JobStartDate.Name = "txtStudent_JobStartDate";
            this.txtStudent_JobStartDate.ReadOnly = true;
            this.txtStudent_JobStartDate.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobStartDate.TabIndex = 26;
            // 
            // lblStudent_JobStartDate
            // 
            this.lblStudent_JobStartDate.AutoSize = true;
            this.lblStudent_JobStartDate.Location = new System.Drawing.Point(304, 52);
            this.lblStudent_JobStartDate.Name = "lblStudent_JobStartDate";
            this.lblStudent_JobStartDate.Size = new System.Drawing.Size(69, 16);
            this.lblStudent_JobStartDate.TabIndex = 25;
            this.lblStudent_JobStartDate.Text = "Start Date:";
            // 
            // txtStudent_JobSalary
            // 
            this.txtStudent_JobSalary.Location = new System.Drawing.Point(80, 77);
            this.txtStudent_JobSalary.Name = "txtStudent_JobSalary";
            this.txtStudent_JobSalary.ReadOnly = true;
            this.txtStudent_JobSalary.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobSalary.TabIndex = 24;
            // 
            // lblStudent_JobSalary
            // 
            this.lblStudent_JobSalary.AutoSize = true;
            this.lblStudent_JobSalary.Location = new System.Drawing.Point(8, 83);
            this.lblStudent_JobSalary.Name = "lblStudent_JobSalary";
            this.lblStudent_JobSalary.Size = new System.Drawing.Size(49, 16);
            this.lblStudent_JobSalary.TabIndex = 23;
            this.lblStudent_JobSalary.Text = "Salary:";
            // 
            // txtStudent_JobName
            // 
            this.txtStudent_JobName.Location = new System.Drawing.Point(80, 49);
            this.txtStudent_JobName.Name = "txtStudent_JobName";
            this.txtStudent_JobName.ReadOnly = true;
            this.txtStudent_JobName.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobName.TabIndex = 22;
            // 
            // lblStudent_JobName
            // 
            this.lblStudent_JobName.AutoSize = true;
            this.lblStudent_JobName.Location = new System.Drawing.Point(8, 55);
            this.lblStudent_JobName.Name = "lblStudent_JobName";
            this.lblStudent_JobName.Size = new System.Drawing.Size(47, 16);
            this.lblStudent_JobName.TabIndex = 21;
            this.lblStudent_JobName.Text = "Name:";
            // 
            // txtStudent_JobID
            // 
            this.txtStudent_JobID.Location = new System.Drawing.Point(80, 21);
            this.txtStudent_JobID.Name = "txtStudent_JobID";
            this.txtStudent_JobID.ReadOnly = true;
            this.txtStudent_JobID.Size = new System.Drawing.Size(172, 22);
            this.txtStudent_JobID.TabIndex = 21;
            // 
            // lblStudent_JobID
            // 
            this.lblStudent_JobID.AutoSize = true;
            this.lblStudent_JobID.Location = new System.Drawing.Point(6, 27);
            this.lblStudent_JobID.Name = "lblStudent_JobID";
            this.lblStudent_JobID.Size = new System.Drawing.Size(23, 16);
            this.lblStudent_JobID.TabIndex = 21;
            this.lblStudent_JobID.Text = "ID:";
            // 
            // txtStudentUserID
            // 
            this.txtStudentUserID.Location = new System.Drawing.Point(92, 44);
            this.txtStudentUserID.Name = "txtStudentUserID";
            this.txtStudentUserID.ReadOnly = true;
            this.txtStudentUserID.Size = new System.Drawing.Size(172, 22);
            this.txtStudentUserID.TabIndex = 19;
            // 
            // lblStudentID
            // 
            this.lblStudentID.AutoSize = true;
            this.lblStudentID.Location = new System.Drawing.Point(16, 47);
            this.lblStudentID.Name = "lblStudentID";
            this.lblStudentID.Size = new System.Drawing.Size(23, 16);
            this.lblStudentID.TabIndex = 18;
            this.lblStudentID.Text = "ID:";
            // 
            // txtStudentContact
            // 
            this.txtStudentContact.Location = new System.Drawing.Point(92, 105);
            this.txtStudentContact.Name = "txtStudentContact";
            this.txtStudentContact.Size = new System.Drawing.Size(281, 22);
            this.txtStudentContact.TabIndex = 17;
            // 
            // lblStudentContact
            // 
            this.lblStudentContact.AutoSize = true;
            this.lblStudentContact.Location = new System.Drawing.Point(15, 108);
            this.lblStudentContact.Name = "lblStudentContact";
            this.lblStudentContact.Size = new System.Drawing.Size(55, 16);
            this.lblStudentContact.TabIndex = 16;
            this.lblStudentContact.Text = "Contact:";
            // 
            // txtStudentEmail
            // 
            this.txtStudentEmail.Location = new System.Drawing.Point(92, 74);
            this.txtStudentEmail.Name = "txtStudentEmail";
            this.txtStudentEmail.Size = new System.Drawing.Size(281, 22);
            this.txtStudentEmail.TabIndex = 15;
            // 
            // lblStudentEmail
            // 
            this.lblStudentEmail.AutoSize = true;
            this.lblStudentEmail.Location = new System.Drawing.Point(16, 77);
            this.lblStudentEmail.Name = "lblStudentEmail";
            this.lblStudentEmail.Size = new System.Drawing.Size(44, 16);
            this.lblStudentEmail.TabIndex = 14;
            this.lblStudentEmail.Text = "Email:";
            // 
            // txtStudentName
            // 
            this.txtStudentName.Location = new System.Drawing.Point(397, 44);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(172, 22);
            this.txtStudentName.TabIndex = 13;
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Location = new System.Drawing.Point(316, 47);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(47, 16);
            this.lblStudentName.TabIndex = 8;
            this.lblStudentName.Text = "Name:";
            // 
            // btnStudentClose
            // 
            this.btnStudentClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentClose.ForeColor = System.Drawing.Color.Red;
            this.btnStudentClose.Location = new System.Drawing.Point(529, 8);
            this.btnStudentClose.Name = "btnStudentClose";
            this.btnStudentClose.Size = new System.Drawing.Size(84, 27);
            this.btnStudentClose.TabIndex = 7;
            this.btnStudentClose.Text = "Close";
            this.btnStudentClose.UseVisualStyleBackColor = true;
            this.btnStudentClose.Click += new System.EventHandler(this.admin_btnStudentClose_Click);
            // 
            // lblStudentProfile
            // 
            this.lblStudentProfile.AutoSize = true;
            this.lblStudentProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentProfile.Location = new System.Drawing.Point(13, 8);
            this.lblStudentProfile.Name = "lblStudentProfile";
            this.lblStudentProfile.Size = new System.Drawing.Size(154, 25);
            this.lblStudentProfile.TabIndex = 6;
            this.lblStudentProfile.Text = "Student Profile";
            // 
            // admin_panel_Company
            // 
            this.admin_panel_Company.Controls.Add(this.btnEditCompany);
            this.admin_panel_Company.Controls.Add(this.btnCompanySearch);
            this.admin_panel_Company.Controls.Add(this.lblCompanyNameFilter);
            this.admin_panel_Company.Controls.Add(this.txtCompanyNameFilter);
            this.admin_panel_Company.Controls.Add(this.cmbCompanyLocation);
            this.admin_panel_Company.Controls.Add(this.btnDeleteCompany);
            this.admin_panel_Company.Controls.Add(this.dgvCompanies);
            this.admin_panel_Company.Location = new System.Drawing.Point(173, 4);
            this.admin_panel_Company.Name = "admin_panel_Company";
            this.admin_panel_Company.Size = new System.Drawing.Size(624, 443);
            this.admin_panel_Company.TabIndex = 14;
            this.admin_panel_Company.Visible = false;
            // 
            // btnEditCompany
            // 
            this.btnEditCompany.Location = new System.Drawing.Point(6, 407);
            this.btnEditCompany.Name = "btnEditCompany";
            this.btnEditCompany.Size = new System.Drawing.Size(84, 27);
            this.btnEditCompany.TabIndex = 13;
            this.btnEditCompany.Text = "Edit";
            this.btnEditCompany.UseVisualStyleBackColor = true;
            // 
            // btnCompanySearch
            // 
            this.btnCompanySearch.Location = new System.Drawing.Point(503, 6);
            this.btnCompanySearch.Name = "btnCompanySearch";
            this.btnCompanySearch.Size = new System.Drawing.Size(109, 27);
            this.btnCompanySearch.TabIndex = 12;
            this.btnCompanySearch.Text = "Search";
            this.btnCompanySearch.UseVisualStyleBackColor = true;
            this.btnCompanySearch.Click += new System.EventHandler(this.btnCompanySearch_Click);
            // 
            // lblCompanyNameFilter
            // 
            this.lblCompanyNameFilter.AutoSize = true;
            this.lblCompanyNameFilter.Location = new System.Drawing.Point(212, 12);
            this.lblCompanyNameFilter.Name = "lblCompanyNameFilter";
            this.lblCompanyNameFilter.Size = new System.Drawing.Size(47, 16);
            this.lblCompanyNameFilter.TabIndex = 11;
            this.lblCompanyNameFilter.Text = "Name:";
            // 
            // txtCompanyNameFilter
            // 
            this.txtCompanyNameFilter.Location = new System.Drawing.Point(275, 10);
            this.txtCompanyNameFilter.Name = "txtCompanyNameFilter";
            this.txtCompanyNameFilter.Size = new System.Drawing.Size(172, 22);
            this.txtCompanyNameFilter.TabIndex = 10;
            // 
            // cmbCompanyLocation
            // 
            this.cmbCompanyLocation.FormattingEnabled = true;
            this.cmbCompanyLocation.Items.AddRange(new object[] {
            "All",
            "Student",
            "Supervisor",
            "Human Resource",
            "Admin"});
            this.cmbCompanyLocation.Location = new System.Drawing.Point(6, 9);
            this.cmbCompanyLocation.Name = "cmbCompanyLocation";
            this.cmbCompanyLocation.Size = new System.Drawing.Size(157, 24);
            this.cmbCompanyLocation.TabIndex = 9;
            this.cmbCompanyLocation.Text = "Chose Role";
            // 
            // btnDeleteCompany
            // 
            this.btnDeleteCompany.Location = new System.Drawing.Point(528, 406);
            this.btnDeleteCompany.Name = "btnDeleteCompany";
            this.btnDeleteCompany.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteCompany.TabIndex = 8;
            this.btnDeleteCompany.Text = "Delete";
            this.btnDeleteCompany.UseVisualStyleBackColor = true;
            // 
            // dgvCompanies
            // 
            this.dgvCompanies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompanies.Location = new System.Drawing.Point(6, 39);
            this.dgvCompanies.MultiSelect = false;
            this.dgvCompanies.Name = "dgvCompanies";
            this.dgvCompanies.ReadOnly = true;
            this.dgvCompanies.RowHeadersWidth = 51;
            this.dgvCompanies.RowTemplate.Height = 24;
            this.dgvCompanies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanies.Size = new System.Drawing.Size(615, 361);
            this.dgvCompanies.TabIndex = 4;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 450);
            this.Controls.Add(this.admin_panel_Company);
            this.Controls.Add(this.admin_panelStudentProfile);
            this.Controls.Add(this.admin_panel_menu);
            this.Controls.Add(this.admin_panel_User);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.admin_panel_menu.ResumeLayout(false);
            this.admin_panel_buttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).EndInit();
            this.admin_panel_User.ResumeLayout(false);
            this.admin_panel_User.PerformLayout();
            this.admin_panelStudentProfile.ResumeLayout(false);
            this.admin_panelStudentProfile.PerformLayout();
            this.grpStudent_Supervisor.ResumeLayout(false);
            this.grpStudent_Supervisor.PerformLayout();
            this.grpStudent_Job.ResumeLayout(false);
            this.grpStudent_Job.PerformLayout();
            this.admin_panel_Company.ResumeLayout(false);
            this.admin_panel_Company.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel admin_panel_menu;
        private System.Windows.Forms.Panel admin_panel_buttons;
        private System.Windows.Forms.Button admin_btnExit;
        private System.Windows.Forms.Button admin_btnOpenCompanyPanel;
        private System.Windows.Forms.Button admin_btnOpenUserPanel;
        private System.Windows.Forms.Button admin_btnOpenProfile;
        private System.Windows.Forms.PictureBox admin_pb_menu;
        private System.Windows.Forms.Button admin_btnHideMenu;
        private System.Windows.Forms.Panel admin_panel_User;
        private System.Windows.Forms.Panel admin_panelStudentProfile;
        private System.Windows.Forms.Label lblStudentProfile;
        private System.Windows.Forms.Button btnStudentClose;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.ComboBox cmbUserRole;
        private System.Windows.Forms.Button btnUserSearch;
        private System.Windows.Forms.Label lblUserNameFilter;
        private System.Windows.Forms.TextBox txtUserNameFilter;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtStudentContact;
        private System.Windows.Forms.Label lblStudentContact;
        private System.Windows.Forms.TextBox txtStudentEmail;
        private System.Windows.Forms.Label lblStudentEmail;
        private System.Windows.Forms.TextBox txtStudentUserID;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.GroupBox grpStudent_Job;
        private System.Windows.Forms.TextBox txtStudent_JobID;
        private System.Windows.Forms.Label lblStudent_JobID;
        private System.Windows.Forms.TextBox txtStudent_JobName;
        private System.Windows.Forms.Label lblStudent_JobName;
        private System.Windows.Forms.TextBox txtStudent_JobStartDate;
        private System.Windows.Forms.Label lblStudent_JobStartDate;
        private System.Windows.Forms.TextBox txtStudent_JobSalary;
        private System.Windows.Forms.Label lblStudent_JobSalary;
        private System.Windows.Forms.GroupBox grpStudent_Supervisor;
        private System.Windows.Forms.TextBox txtStudent_SupervisorContact;
        private System.Windows.Forms.Label lblStudent_SupervisorContact;
        private System.Windows.Forms.TextBox txtStudent_SupervisorEmail;
        private System.Windows.Forms.Label lblStudent_SupervisorEmail;
        private System.Windows.Forms.TextBox txtStudent_SupervisorName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtStudent_SupervisorID;
        private System.Windows.Forms.Label lblStudent_SupervisorID;
        private System.Windows.Forms.TextBox txtStudent_JobCompanyName;
        private System.Windows.Forms.Label lblStudent_JobCompanyName;
        private System.Windows.Forms.TextBox txtStudent_JobEndDate;
        private System.Windows.Forms.Label lblStudent_JobEndDate;
        private System.Windows.Forms.Button btnStudentChangeSupervisor;
        private System.Windows.Forms.Button btnStudentDelete;
        private System.Windows.Forms.Button btnStudentProfileSave;
        private System.Windows.Forms.Button btnStudentProfileReset;
        private System.Windows.Forms.Button btnStudentChangeJob;
        private System.Windows.Forms.Button btnStudent_ChangePassword;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Panel admin_panel_Company;
        private System.Windows.Forms.Button btnEditCompany;
        private System.Windows.Forms.Button btnCompanySearch;
        private System.Windows.Forms.Label lblCompanyNameFilter;
        private System.Windows.Forms.TextBox txtCompanyNameFilter;
        private System.Windows.Forms.ComboBox cmbCompanyLocation;
        private System.Windows.Forms.Button btnDeleteCompany;
        private System.Windows.Forms.DataGridView dgvCompanies;
    }
}