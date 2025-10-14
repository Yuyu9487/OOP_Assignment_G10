namespace OOP_Assignment_G10
{
    partial class StudentForm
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
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "Week 1",
            "11/7",
            "-General overview briefing about the company and safety briefing."}, -1);
            this.stu_panel_menu = new System.Windows.Forms.Panel();
            this.stu_panel_buttons = new System.Windows.Forms.Panel();
            this.stu_btn_exit = new System.Windows.Forms.Button();
            this.stu_btn_log = new System.Windows.Forms.Button();
            this.stu_btn_internMain = new System.Windows.Forms.Button();
            this.stu_btn_profile = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.stu_btn_hideMenu = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.stu_btn_showMenu = new System.Windows.Forms.Button();
            this.stu_panel_internSub = new System.Windows.Forms.Panel();
            this.stu_btn_internDetail = new System.Windows.Forms.Button();
            this.stu_btn_internSchedule = new System.Windows.Forms.Button();
            this.stu_btn_internStatus = new System.Windows.Forms.Button();
            this.stu_btn_internApply = new System.Windows.Forms.Button();
            this.stu_panel_logMain = new System.Windows.Forms.Panel();
            this.stu_lv_logView = new System.Windows.Forms.ListView();
            this.Week = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Activity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.stu_btn_logAdd = new System.Windows.Forms.Button();
            this.stu_btn_logRemove = new System.Windows.Forms.Button();
            this.stu_panel_menu.SuspendLayout();
            this.stu_panel_buttons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.stu_panel_internSub.SuspendLayout();
            this.stu_panel_logMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // stu_panel_menu
            // 
            this.stu_panel_menu.BackColor = System.Drawing.Color.DarkGray;
            this.stu_panel_menu.Controls.Add(this.stu_panel_buttons);
            this.stu_panel_menu.Controls.Add(this.pictureBox1);
            this.stu_panel_menu.Controls.Add(this.stu_btn_hideMenu);
            this.stu_panel_menu.Location = new System.Drawing.Point(0, -4);
            this.stu_panel_menu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.stu_panel_menu.Name = "stu_panel_menu";
            this.stu_panel_menu.Size = new System.Drawing.Size(250, 728);
            this.stu_panel_menu.TabIndex = 0;
            // 
            // stu_panel_buttons
            // 
            this.stu_panel_buttons.BackColor = System.Drawing.Color.White;
            this.stu_panel_buttons.Controls.Add(this.stu_btn_exit);
            this.stu_panel_buttons.Controls.Add(this.stu_btn_log);
            this.stu_panel_buttons.Controls.Add(this.stu_btn_internMain);
            this.stu_panel_buttons.Controls.Add(this.stu_btn_profile);
            this.stu_panel_buttons.Location = new System.Drawing.Point(25, 242);
            this.stu_panel_buttons.Name = "stu_panel_buttons";
            this.stu_panel_buttons.Size = new System.Drawing.Size(200, 440);
            this.stu_panel_buttons.TabIndex = 3;
            // 
            // stu_btn_exit
            // 
            this.stu_btn_exit.Location = new System.Drawing.Point(25, 374);
            this.stu_btn_exit.Name = "stu_btn_exit";
            this.stu_btn_exit.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_exit.TabIndex = 3;
            this.stu_btn_exit.Text = "Log Out";
            this.stu_btn_exit.UseVisualStyleBackColor = true;
            // 
            // stu_btn_log
            // 
            this.stu_btn_log.Location = new System.Drawing.Point(25, 127);
            this.stu_btn_log.Name = "stu_btn_log";
            this.stu_btn_log.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_log.TabIndex = 2;
            this.stu_btn_log.Text = "Logbook";
            this.stu_btn_log.UseVisualStyleBackColor = true;
            // 
            // stu_btn_internMain
            // 
            this.stu_btn_internMain.Location = new System.Drawing.Point(25, 71);
            this.stu_btn_internMain.Name = "stu_btn_internMain";
            this.stu_btn_internMain.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internMain.TabIndex = 1;
            this.stu_btn_internMain.Text = "Internship";
            this.stu_btn_internMain.UseVisualStyleBackColor = true;
            this.stu_btn_internMain.Click += new System.EventHandler(this.stu_btn_internMain_Click);
            // 
            // stu_btn_profile
            // 
            this.stu_btn_profile.Location = new System.Drawing.Point(25, 15);
            this.stu_btn_profile.Name = "stu_btn_profile";
            this.stu_btn_profile.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_profile.TabIndex = 0;
            this.stu_btn_profile.Text = "Profile";
            this.stu_btn_profile.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(50, 50);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // stu_btn_hideMenu
            // 
            this.stu_btn_hideMenu.Location = new System.Drawing.Point(196, 6);
            this.stu_btn_hideMenu.Name = "stu_btn_hideMenu";
            this.stu_btn_hideMenu.Size = new System.Drawing.Size(50, 50);
            this.stu_btn_hideMenu.TabIndex = 2;
            this.stu_btn_hideMenu.Text = "X";
            this.stu_btn_hideMenu.UseVisualStyleBackColor = true;
            this.stu_btn_hideMenu.Click += new System.EventHandler(this.stu_btn_hideMenu_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(226, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(63, 59);
            this.button1.TabIndex = 1;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // stu_btn_showMenu
            // 
            this.stu_btn_showMenu.Location = new System.Drawing.Point(0, 3);
            this.stu_btn_showMenu.Name = "stu_btn_showMenu";
            this.stu_btn_showMenu.Size = new System.Drawing.Size(100, 50);
            this.stu_btn_showMenu.TabIndex = 3;
            this.stu_btn_showMenu.Text = "Show";
            this.stu_btn_showMenu.UseVisualStyleBackColor = true;
            this.stu_btn_showMenu.Click += new System.EventHandler(this.stu_btn_showMenu_Click);
            // 
            // stu_panel_internSub
            // 
            this.stu_panel_internSub.BackColor = System.Drawing.Color.DarkGray;
            this.stu_panel_internSub.Controls.Add(this.stu_btn_internDetail);
            this.stu_panel_internSub.Controls.Add(this.stu_btn_internSchedule);
            this.stu_panel_internSub.Controls.Add(this.stu_btn_internStatus);
            this.stu_panel_internSub.Controls.Add(this.stu_btn_internApply);
            this.stu_panel_internSub.Location = new System.Drawing.Point(200, 309);
            this.stu_panel_internSub.Name = "stu_panel_internSub";
            this.stu_panel_internSub.Size = new System.Drawing.Size(200, 250);
            this.stu_panel_internSub.TabIndex = 4;
            this.stu_panel_internSub.Visible = false;
            // 
            // stu_btn_internDetail
            // 
            this.stu_btn_internDetail.Location = new System.Drawing.Point(25, 127);
            this.stu_btn_internDetail.Name = "stu_btn_internDetail";
            this.stu_btn_internDetail.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internDetail.TabIndex = 7;
            this.stu_btn_internDetail.Text = "Details";
            this.stu_btn_internDetail.UseVisualStyleBackColor = true;
            // 
            // stu_btn_internSchedule
            // 
            this.stu_btn_internSchedule.Location = new System.Drawing.Point(25, 183);
            this.stu_btn_internSchedule.Name = "stu_btn_internSchedule";
            this.stu_btn_internSchedule.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internSchedule.TabIndex = 6;
            this.stu_btn_internSchedule.Text = "Schedule";
            this.stu_btn_internSchedule.UseVisualStyleBackColor = true;
            // 
            // stu_btn_internStatus
            // 
            this.stu_btn_internStatus.Location = new System.Drawing.Point(25, 71);
            this.stu_btn_internStatus.Name = "stu_btn_internStatus";
            this.stu_btn_internStatus.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internStatus.TabIndex = 5;
            this.stu_btn_internStatus.Text = "Application";
            this.stu_btn_internStatus.UseVisualStyleBackColor = true;
            // 
            // stu_btn_internApply
            // 
            this.stu_btn_internApply.Location = new System.Drawing.Point(25, 15);
            this.stu_btn_internApply.Name = "stu_btn_internApply";
            this.stu_btn_internApply.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internApply.TabIndex = 4;
            this.stu_btn_internApply.Text = "Apply";
            this.stu_btn_internApply.UseVisualStyleBackColor = true;
            // 
            // stu_panel_logMain
            // 
            this.stu_panel_logMain.Controls.Add(this.stu_btn_logRemove);
            this.stu_panel_logMain.Controls.Add(this.stu_btn_logAdd);
            this.stu_panel_logMain.Controls.Add(this.stu_lv_logView);
            this.stu_panel_logMain.Controls.Add(this.label1);
            this.stu_panel_logMain.Location = new System.Drawing.Point(259, 3);
            this.stu_panel_logMain.Name = "stu_panel_logMain";
            this.stu_panel_logMain.Size = new System.Drawing.Size(936, 658);
            this.stu_panel_logMain.TabIndex = 5;
            // 
            // stu_lv_logView
            // 
            this.stu_lv_logView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Week,
            this.Date,
            this.Activity});
            this.stu_lv_logView.HideSelection = false;
            this.stu_lv_logView.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.stu_lv_logView.Location = new System.Drawing.Point(34, 63);
            this.stu_lv_logView.Name = "stu_lv_logView";
            this.stu_lv_logView.Size = new System.Drawing.Size(866, 430);
            this.stu_lv_logView.TabIndex = 1;
            this.stu_lv_logView.UseCompatibleStateImageBehavior = false;
            this.stu_lv_logView.View = System.Windows.Forms.View.Details;
            // 
            // Week
            // 
            this.Week.Text = "Week";
            this.Week.Width = 89;
            // 
            // Date
            // 
            this.Date.Text = "Date";
            this.Date.Width = 114;
            // 
            // Activity
            // 
            this.Activity.Text = "Activity";
            this.Activity.Width = 734;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Logbook";
            // 
            // stu_btn_logAdd
            // 
            this.stu_btn_logAdd.Location = new System.Drawing.Point(564, 499);
            this.stu_btn_logAdd.Name = "stu_btn_logAdd";
            this.stu_btn_logAdd.Size = new System.Drawing.Size(165, 73);
            this.stu_btn_logAdd.TabIndex = 2;
            this.stu_btn_logAdd.Text = "Add";
            this.stu_btn_logAdd.UseVisualStyleBackColor = true;
            // 
            // stu_btn_logRemove
            // 
            this.stu_btn_logRemove.Location = new System.Drawing.Point(735, 499);
            this.stu_btn_logRemove.Name = "stu_btn_logRemove";
            this.stu_btn_logRemove.Size = new System.Drawing.Size(165, 73);
            this.stu_btn_logRemove.TabIndex = 3;
            this.stu_btn_logRemove.Text = "Remove";
            this.stu_btn_logRemove.UseVisualStyleBackColor = true;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.stu_panel_internSub);
            this.Controls.Add(this.stu_panel_menu);
            this.Controls.Add(this.stu_btn_showMenu);
            this.Controls.Add(this.stu_panel_logMain);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "StudentForm";
            this.Text = "StudentForm";
            this.stu_panel_menu.ResumeLayout(false);
            this.stu_panel_buttons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.stu_panel_internSub.ResumeLayout(false);
            this.stu_panel_logMain.ResumeLayout(false);
            this.stu_panel_logMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel stu_panel_menu;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button stu_btn_hideMenu;
        private System.Windows.Forms.Button stu_btn_showMenu;
        private System.Windows.Forms.Panel stu_panel_buttons;
        private System.Windows.Forms.Button stu_btn_log;
        private System.Windows.Forms.Button stu_btn_internMain;
        private System.Windows.Forms.Button stu_btn_profile;
        private System.Windows.Forms.Button stu_btn_exit;
        private System.Windows.Forms.Panel stu_panel_internSub;
        private System.Windows.Forms.Button stu_btn_internApply;
        private System.Windows.Forms.Button stu_btn_internDetail;
        private System.Windows.Forms.Button stu_btn_internSchedule;
        private System.Windows.Forms.Button stu_btn_internStatus;
        private System.Windows.Forms.Panel stu_panel_logMain;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView stu_lv_logView;
        private System.Windows.Forms.ColumnHeader Week;
        private System.Windows.Forms.ColumnHeader Date;
        private System.Windows.Forms.ColumnHeader Activity;
        private System.Windows.Forms.Button stu_btn_logRemove;
        private System.Windows.Forms.Button stu_btn_logAdd;
    }
}