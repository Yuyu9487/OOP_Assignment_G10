namespace OOP_Assignment_G10.AdminAdditionForm
{
    partial class AdminProfileForm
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
            this.btnAdmin_ChangePassword = new System.Windows.Forms.Button();
            this.btnAdminProfileReset = new System.Windows.Forms.Button();
            this.btnAdminProfileSave = new System.Windows.Forms.Button();
            this.txtAdminUserID = new System.Windows.Forms.TextBox();
            this.lblAdminID = new System.Windows.Forms.Label();
            this.txtAdminContact = new System.Windows.Forms.TextBox();
            this.lblAdminContact = new System.Windows.Forms.Label();
            this.txtAdminEmail = new System.Windows.Forms.TextBox();
            this.lblAdminEmail = new System.Windows.Forms.Label();
            this.txtAdminName = new System.Windows.Forms.TextBox();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.btnAdminClose = new System.Windows.Forms.Button();
            this.lblAdminProfile = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAdmin_ChangePassword
            // 
            this.btnAdmin_ChangePassword.Location = new System.Drawing.Point(196, 144);
            this.btnAdmin_ChangePassword.Name = "btnAdmin_ChangePassword";
            this.btnAdmin_ChangePassword.Size = new System.Drawing.Size(149, 27);
            this.btnAdmin_ChangePassword.TabIndex = 75;
            this.btnAdmin_ChangePassword.Text = "Change Password";
            this.btnAdmin_ChangePassword.UseVisualStyleBackColor = true;
            this.btnAdmin_ChangePassword.Click += new System.EventHandler(this.btnAdmin_ChangePassword_Click);
            // 
            // btnAdminProfileReset
            // 
            this.btnAdminProfileReset.Location = new System.Drawing.Point(106, 144);
            this.btnAdminProfileReset.Name = "btnAdminProfileReset";
            this.btnAdminProfileReset.Size = new System.Drawing.Size(84, 27);
            this.btnAdminProfileReset.TabIndex = 74;
            this.btnAdminProfileReset.Text = "Reset";
            this.btnAdminProfileReset.UseVisualStyleBackColor = true;
            this.btnAdminProfileReset.Click += new System.EventHandler(this.btnAdminProfileReset_Click);
            // 
            // btnAdminProfileSave
            // 
            this.btnAdminProfileSave.Location = new System.Drawing.Point(16, 144);
            this.btnAdminProfileSave.Name = "btnAdminProfileSave";
            this.btnAdminProfileSave.Size = new System.Drawing.Size(84, 27);
            this.btnAdminProfileSave.TabIndex = 73;
            this.btnAdminProfileSave.Text = "Save";
            this.btnAdminProfileSave.UseVisualStyleBackColor = true;
            this.btnAdminProfileSave.Click += new System.EventHandler(this.btnAdminProfileSave_Click);
            // 
            // txtAdminUserID
            // 
            this.txtAdminUserID.Location = new System.Drawing.Point(91, 45);
            this.txtAdminUserID.Name = "txtAdminUserID";
            this.txtAdminUserID.ReadOnly = true;
            this.txtAdminUserID.Size = new System.Drawing.Size(172, 22);
            this.txtAdminUserID.TabIndex = 72;
            // 
            // lblAdminID
            // 
            this.lblAdminID.AutoSize = true;
            this.lblAdminID.Location = new System.Drawing.Point(15, 48);
            this.lblAdminID.Name = "lblAdminID";
            this.lblAdminID.Size = new System.Drawing.Size(23, 16);
            this.lblAdminID.TabIndex = 71;
            this.lblAdminID.Text = "ID:";
            // 
            // txtAdminContact
            // 
            this.txtAdminContact.Location = new System.Drawing.Point(91, 106);
            this.txtAdminContact.Name = "txtAdminContact";
            this.txtAdminContact.Size = new System.Drawing.Size(498, 22);
            this.txtAdminContact.TabIndex = 70;
            // 
            // lblAdminContact
            // 
            this.lblAdminContact.AutoSize = true;
            this.lblAdminContact.Location = new System.Drawing.Point(14, 109);
            this.lblAdminContact.Name = "lblAdminContact";
            this.lblAdminContact.Size = new System.Drawing.Size(55, 16);
            this.lblAdminContact.TabIndex = 69;
            this.lblAdminContact.Text = "Contact:";
            // 
            // txtAdminEmail
            // 
            this.txtAdminEmail.Location = new System.Drawing.Point(91, 75);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(498, 22);
            this.txtAdminEmail.TabIndex = 68;
            // 
            // lblAdminEmail
            // 
            this.lblAdminEmail.AutoSize = true;
            this.lblAdminEmail.Location = new System.Drawing.Point(15, 78);
            this.lblAdminEmail.Name = "lblAdminEmail";
            this.lblAdminEmail.Size = new System.Drawing.Size(44, 16);
            this.lblAdminEmail.TabIndex = 67;
            this.lblAdminEmail.Text = "Email:";
            // 
            // txtAdminName
            // 
            this.txtAdminName.Location = new System.Drawing.Point(346, 45);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.Size = new System.Drawing.Size(243, 22);
            this.txtAdminName.TabIndex = 66;
            // 
            // lblAdminName
            // 
            this.lblAdminName.AutoSize = true;
            this.lblAdminName.Location = new System.Drawing.Point(283, 48);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(47, 16);
            this.lblAdminName.TabIndex = 65;
            this.lblAdminName.Text = "Name:";
            // 
            // btnAdminClose
            // 
            this.btnAdminClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminClose.ForeColor = System.Drawing.Color.Red;
            this.btnAdminClose.Location = new System.Drawing.Point(515, 9);
            this.btnAdminClose.Name = "btnAdminClose";
            this.btnAdminClose.Size = new System.Drawing.Size(84, 27);
            this.btnAdminClose.TabIndex = 64;
            this.btnAdminClose.Text = "Close";
            this.btnAdminClose.UseVisualStyleBackColor = true;
            this.btnAdminClose.Click += new System.EventHandler(this.btnAdminClose_Click);
            // 
            // lblAdminProfile
            // 
            this.lblAdminProfile.AutoSize = true;
            this.lblAdminProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminProfile.Location = new System.Drawing.Point(12, 9);
            this.lblAdminProfile.Name = "lblAdminProfile";
            this.lblAdminProfile.Size = new System.Drawing.Size(140, 25);
            this.lblAdminProfile.TabIndex = 63;
            this.lblAdminProfile.Text = "Admin Profile";
            // 
            // AdminProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(605, 180);
            this.Controls.Add(this.btnAdmin_ChangePassword);
            this.Controls.Add(this.btnAdminProfileReset);
            this.Controls.Add(this.btnAdminProfileSave);
            this.Controls.Add(this.txtAdminUserID);
            this.Controls.Add(this.lblAdminID);
            this.Controls.Add(this.txtAdminContact);
            this.Controls.Add(this.lblAdminContact);
            this.Controls.Add(this.txtAdminEmail);
            this.Controls.Add(this.lblAdminEmail);
            this.Controls.Add(this.txtAdminName);
            this.Controls.Add(this.lblAdminName);
            this.Controls.Add(this.btnAdminClose);
            this.Controls.Add(this.lblAdminProfile);
            this.Name = "AdminProfileForm";
            this.Text = "Admin Profile";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAdmin_ChangePassword;
        private System.Windows.Forms.Button btnAdminProfileReset;
        private System.Windows.Forms.Button btnAdminProfileSave;
        private System.Windows.Forms.TextBox txtAdminUserID;
        private System.Windows.Forms.Label lblAdminID;
        private System.Windows.Forms.TextBox txtAdminContact;
        private System.Windows.Forms.Label lblAdminContact;
        private System.Windows.Forms.TextBox txtAdminEmail;
        private System.Windows.Forms.Label lblAdminEmail;
        private System.Windows.Forms.TextBox txtAdminName;
        private System.Windows.Forms.Label lblAdminName;
        private System.Windows.Forms.Button btnAdminClose;
        private System.Windows.Forms.Label lblAdminProfile;
    }
}