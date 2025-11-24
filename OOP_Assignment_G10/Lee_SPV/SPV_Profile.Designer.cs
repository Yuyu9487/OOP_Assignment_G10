namespace OOP_Assignment_G10.Lee_SPV
{
    partial class SPV_Profile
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
            this.SPV_name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SPV_gmail = new System.Windows.Forms.TextBox();
            this.SPV_role = new System.Windows.Forms.TextBox();
            this.SPV_id = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.SPV_profile_ps = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // SPV_name
            // 
            this.SPV_name.Location = new System.Drawing.Point(133, 197);
            this.SPV_name.Name = "SPV_name";
            this.SPV_name.Size = new System.Drawing.Size(118, 22);
            this.SPV_name.TabIndex = 0;
            this.SPV_name.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(77, 197);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 314);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "SupervisorID :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 276);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Gmail@ : ";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(77, 236);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Role :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.BackgroundImage = global::OOP_Assignment_G10.Properties.Resources.old_man;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(128, 63);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 105);
            this.button1.TabIndex = 111;
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // SPV_gmail
            // 
            this.SPV_gmail.Location = new System.Drawing.Point(133, 276);
            this.SPV_gmail.Name = "SPV_gmail";
            this.SPV_gmail.Size = new System.Drawing.Size(118, 22);
            this.SPV_gmail.TabIndex = 112;
            // 
            // SPV_role
            // 
            this.SPV_role.Location = new System.Drawing.Point(133, 236);
            this.SPV_role.Name = "SPV_role";
            this.SPV_role.Size = new System.Drawing.Size(118, 22);
            this.SPV_role.TabIndex = 113;
            // 
            // SPV_id
            // 
            this.SPV_id.Location = new System.Drawing.Point(133, 311);
            this.SPV_id.Name = "SPV_id";
            this.SPV_id.Size = new System.Drawing.Size(118, 22);
            this.SPV_id.TabIndex = 114;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(91, 63);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(28, 31);
            this.button2.TabIndex = 115;
            this.button2.Text = "x";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // SPV_profile_ps
            // 
            this.SPV_profile_ps.Location = new System.Drawing.Point(39, 356);
            this.SPV_profile_ps.Name = "SPV_profile_ps";
            this.SPV_profile_ps.Size = new System.Drawing.Size(212, 35);
            this.SPV_profile_ps.TabIndex = 0;
            this.SPV_profile_ps.Text = "Change Password";
            this.SPV_profile_ps.UseVisualStyleBackColor = true;
            this.SPV_profile_ps.Click += new System.EventHandler(this.ChangePassword_Click);
            // 
            // SPV_Profile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(895, 557);
            this.Controls.Add(this.SPV_profile_ps);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.SPV_id);
            this.Controls.Add(this.SPV_role);
            this.Controls.Add(this.SPV_gmail);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SPV_name);
            this.Name = "SPV_Profile";
            this.Text = "SPV_Profile";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox SPV_name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox SPV_gmail;
        private System.Windows.Forms.TextBox SPV_role;
        private System.Windows.Forms.TextBox SPV_id;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button SPV_profile_ps;
    }
}