namespace OOP_Assignment_G10.AdminInputForm
{
    partial class SupervisorProfileForm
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
            this.btnSupervisor_ChangePassword = new System.Windows.Forms.Button();
            this.btnSupervisorProfileReset = new System.Windows.Forms.Button();
            this.btnSupervisorProfileSave = new System.Windows.Forms.Button();
            this.txtStudentUserID = new System.Windows.Forms.TextBox();
            this.lblSupervisorID = new System.Windows.Forms.Label();
            this.txtSupervisorContact = new System.Windows.Forms.TextBox();
            this.lblSupervisorContact = new System.Windows.Forms.Label();
            this.txtSupervisorEmail = new System.Windows.Forms.TextBox();
            this.lblSupervisorEmail = new System.Windows.Forms.Label();
            this.txtSupervisorName = new System.Windows.Forms.TextBox();
            this.lblSupervisorName = new System.Windows.Forms.Label();
            this.btnSupervisorClose = new System.Windows.Forms.Button();
            this.lblSupervisorProfile = new System.Windows.Forms.Label();
            this.dgvStuOrEva = new System.Windows.Forms.DataGridView();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.cmbStuOrEva = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStuOrEva)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSupervisor_ChangePassword
            // 
            this.btnSupervisor_ChangePassword.Location = new System.Drawing.Point(212, 146);
            this.btnSupervisor_ChangePassword.Name = "btnSupervisor_ChangePassword";
            this.btnSupervisor_ChangePassword.Size = new System.Drawing.Size(149, 27);
            this.btnSupervisor_ChangePassword.TabIndex = 69;
            this.btnSupervisor_ChangePassword.Text = "Change Password";
            this.btnSupervisor_ChangePassword.UseVisualStyleBackColor = true;
            this.btnSupervisor_ChangePassword.Click += new System.EventHandler(this.btnSupervisor_ChangePassword_Click);
            // 
            // btnSupervisorProfileReset
            // 
            this.btnSupervisorProfileReset.Location = new System.Drawing.Point(110, 146);
            this.btnSupervisorProfileReset.Name = "btnSupervisorProfileReset";
            this.btnSupervisorProfileReset.Size = new System.Drawing.Size(84, 27);
            this.btnSupervisorProfileReset.TabIndex = 68;
            this.btnSupervisorProfileReset.Text = "Reset";
            this.btnSupervisorProfileReset.UseVisualStyleBackColor = true;
            this.btnSupervisorProfileReset.Click += new System.EventHandler(this.btnSupervisorProfileReset_Click);
            // 
            // btnSupervisorProfileSave
            // 
            this.btnSupervisorProfileSave.Location = new System.Drawing.Point(17, 146);
            this.btnSupervisorProfileSave.Name = "btnSupervisorProfileSave";
            this.btnSupervisorProfileSave.Size = new System.Drawing.Size(84, 27);
            this.btnSupervisorProfileSave.TabIndex = 57;
            this.btnSupervisorProfileSave.Text = "Save";
            this.btnSupervisorProfileSave.UseVisualStyleBackColor = true;
            this.btnSupervisorProfileSave.Click += new System.EventHandler(this.btnSupervisorProfileSave_Click);
            // 
            // txtStudentUserID
            // 
            this.txtStudentUserID.Location = new System.Drawing.Point(90, 46);
            this.txtStudentUserID.Name = "txtStudentUserID";
            this.txtStudentUserID.ReadOnly = true;
            this.txtStudentUserID.Size = new System.Drawing.Size(172, 22);
            this.txtStudentUserID.TabIndex = 63;
            // 
            // lblSupervisorID
            // 
            this.lblSupervisorID.AutoSize = true;
            this.lblSupervisorID.Location = new System.Drawing.Point(14, 49);
            this.lblSupervisorID.Name = "lblSupervisorID";
            this.lblSupervisorID.Size = new System.Drawing.Size(23, 16);
            this.lblSupervisorID.TabIndex = 62;
            this.lblSupervisorID.Text = "ID:";
            // 
            // txtSupervisorContact
            // 
            this.txtSupervisorContact.Location = new System.Drawing.Point(90, 107);
            this.txtSupervisorContact.Name = "txtSupervisorContact";
            this.txtSupervisorContact.Size = new System.Drawing.Size(904, 22);
            this.txtSupervisorContact.TabIndex = 61;
            // 
            // lblSupervisorContact
            // 
            this.lblSupervisorContact.AutoSize = true;
            this.lblSupervisorContact.Location = new System.Drawing.Point(13, 110);
            this.lblSupervisorContact.Name = "lblSupervisorContact";
            this.lblSupervisorContact.Size = new System.Drawing.Size(55, 16);
            this.lblSupervisorContact.TabIndex = 60;
            this.lblSupervisorContact.Text = "Contact:";
            // 
            // txtSupervisorEmail
            // 
            this.txtSupervisorEmail.Location = new System.Drawing.Point(90, 76);
            this.txtSupervisorEmail.Name = "txtSupervisorEmail";
            this.txtSupervisorEmail.Size = new System.Drawing.Size(904, 22);
            this.txtSupervisorEmail.TabIndex = 59;
            // 
            // lblSupervisorEmail
            // 
            this.lblSupervisorEmail.AutoSize = true;
            this.lblSupervisorEmail.Location = new System.Drawing.Point(14, 79);
            this.lblSupervisorEmail.Name = "lblSupervisorEmail";
            this.lblSupervisorEmail.Size = new System.Drawing.Size(44, 16);
            this.lblSupervisorEmail.TabIndex = 58;
            this.lblSupervisorEmail.Text = "Email:";
            // 
            // txtSupervisorName
            // 
            this.txtSupervisorName.Location = new System.Drawing.Point(339, 46);
            this.txtSupervisorName.Name = "txtSupervisorName";
            this.txtSupervisorName.Size = new System.Drawing.Size(655, 22);
            this.txtSupervisorName.TabIndex = 56;
            // 
            // lblSupervisorName
            // 
            this.lblSupervisorName.AutoSize = true;
            this.lblSupervisorName.Location = new System.Drawing.Point(277, 49);
            this.lblSupervisorName.Name = "lblSupervisorName";
            this.lblSupervisorName.Size = new System.Drawing.Size(47, 16);
            this.lblSupervisorName.TabIndex = 55;
            this.lblSupervisorName.Text = "Name:";
            // 
            // btnSupervisorClose
            // 
            this.btnSupervisorClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupervisorClose.ForeColor = System.Drawing.Color.Red;
            this.btnSupervisorClose.Location = new System.Drawing.Point(910, 8);
            this.btnSupervisorClose.Name = "btnSupervisorClose";
            this.btnSupervisorClose.Size = new System.Drawing.Size(84, 27);
            this.btnSupervisorClose.TabIndex = 54;
            this.btnSupervisorClose.Text = "Close";
            this.btnSupervisorClose.UseVisualStyleBackColor = true;
            this.btnSupervisorClose.Click += new System.EventHandler(this.btnSupervisorClose_Click);
            // 
            // lblSupervisorProfile
            // 
            this.lblSupervisorProfile.AutoSize = true;
            this.lblSupervisorProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupervisorProfile.Location = new System.Drawing.Point(11, 10);
            this.lblSupervisorProfile.Name = "lblSupervisorProfile";
            this.lblSupervisorProfile.Size = new System.Drawing.Size(183, 25);
            this.lblSupervisorProfile.TabIndex = 53;
            this.lblSupervisorProfile.Text = "Supervisor Profile";
            // 
            // dgvStuOrEva
            // 
            this.dgvStuOrEva.AllowUserToAddRows = false;
            this.dgvStuOrEva.AllowUserToDeleteRows = false;
            this.dgvStuOrEva.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStuOrEva.Location = new System.Drawing.Point(12, 179);
            this.dgvStuOrEva.MultiSelect = false;
            this.dgvStuOrEva.Name = "dgvStuOrEva";
            this.dgvStuOrEva.ReadOnly = true;
            this.dgvStuOrEva.RowHeadersWidth = 51;
            this.dgvStuOrEva.RowTemplate.Height = 24;
            this.dgvStuOrEva.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStuOrEva.Size = new System.Drawing.Size(982, 227);
            this.dgvStuOrEva.TabIndex = 70;
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.Location = new System.Drawing.Point(12, 412);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(103, 27);
            this.btnAddStudent.TabIndex = 71;
            this.btnAddStudent.Text = "Add Student";
            this.btnAddStudent.UseVisualStyleBackColor = true;
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(867, 412);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(127, 27);
            this.btnRemove.TabIndex = 72;
            this.btnRemove.Text = "Remove Student";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // cmbStuOrEva
            // 
            this.cmbStuOrEva.FormattingEnabled = true;
            this.cmbStuOrEva.Items.AddRange(new object[] {
            "Students",
            "Evaluations"});
            this.cmbStuOrEva.Location = new System.Drawing.Point(873, 148);
            this.cmbStuOrEva.Name = "cmbStuOrEva";
            this.cmbStuOrEva.Size = new System.Drawing.Size(121, 24);
            this.cmbStuOrEva.TabIndex = 73;
            this.cmbStuOrEva.SelectedIndexChanged += new System.EventHandler(this.cmbStuOrEva_SelectedIndexChanged);
            // 
            // SupervisorProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1006, 450);
            this.Controls.Add(this.cmbStuOrEva);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAddStudent);
            this.Controls.Add(this.dgvStuOrEva);
            this.Controls.Add(this.btnSupervisor_ChangePassword);
            this.Controls.Add(this.btnSupervisorProfileReset);
            this.Controls.Add(this.btnSupervisorProfileSave);
            this.Controls.Add(this.txtStudentUserID);
            this.Controls.Add(this.lblSupervisorID);
            this.Controls.Add(this.txtSupervisorContact);
            this.Controls.Add(this.lblSupervisorContact);
            this.Controls.Add(this.txtSupervisorEmail);
            this.Controls.Add(this.lblSupervisorEmail);
            this.Controls.Add(this.txtSupervisorName);
            this.Controls.Add(this.lblSupervisorName);
            this.Controls.Add(this.btnSupervisorClose);
            this.Controls.Add(this.lblSupervisorProfile);
            this.Name = "SupervisorProfileForm";
            this.Text = "Supervisor Profile";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStuOrEva)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSupervisor_ChangePassword;
        private System.Windows.Forms.Button btnSupervisorProfileReset;
        private System.Windows.Forms.Button btnSupervisorProfileSave;
        private System.Windows.Forms.TextBox txtStudentUserID;
        private System.Windows.Forms.Label lblSupervisorID;
        private System.Windows.Forms.TextBox txtSupervisorContact;
        private System.Windows.Forms.Label lblSupervisorContact;
        private System.Windows.Forms.TextBox txtSupervisorEmail;
        private System.Windows.Forms.Label lblSupervisorEmail;
        private System.Windows.Forms.TextBox txtSupervisorName;
        private System.Windows.Forms.Label lblSupervisorName;
        private System.Windows.Forms.Button btnSupervisorClose;
        private System.Windows.Forms.Label lblSupervisorProfile;
        private System.Windows.Forms.DataGridView dgvStuOrEva;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.ComboBox cmbStuOrEva;
    }
}