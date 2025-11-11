namespace OOP_Assignment_G10
{
    partial class SupervisorForm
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
            this.sp_btnListStudent = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.Panel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.rtb2 = new System.Windows.Forms.RichTextBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.rtb1 = new System.Windows.Forms.RichTextBox();
            this.status = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SPV_stu = new System.Windows.Forms.ComboBox();
            this.SPV_job = new System.Windows.Forms.ComboBox();
            this.richTextBox3 = new System.Windows.Forms.RichTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.richTextBox4 = new System.Windows.Forms.RichTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.richTextBox5 = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.linkButton1 = new LinkButton();
            this.cpb1 = new CircularProgressBar();
            this.circularBtn2 = new CircularButton();
            this.circularBtn1 = new CircularButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // sp_btnListStudent
            // 
            this.sp_btnListStudent.Location = new System.Drawing.Point(3, 3);
            this.sp_btnListStudent.Name = "sp_btnListStudent";
            this.sp_btnListStudent.Size = new System.Drawing.Size(257, 55);
            this.sp_btnListStudent.TabIndex = 11;
            this.sp_btnListStudent.Text = "Monitor Stu intership ( Duration & Status( ";
            this.sp_btnListStudent.UseCompatibleTextRendering = true;
            this.sp_btnListStudent.UseVisualStyleBackColor = true;
            this.sp_btnListStudent.Click += new System.EventHandler(this.sp_btnListStudent_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(60, 463);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(127, 24);
            this.comboBox1.TabIndex = 17;
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.sp_btnListStudent);
            this.Panel1.Location = new System.Drawing.Point(0, 503);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(295, 95);
            this.Panel1.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(273, 471);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 16);
            this.label1.TabIndex = 18;
            this.label1.Text = "Intership Time Total ( Start - End) ";
            // 
            // rtb2
            // 
            this.rtb2.Location = new System.Drawing.Point(276, 12);
            this.rtb2.Name = "rtb2";
            this.rtb2.Size = new System.Drawing.Size(238, 180);
            this.rtb2.TabIndex = 24;
            this.rtb2.Text = "";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(276, 206);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(238, 180);
            this.richTextBox1.TabIndex = 25;
            this.richTextBox1.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 20;
            this.label2.Text = "Application ID";
            // 
            // rtb1
            // 
            this.rtb1.Location = new System.Drawing.Point(13, 240);
            this.rtb1.Name = "rtb1";
            this.rtb1.Size = new System.Drawing.Size(329, 79);
            this.rtb1.TabIndex = 21;
            this.rtb1.Text = "";
            // 
            // status
            // 
            this.status.Location = new System.Drawing.Point(13, 96);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(235, 60);
            this.status.TabIndex = 27;
            this.status.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(104, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 28;
            this.label3.Text = "Status:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 29;
            this.label4.Text = "Student ID ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(125, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 16);
            this.label5.TabIndex = 31;
            this.label5.Text = "Job ID";
            // 
            // SPV_stu
            // 
            this.SPV_stu.FormattingEnabled = true;
            this.SPV_stu.Items.AddRange(new object[] {
            "1",
            "4",
            "5"});
            this.SPV_stu.Location = new System.Drawing.Point(13, 53);
            this.SPV_stu.Name = "SPV_stu";
            this.SPV_stu.Size = new System.Drawing.Size(81, 24);
            this.SPV_stu.TabIndex = 33;
            this.SPV_stu.SelectedIndexChanged += new System.EventHandler(this.SPV_stu_SelectedIndexChanged);
            // 
            // SPV_job
            // 
            this.SPV_job.FormattingEnabled = true;
            this.SPV_job.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.SPV_job.Location = new System.Drawing.Point(107, 53);
            this.SPV_job.Name = "SPV_job";
            this.SPV_job.Size = new System.Drawing.Size(81, 24);
            this.SPV_job.TabIndex = 34;
            // 
            // richTextBox3
            // 
            this.richTextBox3.Location = new System.Drawing.Point(16, 188);
            this.richTextBox3.Name = "richTextBox3";
            this.richTextBox3.Size = new System.Drawing.Size(81, 27);
            this.richTextBox3.TabIndex = 36;
            this.richTextBox3.Text = "";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 169);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 16);
            this.label6.TabIndex = 35;
            this.label6.Text = "Satrt Date:";
            // 
            // richTextBox4
            // 
            this.richTextBox4.Location = new System.Drawing.Point(206, 188);
            this.richTextBox4.Name = "richTextBox4";
            this.richTextBox4.Size = new System.Drawing.Size(81, 27);
            this.richTextBox4.TabIndex = 38;
            this.richTextBox4.Text = "";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(215, 169);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 16);
            this.label7.TabIndex = 37;
            this.label7.Text = "End Date:";
            // 
            // richTextBox5
            // 
            this.richTextBox5.Location = new System.Drawing.Point(103, 188);
            this.richTextBox5.Name = "richTextBox5";
            this.richTextBox5.Size = new System.Drawing.Size(97, 27);
            this.richTextBox5.TabIndex = 39;
            this.richTextBox5.Text = "";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(103, 169);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 16);
            this.label8.TabIndex = 40;
            this.label8.Text = "Duraition(Days): ";
            // 
            // linkButton1
            // 
            this.linkButton1.BackColor = System.Drawing.Color.Transparent;
            this.linkButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkButton1.FlatAppearance.BorderSize = 0;
            this.linkButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.linkButton1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.linkButton1.HoverColor = System.Drawing.Color.RoyalBlue;
            this.linkButton1.Location = new System.Drawing.Point(194, 53);
            this.linkButton1.Name = "linkButton1";
            this.linkButton1.Size = new System.Drawing.Size(185, 23);
            this.linkButton1.TabIndex = 43;
            this.linkButton1.Text = "Press Me for Evaluation";
            this.linkButton1.UnderlineOnHover = true;
            this.linkButton1.UseVisualStyleBackColor = false;
            this.linkButton1.Click += new System.EventHandler(this.linkButton1_Click);
            // 
            // cpb1
            // 
            this.cpb1.AmberThreshold = 60;
            this.cpb1.AnimationInterval = 15;
            this.cpb1.AnimationStep = 1;
            this.cpb1.AutoColor = true;
            this.cpb1.Location = new System.Drawing.Point(378, 221);
            this.cpb1.Name = "cpb1";
            this.cpb1.ProgressColor = System.Drawing.Color.MediumSeaGreen;
            this.cpb1.RedThreshold = 85;
            this.cpb1.Size = new System.Drawing.Size(130, 115);
            this.cpb1.StartAngle = -90;
            this.cpb1.TabIndex = 41;
            this.cpb1.Text = "circularProgressBar1";
            this.cpb1.TextColor = System.Drawing.Color.Black;
            this.cpb1.Thickness = 10;
            this.cpb1.TrackColor = System.Drawing.Color.Gainsboro;
            this.cpb1.Value = 0;
            this.cpb1.Visible = false;
            // 
            // circularBtn2
            // 
            this.circularBtn2.BorderColor = System.Drawing.Color.Black;
            this.circularBtn2.BorderThickness = 2;
            this.circularBtn2.FlatAppearance.BorderSize = 0;
            this.circularBtn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.circularBtn2.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.circularBtn2.Location = new System.Drawing.Point(170, 544);
            this.circularBtn2.Name = "circularBtn2";
            this.circularBtn2.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.circularBtn2.Size = new System.Drawing.Size(84, 58);
            this.circularBtn2.TabIndex = 22;
            this.circularBtn2.Text = "Search";
            this.circularBtn2.UseVisualStyleBackColor = true;
            this.circularBtn2.Click += new System.EventHandler(this.circularBtn2_Click);
            // 
            // circularBtn1
            // 
            this.circularBtn1.BorderColor = System.Drawing.Color.Black;
            this.circularBtn1.BorderThickness = 2;
            this.circularBtn1.FlatAppearance.BorderSize = 0;
            this.circularBtn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.circularBtn1.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.circularBtn1.Location = new System.Drawing.Point(127, 386);
            this.circularBtn1.Name = "circularBtn1";
            this.circularBtn1.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.circularBtn1.Size = new System.Drawing.Size(142, 84);
            this.circularBtn1.TabIndex = 16;
            this.circularBtn1.Text = "&K , for Circular_btn_progress";
            this.circularBtn1.UseVisualStyleBackColor = true;
            this.circularBtn1.Click += new System.EventHandler(this.circularBtn1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.status);
            this.panel2.Controls.Add(this.linkButton1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cpb1);
            this.panel2.Controls.Add(this.rtb1);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.richTextBox5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.richTextBox4);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.SPV_stu);
            this.panel2.Controls.Add(this.richTextBox3);
            this.panel2.Controls.Add(this.SPV_job);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Location = new System.Drawing.Point(557, 34);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(545, 371);
            this.panel2.TabIndex = 44;
            // 
            // SupervisorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1519, 648);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.rtb2);
            this.Controls.Add(this.circularBtn2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.circularBtn1);
            this.Name = "SupervisorForm";
            this.Text = "Supervisor";
            this.Load += new System.EventHandler(this.SupervisorForm_Load);
            this.Panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button sp_btnListStudent;
        private CircularButton circularBtn1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.FlowLayoutPanel Panel1;
        private System.Windows.Forms.Label label1;
        private CircularButton circularBtn2;
        private System.Windows.Forms.RichTextBox rtb2;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtb1;
        private System.Windows.Forms.RichTextBox status;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox SPV_stu;
        private System.Windows.Forms.ComboBox SPV_job;
        private System.Windows.Forms.RichTextBox richTextBox3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox richTextBox4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox richTextBox5;
        private System.Windows.Forms.Label label8;
        private CircularProgressBar cpb1;
        private LinkButton linkButton1;
        private System.Windows.Forms.Panel panel2;
    }
}