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
            this.admin_panel_menu = new System.Windows.Forms.Panel();
            this.admin_panel_buttons = new System.Windows.Forms.Panel();
            this.admin_btnExit = new System.Windows.Forms.Button();
            this.admin_btnOpenCompanyPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenUserPanel = new System.Windows.Forms.Button();
            this.admin_btnOpenProfile = new System.Windows.Forms.Button();
            this.admin_pb_menu = new System.Windows.Forms.PictureBox();
            this.admin_btnHideMenu = new System.Windows.Forms.Button();
            this.admin_panel_User = new System.Windows.Forms.Panel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnEditUser = new System.Windows.Forms.Button();
            this.btnUserSearch = new System.Windows.Forms.Button();
            this.lblUserNameFilter = new System.Windows.Forms.Label();
            this.txtUserNameFilter = new System.Windows.Forms.TextBox();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.admin_panel_Company = new System.Windows.Forms.Panel();
            this.btnEditCompany = new System.Windows.Forms.Button();
            this.btnCompanySearch = new System.Windows.Forms.Button();
            this.lblCompanyNameFilter = new System.Windows.Forms.Label();
            this.txtCompanyNameFilter = new System.Windows.Forms.TextBox();
            this.cmbCompanyLocation = new System.Windows.Forms.ComboBox();
            this.btnDeleteCompany = new System.Windows.Forms.Button();
            this.dgvCompanies = new System.Windows.Forms.DataGridView();
            this.admin_panelProfile = new System.Windows.Forms.Panel();
            this.btnProfileChangePassword = new System.Windows.Forms.Button();
            this.btnProfileEdit = new System.Windows.Forms.Button();
            this.lblProfileContact = new System.Windows.Forms.Label();
            this.txtProfileContact = new System.Windows.Forms.TextBox();
            this.lblProfileEmail = new System.Windows.Forms.Label();
            this.txtProfileEmail = new System.Windows.Forms.TextBox();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.txtProfileName = new System.Windows.Forms.TextBox();
            this.lblAdminProfile = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.admin_panel_menu.SuspendLayout();
            this.admin_panel_buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).BeginInit();
            this.admin_panel_User.SuspendLayout();
            this.admin_panel_Company.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).BeginInit();
            this.admin_panelProfile.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(9, 61);
            this.dgvUsers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 24;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(922, 564);
            this.dgvUsers.TabIndex = 4;
            // 
            // admin_panel_menu
            // 
            this.admin_panel_menu.BackColor = System.Drawing.Color.DarkGray;
            this.admin_panel_menu.Controls.Add(this.admin_panel_buttons);
            this.admin_panel_menu.Controls.Add(this.admin_pb_menu);
            this.admin_panel_menu.Controls.Add(this.admin_btnHideMenu);
            this.admin_panel_menu.Location = new System.Drawing.Point(0, 0);
            this.admin_panel_menu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.admin_panel_menu.Name = "admin_panel_menu";
            this.admin_panel_menu.Size = new System.Drawing.Size(250, 728);
            this.admin_panel_menu.TabIndex = 5;
            // 
            // admin_panel_buttons
            // 
            this.admin_panel_buttons.BackColor = System.Drawing.Color.White;
            this.admin_panel_buttons.Controls.Add(this.admin_btnExit);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenCompanyPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenUserPanel);
            this.admin_panel_buttons.Controls.Add(this.admin_btnOpenProfile);
            this.admin_panel_buttons.Location = new System.Drawing.Point(26, 242);
            this.admin_panel_buttons.Name = "admin_panel_buttons";
            this.admin_panel_buttons.Size = new System.Drawing.Size(200, 441);
            this.admin_panel_buttons.TabIndex = 3;
            // 
            // admin_btnExit
            // 
            this.admin_btnExit.Location = new System.Drawing.Point(26, 373);
            this.admin_btnExit.Name = "admin_btnExit";
            this.admin_btnExit.Size = new System.Drawing.Size(150, 50);
            this.admin_btnExit.TabIndex = 3;
            this.admin_btnExit.Text = "Log Out";
            this.admin_btnExit.UseVisualStyleBackColor = true;
            this.admin_btnExit.Click += new System.EventHandler(this.admin_btnExit_Click);
            // 
            // admin_btnOpenCompanyPanel
            // 
            this.admin_btnOpenCompanyPanel.Location = new System.Drawing.Point(26, 127);
            this.admin_btnOpenCompanyPanel.Name = "admin_btnOpenCompanyPanel";
            this.admin_btnOpenCompanyPanel.Size = new System.Drawing.Size(150, 50);
            this.admin_btnOpenCompanyPanel.TabIndex = 2;
            this.admin_btnOpenCompanyPanel.Text = "Company";
            this.admin_btnOpenCompanyPanel.UseVisualStyleBackColor = true;
            this.admin_btnOpenCompanyPanel.Click += new System.EventHandler(this.admin_btnOpenCompanyPanel_Click);
            // 
            // admin_btnOpenUserPanel
            // 
            this.admin_btnOpenUserPanel.Location = new System.Drawing.Point(26, 70);
            this.admin_btnOpenUserPanel.Name = "admin_btnOpenUserPanel";
            this.admin_btnOpenUserPanel.Size = new System.Drawing.Size(150, 50);
            this.admin_btnOpenUserPanel.TabIndex = 1;
            this.admin_btnOpenUserPanel.Text = "User";
            this.admin_btnOpenUserPanel.UseVisualStyleBackColor = true;
            this.admin_btnOpenUserPanel.Click += new System.EventHandler(this.admin_btnOpenUserPanel_Click);
            // 
            // admin_btnOpenProfile
            // 
            this.admin_btnOpenProfile.Location = new System.Drawing.Point(26, 16);
            this.admin_btnOpenProfile.Name = "admin_btnOpenProfile";
            this.admin_btnOpenProfile.Size = new System.Drawing.Size(150, 50);
            this.admin_btnOpenProfile.TabIndex = 0;
            this.admin_btnOpenProfile.Text = "Profile";
            this.admin_btnOpenProfile.UseVisualStyleBackColor = true;
            this.admin_btnOpenProfile.Click += new System.EventHandler(this.admin_btnOpenProfile_Click);
            // 
            // admin_pb_menu
            // 
            this.admin_pb_menu.Image = global::OOP_Assignment_G10.Properties.Resources.logo;
            this.admin_pb_menu.Location = new System.Drawing.Point(50, 50);
            this.admin_pb_menu.Name = "admin_pb_menu";
            this.admin_pb_menu.Size = new System.Drawing.Size(150, 150);
            this.admin_pb_menu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.admin_pb_menu.TabIndex = 0;
            this.admin_pb_menu.TabStop = false;
            // 
            // admin_btnHideMenu
            // 
            this.admin_btnHideMenu.Location = new System.Drawing.Point(196, 6);
            this.admin_btnHideMenu.Name = "admin_btnHideMenu";
            this.admin_btnHideMenu.Size = new System.Drawing.Size(50, 50);
            this.admin_btnHideMenu.TabIndex = 2;
            this.admin_btnHideMenu.Text = "X";
            this.admin_btnHideMenu.UseVisualStyleBackColor = true;
            // 
            // admin_panel_User
            // 
            this.admin_panel_User.Controls.Add(this.btnAddUser);
            this.admin_panel_User.Controls.Add(this.btnEditUser);
            this.admin_panel_User.Controls.Add(this.btnUserSearch);
            this.admin_panel_User.Controls.Add(this.lblUserNameFilter);
            this.admin_panel_User.Controls.Add(this.txtUserNameFilter);
            this.admin_panel_User.Controls.Add(this.cmbUserRole);
            this.admin_panel_User.Controls.Add(this.btnDeleteUser);
            this.admin_panel_User.Controls.Add(this.dgvUsers);
            this.admin_panel_User.Location = new System.Drawing.Point(260, 6);
            this.admin_panel_User.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.admin_panel_User.Name = "admin_panel_User";
            this.admin_panel_User.Size = new System.Drawing.Size(936, 692);
            this.admin_panel_User.TabIndex = 6;
            this.admin_panel_User.Visible = false;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(6, 406);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(84, 27);
            this.btnAddUser.TabIndex = 15;
            this.btnAddUser.Text = "Add";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnEditUser
            // 
            this.btnEditUser.Location = new System.Drawing.Point(96, 406);
            this.btnEditUser.Name = "btnEditUser";
            this.btnEditUser.Size = new System.Drawing.Size(126, 42);
            this.btnEditUser.TabIndex = 13;
            this.btnEditUser.Text = "Edit";
            this.btnEditUser.UseVisualStyleBackColor = true;
            this.btnEditUser.Click += new System.EventHandler(this.btnUserList_EditUser_Click);
            // 
            // btnUserSearch
            // 
            this.btnUserSearch.Location = new System.Drawing.Point(754, 9);
            this.btnUserSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUserSearch.Name = "btnUserSearch";
            this.btnUserSearch.Size = new System.Drawing.Size(164, 42);
            this.btnUserSearch.TabIndex = 12;
            this.btnUserSearch.Text = "Search";
            this.btnUserSearch.UseVisualStyleBackColor = true;
            this.btnUserSearch.Click += new System.EventHandler(this.btnUserSearch_Click);
            // 
            // lblUserNameFilter
            // 
            this.lblUserNameFilter.AutoSize = true;
            this.lblUserNameFilter.Location = new System.Drawing.Point(318, 19);
            this.lblUserNameFilter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserNameFilter.Name = "lblUserNameFilter";
            this.lblUserNameFilter.Size = new System.Drawing.Size(74, 25);
            this.lblUserNameFilter.TabIndex = 11;
            this.lblUserNameFilter.Text = "Name:";
            // 
            // txtUserNameFilter
            // 
            this.txtUserNameFilter.Location = new System.Drawing.Point(412, 16);
            this.txtUserNameFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserNameFilter.Name = "txtUserNameFilter";
            this.txtUserNameFilter.Size = new System.Drawing.Size(256, 31);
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
            this.cmbUserRole.Location = new System.Drawing.Point(9, 14);
            this.cmbUserRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(234, 33);
            this.cmbUserRole.TabIndex = 9;
            this.cmbUserRole.Text = "Chose Role";
            this.cmbUserRole.SelectedIndexChanged += new System.EventHandler(this.cmbUserRole_SelectedIndexChanged);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Location = new System.Drawing.Point(792, 634);
            this.btnDeleteUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(126, 42);
            this.btnDeleteUser.TabIndex = 8;
            this.btnDeleteUser.Text = "Delete";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btn_DeleteUser_Click);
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
            this.admin_panel_Company.Location = new System.Drawing.Point(260, 6);
            this.admin_panel_Company.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.admin_panel_Company.Name = "admin_panel_Company";
            this.admin_panel_Company.Size = new System.Drawing.Size(936, 692);
            this.admin_panel_Company.TabIndex = 14;
            this.admin_panel_Company.Visible = false;
            // 
            // btnEditCompany
            // 
            this.btnEditCompany.Location = new System.Drawing.Point(9, 636);
            this.btnEditCompany.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditCompany.Name = "btnEditCompany";
            this.btnEditCompany.Size = new System.Drawing.Size(126, 42);
            this.btnEditCompany.TabIndex = 13;
            this.btnEditCompany.Text = "Edit";
            this.btnEditCompany.UseVisualStyleBackColor = true;
            this.btnEditCompany.Click += new System.EventHandler(this.btnEditCompany_Click);
            // 
            // btnCompanySearch
            // 
            this.btnCompanySearch.Location = new System.Drawing.Point(754, 9);
            this.btnCompanySearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCompanySearch.Name = "btnCompanySearch";
            this.btnCompanySearch.Size = new System.Drawing.Size(164, 42);
            this.btnCompanySearch.TabIndex = 12;
            this.btnCompanySearch.Text = "Search";
            this.btnCompanySearch.UseVisualStyleBackColor = true;
            this.btnCompanySearch.Click += new System.EventHandler(this.btnCompanySearch_Click);
            // 
            // lblCompanyNameFilter
            // 
            this.lblCompanyNameFilter.AutoSize = true;
            this.lblCompanyNameFilter.Location = new System.Drawing.Point(318, 19);
            this.lblCompanyNameFilter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCompanyNameFilter.Name = "lblCompanyNameFilter";
            this.lblCompanyNameFilter.Size = new System.Drawing.Size(74, 25);
            this.lblCompanyNameFilter.TabIndex = 11;
            this.lblCompanyNameFilter.Text = "Name:";
            // 
            // txtCompanyNameFilter
            // 
            this.txtCompanyNameFilter.Location = new System.Drawing.Point(412, 16);
            this.txtCompanyNameFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCompanyNameFilter.Name = "txtCompanyNameFilter";
            this.txtCompanyNameFilter.Size = new System.Drawing.Size(256, 31);
            this.txtCompanyNameFilter.TabIndex = 10;
            // 
            // cmbCompanyLocation
            // 
            this.cmbCompanyLocation.FormattingEnabled = true;
            this.cmbCompanyLocation.Location = new System.Drawing.Point(6, 9);
            this.cmbCompanyLocation.Name = "cmbCompanyLocation";
            this.cmbCompanyLocation.Size = new System.Drawing.Size(234, 33);
            this.cmbCompanyLocation.TabIndex = 9;
            this.cmbCompanyLocation.Text = "Chose Location";
            this.cmbCompanyLocation.SelectedIndexChanged += new System.EventHandler(this.cmbCompanyLocation_SelectedIndexChanged);
            // 
            // btnDeleteCompany
            // 
            this.btnDeleteCompany.Location = new System.Drawing.Point(792, 634);
            this.btnDeleteCompany.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDeleteCompany.Name = "btnDeleteCompany";
            this.btnDeleteCompany.Size = new System.Drawing.Size(126, 42);
            this.btnDeleteCompany.TabIndex = 8;
            this.btnDeleteCompany.Text = "Delete";
            this.btnDeleteCompany.UseVisualStyleBackColor = true;
            // 
            // dgvCompanies
            // 
            this.dgvCompanies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompanies.Location = new System.Drawing.Point(9, 61);
            this.dgvCompanies.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvCompanies.MultiSelect = false;
            this.dgvCompanies.Name = "dgvCompanies";
            this.dgvCompanies.ReadOnly = true;
            this.dgvCompanies.RowHeadersWidth = 51;
            this.dgvCompanies.RowTemplate.Height = 24;
            this.dgvCompanies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanies.Size = new System.Drawing.Size(922, 564);
            this.dgvCompanies.TabIndex = 4;
            // 
            // admin_panelProfile
            // 
            this.admin_panelProfile.Controls.Add(this.btnProfileChangePassword);
            this.admin_panelProfile.Controls.Add(this.btnProfileEdit);
            this.admin_panelProfile.Controls.Add(this.lblProfileContact);
            this.admin_panelProfile.Controls.Add(this.txtProfileContact);
            this.admin_panelProfile.Controls.Add(this.lblProfileEmail);
            this.admin_panelProfile.Controls.Add(this.txtProfileEmail);
            this.admin_panelProfile.Controls.Add(this.lblProfileName);
            this.admin_panelProfile.Controls.Add(this.txtProfileName);
            this.admin_panelProfile.Controls.Add(this.lblAdminProfile);
            this.admin_panelProfile.Location = new System.Drawing.Point(260, 6);
            this.admin_panelProfile.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.admin_panelProfile.Name = "admin_panelProfile";
            this.admin_panelProfile.Size = new System.Drawing.Size(936, 692);
            this.admin_panelProfile.TabIndex = 15;
            this.admin_panelProfile.Visible = false;
            // 
            // btnProfileChangePassword
            // 
            this.btnProfileChangePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfileChangePassword.Location = new System.Drawing.Point(430, 383);
            this.btnProfileChangePassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnProfileChangePassword.Name = "btnProfileChangePassword";
            this.btnProfileChangePassword.Size = new System.Drawing.Size(314, 53);
            this.btnProfileChangePassword.TabIndex = 20;
            this.btnProfileChangePassword.Text = "Change Password";
            this.btnProfileChangePassword.UseVisualStyleBackColor = true;
            this.btnProfileChangePassword.Click += new System.EventHandler(this.btnProfileChangePassword_Click);
            // 
            // btnProfileEdit
            // 
            this.btnProfileEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProfileEdit.Location = new System.Drawing.Point(248, 383);
            this.btnProfileEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnProfileEdit.Name = "btnProfileEdit";
            this.btnProfileEdit.Size = new System.Drawing.Size(126, 53);
            this.btnProfileEdit.TabIndex = 14;
            this.btnProfileEdit.Text = "Edit";
            this.btnProfileEdit.UseVisualStyleBackColor = true;
            this.btnProfileEdit.Click += new System.EventHandler(this.btnProfileEdit_Click);
            // 
            // lblProfileContact
            // 
            this.lblProfileContact.AutoSize = true;
            this.lblProfileContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileContact.Location = new System.Drawing.Point(244, 295);
            this.lblProfileContact.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProfileContact.Name = "lblProfileContact";
            this.lblProfileContact.Size = new System.Drawing.Size(137, 37);
            this.lblProfileContact.TabIndex = 18;
            this.lblProfileContact.Text = "Contact:";
            // 
            // txtProfileContact
            // 
            this.txtProfileContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileContact.Location = new System.Drawing.Point(398, 291);
            this.txtProfileContact.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProfileContact.Name = "txtProfileContact";
            this.txtProfileContact.ReadOnly = true;
            this.txtProfileContact.Size = new System.Drawing.Size(344, 44);
            this.txtProfileContact.TabIndex = 19;
            // 
            // lblProfileEmail
            // 
            this.lblProfileEmail.AutoSize = true;
            this.lblProfileEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileEmail.Location = new System.Drawing.Point(274, 203);
            this.lblProfileEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProfileEmail.Name = "lblProfileEmail";
            this.lblProfileEmail.Size = new System.Drawing.Size(106, 37);
            this.lblProfileEmail.TabIndex = 16;
            this.lblProfileEmail.Text = "Email:";
            // 
            // txtProfileEmail
            // 
            this.txtProfileEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileEmail.Location = new System.Drawing.Point(398, 198);
            this.txtProfileEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProfileEmail.Name = "txtProfileEmail";
            this.txtProfileEmail.ReadOnly = true;
            this.txtProfileEmail.Size = new System.Drawing.Size(344, 44);
            this.txtProfileEmail.TabIndex = 17;
            // 
            // lblProfileName
            // 
            this.lblProfileName.AutoSize = true;
            this.lblProfileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileName.Location = new System.Drawing.Point(268, 112);
            this.lblProfileName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(112, 37);
            this.lblProfileName.TabIndex = 14;
            this.lblProfileName.Text = "Name:";
            // 
            // txtProfileName
            // 
            this.txtProfileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileName.Location = new System.Drawing.Point(398, 108);
            this.txtProfileName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtProfileName.Name = "txtProfileName";
            this.txtProfileName.ReadOnly = true;
            this.txtProfileName.Size = new System.Drawing.Size(344, 44);
            this.txtProfileName.TabIndex = 15;
            // 
            // lblAdminProfile
            // 
            this.lblAdminProfile.AutoSize = true;
            this.lblAdminProfile.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.lblAdminProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminProfile.ForeColor = System.Drawing.Color.White;
            this.lblAdminProfile.Location = new System.Drawing.Point(322, 19);
            this.lblAdminProfile.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdminProfile.Name = "lblAdminProfile";
            this.lblAdminProfile.Size = new System.Drawing.Size(350, 61);
            this.lblAdminProfile.TabIndex = 14;
            this.lblAdminProfile.Text = "Admin Profile";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 450);
            this.Controls.Add(this.admin_panel_menu);
            this.Controls.Add(this.admin_panel_Company);
            this.Controls.Add(this.admin_panel_User);
            this.Controls.Add(this.admin_panelProfile);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.admin_panel_menu.ResumeLayout(false);
            this.admin_panel_buttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.admin_pb_menu)).EndInit();
            this.admin_panel_User.ResumeLayout(false);
            this.admin_panel_User.PerformLayout();
            this.admin_panel_Company.ResumeLayout(false);
            this.admin_panel_Company.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanies)).EndInit();
            this.admin_panelProfile.ResumeLayout(false);
            this.admin_panelProfile.PerformLayout();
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
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.ComboBox cmbUserRole;
        private System.Windows.Forms.Button btnUserSearch;
        private System.Windows.Forms.Label lblUserNameFilter;
        private System.Windows.Forms.TextBox txtUserNameFilter;
        private System.Windows.Forms.Button btnEditUser;
        private System.Windows.Forms.Panel admin_panel_Company;
        private System.Windows.Forms.Button btnEditCompany;
        private System.Windows.Forms.Button btnCompanySearch;
        private System.Windows.Forms.Label lblCompanyNameFilter;
        private System.Windows.Forms.TextBox txtCompanyNameFilter;
        private System.Windows.Forms.ComboBox cmbCompanyLocation;
        private System.Windows.Forms.Button btnDeleteCompany;
        private System.Windows.Forms.DataGridView dgvCompanies;
        private System.Windows.Forms.Panel admin_panelProfile;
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
    }
}