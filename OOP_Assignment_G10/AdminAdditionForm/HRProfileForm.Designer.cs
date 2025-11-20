namespace OOP_Assignment_G10.AdminAdditionForm
{
    partial class HRProfileForm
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
            this.txtHRUserID = new System.Windows.Forms.TextBox();
            this.lblHRID = new System.Windows.Forms.Label();
            this.txtHRContact = new System.Windows.Forms.TextBox();
            this.lblHRContact = new System.Windows.Forms.Label();
            this.txtHREmail = new System.Windows.Forms.TextBox();
            this.lblHREmail = new System.Windows.Forms.Label();
            this.txtHRName = new System.Windows.Forms.TextBox();
            this.lblHRName = new System.Windows.Forms.Label();
            this.btnHRClose = new System.Windows.Forms.Button();
            this.lblHRProfile = new System.Windows.Forms.Label();
            this.btnHRProfileReset = new System.Windows.Forms.Button();
            this.btnHRProfileSave = new System.Windows.Forms.Button();
            this.btnHR_ChangePassword = new System.Windows.Forms.Button();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtCompanyID = new System.Windows.Forms.TextBox();
            this.grpCompany = new System.Windows.Forms.GroupBox();
            this.lblCompanyLocation = new System.Windows.Forms.Label();
            this.txtCompanyLocation = new System.Windows.Forms.TextBox();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.btnChangeCompany = new System.Windows.Forms.Button();
            this.grpCompany.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtHRUserID
            // 
            this.txtHRUserID.Location = new System.Drawing.Point(87, 44);
            this.txtHRUserID.Name = "txtHRUserID";
            this.txtHRUserID.ReadOnly = true;
            this.txtHRUserID.Size = new System.Drawing.Size(172, 22);
            this.txtHRUserID.TabIndex = 55;
            // 
            // lblHRID
            // 
            this.lblHRID.AutoSize = true;
            this.lblHRID.Location = new System.Drawing.Point(11, 47);
            this.lblHRID.Name = "lblHRID";
            this.lblHRID.Size = new System.Drawing.Size(23, 16);
            this.lblHRID.TabIndex = 54;
            this.lblHRID.Text = "ID:";
            // 
            // txtHRContact
            // 
            this.txtHRContact.Location = new System.Drawing.Point(87, 105);
            this.txtHRContact.Name = "txtHRContact";
            this.txtHRContact.Size = new System.Drawing.Size(671, 22);
            this.txtHRContact.TabIndex = 53;
            // 
            // lblHRContact
            // 
            this.lblHRContact.AutoSize = true;
            this.lblHRContact.Location = new System.Drawing.Point(10, 108);
            this.lblHRContact.Name = "lblHRContact";
            this.lblHRContact.Size = new System.Drawing.Size(55, 16);
            this.lblHRContact.TabIndex = 52;
            this.lblHRContact.Text = "Contact:";
            // 
            // txtHREmail
            // 
            this.txtHREmail.Location = new System.Drawing.Point(87, 74);
            this.txtHREmail.Name = "txtHREmail";
            this.txtHREmail.Size = new System.Drawing.Size(671, 22);
            this.txtHREmail.TabIndex = 51;
            // 
            // lblHREmail
            // 
            this.lblHREmail.AutoSize = true;
            this.lblHREmail.Location = new System.Drawing.Point(11, 77);
            this.lblHREmail.Name = "lblHREmail";
            this.lblHREmail.Size = new System.Drawing.Size(44, 16);
            this.lblHREmail.TabIndex = 50;
            this.lblHREmail.Text = "Email:";
            // 
            // txtHRName
            // 
            this.txtHRName.Location = new System.Drawing.Point(342, 44);
            this.txtHRName.Name = "txtHRName";
            this.txtHRName.Size = new System.Drawing.Size(416, 22);
            this.txtHRName.TabIndex = 49;
            // 
            // lblHRName
            // 
            this.lblHRName.AutoSize = true;
            this.lblHRName.Location = new System.Drawing.Point(279, 47);
            this.lblHRName.Name = "lblHRName";
            this.lblHRName.Size = new System.Drawing.Size(47, 16);
            this.lblHRName.TabIndex = 48;
            this.lblHRName.Text = "Name:";
            // 
            // btnHRClose
            // 
            this.btnHRClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHRClose.ForeColor = System.Drawing.Color.Red;
            this.btnHRClose.Location = new System.Drawing.Point(674, 10);
            this.btnHRClose.Name = "btnHRClose";
            this.btnHRClose.Size = new System.Drawing.Size(84, 27);
            this.btnHRClose.TabIndex = 47;
            this.btnHRClose.Text = "Close";
            this.btnHRClose.UseVisualStyleBackColor = true;
            this.btnHRClose.Click += new System.EventHandler(this.btnHRClose_Click);
            // 
            // lblHRProfile
            // 
            this.lblHRProfile.AutoSize = true;
            this.lblHRProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHRProfile.Location = new System.Drawing.Point(8, 8);
            this.lblHRProfile.Name = "lblHRProfile";
            this.lblHRProfile.Size = new System.Drawing.Size(244, 25);
            this.lblHRProfile.TabIndex = 46;
            this.lblHRProfile.Text = "Human Resource Profile";
            // 
            // btnHRProfileReset
            // 
            this.btnHRProfileReset.Location = new System.Drawing.Point(102, 233);
            this.btnHRProfileReset.Name = "btnHRProfileReset";
            this.btnHRProfileReset.Size = new System.Drawing.Size(84, 27);
            this.btnHRProfileReset.TabIndex = 57;
            this.btnHRProfileReset.Text = "Reset";
            this.btnHRProfileReset.UseVisualStyleBackColor = true;
            this.btnHRProfileReset.Click += new System.EventHandler(this.btnHRProfileReset_Click);
            // 
            // btnHRProfileSave
            // 
            this.btnHRProfileSave.Location = new System.Drawing.Point(12, 233);
            this.btnHRProfileSave.Name = "btnHRProfileSave";
            this.btnHRProfileSave.Size = new System.Drawing.Size(84, 27);
            this.btnHRProfileSave.TabIndex = 56;
            this.btnHRProfileSave.Text = "Save";
            this.btnHRProfileSave.UseVisualStyleBackColor = true;
            this.btnHRProfileSave.Click += new System.EventHandler(this.btnHRProfileSave_Click);
            // 
            // btnHR_ChangePassword
            // 
            this.btnHR_ChangePassword.Location = new System.Drawing.Point(192, 233);
            this.btnHR_ChangePassword.Name = "btnHR_ChangePassword";
            this.btnHR_ChangePassword.Size = new System.Drawing.Size(149, 27);
            this.btnHR_ChangePassword.TabIndex = 58;
            this.btnHR_ChangePassword.Text = "Change Password";
            this.btnHR_ChangePassword.UseVisualStyleBackColor = true;
            this.btnHR_ChangePassword.Click += new System.EventHandler(this.btnHR_ChangePassword_Click);
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Location = new System.Drawing.Point(6, 25);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(23, 16);
            this.lblCompany.TabIndex = 59;
            this.lblCompany.Text = "ID:";
            // 
            // txtCompanyID
            // 
            this.txtCompanyID.Location = new System.Drawing.Point(73, 22);
            this.txtCompanyID.Name = "txtCompanyID";
            this.txtCompanyID.ReadOnly = true;
            this.txtCompanyID.Size = new System.Drawing.Size(172, 22);
            this.txtCompanyID.TabIndex = 60;
            // 
            // grpCompany
            // 
            this.grpCompany.Controls.Add(this.lblCompanyLocation);
            this.grpCompany.Controls.Add(this.txtCompanyLocation);
            this.grpCompany.Controls.Add(this.lblCompanyName);
            this.grpCompany.Controls.Add(this.txtCompanyName);
            this.grpCompany.Controls.Add(this.lblCompany);
            this.grpCompany.Controls.Add(this.txtCompanyID);
            this.grpCompany.Location = new System.Drawing.Point(14, 133);
            this.grpCompany.Name = "grpCompany";
            this.grpCompany.Size = new System.Drawing.Size(750, 83);
            this.grpCompany.TabIndex = 61;
            this.grpCompany.TabStop = false;
            this.grpCompany.Text = "Company";
            // 
            // lblCompanyLocation
            // 
            this.lblCompanyLocation.AutoSize = true;
            this.lblCompanyLocation.Location = new System.Drawing.Point(6, 53);
            this.lblCompanyLocation.Name = "lblCompanyLocation";
            this.lblCompanyLocation.Size = new System.Drawing.Size(61, 16);
            this.lblCompanyLocation.TabIndex = 63;
            this.lblCompanyLocation.Text = "Location:";
            // 
            // txtCompanyLocation
            // 
            this.txtCompanyLocation.Location = new System.Drawing.Point(73, 50);
            this.txtCompanyLocation.Name = "txtCompanyLocation";
            this.txtCompanyLocation.ReadOnly = true;
            this.txtCompanyLocation.Size = new System.Drawing.Size(671, 22);
            this.txtCompanyLocation.TabIndex = 64;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Location = new System.Drawing.Point(280, 25);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(47, 16);
            this.lblCompanyName.TabIndex = 61;
            this.lblCompanyName.Text = "Name:";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Location = new System.Drawing.Point(333, 21);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.ReadOnly = true;
            this.txtCompanyName.Size = new System.Drawing.Size(411, 22);
            this.txtCompanyName.TabIndex = 62;
            // 
            // btnChangeCompany
            // 
            this.btnChangeCompany.Location = new System.Drawing.Point(347, 233);
            this.btnChangeCompany.Name = "btnChangeCompany";
            this.btnChangeCompany.Size = new System.Drawing.Size(149, 27);
            this.btnChangeCompany.TabIndex = 62;
            this.btnChangeCompany.Text = "Change Company";
            this.btnChangeCompany.UseVisualStyleBackColor = true;
            this.btnChangeCompany.Click += new System.EventHandler(this.btnChangeCompany_Click);
            // 
            // HRProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(776, 272);
            this.Controls.Add(this.btnChangeCompany);
            this.Controls.Add(this.grpCompany);
            this.Controls.Add(this.btnHR_ChangePassword);
            this.Controls.Add(this.btnHRProfileReset);
            this.Controls.Add(this.btnHRProfileSave);
            this.Controls.Add(this.txtHRUserID);
            this.Controls.Add(this.lblHRID);
            this.Controls.Add(this.txtHRContact);
            this.Controls.Add(this.lblHRContact);
            this.Controls.Add(this.txtHREmail);
            this.Controls.Add(this.lblHREmail);
            this.Controls.Add(this.txtHRName);
            this.Controls.Add(this.lblHRName);
            this.Controls.Add(this.btnHRClose);
            this.Controls.Add(this.lblHRProfile);
            this.Name = "HRProfileForm";
            this.Text = "HR Profile";
            this.grpCompany.ResumeLayout(false);
            this.grpCompany.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtHRUserID;
        private System.Windows.Forms.Label lblHRID;
        private System.Windows.Forms.TextBox txtHRContact;
        private System.Windows.Forms.Label lblHRContact;
        private System.Windows.Forms.TextBox txtHREmail;
        private System.Windows.Forms.Label lblHREmail;
        private System.Windows.Forms.TextBox txtHRName;
        private System.Windows.Forms.Label lblHRName;
        private System.Windows.Forms.Button btnHRClose;
        private System.Windows.Forms.Label lblHRProfile;
        private System.Windows.Forms.Button btnHRProfileReset;
        private System.Windows.Forms.Button btnHRProfileSave;
        private System.Windows.Forms.Button btnHR_ChangePassword;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.TextBox txtCompanyID;
        private System.Windows.Forms.GroupBox grpCompany;
        private System.Windows.Forms.Label lblCompanyLocation;
        private System.Windows.Forms.TextBox txtCompanyLocation;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Button btnChangeCompany;
    }
}