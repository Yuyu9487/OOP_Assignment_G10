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
            this.HR_panel_buttons = new System.Windows.Forms.Panel();
            this.HR_btnOfferInt = new System.Windows.Forms.Button();
            this.HR_Schedule_btnSchedule = new System.Windows.Forms.Button();
            this.HR_UpdOffer_btnUpd = new System.Windows.Forms.Button();
            this.HR_ReviewApp_btnReview = new System.Windows.Forms.Button();
            this.HR_closeMenu = new System.Windows.Forms.Button();
            this.HR_openMenu = new System.Windows.Forms.Button();
            this.HR_OfferInt_PanelMain = new System.Windows.Forms.Panel();
            this.HR_OfferInt_lblMain = new System.Windows.Forms.Label();
            this.HR_OfferInt_rtbJobTask = new System.Windows.Forms.RichTextBox();
            this.HR_OfferInt_lblTask = new System.Windows.Forms.Label();
            this.HR_OfferInt_txtDuration = new System.Windows.Forms.TextBox();
            this.HR_OfferInt_lblDuration = new System.Windows.Forms.Label();
            this.HR_OfferInt_btnSaveInt = new System.Windows.Forms.Button();
            this.HR_OfferInt_lblEndDate = new System.Windows.Forms.Label();
            this.HR_OfferInt_CalendarStart = new System.Windows.Forms.MonthCalendar();
            this.HR_OfferInt_lblStartDate = new System.Windows.Forms.Label();
            this.HR_OfferInt_Qualification = new System.Windows.Forms.TextBox();
            this.HR_OfferInt_Quali = new System.Windows.Forms.Label();
            this.HR_OfferInt_txtMaxSalary = new System.Windows.Forms.TextBox();
            this.HR_OfferInt_lblMaxSal = new System.Windows.Forms.Label();
            this.HR_OfferInt_txtStartSalary = new System.Windows.Forms.TextBox();
            this.HR_OfferInt_lblStartSal = new System.Windows.Forms.Label();
            this.HR_OfferInt_btnCancelAddJob = new System.Windows.Forms.Button();
            this.HR_OfferInt_AddRoleTextBox = new System.Windows.Forms.TextBox();
            this.HR_OfferInt_btnAddJob = new System.Windows.Forms.Button();
            this.HR_OfferInt_JobRoleBox = new System.Windows.Forms.ComboBox();
            this.HR_OfferInt_lblJobRole = new System.Windows.Forms.Label();
            this.HR_Panel_UpdOffer = new System.Windows.Forms.Panel();
            this.HR_UpdOffer_UpdateChanges = new System.Windows.Forms.Button();
            this.HR_UpdOffer_dgvJobID = new System.Windows.Forms.DataGridView();
            this.HR_UpdOffer_rtbConfirmUpdate = new System.Windows.Forms.RichTextBox();
            this.HR_UpdOffer_lblTest = new System.Windows.Forms.Label();
            this.HR_UpdOffer_lblJobOffers = new System.Windows.Forms.Label();
            this.HR_UpdOffer_lblMain = new System.Windows.Forms.Label();
            this.HR_OfferInt_ScrollPanel = new System.Windows.Forms.Panel();
            this.HR_mainMenu.SuspendLayout();
            this.HR_panel_buttons.SuspendLayout();
            this.HR_OfferInt_PanelMain.SuspendLayout();
            this.HR_Panel_UpdOffer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HR_UpdOffer_dgvJobID)).BeginInit();
            this.HR_OfferInt_ScrollPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // HR_mainMenu
            // 
            this.HR_mainMenu.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.HR_mainMenu.Controls.Add(this.HR_panel_buttons);
            this.HR_mainMenu.Controls.Add(this.HR_closeMenu);
            this.HR_mainMenu.Location = new System.Drawing.Point(-2, 0);
            this.HR_mainMenu.Name = "HR_mainMenu";
            this.HR_mainMenu.Size = new System.Drawing.Size(211, 527);
            this.HR_mainMenu.TabIndex = 0;
            this.HR_mainMenu.Visible = false;
            // 
            // HR_panel_buttons
            // 
            this.HR_panel_buttons.BackColor = System.Drawing.Color.White;
            this.HR_panel_buttons.Controls.Add(this.HR_btnOfferInt);
            this.HR_panel_buttons.Controls.Add(this.HR_Schedule_btnSchedule);
            this.HR_panel_buttons.Controls.Add(this.HR_UpdOffer_btnUpd);
            this.HR_panel_buttons.Controls.Add(this.HR_ReviewApp_btnReview);
            this.HR_panel_buttons.Location = new System.Drawing.Point(20, 168);
            this.HR_panel_buttons.Name = "HR_panel_buttons";
            this.HR_panel_buttons.Size = new System.Drawing.Size(170, 328);
            this.HR_panel_buttons.TabIndex = 5;
            // 
            // HR_btnOfferInt
            // 
            this.HR_btnOfferInt.Location = new System.Drawing.Point(8, 35);
            this.HR_btnOfferInt.Name = "HR_btnOfferInt";
            this.HR_btnOfferInt.Size = new System.Drawing.Size(151, 50);
            this.HR_btnOfferInt.TabIndex = 1;
            this.HR_btnOfferInt.Text = "Offer Internship";
            this.HR_btnOfferInt.UseVisualStyleBackColor = true;
            this.HR_btnOfferInt.Click += new System.EventHandler(this.HR_btnOfferInt_Click);
            // 
            // HR_Schedule_btnSchedule
            // 
            this.HR_Schedule_btnSchedule.Location = new System.Drawing.Point(8, 191);
            this.HR_Schedule_btnSchedule.Name = "HR_Schedule_btnSchedule";
            this.HR_Schedule_btnSchedule.Size = new System.Drawing.Size(151, 50);
            this.HR_Schedule_btnSchedule.TabIndex = 4;
            this.HR_Schedule_btnSchedule.Text = "Schedule";
            this.HR_Schedule_btnSchedule.UseVisualStyleBackColor = true;
            // 
            // HR_UpdOffer_btnUpd
            // 
            this.HR_UpdOffer_btnUpd.Location = new System.Drawing.Point(8, 85);
            this.HR_UpdOffer_btnUpd.Name = "HR_UpdOffer_btnUpd";
            this.HR_UpdOffer_btnUpd.Size = new System.Drawing.Size(151, 50);
            this.HR_UpdOffer_btnUpd.TabIndex = 2;
            this.HR_UpdOffer_btnUpd.Text = "Update Offers";
            this.HR_UpdOffer_btnUpd.UseVisualStyleBackColor = true;
            this.HR_UpdOffer_btnUpd.Click += new System.EventHandler(this.HR_btnUpdOff_Click);
            // 
            // HR_ReviewApp_btnReview
            // 
            this.HR_ReviewApp_btnReview.Location = new System.Drawing.Point(8, 135);
            this.HR_ReviewApp_btnReview.Name = "HR_ReviewApp_btnReview";
            this.HR_ReviewApp_btnReview.Size = new System.Drawing.Size(151, 50);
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
            this.HR_closeMenu.Click += new System.EventHandler(this.HR_closeMenu_Click);
            // 
            // HR_openMenu
            // 
            this.HR_openMenu.Location = new System.Drawing.Point(-2, -2);
            this.HR_openMenu.Name = "HR_openMenu";
            this.HR_openMenu.Size = new System.Drawing.Size(45, 41);
            this.HR_openMenu.TabIndex = 1;
            this.HR_openMenu.Text = ">";
            this.HR_openMenu.UseVisualStyleBackColor = true;
            this.HR_openMenu.Click += new System.EventHandler(this.HR_openMenu_Click_1);
            // 
            // HR_OfferInt_PanelMain
            // 
            this.HR_OfferInt_PanelMain.AutoScroll = true;
            this.HR_OfferInt_PanelMain.AutoSize = true;
            this.HR_OfferInt_PanelMain.BackColor = System.Drawing.Color.Gainsboro;
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblMain);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_rtbJobTask);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblTask);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_txtDuration);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblDuration);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_btnSaveInt);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblEndDate);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_CalendarStart);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblStartDate);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_Qualification);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_Quali);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_txtMaxSalary);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblMaxSal);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_txtStartSalary);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblStartSal);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_btnCancelAddJob);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_AddRoleTextBox);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_btnAddJob);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_JobRoleBox);
            this.HR_OfferInt_PanelMain.Controls.Add(this.HR_OfferInt_lblJobRole);
            this.HR_OfferInt_PanelMain.Location = new System.Drawing.Point(3, 0);
            this.HR_OfferInt_PanelMain.Name = "HR_OfferInt_PanelMain";
            this.HR_OfferInt_PanelMain.Size = new System.Drawing.Size(614, 918);
            this.HR_OfferInt_PanelMain.TabIndex = 2;
            this.HR_OfferInt_PanelMain.Visible = false;
            // 
            // HR_OfferInt_lblMain
            // 
            this.HR_OfferInt_lblMain.AutoSize = true;
            this.HR_OfferInt_lblMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_OfferInt_lblMain.Location = new System.Drawing.Point(40, 31);
            this.HR_OfferInt_lblMain.Name = "HR_OfferInt_lblMain";
            this.HR_OfferInt_lblMain.Size = new System.Drawing.Size(225, 32);
            this.HR_OfferInt_lblMain.TabIndex = 39;
            this.HR_OfferInt_lblMain.Text = "Offer Internship";
            // 
            // HR_OfferInt_rtbJobTask
            // 
            this.HR_OfferInt_rtbJobTask.Location = new System.Drawing.Point(238, 758);
            this.HR_OfferInt_rtbJobTask.Name = "HR_OfferInt_rtbJobTask";
            this.HR_OfferInt_rtbJobTask.Size = new System.Drawing.Size(309, 96);
            this.HR_OfferInt_rtbJobTask.TabIndex = 37;
            this.HR_OfferInt_rtbJobTask.Text = "";
            // 
            // HR_OfferInt_lblTask
            // 
            this.HR_OfferInt_lblTask.AutoSize = true;
            this.HR_OfferInt_lblTask.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblTask.Location = new System.Drawing.Point(105, 757);
            this.HR_OfferInt_lblTask.Name = "HR_OfferInt_lblTask";
            this.HR_OfferInt_lblTask.Size = new System.Drawing.Size(105, 26);
            this.HR_OfferInt_lblTask.TabIndex = 36;
            this.HR_OfferInt_lblTask.Text = "Job Task:";
            // 
            // HR_OfferInt_txtDuration
            // 
            this.HR_OfferInt_txtDuration.Location = new System.Drawing.Point(238, 697);
            this.HR_OfferInt_txtDuration.Name = "HR_OfferInt_txtDuration";
            this.HR_OfferInt_txtDuration.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_txtDuration.TabIndex = 35;
            this.HR_OfferInt_txtDuration.TextChanged += new System.EventHandler(this.HR_OfferInt_txtDuration_TextChanged);
            // 
            // HR_OfferInt_lblDuration
            // 
            this.HR_OfferInt_lblDuration.AutoSize = true;
            this.HR_OfferInt_lblDuration.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblDuration.Location = new System.Drawing.Point(111, 695);
            this.HR_OfferInt_lblDuration.Name = "HR_OfferInt_lblDuration";
            this.HR_OfferInt_lblDuration.Size = new System.Drawing.Size(106, 26);
            this.HR_OfferInt_lblDuration.TabIndex = 34;
            this.HR_OfferInt_lblDuration.Text = "Duration: ";
            // 
            // HR_OfferInt_btnSaveInt
            // 
            this.HR_OfferInt_btnSaveInt.AutoSize = true;
            this.HR_OfferInt_btnSaveInt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.HR_OfferInt_btnSaveInt.Location = new System.Drawing.Point(240, 880);
            this.HR_OfferInt_btnSaveInt.Name = "HR_OfferInt_btnSaveInt";
            this.HR_OfferInt_btnSaveInt.Size = new System.Drawing.Size(75, 35);
            this.HR_OfferInt_btnSaveInt.TabIndex = 33;
            this.HR_OfferInt_btnSaveInt.Text = "Save";
            this.HR_OfferInt_btnSaveInt.UseVisualStyleBackColor = true;
            this.HR_OfferInt_btnSaveInt.Click += new System.EventHandler(this.HR_btnSaveInt_Click);
            // 
            // HR_OfferInt_lblEndDate
            // 
            this.HR_OfferInt_lblEndDate.AutoSize = true;
            this.HR_OfferInt_lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblEndDate.Location = new System.Drawing.Point(101, 644);
            this.HR_OfferInt_lblEndDate.Name = "HR_OfferInt_lblEndDate";
            this.HR_OfferInt_lblEndDate.Size = new System.Drawing.Size(109, 26);
            this.HR_OfferInt_lblEndDate.TabIndex = 32;
            this.HR_OfferInt_lblEndDate.Text = "End Date:";
            // 
            // HR_OfferInt_CalendarStart
            // 
            this.HR_OfferInt_CalendarStart.Location = new System.Drawing.Point(229, 372);
            this.HR_OfferInt_CalendarStart.MaxSelectionCount = 1;
            this.HR_OfferInt_CalendarStart.Name = "HR_OfferInt_CalendarStart";
            this.HR_OfferInt_CalendarStart.TabIndex = 29;
            this.HR_OfferInt_CalendarStart.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.HR_CalendarStart_DateChanged);
            // 
            // HR_OfferInt_lblStartDate
            // 
            this.HR_OfferInt_lblStartDate.AutoSize = true;
            this.HR_OfferInt_lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblStartDate.Location = new System.Drawing.Point(94, 372);
            this.HR_OfferInt_lblStartDate.Name = "HR_OfferInt_lblStartDate";
            this.HR_OfferInt_lblStartDate.Size = new System.Drawing.Size(116, 26);
            this.HR_OfferInt_lblStartDate.TabIndex = 28;
            this.HR_OfferInt_lblStartDate.Text = "Start Date:";
            // 
            // HR_OfferInt_Qualification
            // 
            this.HR_OfferInt_Qualification.AccessibleRole = System.Windows.Forms.AccessibleRole.RadioButton;
            this.HR_OfferInt_Qualification.Location = new System.Drawing.Point(238, 308);
            this.HR_OfferInt_Qualification.Name = "HR_OfferInt_Qualification";
            this.HR_OfferInt_Qualification.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_Qualification.TabIndex = 27;
            // 
            // HR_OfferInt_Quali
            // 
            this.HR_OfferInt_Quali.AutoSize = true;
            this.HR_OfferInt_Quali.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_Quali.Location = new System.Drawing.Point(77, 308);
            this.HR_OfferInt_Quali.Name = "HR_OfferInt_Quali";
            this.HR_OfferInt_Quali.Size = new System.Drawing.Size(144, 26);
            this.HR_OfferInt_Quali.TabIndex = 26;
            this.HR_OfferInt_Quali.Text = "Qualification: ";
            // 
            // HR_OfferInt_txtMaxSalary
            // 
            this.HR_OfferInt_txtMaxSalary.Location = new System.Drawing.Point(238, 251);
            this.HR_OfferInt_txtMaxSalary.Name = "HR_OfferInt_txtMaxSalary";
            this.HR_OfferInt_txtMaxSalary.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_txtMaxSalary.TabIndex = 25;
            // 
            // HR_OfferInt_lblMaxSal
            // 
            this.HR_OfferInt_lblMaxSal.AutoSize = true;
            this.HR_OfferInt_lblMaxSal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblMaxSal.Location = new System.Drawing.Point(94, 249);
            this.HR_OfferInt_lblMaxSal.Name = "HR_OfferInt_lblMaxSal";
            this.HR_OfferInt_lblMaxSal.Size = new System.Drawing.Size(127, 26);
            this.HR_OfferInt_lblMaxSal.TabIndex = 24;
            this.HR_OfferInt_lblMaxSal.Text = "Max Salary:";
            // 
            // HR_OfferInt_txtStartSalary
            // 
            this.HR_OfferInt_txtStartSalary.Location = new System.Drawing.Point(238, 193);
            this.HR_OfferInt_txtStartSalary.Name = "HR_OfferInt_txtStartSalary";
            this.HR_OfferInt_txtStartSalary.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_txtStartSalary.TabIndex = 23;
            // 
            // HR_OfferInt_lblStartSal
            // 
            this.HR_OfferInt_lblStartSal.AutoSize = true;
            this.HR_OfferInt_lblStartSal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblStartSal.Location = new System.Drawing.Point(60, 191);
            this.HR_OfferInt_lblStartSal.Name = "HR_OfferInt_lblStartSal";
            this.HR_OfferInt_lblStartSal.Size = new System.Drawing.Size(161, 26);
            this.HR_OfferInt_lblStartSal.TabIndex = 22;
            this.HR_OfferInt_lblStartSal.Text = "Starting Salary:";
            // 
            // HR_OfferInt_btnCancelAddJob
            // 
            this.HR_OfferInt_btnCancelAddJob.AutoSize = true;
            this.HR_OfferInt_btnCancelAddJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_OfferInt_btnCancelAddJob.Location = new System.Drawing.Point(403, 132);
            this.HR_OfferInt_btnCancelAddJob.Name = "HR_OfferInt_btnCancelAddJob";
            this.HR_OfferInt_btnCancelAddJob.Size = new System.Drawing.Size(34, 35);
            this.HR_OfferInt_btnCancelAddJob.TabIndex = 21;
            this.HR_OfferInt_btnCancelAddJob.Text = "-";
            this.HR_OfferInt_btnCancelAddJob.UseVisualStyleBackColor = true;
            this.HR_OfferInt_btnCancelAddJob.Visible = false;
            this.HR_OfferInt_btnCancelAddJob.Click += new System.EventHandler(this.HR_btnCancelAddJob_Click_1);
            // 
            // HR_OfferInt_AddRoleTextBox
            // 
            this.HR_OfferInt_AddRoleTextBox.Location = new System.Drawing.Point(238, 137);
            this.HR_OfferInt_AddRoleTextBox.Name = "HR_OfferInt_AddRoleTextBox";
            this.HR_OfferInt_AddRoleTextBox.Size = new System.Drawing.Size(159, 26);
            this.HR_OfferInt_AddRoleTextBox.TabIndex = 19;
            this.HR_OfferInt_AddRoleTextBox.Visible = false;
            this.HR_OfferInt_AddRoleTextBox.TextChanged += new System.EventHandler(this.HR_OfferInt_AddRoleTextBox_TextChanged);
            // 
            // HR_OfferInt_btnAddJob
            // 
            this.HR_OfferInt_btnAddJob.AutoSize = true;
            this.HR_OfferInt_btnAddJob.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.HR_OfferInt_btnAddJob.Location = new System.Drawing.Point(403, 132);
            this.HR_OfferInt_btnAddJob.Name = "HR_OfferInt_btnAddJob";
            this.HR_OfferInt_btnAddJob.Size = new System.Drawing.Size(34, 35);
            this.HR_OfferInt_btnAddJob.TabIndex = 18;
            this.HR_OfferInt_btnAddJob.Text = "+";
            this.HR_OfferInt_btnAddJob.UseVisualStyleBackColor = true;
            this.HR_OfferInt_btnAddJob.Click += new System.EventHandler(this.HR_btnAddJob_Click_1);
            // 
            // HR_OfferInt_JobRoleBox
            // 
            this.HR_OfferInt_JobRoleBox.FormattingEnabled = true;
            this.HR_OfferInt_JobRoleBox.Items.AddRange(new object[] {
            "Software Engineer",
            "Web Developer",
            "Data Analyst",
            "AI Engineer"});
            this.HR_OfferInt_JobRoleBox.Location = new System.Drawing.Point(238, 137);
            this.HR_OfferInt_JobRoleBox.Name = "HR_OfferInt_JobRoleBox";
            this.HR_OfferInt_JobRoleBox.Size = new System.Drawing.Size(154, 28);
            this.HR_OfferInt_JobRoleBox.TabIndex = 17;
            this.HR_OfferInt_JobRoleBox.SelectedIndexChanged += new System.EventHandler(this.HR_JobRoleBox_SelectedIndexChanged_1);
            // 
            // HR_OfferInt_lblJobRole
            // 
            this.HR_OfferInt_lblJobRole.AutoSize = true;
            this.HR_OfferInt_lblJobRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.HR_OfferInt_lblJobRole.Location = new System.Drawing.Point(117, 141);
            this.HR_OfferInt_lblJobRole.Name = "HR_OfferInt_lblJobRole";
            this.HR_OfferInt_lblJobRole.Size = new System.Drawing.Size(104, 26);
            this.HR_OfferInt_lblJobRole.TabIndex = 16;
            this.HR_OfferInt_lblJobRole.Text = "Job Role:";
            // 
            // HR_Panel_UpdOffer
            // 
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_UpdateChanges);
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_dgvJobID);
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_rtbConfirmUpdate);
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_lblTest);
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_lblJobOffers);
            this.HR_Panel_UpdOffer.Controls.Add(this.HR_UpdOffer_lblMain);
            this.HR_Panel_UpdOffer.Location = new System.Drawing.Point(213, 3);
            this.HR_Panel_UpdOffer.Name = "HR_Panel_UpdOffer";
            this.HR_Panel_UpdOffer.Size = new System.Drawing.Size(616, 527);
            this.HR_Panel_UpdOffer.TabIndex = 38;
            this.HR_Panel_UpdOffer.Visible = false;
            // 
            // HR_UpdOffer_UpdateChanges
            // 
            this.HR_UpdOffer_UpdateChanges.AutoSize = true;
            this.HR_UpdOffer_UpdateChanges.BackColor = System.Drawing.SystemColors.Control;
            this.HR_UpdOffer_UpdateChanges.Location = new System.Drawing.Point(232, 244);
            this.HR_UpdOffer_UpdateChanges.Name = "HR_UpdOffer_UpdateChanges";
            this.HR_UpdOffer_UpdateChanges.Size = new System.Drawing.Size(140, 30);
            this.HR_UpdOffer_UpdateChanges.TabIndex = 7;
            this.HR_UpdOffer_UpdateChanges.Text = "Update Changes";
            this.HR_UpdOffer_UpdateChanges.UseVisualStyleBackColor = false;
            this.HR_UpdOffer_UpdateChanges.Click += new System.EventHandler(this.HR_UpdOffer_UpdateChanges_Click);
            // 
            // HR_UpdOffer_dgvJobID
            // 
            this.HR_UpdOffer_dgvJobID.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HR_UpdOffer_dgvJobID.Location = new System.Drawing.Point(13, 80);
            this.HR_UpdOffer_dgvJobID.Name = "HR_UpdOffer_dgvJobID";
            this.HR_UpdOffer_dgvJobID.ReadOnly = true;
            this.HR_UpdOffer_dgvJobID.RowHeadersWidth = 62;
            this.HR_UpdOffer_dgvJobID.RowTemplate.Height = 28;
            this.HR_UpdOffer_dgvJobID.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.HR_UpdOffer_dgvJobID.Size = new System.Drawing.Size(586, 162);
            this.HR_UpdOffer_dgvJobID.TabIndex = 6;
            this.HR_UpdOffer_dgvJobID.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.HR_UpdOffer_dgvJobID_CellContentClick);
            // 
            // HR_UpdOffer_rtbConfirmUpdate
            // 
            this.HR_UpdOffer_rtbConfirmUpdate.Location = new System.Drawing.Point(13, 305);
            this.HR_UpdOffer_rtbConfirmUpdate.Name = "HR_UpdOffer_rtbConfirmUpdate";
            this.HR_UpdOffer_rtbConfirmUpdate.Size = new System.Drawing.Size(590, 156);
            this.HR_UpdOffer_rtbConfirmUpdate.TabIndex = 5;
            this.HR_UpdOffer_rtbConfirmUpdate.Text = "";
            // 
            // HR_UpdOffer_lblTest
            // 
            this.HR_UpdOffer_lblTest.AutoSize = true;
            this.HR_UpdOffer_lblTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_UpdOffer_lblTest.Location = new System.Drawing.Point(12, 277);
            this.HR_UpdOffer_lblTest.Name = "HR_UpdOffer_lblTest";
            this.HR_UpdOffer_lblTest.Size = new System.Drawing.Size(158, 25);
            this.HR_UpdOffer_lblTest.TabIndex = 4;
            this.HR_UpdOffer_lblTest.Text = "New Information:";
            this.HR_UpdOffer_lblTest.Click += new System.EventHandler(this.HR_UpdOffer_lblTest_Click);
            // 
            // HR_UpdOffer_lblJobOffers
            // 
            this.HR_UpdOffer_lblJobOffers.AutoSize = true;
            this.HR_UpdOffer_lblJobOffers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_UpdOffer_lblJobOffers.Location = new System.Drawing.Point(8, 51);
            this.HR_UpdOffer_lblJobOffers.Name = "HR_UpdOffer_lblJobOffers";
            this.HR_UpdOffer_lblJobOffers.Size = new System.Drawing.Size(109, 25);
            this.HR_UpdOffer_lblJobOffers.TabIndex = 2;
            this.HR_UpdOffer_lblJobOffers.Text = "Job Offers:";
            // 
            // HR_UpdOffer_lblMain
            // 
            this.HR_UpdOffer_lblMain.AutoSize = true;
            this.HR_UpdOffer_lblMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HR_UpdOffer_lblMain.Location = new System.Drawing.Point(6, 9);
            this.HR_UpdOffer_lblMain.Name = "HR_UpdOffer_lblMain";
            this.HR_UpdOffer_lblMain.Size = new System.Drawing.Size(229, 37);
            this.HR_UpdOffer_lblMain.TabIndex = 0;
            this.HR_UpdOffer_lblMain.Text = "Update Offers";
            // 
            // HR_OfferInt_ScrollPanel
            // 
            this.HR_OfferInt_ScrollPanel.AutoScroll = true;
            this.HR_OfferInt_ScrollPanel.BackColor = System.Drawing.Color.Gainsboro;
            this.HR_OfferInt_ScrollPanel.Controls.Add(this.HR_OfferInt_PanelMain);
            this.HR_OfferInt_ScrollPanel.Location = new System.Drawing.Point(215, 0);
            this.HR_OfferInt_ScrollPanel.Name = "HR_OfferInt_ScrollPanel";
            this.HR_OfferInt_ScrollPanel.Size = new System.Drawing.Size(645, 527);
            this.HR_OfferInt_ScrollPanel.TabIndex = 3;
            // 
            // HRForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(861, 520);
            this.Controls.Add(this.HR_Panel_UpdOffer);
            this.Controls.Add(this.HR_OfferInt_ScrollPanel);
            this.Controls.Add(this.HR_openMenu);
            this.Controls.Add(this.HR_mainMenu);
            this.Name = "HRForm";
            this.Text = "HR_Role";
            this.HR_mainMenu.ResumeLayout(false);
            this.HR_panel_buttons.ResumeLayout(false);
            this.HR_OfferInt_PanelMain.ResumeLayout(false);
            this.HR_OfferInt_PanelMain.PerformLayout();
            this.HR_Panel_UpdOffer.ResumeLayout(false);
            this.HR_Panel_UpdOffer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HR_UpdOffer_dgvJobID)).EndInit();
            this.HR_OfferInt_ScrollPanel.ResumeLayout(false);
            this.HR_OfferInt_ScrollPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HR_mainMenu;
        private System.Windows.Forms.Button HR_closeMenu;
        private System.Windows.Forms.Button HR_openMenu;
        private System.Windows.Forms.Button HR_btnOfferInt;
        private System.Windows.Forms.Panel HR_OfferInt_PanelMain;
        private System.Windows.Forms.Button HR_ReviewApp_btnReview;
        private System.Windows.Forms.Button HR_UpdOffer_btnUpd;
        private System.Windows.Forms.Button HR_Schedule_btnSchedule;
        private System.Windows.Forms.Panel HR_panel_buttons;
        private System.Windows.Forms.MonthCalendar HR_OfferInt_CalendarStart;
        private System.Windows.Forms.Label HR_OfferInt_lblStartDate;
        private System.Windows.Forms.TextBox HR_OfferInt_Qualification;
        private System.Windows.Forms.Label HR_OfferInt_Quali;
        private System.Windows.Forms.TextBox HR_OfferInt_txtMaxSalary;
        private System.Windows.Forms.Label HR_OfferInt_lblMaxSal;
        private System.Windows.Forms.TextBox HR_OfferInt_txtStartSalary;
        private System.Windows.Forms.Label HR_OfferInt_lblStartSal;
        private System.Windows.Forms.Button HR_OfferInt_btnCancelAddJob;
        private System.Windows.Forms.TextBox HR_OfferInt_AddRoleTextBox;
        private System.Windows.Forms.Button HR_OfferInt_btnAddJob;
        private System.Windows.Forms.ComboBox HR_OfferInt_JobRoleBox;
        private System.Windows.Forms.Label HR_OfferInt_lblJobRole;
        private System.Windows.Forms.Panel HR_OfferInt_ScrollPanel;
        private System.Windows.Forms.Label HR_OfferInt_lblEndDate;
        private System.Windows.Forms.Button HR_OfferInt_btnSaveInt;
        private System.Windows.Forms.Label HR_OfferInt_lblDuration;
        private System.Windows.Forms.TextBox HR_OfferInt_txtDuration;
        private System.Windows.Forms.Label HR_OfferInt_lblTask;
        private System.Windows.Forms.RichTextBox HR_OfferInt_rtbJobTask;
        private System.Windows.Forms.Panel HR_Panel_UpdOffer;
        private System.Windows.Forms.Label HR_UpdOffer_lblMain;
        private System.Windows.Forms.Label HR_UpdOffer_lblJobOffers;
        private System.Windows.Forms.RichTextBox HR_UpdOffer_rtbConfirmUpdate;
        private System.Windows.Forms.Label HR_UpdOffer_lblTest;
        private System.Windows.Forms.DataGridView HR_UpdOffer_dgvJobID;
        private System.Windows.Forms.Label HR_OfferInt_lblMain;
        private System.Windows.Forms.Button HR_UpdOffer_UpdateChanges;
    }
}