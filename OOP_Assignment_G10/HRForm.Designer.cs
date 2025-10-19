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
            this.panel1 = new System.Windows.Forms.Panel();
            this.HR_btnRevApply = new System.Windows.Forms.Button();
            this.HR_Schedule_btnSchedule = new System.Windows.Forms.Button();
            this.HR_UpdOffer_btnUpd = new System.Windows.Forms.Button();
            this.HR_ReviewApp_btnReview = new System.Windows.Forms.Button();
            this.HR_closeMenu = new System.Windows.Forms.Button();
            this.HR_openMenu = new System.Windows.Forms.Button();
            this.HR_panel_internOffer = new System.Windows.Forms.Panel();
            this.HR_btnSaveInt = new System.Windows.Forms.Button();
            this.HR_lblEndDate = new System.Windows.Forms.Label();
            this.HR_CalendarStart = new System.Windows.Forms.MonthCalendar();
            this.label5 = new System.Windows.Forms.Label();
            this.HR_OffInt_Qualification = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.HR_OfferInt_txtMaxSalary = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.HR_OfferInt_txtStartSalary = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.HR_OfferInt_btnCancelAddJob = new System.Windows.Forms.Button();
            this.HR_OfferInt_btnWriteAddJob = new System.Windows.Forms.Button();
            this.HR_OfferInt_AddRoleTextBox = new System.Windows.Forms.TextBox();
            this.HR_OfferINt_btnAddJob = new System.Windows.Forms.Button();
            this.HR_JobRoleBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.HR_mainMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.HR_panel_internOffer.SuspendLayout();
            this.panel2.SuspendLayout();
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
            this.HR_mainMenu.Visible = false;
            this.HR_mainMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.HR_btnRevApply);
            this.panel1.Controls.Add(this.HR_Schedule_btnSchedule);
            this.panel1.Controls.Add(this.HR_UpdOffer_btnUpd);
            this.panel1.Controls.Add(this.HR_ReviewApp_btnReview);
            this.panel1.Location = new System.Drawing.Point(14, 161);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(162, 355);
            this.panel1.TabIndex = 5;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint_1);
            // 
            // HR_btnRevApply
            // 
            this.HR_btnRevApply.Location = new System.Drawing.Point(8, 35);
            this.HR_btnRevApply.Name = "HR_btnRevApply";
            this.HR_btnRevApply.Size = new System.Drawing.Size(147, 50);
            this.HR_btnRevApply.TabIndex = 1;
            this.HR_btnRevApply.Text = "Offer Internship";
            this.HR_btnRevApply.UseVisualStyleBackColor = true;
            this.HR_btnRevApply.Click += new System.EventHandler(this.HR_btnRevApply_Click);
            // 
            // HR_Schedule_btnSchedule
            // 
            this.HR_Schedule_btnSchedule.Location = new System.Drawing.Point(8, 191);
            this.HR_Schedule_btnSchedule.Name = "HR_Schedule_btnSchedule";
            this.HR_Schedule_btnSchedule.Size = new System.Drawing.Size(147, 50);
            this.HR_Schedule_btnSchedule.TabIndex = 4;
            this.HR_Schedule_btnSchedule.Text = "Schedule";
            this.HR_Schedule_btnSchedule.UseVisualStyleBackColor = true;
            this.HR_Schedule_btnSchedule.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // HR_UpdOffer_btnUpd
            // 
            this.HR_UpdOffer_btnUpd.Location = new System.Drawing.Point(8, 85);
            this.HR_UpdOffer_btnUpd.Name = "HR_UpdOffer_btnUpd";
            this.HR_UpdOffer_btnUpd.Size = new System.Drawing.Size(147, 50);
            this.HR_UpdOffer_btnUpd.TabIndex = 2;
            this.HR_UpdOffer_btnUpd.Text = "Update Offers";
            this.HR_UpdOffer_btnUpd.UseVisualStyleBackColor = true;
            this.HR_UpdOffer_btnUpd.Click += new System.EventHandler(this.HR_btnUpdOff_Click);
            // 
            // HR_ReviewApp_btnReview
            // 
            this.HR_ReviewApp_btnReview.Location = new System.Drawing.Point(8, 135);
            this.HR_ReviewApp_btnReview.Name = "HR_ReviewApp_btnReview";
            this.HR_ReviewApp_btnReview.Size = new System.Drawing.Size(147, 50);
            this.HR_ReviewApp_btnReview.TabIndex = 3;
            this.HR_ReviewApp_btnReview.Text = "Review Application";
            this.HR_ReviewApp_btnReview.UseVisualStyleBackColor = true;
            this.HR_ReviewApp_btnReview.Click += new System.EventHandler(this.HR_btnReview_Click);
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
            this.HR_closeMenu.Visible = false;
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
            this.HR_openMenu.Click += new System.EventHandler(this.HR_openMainBar_Click);
            // 
            // HR_panel_internOffer
            // 
            this.HR_panel_internOffer.AutoScroll = true;
            this.HR_panel_internOffer.AutoSize = true;
            this.HR_panel_internOffer.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.HR_panel_internOffer.Controls.Add(this.HR_btnSaveInt);
            this.HR_panel_internOffer.Controls.Add(this.HR_lblEndDate);
            this.HR_panel_internOffer.Controls.Add(this.HR_CalendarStart);
            this.HR_panel_internOffer.Controls.Add(this.label5);
            this.HR_panel_internOffer.Controls.Add(this.HR_OffInt_Qualification);
            this.HR_panel_internOffer.Controls.Add(this.label4);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferInt_txtMaxSalary);
            this.HR_panel_internOffer.Controls.Add(this.label3);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferInt_txtStartSalary);
            this.HR_panel_internOffer.Controls.Add(this.label2);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferInt_btnCancelAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferInt_btnWriteAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferInt_AddRoleTextBox);
            this.HR_panel_internOffer.Controls.Add(this.HR_OfferINt_btnAddJob);
            this.HR_panel_internOffer.Controls.Add(this.HR_JobRoleBox);
            this.HR_panel_internOffer.Controls.Add(this.label1);
            this.HR_panel_internOffer.Location = new System.Drawing.Point(3, 3);
            this.HR_panel_internOffer.Name = "HR_panel_internOffer";
            this.HR_panel_internOffer.Size = new System.Drawing.Size(561, 918);
            this.HR_panel_internOffer.TabIndex = 2;
            this.HR_panel_internOffer.Visible = false;
            this.HR_panel_internOffer.Paint += new System.Windows.Forms.PaintEventHandler(this.HR_panel_internOffer_Paint);
            // 
            // HR_btnSaveInt
            // 
            this.HR_btnSaveInt.AutoSize = true;
            this.HR_btnSaveInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.HR_btnSaveInt.Location = new System.Drawing.Point(226, 701);
            this.HR_btnSaveInt.Name = "HR_btnSaveInt";
            this.HR_btnSaveInt.Size = new System.Drawing.Size(75, 35);
            this.HR_btnSaveInt.TabIndex = 33;
            this.HR_btnSaveInt.Text = "Save";
            this.HR_btnSaveInt.UseVisualStyleBackColor = true;
            this.HR_btnSaveInt.Click += new System.EventHandler(this.HR_btnSaveInt_Click);
            // 
            // HR_lblEndDate
            // 
            this.HR_lblEndDate.AutoSize = true;
            this.HR_lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_lblEndDate.Location = new System.Drawing.Point(73, 613);
            this.HR_lblEndDate.Name = "HR_lblEndDate";
            this.HR_lblEndDate.Size = new System.Drawing.Size(109, 26);
            this.HR_lblEndDate.TabIndex = 32;
            this.HR_lblEndDate.Text = "End Date:";
            this.HR_lblEndDate.Click += new System.EventHandler(this.label6_Click);
            // 
            // HR_CalendarStart
            // 
            this.HR_CalendarStart.Location = new System.Drawing.Point(208, 339);
            this.HR_CalendarStart.Name = "HR_CalendarStart";
            this.HR_CalendarStart.TabIndex = 29;
            this.HR_CalendarStart.Visible = false;
            this.HR_CalendarStart.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.HR_CalendarStart_DateChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label5.Location = new System.Drawing.Point(73, 339);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 26);
            this.label5.TabIndex = 28;
            this.label5.Text = "Start Date:";
            // 
            // HR_OffInt_Qualification
            // 
            this.HR_OffInt_Qualification.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton;
            this.HR_OffInt_Qualification.Location = new System.Drawing.Point(217, 281);
            this.HR_OffInt_Qualification.Name = "HR_OffInt_Qualification";
            this.HR_OffInt_Qualification.Size = new System.Drawing.Size(159, 26);
            this.HR_OffInt_Qualification.TabIndex = 27;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label4.Location = new System.Drawing.Point(56, 281);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(144, 26);
            this.label4.TabIndex = 26;
            this.label4.Text = "Qualification: ";
            // 
            // HR_OfferInt_txtMaxSalary
            // 
            this.HR_OfferInt_txtMaxSalary.Location = new System.Drawing.Point(217, 199);
            this.HR_OfferInt_txtMaxSalary.Name = "HR_OfferInt_txtMaxSalary";
            this.HR_OfferInt_txtMaxSalary.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_txtMaxSalary.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label3.Location = new System.Drawing.Point(73, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(127, 26);
            this.label3.TabIndex = 24;
            this.label3.Text = "Max Salary:";
            // 
            // HR_OfferInt_txtStartSalary
            // 
            this.HR_OfferInt_txtStartSalary.Location = new System.Drawing.Point(217, 159);
            this.HR_OfferInt_txtStartSalary.Name = "HR_OfferInt_txtStartSalary";
            this.HR_OfferInt_txtStartSalary.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_txtStartSalary.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(39, 157);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 26);
            this.label2.TabIndex = 22;
            this.label2.Text = "Starting Salary:";
            // 
            // HR_OfferInt_btnCancelAddJob
            // 
            this.HR_OfferInt_btnCancelAddJob.AutoSize = true;
            this.HR_OfferInt_btnCancelAddJob.Location = new System.Drawing.Point(298, 90);
            this.HR_OfferInt_btnCancelAddJob.Name = "HR_OfferInt_btnCancelAddJob";
            this.HR_OfferInt_btnCancelAddJob.Size = new System.Drawing.Size(75, 30);
            this.HR_OfferInt_btnCancelAddJob.TabIndex = 21;
            this.HR_OfferInt_btnCancelAddJob.Text = "Cancel";
            this.HR_OfferInt_btnCancelAddJob.UseVisualStyleBackColor = true;
            this.HR_OfferInt_btnCancelAddJob.Visible = false;
            this.HR_OfferInt_btnCancelAddJob.Click += new System.EventHandler(this.HR_btnCancelAddJob_Click_1);
            // 
            // HR_OfferInt_btnWriteAddJob
            // 
            this.HR_OfferInt_btnWriteAddJob.AutoSize = true;
            this.HR_OfferInt_btnWriteAddJob.Location = new System.Drawing.Point(217, 90);
            this.HR_OfferInt_btnWriteAddJob.Name = "HR_OfferInt_btnWriteAddJob";
            this.HR_OfferInt_btnWriteAddJob.Size = new System.Drawing.Size(75, 30);
            this.HR_OfferInt_btnWriteAddJob.TabIndex = 20;
            this.HR_OfferInt_btnWriteAddJob.Text = "Add";
            this.HR_OfferInt_btnWriteAddJob.UseVisualStyleBackColor = true;
            this.HR_OfferInt_btnWriteAddJob.Visible = false;
            // 
            // HR_OfferInt_AddRoleTextBox
            // 
            this.HR_OfferInt_AddRoleTextBox.Location = new System.Drawing.Point(217, 43);
            this.HR_OfferInt_AddRoleTextBox.Name = "HR_OfferInt_AddRoleTextBox";
            this.HR_OfferInt_AddRoleTextBox.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_AddRoleTextBox.TabIndex = 19;
            this.HR_OfferInt_AddRoleTextBox.Visible = false;
            this.HR_OfferInt_AddRoleTextBox.TextChanged += new System.EventHandler(this.HR_OfferInt_AddRoleTextBox_TextChanged);
            // 
            // HR_OfferINt_btnAddJob
            // 
            this.HR_OfferINt_btnAddJob.AutoSize = true;
            this.HR_OfferINt_btnAddJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.HR_OfferINt_btnAddJob.Location = new System.Drawing.Point(379, 43);
            this.HR_OfferINt_btnAddJob.Name = "HR_OfferINt_btnAddJob";
            this.HR_OfferINt_btnAddJob.Size = new System.Drawing.Size(34, 35);
            this.HR_OfferINt_btnAddJob.TabIndex = 18;
            this.HR_OfferINt_btnAddJob.Text = "+";
            this.HR_OfferINt_btnAddJob.UseVisualStyleBackColor = true;
            this.HR_OfferINt_btnAddJob.Click += new System.EventHandler(this.HR_btnAddJob_Click_1);
            // 
            // HR_JobRoleBox
            // 
            this.HR_JobRoleBox.FormattingEnabled = true;
            this.HR_JobRoleBox.Items.AddRange(new object[] {
            "Software Engineer",
            "Web Developer",
            "Data Analyst",
            "AI Engineer"});
            this.HR_JobRoleBox.Location = new System.Drawing.Point(217, 43);
            this.HR_JobRoleBox.Name = "HR_JobRoleBox";
            this.HR_JobRoleBox.Size = new System.Drawing.Size(154, 28);
            this.HR_JobRoleBox.TabIndex = 17;
            this.HR_JobRoleBox.SelectedIndexChanged += new System.EventHandler(this.HR_JobRoleBox_SelectedIndexChanged_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.Location = new System.Drawing.Point(96, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 26);
            this.label1.TabIndex = 16;
            this.label1.Text = "Job Role:";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.Controls.Add(this.HR_panel_internOffer);
            this.panel2.Location = new System.Drawing.Point(204, 1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(593, 524);
            this.panel2.TabIndex = 3;
            // 
            // HRForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(798, 517);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.HR_openMenu);
            this.Controls.Add(this.HR_mainMenu);
            this.Name = "HRForm";
            this.Text = "HR_Role";
            this.Load += new System.EventHandler(this.HRForm_Load);
            this.HR_mainMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.HR_panel_internOffer.ResumeLayout(false);
            this.HR_panel_internOffer.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HR_mainMenu;
        private System.Windows.Forms.Button HR_closeMenu;
        private System.Windows.Forms.Button HR_openMenu;
        private System.Windows.Forms.Button HR_btnRevApply;
        private System.Windows.Forms.Panel HR_panel_internOffer;
        private System.Windows.Forms.Button HR_ReviewApp_btnReview;
        private System.Windows.Forms.Button HR_UpdOffer_btnUpd;
        private System.Windows.Forms.Button HR_Schedule_btnSchedule;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MonthCalendar HR_CalendarStart;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox HR_OffInt_Qualification;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox HR_OfferInt_txtMaxSalary;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox HR_OfferInt_txtStartSalary;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button HR_OfferInt_btnCancelAddJob;
        private System.Windows.Forms.Button HR_OfferInt_btnWriteAddJob;
        private System.Windows.Forms.TextBox HR_OfferInt_AddRoleTextBox;
        private System.Windows.Forms.Button HR_OfferINt_btnAddJob;
        private System.Windows.Forms.ComboBox HR_JobRoleBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label HR_lblEndDate;
        private System.Windows.Forms.Button HR_btnSaveInt;
    }
}