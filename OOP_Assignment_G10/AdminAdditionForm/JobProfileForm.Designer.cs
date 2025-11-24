namespace OOP_Assignment_G10.AdminAdditionForm
{
    partial class JobProfileForm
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
            this.txtJobID = new System.Windows.Forms.TextBox();
            this.lblJobID = new System.Windows.Forms.Label();
            this.txtJobName = new System.Windows.Forms.TextBox();
            this.lblJobName = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblJobProfile = new System.Windows.Forms.Label();
            this.lblJobQuantification = new System.Windows.Forms.Label();
            this.txtJobSalary = new System.Windows.Forms.TextBox();
            this.lblJobSalary = new System.Windows.Forms.Label();
            this.lblJobTask = new System.Windows.Forms.Label();
            this.txtJobStatus = new System.Windows.Forms.TextBox();
            this.lblJobStatus = new System.Windows.Forms.Label();
            this.rtxJobQuantification = new System.Windows.Forms.RichTextBox();
            this.rtxJobTask = new System.Windows.Forms.RichTextBox();
            this.btnChangeJobStatus = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtJobID
            // 
            this.txtJobID.Location = new System.Drawing.Point(104, 50);
            this.txtJobID.Name = "txtJobID";
            this.txtJobID.ReadOnly = true;
            this.txtJobID.Size = new System.Drawing.Size(241, 22);
            this.txtJobID.TabIndex = 51;
            // 
            // lblJobID
            // 
            this.lblJobID.AutoSize = true;
            this.lblJobID.Location = new System.Drawing.Point(14, 53);
            this.lblJobID.Name = "lblJobID";
            this.lblJobID.Size = new System.Drawing.Size(23, 16);
            this.lblJobID.TabIndex = 50;
            this.lblJobID.Text = "ID:";
            // 
            // txtJobName
            // 
            this.txtJobName.Location = new System.Drawing.Point(104, 79);
            this.txtJobName.Name = "txtJobName";
            this.txtJobName.ReadOnly = true;
            this.txtJobName.Size = new System.Drawing.Size(761, 22);
            this.txtJobName.TabIndex = 49;
            // 
            // lblJobName
            // 
            this.lblJobName.AutoSize = true;
            this.lblJobName.Location = new System.Drawing.Point(14, 82);
            this.lblJobName.Name = "lblJobName";
            this.lblJobName.Size = new System.Drawing.Size(47, 16);
            this.lblJobName.TabIndex = 48;
            this.lblJobName.Text = "Name:";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(781, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(84, 27);
            this.btnClose.TabIndex = 47;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblJobProfile
            // 
            this.lblJobProfile.AutoSize = true;
            this.lblJobProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJobProfile.Location = new System.Drawing.Point(11, 14);
            this.lblJobProfile.Name = "lblJobProfile";
            this.lblJobProfile.Size = new System.Drawing.Size(115, 25);
            this.lblJobProfile.TabIndex = 46;
            this.lblJobProfile.Text = "Job Profile";
            // 
            // lblJobQuantification
            // 
            this.lblJobQuantification.AutoSize = true;
            this.lblJobQuantification.Location = new System.Drawing.Point(14, 110);
            this.lblJobQuantification.Name = "lblJobQuantification";
            this.lblJobQuantification.Size = new System.Drawing.Size(83, 16);
            this.lblJobQuantification.TabIndex = 52;
            this.lblJobQuantification.Text = "Qualification:";
            // 
            // txtJobSalary
            // 
            this.txtJobSalary.Location = new System.Drawing.Point(104, 177);
            this.txtJobSalary.Name = "txtJobSalary";
            this.txtJobSalary.ReadOnly = true;
            this.txtJobSalary.Size = new System.Drawing.Size(761, 22);
            this.txtJobSalary.TabIndex = 55;
            // 
            // lblJobSalary
            // 
            this.lblJobSalary.AutoSize = true;
            this.lblJobSalary.Location = new System.Drawing.Point(14, 180);
            this.lblJobSalary.Name = "lblJobSalary";
            this.lblJobSalary.Size = new System.Drawing.Size(49, 16);
            this.lblJobSalary.TabIndex = 54;
            this.lblJobSalary.Text = "Salary:";
            // 
            // lblJobTask
            // 
            this.lblJobTask.AutoSize = true;
            this.lblJobTask.Location = new System.Drawing.Point(14, 208);
            this.lblJobTask.Name = "lblJobTask";
            this.lblJobTask.Size = new System.Drawing.Size(41, 16);
            this.lblJobTask.TabIndex = 56;
            this.lblJobTask.Text = "Task:";
            // 
            // txtJobStatus
            // 
            this.txtJobStatus.Location = new System.Drawing.Point(104, 390);
            this.txtJobStatus.Name = "txtJobStatus";
            this.txtJobStatus.ReadOnly = true;
            this.txtJobStatus.Size = new System.Drawing.Size(168, 22);
            this.txtJobStatus.TabIndex = 59;
            // 
            // lblJobStatus
            // 
            this.lblJobStatus.AutoSize = true;
            this.lblJobStatus.Location = new System.Drawing.Point(14, 393);
            this.lblJobStatus.Name = "lblJobStatus";
            this.lblJobStatus.Size = new System.Drawing.Size(47, 16);
            this.lblJobStatus.TabIndex = 58;
            this.lblJobStatus.Text = "Status:";
            // 
            // rtxJobQuantification
            // 
            this.rtxJobQuantification.Location = new System.Drawing.Point(104, 107);
            this.rtxJobQuantification.Name = "rtxJobQuantification";
            this.rtxJobQuantification.ReadOnly = true;
            this.rtxJobQuantification.Size = new System.Drawing.Size(761, 64);
            this.rtxJobQuantification.TabIndex = 60;
            this.rtxJobQuantification.Text = "";
            // 
            // rtxJobTask
            // 
            this.rtxJobTask.Location = new System.Drawing.Point(104, 205);
            this.rtxJobTask.Name = "rtxJobTask";
            this.rtxJobTask.ReadOnly = true;
            this.rtxJobTask.Size = new System.Drawing.Size(761, 175);
            this.rtxJobTask.TabIndex = 61;
            this.rtxJobTask.Text = "";
            // 
            // btnChangeJobStatus
            // 
            this.btnChangeJobStatus.Location = new System.Drawing.Point(291, 386);
            this.btnChangeJobStatus.Name = "btnChangeJobStatus";
            this.btnChangeJobStatus.Size = new System.Drawing.Size(125, 30);
            this.btnChangeJobStatus.TabIndex = 62;
            this.btnChangeJobStatus.Text = "Open Job";
            this.btnChangeJobStatus.UseVisualStyleBackColor = true;
            this.btnChangeJobStatus.Click += new System.EventHandler(this.btnChangeJobStatus_Click);
            // 
            // JobProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(877, 428);
            this.Controls.Add(this.btnChangeJobStatus);
            this.Controls.Add(this.rtxJobTask);
            this.Controls.Add(this.rtxJobQuantification);
            this.Controls.Add(this.txtJobStatus);
            this.Controls.Add(this.lblJobStatus);
            this.Controls.Add(this.lblJobTask);
            this.Controls.Add(this.txtJobSalary);
            this.Controls.Add(this.lblJobSalary);
            this.Controls.Add(this.lblJobQuantification);
            this.Controls.Add(this.txtJobID);
            this.Controls.Add(this.lblJobID);
            this.Controls.Add(this.txtJobName);
            this.Controls.Add(this.lblJobName);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblJobProfile);
            this.Name = "JobProfileForm";
            this.Text = "Job Profile";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtJobID;
        private System.Windows.Forms.Label lblJobID;
        private System.Windows.Forms.TextBox txtJobName;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblJobProfile;
        private System.Windows.Forms.Label lblJobQuantification;
        private System.Windows.Forms.TextBox txtJobSalary;
        private System.Windows.Forms.Label lblJobSalary;
        private System.Windows.Forms.Label lblJobTask;
        private System.Windows.Forms.TextBox txtJobStatus;
        private System.Windows.Forms.Label lblJobStatus;
        private System.Windows.Forms.RichTextBox rtxJobQuantification;
        private System.Windows.Forms.RichTextBox rtxJobTask;
        private System.Windows.Forms.Button btnChangeJobStatus;
    }
}