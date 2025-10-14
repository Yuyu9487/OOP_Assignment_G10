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
            this.stu_panel_menu = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.stu_btn_hideMenu = new System.Windows.Forms.Button();
            this.stu_btn_showMenu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.stu_btn_profile = new System.Windows.Forms.Button();
            this.stu_btn_internMain = new System.Windows.Forms.Button();
            this.stu_btn_Log = new System.Windows.Forms.Button();
            this.stu_btn_exit = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.stu_btn_internshipApply = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.stu_panel_menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // stu_panel_menu
            // 
            this.stu_panel_menu.BackColor = System.Drawing.Color.DarkGray;
            this.stu_panel_menu.Controls.Add(this.panel1);
            this.stu_panel_menu.Controls.Add(this.pictureBox1);
            this.stu_panel_menu.Controls.Add(this.stu_btn_hideMenu);
            this.stu_panel_menu.Location = new System.Drawing.Point(0, -4);
            this.stu_panel_menu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.stu_panel_menu.Name = "stu_panel_menu";
            this.stu_panel_menu.Size = new System.Drawing.Size(250, 728);
            this.stu_panel_menu.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(50, 50);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.stu_btn_exit);
            this.panel1.Controls.Add(this.stu_btn_Log);
            this.panel1.Controls.Add(this.stu_btn_internMain);
            this.panel1.Controls.Add(this.stu_btn_profile);
            this.panel1.Location = new System.Drawing.Point(25, 242);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 440);
            this.panel1.TabIndex = 3;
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
            // stu_btn_internMain
            // 
            this.stu_btn_internMain.Location = new System.Drawing.Point(25, 71);
            this.stu_btn_internMain.Name = "stu_btn_internMain";
            this.stu_btn_internMain.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internMain.TabIndex = 1;
            this.stu_btn_internMain.Text = "Internship";
            this.stu_btn_internMain.UseVisualStyleBackColor = true;
            // 
            // stu_btn_Log
            // 
            this.stu_btn_Log.Location = new System.Drawing.Point(25, 127);
            this.stu_btn_Log.Name = "stu_btn_Log";
            this.stu_btn_Log.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_Log.TabIndex = 2;
            this.stu_btn_Log.Text = "Logbook";
            this.stu_btn_Log.UseVisualStyleBackColor = true;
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkGray;
            this.panel2.Controls.Add(this.button4);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.stu_btn_internshipApply);
            this.panel2.Location = new System.Drawing.Point(200, 309);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 250);
            this.panel2.TabIndex = 4;
            // 
            // stu_btn_internshipApply
            // 
            this.stu_btn_internshipApply.Location = new System.Drawing.Point(25, 15);
            this.stu_btn_internshipApply.Name = "stu_btn_internshipApply";
            this.stu_btn_internshipApply.Size = new System.Drawing.Size(150, 50);
            this.stu_btn_internshipApply.TabIndex = 4;
            this.stu_btn_internshipApply.Text = "Apply";
            this.stu_btn_internshipApply.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(25, 71);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(150, 50);
            this.button2.TabIndex = 5;
            this.button2.Text = "Aplication";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(25, 183);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(150, 50);
            this.button3.TabIndex = 6;
            this.button3.Text = "Schedule";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(25, 127);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(150, 50);
            this.button4.TabIndex = 7;
            this.button4.Text = "Details";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.stu_panel_menu);
            this.Controls.Add(this.stu_btn_showMenu);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "StudentForm";
            this.Text = "StudentForm";
            this.stu_panel_menu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel stu_panel_menu;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button stu_btn_hideMenu;
        private System.Windows.Forms.Button stu_btn_showMenu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button stu_btn_Log;
        private System.Windows.Forms.Button stu_btn_internMain;
        private System.Windows.Forms.Button stu_btn_profile;
        private System.Windows.Forms.Button stu_btn_exit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button stu_btn_internshipApply;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
    }
}