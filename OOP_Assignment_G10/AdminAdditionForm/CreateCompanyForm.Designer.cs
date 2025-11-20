namespace OOP_Assignment_G10.AdminAdditionForm
{
    partial class CreateCompanyForm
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
            this.txtCompanyLocation = new System.Windows.Forms.TextBox();
            this.lblCompanyLocation = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCreateCompany = new System.Windows.Forms.Label();
            this.btnCreateCompany = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtCompanyLocation
            // 
            this.txtCompanyLocation.Location = new System.Drawing.Point(91, 75);
            this.txtCompanyLocation.Name = "txtCompanyLocation";
            this.txtCompanyLocation.Size = new System.Drawing.Size(477, 22);
            this.txtCompanyLocation.TabIndex = 79;
            // 
            // lblCompanyLocation
            // 
            this.lblCompanyLocation.AutoSize = true;
            this.lblCompanyLocation.Location = new System.Drawing.Point(15, 78);
            this.lblCompanyLocation.Name = "lblCompanyLocation";
            this.lblCompanyLocation.Size = new System.Drawing.Size(61, 16);
            this.lblCompanyLocation.TabIndex = 78;
            this.lblCompanyLocation.Text = "Location:";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Location = new System.Drawing.Point(91, 45);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(477, 22);
            this.txtCompanyName.TabIndex = 77;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Location = new System.Drawing.Point(14, 48);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(47, 16);
            this.lblCompanyName.TabIndex = 76;
            this.lblCompanyName.Text = "Name:";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(484, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(84, 27);
            this.btnClose.TabIndex = 75;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblCreateCompany
            // 
            this.lblCreateCompany.AutoSize = true;
            this.lblCreateCompany.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateCompany.Location = new System.Drawing.Point(12, 9);
            this.lblCreateCompany.Name = "lblCreateCompany";
            this.lblCreateCompany.Size = new System.Drawing.Size(175, 25);
            this.lblCreateCompany.TabIndex = 74;
            this.lblCreateCompany.Text = "Create Company";
            // 
            // btnCreateCompany
            // 
            this.btnCreateCompany.Location = new System.Drawing.Point(12, 103);
            this.btnCreateCompany.Name = "btnCreateCompany";
            this.btnCreateCompany.Size = new System.Drawing.Size(84, 27);
            this.btnCreateCompany.TabIndex = 82;
            this.btnCreateCompany.Text = "Create";
            this.btnCreateCompany.UseVisualStyleBackColor = true;
            this.btnCreateCompany.Click += new System.EventHandler(this.btnCreateCompany_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(112, 103);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(84, 27);
            this.btnReset.TabIndex = 83;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // CreateCompanyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(580, 140);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCreateCompany);
            this.Controls.Add(this.txtCompanyLocation);
            this.Controls.Add(this.lblCompanyLocation);
            this.Controls.Add(this.txtCompanyName);
            this.Controls.Add(this.lblCompanyName);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCreateCompany);
            this.Name = "CreateCompanyForm";
            this.Text = "Create Company";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtCompanyLocation;
        private System.Windows.Forms.Label lblCompanyLocation;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCreateCompany;
        private System.Windows.Forms.Button btnCreateCompany;
        private System.Windows.Forms.Button btnReset;
    }
}