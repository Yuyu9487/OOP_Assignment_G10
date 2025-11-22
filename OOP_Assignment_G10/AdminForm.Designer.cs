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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.panelUser = new System.Windows.Forms.Panel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnUserSearch = new System.Windows.Forms.Button();
            this.lblUserNameFilter = new System.Windows.Forms.Label();
            this.txtUserNameFilter = new System.Windows.Forms.TextBox();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.panelCompany = new System.Windows.Forms.Panel();
            this.btnAddCompany = new System.Windows.Forms.Button();
            this.btnEditCompany = new System.Windows.Forms.Button();
            this.btnCompanySearch = new System.Windows.Forms.Button();
            this.lblCompanyNameFilter = new System.Windows.Forms.Label();
            this.txtCompanyNameFilter = new System.Windows.Forms.TextBox();
            this.cmbCompanyLocation = new System.Windows.Forms.ComboBox();
            this.btnDeleteCompany = new System.Windows.Forms.Button();
            this.dgvCompanies = new System.Windows.Forms.DataGridView();
            this.panelProfile = new System.Windows.Forms.Panel();
            this.btnProfileChangePassword = new System.Windows.Forms.Button();
            this.btnProfileEdit = new System.Windows.Forms.Button();
            this.lblProfileContact = new System.Windows.Forms.Label();
            this.txtProfileContact = new System.Windows.Forms.TextBox();
            this.lblProfileEmail = new System.Windows.Forms.Label();
            this.txtProfileEmail = new System.Windows.Forms.TextBox();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.txtProfileName = new System.Windows.Forms.TextBox();
            this.lblAdminProfile = new System.Windows.Forms.Label();
            this.panelJob = new System.Windows.Forms.Panel();
            this.btnEditJob = new System.Windows.Forms.Button();
            this.btnSearchJob = new System.Windows.Forms.Button();
            this.lblJobName = new System.Windows.Forms.Label();
            this.txtJobName = new System.Windows.Forms.TextBox();
            this.cmbJobCompany = new System.Windows.Forms.ComboBox();
            this.btnDeleteJob = new System.Windows.Forms.Button();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.panelApplication = new System.Windows.Forms.Panel();
            this.btnSearchApplication = new System.Windows.Forms.Button();
            this.lblApplicationJobName = new System.Windows.Forms.Label();
            this.txtApplicationJobName = new System.Windows.Forms.TextBox();
            this.cmbApplicationCompany = new System.Windows.Forms.ComboBox();
            this.btnDeleteApplication = new System.Windows.Forms.Button();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelMenuButtons = new System.Windows.Forms.Panel();
            this.btnOpenApplicationPanel = new System.Windows.Forms.Button();
            this.btnOpenReportPanel = new System.Windows.Forms.Button();
            this.btnOpenJobPanel = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnOpenCompanyPanel = new System.Windows.Forms.Button();
            this.btnOpenUserPanel = new System.Windows.Forms.Button();
            this.btnOpenProfile = new System.Windows.Forms.Button();
            this.admin_pb_menu = new System.Windows.Forms.PictureBox();
            this.btnHideMenu = new System.Windows.Forms.Button();
            this.panelReport = new System.Windows.Forms.Panel();
            this.chartApplication = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartJob = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCompany = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartStudent = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnOpenMenu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.panelUser.SuspendLayout();
            this.panelCompany.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).BeginInit();
            this.panelProfile.SuspendLayout();
            this.panelJob.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.panelApplication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.panelMenuButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).BeginInit();
            this.panelReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartApplication)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartJob)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCompany)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(6, 39);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(951, 543);
            this.dgvUsers.TabIndex = 4;
            // 
            // panelUser
            // 
            this.panelUser.Controls.Add(this.btnAddUser);
            this.panelUser.Controls.Add(this.btnEditUser);
            this.panelUser.Controls.Add(this.btnUserSearch);
            this.panelUser.Controls.Add(this.lblUserNameFilter);
            this.panelUser.Controls.Add(this.txtUserNameFilter);
            this.panelUser.Controls.Add(this.cmbUserRole);
            this.panelUser.Controls.Add(this.btnDeleteUser);
            this.panelUser.Controls.Add(this.dgvUsers);
            this.panelUser.Location = new System.Drawing.Point(173, 0);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(960, 626);
            this.panelUser.TabIndex = 6;
            this.panelUser.Visible = false;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(6, 588);
            this.btnAddUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(78, 27);
            this.btnAddUser.TabIndex = 15;
            this.btnAddUser.Text = "Add";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Location = new System.Drawing.Point(88, 588);
            this.btnEditUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(84, 27);
            this.btnEditUser.TabIndex = 13;
            this.btnEditUser.Text = "Edit";
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new System.EventHandler(this.btnUserList_EditUser_Click);
            // 
            // btnUserSearch
            // 
            this.btnUserSearch.Location = new System.Drawing.Point(848, 6);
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
            this.txtUserNameFilter.Size = new System.Drawing.Size(500, 22);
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
            this.cmbUserRole.Text = "Choice Role";
            this.cmbUserRole.SelectedIndexChanged += new System.EventHandler(this.cmbUserRole_SelectedIndexChanged);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteUser.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteUser.Location = new System.Drawing.Point(872, 588);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteUser.TabIndex = 8;
            this.btnDeleteUser.Text = "Delete";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btn_DeleteUser_Click);
            // 
            // panelCompany
            // 
            this.panelCompany.Controls.Add(this.btnAddCompany);
            this.panelCompany.Controls.Add(this.btnEditCompany);
            this.panelCompany.Controls.Add(this.btnCompanySearch);
            this.panelCompany.Controls.Add(this.lblCompanyNameFilter);
            this.panelCompany.Controls.Add(this.txtCompanyNameFilter);
            this.panelCompany.Controls.Add(this.cmbCompanyLocation);
            this.panelCompany.Controls.Add(this.btnDeleteCompany);
            this.panelCompany.Controls.Add(this.dgvCompanies);
            this.panelCompany.Location = new System.Drawing.Point(173, 0);
            this.panelCompany.Name = "panelCompany";
            this.panelCompany.Size = new System.Drawing.Size(960, 626);
            this.panelCompany.TabIndex = 14;
            this.panelCompany.Visible = false;
            // 
            // btnAddCompany
            // 
            this.btnAddCompany.Location = new System.Drawing.Point(9, 588);
            this.btnAddCompany.Name = "btnAddCompany";
            this.btnAddCompany.Size = new System.Drawing.Size(84, 27);
            this.btnAddCompany.TabIndex = 14;
            this.btnAddCompany.Text = "Add";
            this.btnAddCompany.UseVisualStyleBackColor = true;
            this.btnAddCompany.Click += new System.EventHandler(this.btnAddCompany_Click);
            // 
            // btnEditCompany
            // 
            this.btnEditCompany.Location = new System.Drawing.Point(99, 588);
            this.btnEditCompany.Name = "btnEditCompany";
            this.btnEditCompany.Size = new System.Drawing.Size(84, 27);
            this.btnEditCompany.TabIndex = 13;
            this.btnEditCompany.Text = "Edit";
            this.btnEditCompany.UseVisualStyleBackColor = true;
            this.btnEditCompany.Click += new System.EventHandler(this.btnEditCompany_Click);
            // 
            // btnCompanySearch
            // 
            this.btnCompanySearch.Location = new System.Drawing.Point(848, 9);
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
            this.txtCompanyNameFilter.Size = new System.Drawing.Size(492, 22);
            this.txtCompanyNameFilter.TabIndex = 10;
            // 
            // cmbCompanyLocation
            // 
            this.cmbCompanyLocation.FormattingEnabled = true;
            this.cmbCompanyLocation.Location = new System.Drawing.Point(4, 6);
            this.cmbCompanyLocation.Margin = new System.Windows.Forms.Padding(2);
            this.cmbCompanyLocation.Name = "cmbCompanyLocation";
            this.cmbCompanyLocation.Size = new System.Drawing.Size(157, 24);
            this.cmbCompanyLocation.TabIndex = 9;
            this.cmbCompanyLocation.Text = "Choice Location";
            this.cmbCompanyLocation.SelectedIndexChanged += new System.EventHandler(this.cmbCompanyLocation_SelectedIndexChanged);
            // 
            // btnDeleteCompany
            // 
            this.btnDeleteCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCompany.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteCompany.Location = new System.Drawing.Point(872, 588);
            this.btnDeleteCompany.Name = "btnDeleteCompany";
            this.btnDeleteCompany.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteCompany.TabIndex = 8;
            this.btnDeleteCompany.Text = "Delete";
            this.btnDeleteCompany.UseVisualStyleBackColor = true;
            this.btnDeleteCompany.Click += new System.EventHandler(this.btnDeleteCompany_Click);
            // 
            // dgvCompanies
            // 
            this.dgvCompanies.AllowUserToAddRows = false;
            this.dgvCompanies.AllowUserToDeleteRows = false;
            this.dgvCompanies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompanies.Location = new System.Drawing.Point(6, 39);
            this.dgvCompanies.MultiSelect = false;
            this.dgvCompanies.Name = "dgvCompanies";
            this.dgvCompanies.ReadOnly = true;
            this.dgvCompanies.RowHeadersWidth = 51;
            this.dgvCompanies.RowTemplate.Height = 24;
            this.dgvCompanies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanies.Size = new System.Drawing.Size(951, 542);
            this.dgvCompanies.TabIndex = 4;
            // 
            // panelProfile
            // 
            this.panelProfile.Controls.Add(this.btnProfileChangePassword);
            this.panelProfile.Controls.Add(this.btnProfileEdit);
            this.panelProfile.Controls.Add(this.lblProfileContact);
            this.panelProfile.Controls.Add(this.txtProfileContact);
            this.panelProfile.Controls.Add(this.lblProfileEmail);
            this.panelProfile.Controls.Add(this.txtProfileEmail);
            this.panelProfile.Controls.Add(this.lblProfileName);
            this.panelProfile.Controls.Add(this.txtProfileName);
            this.panelProfile.Controls.Add(this.lblAdminProfile);
            this.panelProfile.Location = new System.Drawing.Point(173, 0);
            this.panelProfile.Name = "panelProfile";
            this.panelProfile.Size = new System.Drawing.Size(960, 626);
            this.panelProfile.TabIndex = 15;
            this.panelProfile.Visible = false;
            // 
            // btnProfileChangePassword
            // 
            this.btnProfileChangePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfileChangePassword.Location = new System.Drawing.Point(626, 251);
            this.btnProfileChangePassword.Name = "btnProfileChangePassword";
            this.btnProfileChangePassword.Size = new System.Drawing.Size(209, 34);
            this.btnProfileChangePassword.TabIndex = 20;
            this.btnProfileChangePassword.Text = "Change Password";
            this.btnProfileChangePassword.UseVisualStyleBackColor = true;
            this.btnProfileChangePassword.Click += new System.EventHandler(this.btnProfileChangePassword_Click);
            // 
            // btnProfileEdit
            // 
            this.btnProfileEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfileEdit.Location = new System.Drawing.Point(102, 251);
            this.btnProfileEdit.Name = "btnProfileEdit";
            this.btnProfileEdit.Size = new System.Drawing.Size(84, 34);
            this.btnProfileEdit.TabIndex = 14;
            this.btnProfileEdit.Text = "Edit";
            this.btnProfileEdit.UseVisualStyleBackColor = true;
            this.btnProfileEdit.Click += new System.EventHandler(this.btnProfileEdit_Click);
            // 
            // lblProfileContact
            // 
            this.lblProfileContact.AutoSize = true;
            this.lblProfileContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileContact.Location = new System.Drawing.Point(97, 201);
            this.lblProfileContact.Name = "lblProfileContact";
            this.lblProfileContact.Size = new System.Drawing.Size(86, 25);
            this.lblProfileContact.TabIndex = 18;
            this.lblProfileContact.Text = "Contact:";
            // 
            // txtProfileContact
            // 
            this.txtProfileContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileContact.Location = new System.Drawing.Point(199, 198);
            this.txtProfileContact.Name = "txtProfileContact";
            this.txtProfileContact.ReadOnly = true;
            this.txtProfileContact.Size = new System.Drawing.Size(636, 30);
            this.txtProfileContact.TabIndex = 19;
            // 
            // lblProfileEmail
            // 
            this.lblProfileEmail.AutoSize = true;
            this.lblProfileEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileEmail.Location = new System.Drawing.Point(117, 142);
            this.lblProfileEmail.Name = "lblProfileEmail";
            this.lblProfileEmail.Size = new System.Drawing.Size(66, 25);
            this.lblProfileEmail.TabIndex = 16;
            this.lblProfileEmail.Text = "Email:";
            // 
            // txtProfileEmail
            // 
            this.txtProfileEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileEmail.Location = new System.Drawing.Point(199, 139);
            this.txtProfileEmail.Name = "txtProfileEmail";
            this.txtProfileEmail.ReadOnly = true;
            this.txtProfileEmail.Size = new System.Drawing.Size(636, 30);
            this.txtProfileEmail.TabIndex = 17;
            // 
            // lblProfileName
            // 
            this.lblProfileName.AutoSize = true;
            this.lblProfileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileName.Location = new System.Drawing.Point(113, 84);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(70, 25);
            this.lblProfileName.TabIndex = 14;
            this.lblProfileName.Text = "Name:";
            // 
            // txtProfileName
            // 
            this.txtProfileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileName.Location = new System.Drawing.Point(199, 81);
            this.txtProfileName.Name = "txtProfileName";
            this.txtProfileName.ReadOnly = true;
            this.txtProfileName.Size = new System.Drawing.Size(636, 30);
            this.txtProfileName.TabIndex = 15;
            // 
            // lblAdminProfile
            // 
            this.lblAdminProfile.AutoSize = true;
            this.lblAdminProfile.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblAdminProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminProfile.ForeColor = System.Drawing.Color.White;
            this.lblAdminProfile.Location = new System.Drawing.Point(385, 28);
            this.lblAdminProfile.Name = "lblAdminProfile";
            this.lblAdminProfile.Size = new System.Drawing.Size(223, 38);
            this.lblAdminProfile.TabIndex = 14;
            this.lblAdminProfile.Text = "Admin Profile";
            // 
            // panelJob
            // 
            this.panelJob.Controls.Add(this.btnEditJob);
            this.panelJob.Controls.Add(this.btnSearchJob);
            this.panelJob.Controls.Add(this.lblJobName);
            this.panelJob.Controls.Add(this.txtJobName);
            this.panelJob.Controls.Add(this.cmbJobCompany);
            this.panelJob.Controls.Add(this.btnDeleteJob);
            this.panelJob.Controls.Add(this.dgvJobs);
            this.panelJob.Location = new System.Drawing.Point(173, 0);
            this.panelJob.Name = "panelJob";
            this.panelJob.Size = new System.Drawing.Size(960, 626);
            this.panelJob.TabIndex = 15;
            this.panelJob.Visible = false;
            // 
            // btnEditJob
            // 
            this.btnEditJob.Location = new System.Drawing.Point(6, 588);
            this.btnEditJob.Name = "btnEditJob";
            this.btnEditJob.Size = new System.Drawing.Size(84, 27);
            this.btnEditJob.TabIndex = 13;
            this.btnEditJob.Text = "Edit";
            this.btnEditJob.UseVisualStyleBackColor = true;
            this.btnEditJob.Click += new System.EventHandler(this.btnEditJob_Click);
            // 
            // btnSearchJob
            // 
            this.btnSearchJob.Location = new System.Drawing.Point(848, 7);
            this.btnSearchJob.Name = "btnSearchJob";
            this.btnSearchJob.Size = new System.Drawing.Size(109, 27);
            this.btnSearchJob.TabIndex = 12;
            this.btnSearchJob.Text = "Search";
            this.btnSearchJob.UseVisualStyleBackColor = true;
            this.btnSearchJob.Click += new System.EventHandler(this.btnSearchJob_Click);
            // 
            // lblJobName
            // 
            this.lblJobName.AutoSize = true;
            this.lblJobName.Location = new System.Drawing.Point(212, 12);
            this.lblJobName.Name = "lblJobName";
            this.lblJobName.Size = new System.Drawing.Size(47, 16);
            this.lblJobName.TabIndex = 11;
            this.lblJobName.Text = "Name:";
            // 
            // txtJobName
            // 
            this.txtJobName.Location = new System.Drawing.Point(275, 10);
            this.txtJobName.Name = "txtJobName";
            this.txtJobName.Size = new System.Drawing.Size(515, 22);
            this.txtJobName.TabIndex = 10;
            // 
            // cmbJobCompany
            // 
            this.cmbJobCompany.FormattingEnabled = true;
            this.cmbJobCompany.Location = new System.Drawing.Point(4, 6);
            this.cmbJobCompany.Margin = new System.Windows.Forms.Padding(2);
            this.cmbJobCompany.Name = "cmbJobCompany";
            this.cmbJobCompany.Size = new System.Drawing.Size(157, 24);
            this.cmbJobCompany.TabIndex = 9;
            this.cmbJobCompany.Text = "Choice Company";
            this.cmbJobCompany.SelectedIndexChanged += new System.EventHandler(this.cmbJobCompany_SelectedIndexChanged);
            // 
            // btnDeleteJob
            // 
            this.btnDeleteJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteJob.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteJob.Location = new System.Drawing.Point(872, 588);
            this.btnDeleteJob.Name = "btnDeleteJob";
            this.btnDeleteJob.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteJob.TabIndex = 8;
            this.btnDeleteJob.Text = "Delete";
            this.btnDeleteJob.UseVisualStyleBackColor = true;
            this.btnDeleteJob.Click += new System.EventHandler(this.btnDeleteJob_Click);
            // 
            // dgvJobs
            // 
            this.dgvJobs.AllowUserToAddRows = false;
            this.dgvJobs.AllowUserToDeleteRows = false;
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Location = new System.Drawing.Point(6, 39);
            this.dgvJobs.MultiSelect = false;
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.ReadOnly = true;
            this.dgvJobs.RowHeadersWidth = 51;
            this.dgvJobs.RowTemplate.Height = 24;
            this.dgvJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvJobs.Size = new System.Drawing.Size(951, 543);
            this.dgvJobs.TabIndex = 4;
            // 
            // panelApplication
            // 
            this.panelApplication.Controls.Add(this.btnSearchApplication);
            this.panelApplication.Controls.Add(this.lblApplicationJobName);
            this.panelApplication.Controls.Add(this.txtApplicationJobName);
            this.panelApplication.Controls.Add(this.cmbApplicationCompany);
            this.panelApplication.Controls.Add(this.btnDeleteApplication);
            this.panelApplication.Controls.Add(this.dgvApplications);
            this.panelApplication.Location = new System.Drawing.Point(173, 0);
            this.panelApplication.Name = "panelApplication";
            this.panelApplication.Size = new System.Drawing.Size(960, 626);
            this.panelApplication.TabIndex = 16;
            this.panelApplication.Visible = false;
            // 
            // btnSearchApplication
            // 
            this.btnSearchApplication.Location = new System.Drawing.Point(848, 7);
            this.btnSearchApplication.Name = "btnSearchApplication";
            this.btnSearchApplication.Size = new System.Drawing.Size(109, 27);
            this.btnSearchApplication.TabIndex = 12;
            this.btnSearchApplication.Text = "Search";
            this.btnSearchApplication.UseVisualStyleBackColor = true;
            this.btnSearchApplication.Click += new System.EventHandler(this.btnSearchApplication_Click);
            // 
            // lblApplicationJobName
            // 
            this.lblApplicationJobName.AutoSize = true;
            this.lblApplicationJobName.Location = new System.Drawing.Point(196, 12);
            this.lblApplicationJobName.Name = "lblApplicationJobName";
            this.lblApplicationJobName.Size = new System.Drawing.Size(73, 16);
            this.lblApplicationJobName.TabIndex = 11;
            this.lblApplicationJobName.Text = "Job Name:";
            // 
            // txtApplicationJobName
            // 
            this.txtApplicationJobName.Location = new System.Drawing.Point(275, 10);
            this.txtApplicationJobName.Name = "txtApplicationJobName";
            this.txtApplicationJobName.Size = new System.Drawing.Size(516, 22);
            this.txtApplicationJobName.TabIndex = 10;
            // 
            // cmbApplicationCompany
            // 
            this.cmbApplicationCompany.FormattingEnabled = true;
            this.cmbApplicationCompany.Location = new System.Drawing.Point(4, 6);
            this.cmbApplicationCompany.Margin = new System.Windows.Forms.Padding(2);
            this.cmbApplicationCompany.Name = "cmbApplicationCompany";
            this.cmbApplicationCompany.Size = new System.Drawing.Size(157, 24);
            this.cmbApplicationCompany.TabIndex = 9;
            this.cmbApplicationCompany.Text = "Choice Company";
            this.cmbApplicationCompany.SelectedIndexChanged += new System.EventHandler(this.cmbApplicationCompany_SelectedIndexChanged);
            // 
            // btnDeleteApplication
            // 
            this.btnDeleteApplication.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteApplication.ForeColor = System.Drawing.Color.Red;
            this.btnDeleteApplication.Location = new System.Drawing.Point(876, 586);
            this.btnDeleteApplication.Name = "btnDeleteApplication";
            this.btnDeleteApplication.Size = new System.Drawing.Size(84, 27);
            this.btnDeleteApplication.TabIndex = 8;
            this.btnDeleteApplication.Text = "Delete";
            this.btnDeleteApplication.UseVisualStyleBackColor = true;
            this.btnDeleteApplication.Click += new System.EventHandler(this.btnDeleteApplication_Click);
            // 
            // dgvApplications
            // 
            this.dgvApplications.AllowUserToAddRows = false;
            this.dgvApplications.AllowUserToDeleteRows = false;
            this.dgvApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplications.Location = new System.Drawing.Point(6, 39);
            this.dgvApplications.MultiSelect = false;
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.ReadOnly = true;
            this.dgvApplications.RowHeadersWidth = 51;
            this.dgvApplications.RowTemplate.Height = 24;
            this.dgvApplications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApplications.Size = new System.Drawing.Size(951, 536);
            this.dgvApplications.TabIndex = 4;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.DarkGray;
            this.panelMenu.BackgroundImage = global::OOP_Assignment_G10.Properties.Resources.vertical;
            this.panelMenu.Controls.Add(this.panelMenuButtons);
            this.panelMenu.Controls.Add(this.admin_pb_menu);
            this.panelMenu.Controls.Add(this.btnHideMenu);
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(167, 626);
            this.panelMenu.TabIndex = 5;
            // 
            // panelMenuButtons
            // 
            this.panelMenuButtons.BackColor = System.Drawing.Color.AliceBlue;
            this.panelMenuButtons.Controls.Add(this.btnOpenApplicationPanel);
            this.panelMenuButtons.Controls.Add(this.btnOpenReportPanel);
            this.panelMenuButtons.Controls.Add(this.btnOpenJobPanel);
            this.panelMenuButtons.Controls.Add(this.btnLogout);
            this.panelMenuButtons.Controls.Add(this.btnOpenCompanyPanel);
            this.panelMenuButtons.Controls.Add(this.btnOpenUserPanel);
            this.panelMenuButtons.Controls.Add(this.btnOpenProfile);
            this.panelMenuButtons.Location = new System.Drawing.Point(17, 155);
            this.panelMenuButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelMenuButtons.Name = "panelMenuButtons";
            this.panelMenuButtons.Size = new System.Drawing.Size(133, 460);
            this.panelMenuButtons.TabIndex = 3;
            // 
            // btnOpenApplicationPanel
            // 
            this.btnOpenApplicationPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenApplicationPanel.Location = new System.Drawing.Point(8, 207);
            this.btnOpenApplicationPanel.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenApplicationPanel.Name = "btnOpenApplicationPanel";
            this.btnOpenApplicationPanel.Size = new System.Drawing.Size(114, 38);
            this.btnOpenApplicationPanel.TabIndex = 6;
            this.btnOpenApplicationPanel.Text = "Application";
            this.btnOpenApplicationPanel.UseVisualStyleBackColor = true;
            this.btnOpenApplicationPanel.Click += new System.EventHandler(this.btnOpenApplicationPanel_Click);
            // 
            // btnOpenReportPanel
            // 
            this.btnOpenReportPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenReportPanel.Location = new System.Drawing.Point(9, 259);
            this.btnOpenReportPanel.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenReportPanel.Name = "btnOpenReportPanel";
            this.btnOpenReportPanel.Size = new System.Drawing.Size(114, 38);
            this.btnOpenReportPanel.TabIndex = 5;
            this.btnOpenReportPanel.Text = "Report";
            this.btnOpenReportPanel.UseVisualStyleBackColor = true;
            this.btnOpenReportPanel.Click += new System.EventHandler(this.btnOpenReportPanel_Click);
            // 
            // btnOpenJobPanel
            // 
            this.btnOpenJobPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenJobPanel.Location = new System.Drawing.Point(8, 160);
            this.btnOpenJobPanel.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenJobPanel.Name = "btnOpenJobPanel";
            this.btnOpenJobPanel.Size = new System.Drawing.Size(114, 38);
            this.btnOpenJobPanel.TabIndex = 4;
            this.btnOpenJobPanel.Text = "Job";
            this.btnOpenJobPanel.UseVisualStyleBackColor = true;
            this.btnOpenJobPanel.Click += new System.EventHandler(this.btnOpenJobPanel_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.ForeColor = System.Drawing.Color.Red;
            this.btnLogout.Location = new System.Drawing.Point(16, 417);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 32);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnOpenCompanyPanel
            // 
            this.btnOpenCompanyPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenCompanyPanel.Location = new System.Drawing.Point(9, 111);
            this.btnOpenCompanyPanel.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenCompanyPanel.Name = "btnOpenCompanyPanel";
            this.btnOpenCompanyPanel.Size = new System.Drawing.Size(114, 38);
            this.btnOpenCompanyPanel.TabIndex = 2;
            this.btnOpenCompanyPanel.Text = "Company";
            this.btnOpenCompanyPanel.UseVisualStyleBackColor = true;
            this.btnOpenCompanyPanel.Click += new System.EventHandler(this.btnOpenCompanyPanel_Click);
            // 
            // btnOpenUserPanel
            // 
            this.btnOpenUserPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenUserPanel.Location = new System.Drawing.Point(8, 63);
            this.btnOpenUserPanel.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenUserPanel.Name = "btnOpenUserPanel";
            this.btnOpenUserPanel.Size = new System.Drawing.Size(114, 38);
            this.btnOpenUserPanel.TabIndex = 1;
            this.btnOpenUserPanel.Text = "User";
            this.btnOpenUserPanel.UseVisualStyleBackColor = true;
            this.btnOpenUserPanel.Click += new System.EventHandler(this.btnOpenUserPanel_Click);
            // 
            // btnOpenProfile
            // 
            this.btnOpenProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenProfile.Location = new System.Drawing.Point(9, 12);
            this.btnOpenProfile.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenProfile.Name = "btnOpenProfile";
            this.btnOpenProfile.Size = new System.Drawing.Size(114, 38);
            this.btnOpenProfile.TabIndex = 0;
            this.btnOpenProfile.Text = "Profile";
            this.btnOpenProfile.UseVisualStyleBackColor = true;
            this.btnOpenProfile.Click += new System.EventHandler(this.btnOpenProfile_Click);
            // 
            // admin_pb_menu
            // 
            this.admin_pb_menu.Image = global::OOP_Assignment_G10.Properties.Resources.logo;
            this.admin_pb_menu.Location = new System.Drawing.Point(33, 28);
            this.admin_pb_menu.Margin = new System.Windows.Forms.Padding(2);
            this.admin_pb_menu.Name = "admin_pb_menu";
            this.admin_pb_menu.Size = new System.Drawing.Size(100, 96);
            this.admin_pb_menu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.admin_pb_menu.TabIndex = 0;
            this.admin_pb_menu.TabStop = false;
            // 
            // btnHideMenu
            // 
            this.btnHideMenu.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnHideMenu.Location = new System.Drawing.Point(144, 4);
            this.btnHideMenu.Margin = new System.Windows.Forms.Padding(2);
            this.btnHideMenu.Name = "btnHideMenu";
            this.btnHideMenu.Size = new System.Drawing.Size(20, 30);
            this.btnHideMenu.TabIndex = 2;
            this.btnHideMenu.Text = "<";
            this.btnHideMenu.UseVisualStyleBackColor = true;
            this.btnHideMenu.Click += new System.EventHandler(this.btnHideMenu_Click);
            // 
            // panelReport
            // 
            this.panelReport.AutoScroll = true;
            this.panelReport.Controls.Add(this.chartApplication);
            this.panelReport.Controls.Add(this.chartJob);
            this.panelReport.Controls.Add(this.chartCompany);
            this.panelReport.Controls.Add(this.chartStudent);
            this.panelReport.Location = new System.Drawing.Point(173, 0);
            this.panelReport.Name = "panelReport";
            this.panelReport.Size = new System.Drawing.Size(960, 626);
            this.panelReport.TabIndex = 17;
            this.panelReport.Visible = false;
            // 
            // chartApplication
            // 
            this.chartApplication.Location = new System.Drawing.Point(11, 1277);
            this.chartApplication.Name = "chartApplication";
            this.chartApplication.Size = new System.Drawing.Size(917, 369);
            this.chartApplication.TabIndex = 3;
            this.chartApplication.Text = "Application Report";
            // 
            // chartJob
            // 
            this.chartJob.Location = new System.Drawing.Point(11, 910);
            this.chartJob.Name = "chartJob";
            this.chartJob.Size = new System.Drawing.Size(917, 361);
            this.chartJob.TabIndex = 2;
            this.chartJob.Text = "Job Report";
            // 
            // chartCompany
            // 
            this.chartCompany.Location = new System.Drawing.Point(11, 372);
            this.chartCompany.Name = "chartCompany";
            this.chartCompany.Size = new System.Drawing.Size(917, 532);
            this.chartCompany.TabIndex = 1;
            this.chartCompany.Text = "Company";
            // 
            // chartStudent
            // 
            this.chartStudent.Location = new System.Drawing.Point(11, 10);
            this.chartStudent.Name = "chartStudent";
            this.chartStudent.Size = new System.Drawing.Size(917, 353);
            this.chartStudent.TabIndex = 0;
            this.chartStudent.Text = "Student";
            // 
            // btnOpenMenu
            // 
            this.btnOpenMenu.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnOpenMenu.Location = new System.Drawing.Point(0, 0);
            this.btnOpenMenu.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenMenu.Name = "btnOpenMenu";
            this.btnOpenMenu.Size = new System.Drawing.Size(21, 36);
            this.btnOpenMenu.TabIndex = 4;
            this.btnOpenMenu.Text = ">";
            this.btnOpenMenu.UseVisualStyleBackColor = true;
            this.btnOpenMenu.Click += new System.EventHandler(this.btnOpenMenu_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.BackgroundImage = global::OOP_Assignment_G10.Properties.Resources.logo__transparent_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1141, 626);
            this.Controls.Add(this.panelReport);
            this.Controls.Add(this.panelApplication);
            this.Controls.Add(this.panelJob);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelCompany);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.panelProfile);
            this.Controls.Add(this.btnOpenMenu);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.Desktop;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.panelUser.ResumeLayout(false);
            this.panelUser.PerformLayout();
            this.panelCompany.ResumeLayout(false);
            this.panelCompany.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).EndInit();
            this.panelProfile.ResumeLayout(false);
            this.panelProfile.PerformLayout();
            this.panelJob.ResumeLayout(false);
            this.panelJob.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.panelApplication.ResumeLayout(false);
            this.panelApplication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.panelMenuButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).EndInit();
            this.panelReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartApplication)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartJob)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCompany)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStudent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelMenuButtons;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnOpenCompanyPanel;
        private System.Windows.Forms.Button btnOpenUserPanel;
        private System.Windows.Forms.Button btnOpenProfile;
        private System.Windows.Forms.PictureBox admin_pb_menu;
        private System.Windows.Forms.Button btnHideMenu;
        private System.Windows.Forms.Panel panelUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.ComboBox cmbUserRole;
        private System.Windows.Forms.Button btnUserSearch;
        private System.Windows.Forms.Label lblUserNameFilter;
        private System.Windows.Forms.TextBox txtUserNameFilter;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Panel panelCompany;
        private System.Windows.Forms.Button btnEditCompany;
        private System.Windows.Forms.Button btnCompanySearch;
        private System.Windows.Forms.Label lblCompanyNameFilter;
        private System.Windows.Forms.TextBox txtCompanyNameFilter;
        private System.Windows.Forms.ComboBox cmbCompanyLocation;
        private System.Windows.Forms.Button btnDeleteCompany;
        private System.Windows.Forms.DataGridView dgvCompanies;
        private System.Windows.Forms.Panel panelProfile;
        private System.Windows.Forms.Label lblProfileContact;
        private System.Windows.Forms.TextBox txtProfileContact;
        private System.Windows.Forms.Label lblProfileEmail;
        private System.Windows.Forms.TextBox txtProfileEmail;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.TextBox txtProfileName;
        private System.Windows.Forms.Label lblAdminProfile;
        private System.Windows.Forms.Button btnProfileChangePassword;
        private System.Windows.Forms.Button btnProfileEdit;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnOpenJobPanel;
        private System.Windows.Forms.Panel panelJob;
        private System.Windows.Forms.Button btnEditJob;
        private System.Windows.Forms.Button btnSearchJob;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.TextBox txtJobName;
        private System.Windows.Forms.ComboBox cmbJobCompany;
        private System.Windows.Forms.Button btnDeleteJob;
        private System.Windows.Forms.DataGridView dgvJobs;
        private System.Windows.Forms.Button btnOpenApplicationPanel;
        private System.Windows.Forms.Button btnOpenReportPanel;
        private System.Windows.Forms.Panel panelApplication;
        private System.Windows.Forms.Button btnSearchApplication;
        private System.Windows.Forms.Label lblApplicationJobName;
        private System.Windows.Forms.TextBox txtApplicationJobName;
        private System.Windows.Forms.ComboBox cmbApplicationCompany;
        private System.Windows.Forms.Button btnDeleteApplication;
        private System.Windows.Forms.DataGridView dgvApplications;
        private System.Windows.Forms.Button btnAddCompany;
        private System.Windows.Forms.Panel panelReport;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStudent;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCompany;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartJob;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartApplication;
        private System.Windows.Forms.Button btnOpenMenu;
    }
}
