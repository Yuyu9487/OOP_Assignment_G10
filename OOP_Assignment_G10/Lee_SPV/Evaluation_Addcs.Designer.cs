namespace OOP_Assignment_G10.Lee_SPV
{
    partial class Evaluation_Addcs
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
            this.label2 = new System.Windows.Forms.Label();
            this.SPV_studentID = new System.Windows.Forms.TextBox();
            this.SPV_reset = new System.Windows.Forms.Button();
            this.SPV_exit = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.SPV_stuName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.SPV_Save = new System.Windows.Forms.Button();
            this.SPV_Feedback = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SPV_Marks = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(450, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 96;
            this.label2.Text = "StudentID:";
            // 
            // SPV_studentID
            // 
            this.SPV_studentID.Location = new System.Drawing.Point(439, 87);
            this.SPV_studentID.Name = "SPV_studentID";
            this.SPV_studentID.Size = new System.Drawing.Size(121, 22);
            this.SPV_studentID.TabIndex = 95;
            // 
            // SPV_reset
            // 
            this.SPV_reset.Location = new System.Drawing.Point(357, 395);
            this.SPV_reset.Name = "SPV_reset";
            this.SPV_reset.Size = new System.Drawing.Size(100, 30);
            this.SPV_reset.TabIndex = 94;
            this.SPV_reset.Text = "Reset";
            this.SPV_reset.UseVisualStyleBackColor = true;
            // 
            // SPV_exit
            // 
            this.SPV_exit.Location = new System.Drawing.Point(477, 395);
            this.SPV_exit.Name = "SPV_exit";
            this.SPV_exit.Size = new System.Drawing.Size(100, 30);
            this.SPV_exit.TabIndex = 92;
            this.SPV_exit.Text = "Exit x";
            this.SPV_exit.UseVisualStyleBackColor = false;
            this.SPV_exit.Click += new System.EventHandler(this.SPV2_exit_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(312, 68);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 16);
            this.label10.TabIndex = 91;
            this.label10.Text = "Student Name : ";
            // 
            // SPV_stuName
            // 
            this.SPV_stuName.Location = new System.Drawing.Point(303, 87);
            this.SPV_stuName.Name = "SPV_stuName";
            this.SPV_stuName.Size = new System.Drawing.Size(112, 22);
            this.SPV_stuName.TabIndex = 88;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(183, 202);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 16);
            this.label11.TabIndex = 90;
            this.label11.Text = "Feedback : ";
            // 
            // SPV_Save
            // 
            this.SPV_Save.Location = new System.Drawing.Point(231, 395);
            this.SPV_Save.Name = "SPV_Save";
            this.SPV_Save.Size = new System.Drawing.Size(100, 30);
            this.SPV_Save.TabIndex = 89;
            this.SPV_Save.Text = "Add";
            this.SPV_Save.UseVisualStyleBackColor = true;
            this.SPV_Save.Click += new System.EventHandler(this.SPV2_Save_Click);
            // 
            // SPV_Feedback
            // 
            this.SPV_Feedback.Location = new System.Drawing.Point(267, 199);
            this.SPV_Feedback.Name = "SPV_Feedback";
            this.SPV_Feedback.Size = new System.Drawing.Size(359, 79);
            this.SPV_Feedback.TabIndex = 84;
            this.SPV_Feedback.Text = "";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(211, 121);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(50, 16);
            this.label13.TabIndex = 86;
            this.label13.Text = "Marks: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(226, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 29);
            this.label1.TabIndex = 83;
            this.label1.Text = " Evaluation Form";
            // 
            // SPV_Marks
            // 
            this.SPV_Marks.Location = new System.Drawing.Point(267, 115);
            this.SPV_Marks.Name = "SPV_Marks";
            this.SPV_Marks.Size = new System.Drawing.Size(157, 22);
            this.SPV_Marks.TabIndex = 97;
            // 
            // Evaluation_Addcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SPV_Marks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SPV_studentID);
            this.Controls.Add(this.SPV_reset);
            this.Controls.Add(this.SPV_exit);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.SPV_stuName);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.SPV_Save);
            this.Controls.Add(this.SPV_Feedback);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label1);
            this.Name = "Evaluation_Addcs";
            this.Text = "Evaluation_Addcs";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox SPV_studentID;
        private System.Windows.Forms.Button SPV_reset;
        private System.Windows.Forms.Button SPV_exit;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox SPV_stuName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button SPV_Save;
        private System.Windows.Forms.RichTextBox SPV_Feedback;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox SPV_Marks;
    }
}