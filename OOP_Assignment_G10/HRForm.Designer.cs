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
            this.HR_closeMenu = new System.Windows.Forms.Button();
            this.HR_openMenu = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.HR_JobRoleBox = new System.Windows.Forms.ComboBox();
            this.button4 = new System.Windows.Forms.Button();
            this.HR_AddRoleTextBox = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.HR_mainMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // HR_mainMenu
            // 
            this.HR_mainMenu.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.HR_mainMenu.Controls.Add(this.button3);
            this.HR_mainMenu.Controls.Add(this.button2);
            this.HR_mainMenu.Controls.Add(this.button1);
            this.HR_mainMenu.Controls.Add(this.HR_closeMenu);
            this.HR_mainMenu.Location = new System.Drawing.Point(-2, -2);
            this.HR_mainMenu.Name = "HR_mainMenu";
            this.HR_mainMenu.Size = new System.Drawing.Size(200, 527);
            this.HR_mainMenu.TabIndex = 0;
            this.HR_mainMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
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
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(35, 150);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 44);
            this.button1.TabIndex = 1;
            this.button1.Text = "Offer Internship";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(35, 200);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(128, 44);
            this.button2.TabIndex = 2;
            this.button2.Text = "Offer Internship";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(35, 250);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(128, 44);
            this.button3.TabIndex = 3;
            this.button3.Text = "Offer Internship";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.HR_AddRoleTextBox);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.HR_JobRoleBox);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(204, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(661, 524);
            this.panel1.TabIndex = 2;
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
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button4.Location = new System.Drawing.Point(425, 115);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(30, 28);
            this.button4.TabIndex = 2;
            this.button4.Text = "+";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // HR_AddRoleTextBox
            // 
            this.HR_AddRoleTextBox.Location = new System.Drawing.Point(277, 115);
            this.HR_AddRoleTextBox.Name = "HR_AddRoleTextBox";
            this.HR_AddRoleTextBox.Size = new System.Drawing.Size(141, 26);
            this.HR_AddRoleTextBox.TabIndex = 3;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(261, 168);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 4;
            this.button5.Text = "Add";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(360, 168);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(75, 23);
            this.button6.TabIndex = 5;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // HR_Role
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 526);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.HR_openMenu);
            this.Controls.Add(this.HR_mainMenu);
            this.Name = "HR_Role";
            this.Text = "HR_Role";
            this.HR_mainMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HR_mainMenu;
        private System.Windows.Forms.Button HR_closeMenu;
        private System.Windows.Forms.Button HR_openMenu;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox HR_JobRoleBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TextBox HR_AddRoleTextBox;
    }
}