namespace OOP_Assignment_G10.AdminAdditionForm
{
    partial class CompanyProfileForm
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
            this.txtCompanyID = new System.Windows.Forms.TextBox();
            this.lblCompanyID = new System.Windows.Forms.Label();
            this.txtCompanyLocation = new System.Windows.Forms.TextBox();
            this.lblCompanyLocation = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCompanyProfile = new System.Windows.Forms.Label();
            this.dgvHROrJobs = new System.Windows.Forms.DataGridView();
            this.cmbHROrJobs = new System.Windows.Forms.ComboBox();
            this.btnCompanyProfileReset = new System.Windows.Forms.Button();
            this.btnCompanyProfileSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHROrJobs)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCompanyID
            // 
            this.txtCompanyID.Location = new System.Drawing.Point(90, 47);
            this.txtCompanyID.Name = "txtCompanyID";
            this.txtCompanyID.ReadOnly = true;
            this.txtCompanyID.Size = new System.Drawing.Size(172, 22);
            this.txtCompanyID.TabIndex = 73;
            // 
            // lblCompanyID
            // 
            this.lblCompanyID.AutoSize = true;
            this.lblCompanyID.Location = new System.Drawing.Point(14, 50);
            this.lblCompanyID.Name = "lblCompanyID";
            this.lblCompanyID.Size = new System.Drawing.Size(23, 16);
            this.lblCompanyID.TabIndex = 72;
            this.lblCompanyID.Text = "ID:";
            // 
            // txtCompanyLocation
            // 
            this.txtCompanyLocation.Location = new System.Drawing.Point(90, 77);
            this.txtCompanyLocation.Name = "txtCompanyLocation";
            this.txtCompanyLocation.Size = new System.Drawing.Size(840, 22);
            this.txtCompanyLocation.TabIndex = 69;
            // 
            // lblCompanyLocation
            // 
            this.lblCompanyLocation.AutoSize = true;
            this.lblCompanyLocation.Location = new System.Drawing.Point(14, 80);
            this.lblCompanyLocation.Name = "lblCompanyLocation";
            this.lblCompanyLocation.Size = new System.Drawing.Size(61, 16);
            this.lblCompanyLocation.TabIndex = 68;
            this.lblCompanyLocation.Text = "Location:";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Location = new System.Drawing.Point(332, 47);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(598, 22);
            this.txtCompanyName.TabIndex = 67;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Location = new System.Drawing.Point(279, 50);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(47, 16);
            this.lblCompanyName.TabIndex = 66;
            this.lblCompanyName.Text = "Name:";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(846, 14);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(84, 27);
            this.btnClose.TabIndex = 65;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblCompanyProfile
            // 
            this.lblCompanyProfile.AutoSize = true;
            this.lblCompanyProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompanyProfile.Location = new System.Drawing.Point(11, 11);
            this.lblCompanyProfile.Name = "lblCompanyProfile";
            this.lblCompanyProfile.Size = new System.Drawing.Size(171, 25);
            this.lblCompanyProfile.TabIndex = 64;
            this.lblCompanyProfile.Text = "Company Profile";
            // 
            // dgvHROrJobs
            // 
            this.dgvHROrJobs.AllowUserToAddRows = false;
            this.dgvHROrJobs.AllowUserToDeleteRows = false;
            this.dgvHROrJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHROrJobs.Location = new System.Drawing.Point(13, 141);
            this.dgvHROrJobs.MultiSelect = false;
            this.dgvHROrJobs.Name = "dgvHROrJobs";
            this.dgvHROrJobs.ReadOnly = true;
            this.dgvHROrJobs.RowHeadersWidth = 51;
            this.dgvHROrJobs.RowTemplate.Height = 24;
            this.dgvHROrJobs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHROrJobs.Size = new System.Drawing.Size(917, 272);
            this.dgvHROrJobs.TabIndex = 74;
            // 
            // cmbHROrJobs
            // 
            this.cmbHROrJobs.FormattingEnabled = true;
            this.cmbHROrJobs.Items.AddRange(new object[] {
            "HR",
            "Jobs"});
            this.cmbHROrJobs.Location = new System.Drawing.Point(753, 110);
            this.cmbHROrJobs.Name = "cmbHROrJobs";
            this.cmbHROrJobs.Size = new System.Drawing.Size(177, 24);
            this.cmbHROrJobs.TabIndex = 75;
            this.cmbHROrJobs.SelectedIndexChanged += new System.EventHandler(this.cmbHROrJobs_SelectedIndexChanged);
            // 
            // btnCompanyProfileReset
            // 
            this.btnCompanyProfileReset.Location = new System.Drawing.Point(107, 108);
            this.btnCompanyProfileReset.Name = "btnCompanyProfileReset";
            this.btnCompanyProfileReset.Size = new System.Drawing.Size(84, 27);
            this.btnCompanyProfileReset.TabIndex = 77;
            this.btnCompanyProfileReset.Text = "Reset";
            this.btnCompanyProfileReset.UseVisualStyleBackColor = true;
            this.btnCompanyProfileReset.Click += new System.EventHandler(this.btnCompanyProfileReset_Click);
            // 
            // btnCompanyProfileSave
            // 
            this.btnCompanyProfileSave.Location = new System.Drawing.Point(14, 108);
            this.btnCompanyProfileSave.Name = "btnCompanyProfileSave";
            this.btnCompanyProfileSave.Size = new System.Drawing.Size(84, 27);
            this.btnCompanyProfileSave.TabIndex = 76;
            this.btnCompanyProfileSave.Text = "Save";
            this.btnCompanyProfileSave.UseVisualStyleBackColor = true;
            this.btnCompanyProfileSave.Click += new System.EventHandler(this.btnCompanyProfileSave_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(12, 419);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(84, 27);
            this.btnEdit.TabIndex = 78;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // CompanyProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(942, 450);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnCompanyProfileReset);
            this.Controls.Add(this.btnCompanyProfileSave);
            this.Controls.Add(this.cmbHROrJobs);
            this.Controls.Add(this.dgvHROrJobs);
            this.Controls.Add(this.txtCompanyID);
            this.Controls.Add(this.lblCompanyID);
            this.Controls.Add(this.txtCompanyLocation);
            this.Controls.Add(this.lblCompanyLocation);
            this.Controls.Add(this.txtCompanyName);
            this.Controls.Add(this.lblCompanyName);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCompanyProfile);
            this.Name = "CompanyProfileForm";
            this.Text = "Company Profile";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHROrJobs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCompanyID;
        private System.Windows.Forms.Label lblCompanyID;
        private System.Windows.Forms.TextBox txtCompanyLocation;
        private System.Windows.Forms.Label lblCompanyLocation;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCompanyProfile;
        private System.Windows.Forms.DataGridView dgvHROrJobs;
        private System.Windows.Forms.ComboBox cmbHROrJobs;
        private System.Windows.Forms.Button btnCompanyProfileReset;
        private System.Windows.Forms.Button btnCompanyProfileSave;
        private System.Windows.Forms.Button btnEdit;
    }
}