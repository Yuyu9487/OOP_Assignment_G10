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
            this.txtStudentUserID = new System.Windows.Forms.TextBox();
            this.lblSupervisorID = new System.Windows.Forms.Label();
            this.txtSupervisorContact = new System.Windows.Forms.TextBox();
            this.lblSupervisorContact = new System.Windows.Forms.Label();
            this.txtSupervisorEmail = new System.Windows.Forms.TextBox();
            this.lblSupervisorEmail = new System.Windows.Forms.Label();
            this.txtSupervisorName = new System.Windows.Forms.TextBox();
            this.lblSupervisorName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCompanyProfile = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtStudentUserID
            // 
            this.txtStudentUserID.Location = new System.Drawing.Point(90, 47);
            this.txtStudentUserID.Name = "txtStudentUserID";
            this.txtStudentUserID.ReadOnly = true;
            this.txtStudentUserID.Size = new System.Drawing.Size(172, 22);
            this.txtStudentUserID.TabIndex = 73;
            // 
            // lblSupervisorID
            // 
            this.lblSupervisorID.AutoSize = true;
            this.lblSupervisorID.Location = new System.Drawing.Point(14, 50);
            this.lblSupervisorID.Name = "lblSupervisorID";
            this.lblSupervisorID.Size = new System.Drawing.Size(23, 16);
            this.lblSupervisorID.TabIndex = 72;
            this.lblSupervisorID.Text = "ID:";
            // 
            // txtSupervisorContact
            // 
            this.txtSupervisorContact.Location = new System.Drawing.Point(90, 108);
            this.txtSupervisorContact.Name = "txtSupervisorContact";
            this.txtSupervisorContact.Size = new System.Drawing.Size(477, 22);
            this.txtSupervisorContact.TabIndex = 71;
            // 
            // lblSupervisorContact
            // 
            this.lblSupervisorContact.AutoSize = true;
            this.lblSupervisorContact.Location = new System.Drawing.Point(13, 111);
            this.lblSupervisorContact.Name = "lblSupervisorContact";
            this.lblSupervisorContact.Size = new System.Drawing.Size(55, 16);
            this.lblSupervisorContact.TabIndex = 70;
            this.lblSupervisorContact.Text = "Contact:";
            // 
            // txtSupervisorEmail
            // 
            this.txtSupervisorEmail.Location = new System.Drawing.Point(90, 77);
            this.txtSupervisorEmail.Name = "txtSupervisorEmail";
            this.txtSupervisorEmail.Size = new System.Drawing.Size(477, 22);
            this.txtSupervisorEmail.TabIndex = 69;
            // 
            // lblSupervisorEmail
            // 
            this.lblSupervisorEmail.AutoSize = true;
            this.lblSupervisorEmail.Location = new System.Drawing.Point(14, 80);
            this.lblSupervisorEmail.Name = "lblSupervisorEmail";
            this.lblSupervisorEmail.Size = new System.Drawing.Size(44, 16);
            this.lblSupervisorEmail.TabIndex = 68;
            this.lblSupervisorEmail.Text = "Email:";
            // 
            // txtSupervisorName
            // 
            this.txtSupervisorName.Location = new System.Drawing.Point(339, 47);
            this.txtSupervisorName.Name = "txtSupervisorName";
            this.txtSupervisorName.Size = new System.Drawing.Size(228, 22);
            this.txtSupervisorName.TabIndex = 67;
            // 
            // lblSupervisorName
            // 
            this.lblSupervisorName.AutoSize = true;
            this.lblSupervisorName.Location = new System.Drawing.Point(277, 50);
            this.lblSupervisorName.Name = "lblSupervisorName";
            this.lblSupervisorName.Size = new System.Drawing.Size(47, 16);
            this.lblSupervisorName.TabIndex = 66;
            this.lblSupervisorName.Text = "Name:";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(514, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(84, 27);
            this.btnClose.TabIndex = 65;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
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
            // CompanyProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtStudentUserID);
            this.Controls.Add(this.lblSupervisorID);
            this.Controls.Add(this.txtSupervisorContact);
            this.Controls.Add(this.lblSupervisorContact);
            this.Controls.Add(this.txtSupervisorEmail);
            this.Controls.Add(this.lblSupervisorEmail);
            this.Controls.Add(this.txtSupervisorName);
            this.Controls.Add(this.lblSupervisorName);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCompanyProfile);
            this.Name = "CompanyProfileForm";
            this.Text = "CompanyProfileForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtStudentUserID;
        private System.Windows.Forms.Label lblSupervisorID;
        private System.Windows.Forms.TextBox txtSupervisorContact;
        private System.Windows.Forms.Label lblSupervisorContact;
        private System.Windows.Forms.TextBox txtSupervisorEmail;
        private System.Windows.Forms.Label lblSupervisorEmail;
        private System.Windows.Forms.TextBox txtSupervisorName;
        private System.Windows.Forms.Label lblSupervisorName;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCompanyProfile;
    }
}