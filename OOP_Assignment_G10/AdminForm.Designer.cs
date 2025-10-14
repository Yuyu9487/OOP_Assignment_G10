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
            this.admin_lblUserID = new System.Windows.Forms.Label();
            this.admin_txtUserID = new System.Windows.Forms.TextBox();
            this.admin_btnSearchUser = new System.Windows.Forms.Button();
            this.admin_usersList = new System.Windows.Forms.DataGridView();
            this.txtTest = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.admin_usersList)).BeginInit();
            this.SuspendLayout();
            // 
            // admin_lblUserID
            // 
            this.admin_lblUserID.AutoSize = true;
            this.admin_lblUserID.Location = new System.Drawing.Point(159, 53);
            this.admin_lblUserID.Name = "admin_lblUserID";
            this.admin_lblUserID.Size = new System.Drawing.Size(58, 16);
            this.admin_lblUserID.TabIndex = 0;
            this.admin_lblUserID.Text = "User ID :";
            // 
            // admin_txtUserID
            // 
            this.admin_txtUserID.Location = new System.Drawing.Point(234, 50);
            this.admin_txtUserID.Name = "admin_txtUserID";
            this.admin_txtUserID.Size = new System.Drawing.Size(146, 22);
            this.admin_txtUserID.TabIndex = 1;
            // 
            // admin_btnSearchUser
            // 
            this.admin_btnSearchUser.Location = new System.Drawing.Point(429, 50);
            this.admin_btnSearchUser.Name = "admin_btnSearchUser";
            this.admin_btnSearchUser.Size = new System.Drawing.Size(75, 23);
            this.admin_btnSearchUser.TabIndex = 3;
            this.admin_btnSearchUser.Text = "Search";
            this.admin_btnSearchUser.UseVisualStyleBackColor = true;
            this.admin_btnSearchUser.Click += new System.EventHandler(this.admin_btnSearchUser_Click);
            // 
            // admin_usersList
            // 
            this.admin_usersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.admin_usersList.Location = new System.Drawing.Point(96, 100);
            this.admin_usersList.Name = "admin_usersList";
            this.admin_usersList.RowHeadersWidth = 51;
            this.admin_usersList.RowTemplate.Height = 24;
            this.admin_usersList.Size = new System.Drawing.Size(466, 264);
            this.admin_usersList.TabIndex = 4;
            // 
            // txtTest
            // 
            this.txtTest.Location = new System.Drawing.Point(568, 138);
            this.txtTest.Name = "txtTest";
            this.txtTest.Size = new System.Drawing.Size(146, 22);
            this.txtTest.TabIndex = 5;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtTest);
            this.Controls.Add(this.admin_usersList);
            this.Controls.Add(this.admin_btnSearchUser);
            this.Controls.Add(this.admin_txtUserID);
            this.Controls.Add(this.admin_lblUserID);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.admin_usersList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label admin_lblUserID;
        private System.Windows.Forms.TextBox admin_txtUserID;
        private System.Windows.Forms.Button admin_btnSearchUser;
        private System.Windows.Forms.DataGridView admin_usersList;
        private System.Windows.Forms.TextBox txtTest;
    }
}