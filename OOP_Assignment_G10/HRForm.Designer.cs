namespace OOP_Assignment_G10
{
    partial class HRForm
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
            this.HR_mainMenu = new System.Windows.Forms.Panel();
            this.HR_btnRevApply = new System.Windows.Forms.Button();
            this.HR_closeMenu = new System.Windows.Forms.Button();
            this.HR_openMenu = new System.Windows.Forms.Button();
            this.HR_panel_internOffer = new System.Windows.Forms.Panel();
            this.HR_btnCancelAddJob = new System.Windows.Forms.Button();
            this.HR_btnWriteAddJob = new System.Windows.Forms.Button();
            this.HR_AddRoleTextBox = new System.Windows.Forms.TextBox();
            this.HR_btnAddJob = new System.Windows.Forms.Button();
            this.HR_JobRoleBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.HR_btnUpdOff = new System.Windows.Forms.Button();
            this.HR_btnReview = new System.Windows.Forms.Button();
            this.HR_btnSchedule = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.HR_mainMenu.SuspendLayout();
            this.HR_panel_internOffer.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // HR_mainMenu
            // 
            this.HR_mainMenu.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.HR_mainMenu.Controls.Add(this.panel1);
            this.HR_mainMenu.Controls.Add(this.HR_closeMenu);
            this.HR_mainMenu.Location = new System.Drawing.Point(-2, -2);
            this.HR_mainMenu.Name = "HR_mainMenu";
            this.HR_mainMenu.Size = new System.Drawing.Size(200, 527);
            this.HR_mainMenu.TabIndex = 0;
            this.HR_mainMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // HR_btnRevApply
            // 
            this.HR_btnRevApply.Location = new System.Drawing.Point(8, 35);
            this.HR_btnRevApply.Name = "HR_btnRevApply";
            this.HR_btnRevApply.Size = new System.Drawing.Size(161, 44);
            this.HR_btnRevApply.TabIndex = 1;
            this.HR_btnRevApply.Text = "Offer Internship";
            this.HR_btnRevApply.UseVisualStyleBackColor = true;
            this.HR_btnRevApply.Click += new System.EventHandler(this.HR_btnRevApply_Click);
            // 
            // HR_closeMenu
            // 
            this.HR_closeMenu.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.HR_closeMenu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.HR_closeMenu.Location = new System.Drawing.Point(157, 3);
            this.HR_closeMenu.Name = "HR_closeMenu";
            this.HR_closeMenu.Size = new System.Drawing.Size(40, 35);
            this.HR_closeMenu.TabIndex = 0;
            this.HR_closeMenu.Text = "X";
            this.HR_closeMenu.UseVisualStyleBackColor = false;
            this.HR_closeMenu.Click += new System.EventHandler(this.button1_Click);
            // 
            // HR_openMenu
            // 
            this.HR_openMenu.Location = new System.Drawing.Point(-2, -2);
            this.HR_openMenu.Name = "HR_openMenu";
            this.HR_openMenu.Size = new System.Drawing.Size(45, 41);
            this.HR_openMenu.TabIndex = 1;
            this.HR_openMenu.Text = ">";
            this.HR_openMenu.UseVisualStyleBackColor = true;
            this.HR_openMenu.Visible = false;
            this.HR_openMenu.Click += new System.EventHandler(this.HR_openMainBar_Click);
            // 
            // HR_panel_internOffer
            // 
            this.HR_panel_internOffer.AutoSize = true;
            this.HR_panel_internOffer.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_panel_internOffer.Controls.Add(this.HR_btnCancelAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_btnWriteAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_AddRoleTextBox);
            this.HR_panel_internOffer.Controls.Add(this.HR_btnAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_JobRoleBox);
            this.HR_panel_internOffer.Controls.Add(this.label1);
            this.HR_panel_internOffer.Location = new System.Drawing.Point(204, 1);
            this.HR_panel_internOffer.Name = "HR_panel_internOffer";
            this.HR_panel_internOffer.Size = new System.Drawing.Size(661, 524);
            this.HR_panel_internOffer.TabIndex = 2;
            this.HR_panel_internOffer.Visible = false;
            // 
            // HR_btnCancelAddJob
            // 
            this.HR_btnCancelAddJob.Location = new System.Drawing.Point(357, 158);
            this.HR_btnCancelAddJob.Name = "HR_btnCancelAddJob";
            this.HR_btnCancelAddJob.Size = new System.Drawing.Size(75, 23);
            this.HR_btnCancelAddJob.TabIndex = 5;
            this.HR_btnCancelAddJob.Text = "Cancel";
            this.HR_btnCancelAddJob.UseVisualStyleBackColor = true;
            this.HR_btnCancelAddJob.Visible = false;
            this.HR_btnCancelAddJob.Click += new System.EventHandler(this.HR_btnCancelAddJob_Click);
            // 
            // HR_btnWriteAddJob
            // 
            this.HR_btnWriteAddJob.Location = new System.Drawing.Point(276, 158);
            this.HR_btnWriteAddJob.Name = "HR_btnWriteAddJob";
            this.HR_btnWriteAddJob.Size = new System.Drawing.Size(75, 23);
            this.HR_btnWriteAddJob.TabIndex = 4;
            this.HR_btnWriteAddJob.Text = "Add";
            this.HR_btnWriteAddJob.UseVisualStyleBackColor = true;
            this.HR_btnWriteAddJob.Visible = false;
            // 
            // HR_AddRoleTextBox
            // 
            this.HR_AddRoleTextBox.Location = new System.Drawing.Point(277, 115);
            this.HR_AddRoleTextBox.Name = "HR_AddRoleTextBox";
            this.HR_AddRoleTextBox.Size = new System.Drawing.Size(170, 26);
            this.HR_AddRoleTextBox.TabIndex = 3;
            this.HR_AddRoleTextBox.Visible = false;
            // 
            // HR_btnAddJob
            // 
            this.HR_btnAddJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.HR_btnAddJob.Location = new System.Drawing.Point(453, 116);
            this.HR_btnAddJob.Name = "HR_btnAddJob";
            this.HR_btnAddJob.Size = new System.Drawing.Size(30, 28);
            this.HR_btnAddJob.TabIndex = 2;
            this.HR_btnAddJob.Text = "+";
            this.HR_btnAddJob.UseVisualStyleBackColor = true;
            this.HR_btnAddJob.Click += new System.EventHandler(this.HR_btnAddJob_Click);
            // 
            // HR_JobRoleBox
            // 
            this.HR_JobRoleBox.FormattingEnabled = true;
            this.HR_JobRoleBox.Items.AddRange(new object[] {
            "Software Engineer",
            "Web Developer",
            "Data Analyst",
            "AI Engineer"});
            this.HR_JobRoleBox.Location = new System.Drawing.Point(277, 115);
            this.HR_JobRoleBox.Name = "HR_JobRoleBox";
            this.HR_JobRoleBox.Size = new System.Drawing.Size(141, 28);
            this.HR_JobRoleBox.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(125, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Job Role:";
            // 
            // HR_btnUpdOff
            // 
            this.HR_btnUpdOff.Location = new System.Drawing.Point(8, 85);
            this.HR_btnUpdOff.Name = "HR_btnUpdOff";
            this.HR_btnUpdOff.Size = new System.Drawing.Size(161, 44);
            this.HR_btnUpdOff.TabIndex = 2;
            this.HR_btnUpdOff.Text = "Update Offers";
            this.HR_btnUpdOff.UseVisualStyleBackColor = true;
            // 
            // HR_btnReview
            // 
            this.HR_btnReview.Location = new System.Drawing.Point(8, 135);
            this.HR_btnReview.Name = "HR_btnReview";
            this.HR_btnReview.Size = new System.Drawing.Size(161, 44);
            this.HR_btnReview.TabIndex = 3;
            this.HR_btnReview.Text = "Review Application";
            this.HR_btnReview.UseVisualStyleBackColor = true;
            // 
            // HR_btnSchedule
            // 
            this.HR_btnSchedule.Location = new System.Drawing.Point(8, 185);
            this.HR_btnSchedule.Name = "HR_btnSchedule";
            this.HR_btnSchedule.Size = new System.Drawing.Size(161, 44);
            this.HR_btnSchedule.TabIndex = 4;
            this.HR_btnSchedule.Text = "Schedule";
            this.HR_btnSchedule.UseVisualStyleBackColor = true;
            this.HR_btnSchedule.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.HR_btnRevApply);
            this.panel1.Controls.Add(this.HR_btnSchedule);
            this.panel1.Controls.Add(this.HR_btnUpdOff);
            this.panel1.Controls.Add(this.HR_btnReview);
            this.panel1.Location = new System.Drawing.Point(14, 161);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(172, 366);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
            // 
            // HRForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(865, 526);
            this.Controls.Add(this.HR_panel_internOffer);
            this.Controls.Add(this.HR_openMenu);
            this.Controls.Add(this.HR_mainMenu);
            this.Name = "HRForm";
            this.Text = "HR_Role";
            this.HR_mainMenu.ResumeLayout(false);
            this.HR_panel_internOffer.ResumeLayout(false);
            this.HR_panel_internOffer.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel HR_mainMenu;
        private System.Windows.Forms.Button HR_closeMenu;
        private System.Windows.Forms.Button HR_openMenu;
        private System.Windows.Forms.Button HR_btnRevApply;
        private System.Windows.Forms.Panel HR_panel_internOffer;
        private System.Windows.Forms.ComboBox HR_JobRoleBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button HR_btnAddJob;
        private System.Windows.Forms.Button HR_btnCancelAddJob;
        private System.Windows.Forms.Button HR_btnWriteAddJob;
        private System.Windows.Forms.TextBox HR_AddRoleTextBox;
        private System.Windows.Forms.Button HR_btnReview;
        private System.Windows.Forms.Button HR_btnUpdOff;
        private System.Windows.Forms.Button HR_btnSchedule;
        private System.Windows.Forms.Panel panel1;
    }
}