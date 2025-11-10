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
            this.sp_studentList = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.Panel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rtb1 = new System.Windows.Forms.RichTextBox();
            this.circularProgressBar1 = new CircularProgressBar();
            this.circularBtn2 = new CircularButton();
            this.circularBtn1 = new CircularButton();
            this.rtb2 = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.sp_studentList)).BeginInit();
            this.Panel1.SuspendLayout();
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
            // sp_studentList
            // 
            this.sp_studentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sp_studentList.Location = new System.Drawing.Point(574, 544);
            this.sp_studentList.Name = "sp_studentList";
            this.sp_studentList.RowHeadersWidth = 51;
            this.sp_studentList.RowTemplate.Height = 24;
            this.sp_studentList.Size = new System.Drawing.Size(97, 87);
            this.sp_studentList.TabIndex = 15;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(368, 381);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(127, 24);
            this.comboBox1.TabIndex = 17;
            // 
            // Panel1
            // 
            this.Panel1.Controls.Add(this.sp_btnListStudent);
            this.Panel1.Location = new System.Drawing.Point(308, 421);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(295, 95);
            this.Panel1.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(581, 389);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 16);
            this.label1.TabIndex = 18;
            this.label1.Text = "Intership Time Total ( Start - End) ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 16);
            this.label2.TabIndex = 20;
            this.label2.Text = "Duration and Status:";
            // 
            // rtb1
            // 
            this.rtb1.Location = new System.Drawing.Point(28, 78);
            this.rtb1.Name = "rtb1";
            this.rtb1.Size = new System.Drawing.Size(238, 180);
            this.rtb1.TabIndex = 21;
            this.rtb1.Text = "";
            // 
            // circularProgressBar1
            // 
            this.circularProgressBar1.AmberThreshold = 60;
            this.circularProgressBar1.AnimationInterval = 15;
            this.circularProgressBar1.AnimationStep = 1;
            this.circularProgressBar1.AutoColor = true;
            this.circularProgressBar1.Location = new System.Drawing.Point(558, 78);
            this.circularProgressBar1.Name = "circularProgressBar1";
            this.circularProgressBar1.ProgressColor = System.Drawing.Color.MediumSeaGreen;
            this.circularProgressBar1.RedThreshold = 85;
            this.circularProgressBar1.Size = new System.Drawing.Size(211, 111);
            this.circularProgressBar1.StartAngle = -90;
            this.circularProgressBar1.TabIndex = 23;
            this.circularProgressBar1.Text = "circularProgressBar1";
            this.circularProgressBar1.TextColor = System.Drawing.Color.Black;
            this.circularProgressBar1.Thickness = 10;
            this.circularProgressBar1.TrackColor = System.Drawing.Color.Gainsboro;
            this.circularProgressBar1.Value = 0;
            this.circularProgressBar1.Click += new System.EventHandler(this.circularProgressBar1_Click);
            // 
            // circularBtn2
            // 
            this.circularBtn2.BorderColor = System.Drawing.Color.Black;
            this.circularBtn2.BorderThickness = 2;
            this.circularBtn2.FlatAppearance.BorderSize = 0;
            this.circularBtn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.circularBtn2.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.circularBtn2.Location = new System.Drawing.Point(70, 294);
            this.circularBtn2.Name = "circularBtn2";
            this.circularBtn2.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.circularBtn2.Size = new System.Drawing.Size(145, 97);
            this.circularBtn2.TabIndex = 22;
            this.circularBtn2.Text = "&G";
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
            this.circularBtn1.Location = new System.Drawing.Point(613, 220);
            this.circularBtn1.Name = "circularBtn1";
            this.circularBtn1.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.circularBtn1.Size = new System.Drawing.Size(171, 135);
            this.circularBtn1.TabIndex = 16;
            this.circularBtn1.Text = "&K , for Circular_btn_progress";
            this.circularBtn1.UseVisualStyleBackColor = true;
            this.circularBtn1.Click += new System.EventHandler(this.circularBtn1_Click);
            // 
            // rtb2
            // 
            this.rtb2.Location = new System.Drawing.Point(272, 78);
            this.rtb2.Name = "rtb2";
            this.rtb2.Size = new System.Drawing.Size(238, 180);
            this.rtb2.TabIndex = 24;
            this.rtb2.Text = "";
            // 
            // SupervisorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(952, 719);
            this.Controls.Add(this.rtb2);
            this.Controls.Add(this.circularProgressBar1);
            this.Controls.Add(this.circularBtn2);
            this.Controls.Add(this.rtb1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.circularBtn1);
            this.Controls.Add(this.sp_studentList);
            this.Name = "SupervisorForm";
            this.Text = "Supervisor";
            this.Load += new System.EventHandler(this.SupervisorForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sp_studentList)).EndInit();
            this.Panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button sp_btnListStudent;
        private System.Windows.Forms.DataGridView sp_studentList;
        private CircularButton circularBtn1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.FlowLayoutPanel Panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox rtb1;
        private CircularButton circularBtn2;
        private CircularProgressBar circularProgressBar1;
        private System.Windows.Forms.RichTextBox rtb2;
    }
}