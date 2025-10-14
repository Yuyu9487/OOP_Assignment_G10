namespace OOP_Assignment_G10
{
    partial class HomeForm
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
            this.home_txtPassword_l = new System.Windows.Forms.TextBox();
            this.home_lblPassword_l = new System.Windows.Forms.Label();
            this.home_lblName_l = new System.Windows.Forms.Label();
            this.home_txtName_l = new System.Windows.Forms.TextBox();
            this.home_btnLogin = new System.Windows.Forms.Button();
            this.home_panelLogin = new System.Windows.Forms.Panel();
            this.home_btnToRegister = new System.Windows.Forms.Button();
            this.home_panelRegister = new System.Windows.Forms.Panel();
            this.btnToLogin = new System.Windows.Forms.Button();
            this.home_cboRole = new System.Windows.Forms.ComboBox();
            this.home_lblRole = new System.Windows.Forms.Label();
            this.home_lblPassword_r = new System.Windows.Forms.Label();
            this.home_btnRegister = new System.Windows.Forms.Button();
            this.home_txtPassword_r = new System.Windows.Forms.TextBox();
            this.home_lblName_r = new System.Windows.Forms.Label();
            this.home_txtName_r = new System.Windows.Forms.TextBox();
            this.home_panelLogin.SuspendLayout();
            this.home_panelRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // home_txtPassword_l
            // 
            this.home_txtPassword_l.Location = new System.Drawing.Point(95, 39);
            this.home_txtPassword_l.Name = "home_txtPassword_l";
            this.home_txtPassword_l.Size = new System.Drawing.Size(154, 22);
            this.home_txtPassword_l.TabIndex = 0;
            // 
            // home_lblPassword_l
            // 
            this.home_lblPassword_l.AutoSize = true;
            this.home_lblPassword_l.Location = new System.Drawing.Point(15, 41);
            this.home_lblPassword_l.Name = "home_lblPassword_l";
            this.home_lblPassword_l.Size = new System.Drawing.Size(73, 16);
            this.home_lblPassword_l.TabIndex = 1;
            this.home_lblPassword_l.Text = "Password :";
            // 
            // home_lblName_l
            // 
            this.home_lblName_l.AutoSize = true;
            this.home_lblName_l.Location = new System.Drawing.Point(15, 15);
            this.home_lblName_l.Name = "home_lblName_l";
            this.home_lblName_l.Size = new System.Drawing.Size(50, 16);
            this.home_lblName_l.TabIndex = 3;
            this.home_lblName_l.Text = "Name :";
            // 
            // home_txtName_l
            // 
            this.home_txtName_l.Location = new System.Drawing.Point(95, 12);
            this.home_txtName_l.Margin = new System.Windows.Forms.Padding(2);
            this.home_txtName_l.Name = "home_txtName_l";
            this.home_txtName_l.Size = new System.Drawing.Size(154, 22);
            this.home_txtName_l.TabIndex = 2;
            // 
            // home_btnLogin
            // 
            this.home_btnLogin.Location = new System.Drawing.Point(110, 66);
            this.home_btnLogin.Margin = new System.Windows.Forms.Padding(2);
            this.home_btnLogin.Name = "home_btnLogin";
            this.home_btnLogin.Size = new System.Drawing.Size(105, 25);
            this.home_btnLogin.TabIndex = 4;
            this.home_btnLogin.Text = "Login";
            this.home_btnLogin.UseVisualStyleBackColor = true;
            this.home_btnLogin.Click += new System.EventHandler(this.home_btnLogin_Click);
            // 
            // home_panelLogin
            // 
            this.home_panelLogin.BackColor = System.Drawing.Color.White;
            this.home_panelLogin.Controls.Add(this.home_btnToRegister);
            this.home_panelLogin.Controls.Add(this.home_lblPassword_l);
            this.home_panelLogin.Controls.Add(this.home_btnLogin);
            this.home_panelLogin.Controls.Add(this.home_txtPassword_l);
            this.home_panelLogin.Controls.Add(this.home_lblName_l);
            this.home_panelLogin.Controls.Add(this.home_txtName_l);
            this.home_panelLogin.Location = new System.Drawing.Point(8, 8);
            this.home_panelLogin.Margin = new System.Windows.Forms.Padding(2);
            this.home_panelLogin.Name = "home_panelLogin";
            this.home_panelLogin.Size = new System.Drawing.Size(261, 147);
            this.home_panelLogin.TabIndex = 5;
            // 
            // home_btnToRegister
            // 
            this.home_btnToRegister.Location = new System.Drawing.Point(110, 95);
            this.home_btnToRegister.Margin = new System.Windows.Forms.Padding(2);
            this.home_btnToRegister.Name = "home_btnToRegister";
            this.home_btnToRegister.Size = new System.Drawing.Size(105, 25);
            this.home_btnToRegister.TabIndex = 5;
            this.home_btnToRegister.Text = "Register";
            this.home_btnToRegister.UseVisualStyleBackColor = true;
            this.home_btnToRegister.Click += new System.EventHandler(this.btnToRegister_Click);
            // 
            // home_panelRegister
            // 
            this.home_panelRegister.BackColor = System.Drawing.Color.White;
            this.home_panelRegister.Controls.Add(this.btnToLogin);
            this.home_panelRegister.Controls.Add(this.home_cboRole);
            this.home_panelRegister.Controls.Add(this.home_lblRole);
            this.home_panelRegister.Controls.Add(this.home_lblPassword_r);
            this.home_panelRegister.Controls.Add(this.home_btnRegister);
            this.home_panelRegister.Controls.Add(this.home_txtPassword_r);
            this.home_panelRegister.Controls.Add(this.home_lblName_r);
            this.home_panelRegister.Controls.Add(this.home_txtName_r);
            this.home_panelRegister.Location = new System.Drawing.Point(273, 11);
            this.home_panelRegister.Margin = new System.Windows.Forms.Padding(2);
            this.home_panelRegister.Name = "home_panelRegister";
            this.home_panelRegister.Size = new System.Drawing.Size(249, 163);
            this.home_panelRegister.TabIndex = 6;
            this.home_panelRegister.Visible = false;
            // 
            // btnToLogin
            // 
            this.btnToLogin.Location = new System.Drawing.Point(102, 132);
            this.btnToLogin.Margin = new System.Windows.Forms.Padding(2);
            this.btnToLogin.Name = "btnToLogin";
            this.btnToLogin.Size = new System.Drawing.Size(126, 25);
            this.btnToLogin.TabIndex = 6;
            this.btnToLogin.Text = "Login";
            this.btnToLogin.UseVisualStyleBackColor = true;
            this.btnToLogin.Click += new System.EventHandler(this.btnToLogin_Click);
            // 
            // home_cboRole
            // 
            this.home_cboRole.FormattingEnabled = true;
            this.home_cboRole.Location = new System.Drawing.Point(103, 71);
            this.home_cboRole.Margin = new System.Windows.Forms.Padding(2);
            this.home_cboRole.Name = "home_cboRole";
            this.home_cboRole.Size = new System.Drawing.Size(125, 24);
            this.home_cboRole.TabIndex = 6;
            // 
            // home_lblRole
            // 
            this.home_lblRole.AutoSize = true;
            this.home_lblRole.Location = new System.Drawing.Point(12, 74);
            this.home_lblRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.home_lblRole.Name = "home_lblRole";
            this.home_lblRole.Size = new System.Drawing.Size(42, 16);
            this.home_lblRole.TabIndex = 5;
            this.home_lblRole.Text = "Role :";
            // 
            // home_lblPassword_r
            // 
            this.home_lblPassword_r.AutoSize = true;
            this.home_lblPassword_r.Location = new System.Drawing.Point(12, 41);
            this.home_lblPassword_r.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.home_lblPassword_r.Name = "home_lblPassword_r";
            this.home_lblPassword_r.Size = new System.Drawing.Size(73, 16);
            this.home_lblPassword_r.TabIndex = 1;
            this.home_lblPassword_r.Text = "Password :";
            // 
            // home_btnRegister
            // 
            this.home_btnRegister.Location = new System.Drawing.Point(103, 99);
            this.home_btnRegister.Margin = new System.Windows.Forms.Padding(2);
            this.home_btnRegister.Name = "home_btnRegister";
            this.home_btnRegister.Size = new System.Drawing.Size(125, 29);
            this.home_btnRegister.TabIndex = 4;
            this.home_btnRegister.Text = "Register";
            this.home_btnRegister.UseVisualStyleBackColor = true;
            this.home_btnRegister.Click += new System.EventHandler(this.home_btnRegister_Click);
            // 
            // home_txtPassword_r
            // 
            this.home_txtPassword_r.Location = new System.Drawing.Point(103, 38);
            this.home_txtPassword_r.Margin = new System.Windows.Forms.Padding(2);
            this.home_txtPassword_r.Name = "home_txtPassword_r";
            this.home_txtPassword_r.Size = new System.Drawing.Size(125, 22);
            this.home_txtPassword_r.TabIndex = 0;
            // 
            // home_lblName_r
            // 
            this.home_lblName_r.AutoSize = true;
            this.home_lblName_r.Location = new System.Drawing.Point(12, 9);
            this.home_lblName_r.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.home_lblName_r.Name = "home_lblName_r";
            this.home_lblName_r.Size = new System.Drawing.Size(50, 16);
            this.home_lblName_r.TabIndex = 3;
            this.home_lblName_r.Text = "Name :";
            // 
            // home_txtName_r
            // 
            this.home_txtName_r.Location = new System.Drawing.Point(103, 9);
            this.home_txtName_r.Margin = new System.Windows.Forms.Padding(2);
            this.home_txtName_r.Name = "home_txtName_r";
            this.home_txtName_r.Size = new System.Drawing.Size(125, 22);
            this.home_txtName_r.TabIndex = 2;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(533, 288);
            this.Controls.Add(this.home_panelRegister);
            this.Controls.Add(this.home_panelLogin);
            this.Name = "HomeForm";
            this.Text = "Login";
            this.home_panelLogin.ResumeLayout(false);
            this.home_panelLogin.PerformLayout();
            this.home_panelRegister.ResumeLayout(false);
            this.home_panelRegister.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox home_txtPassword_l;
        private System.Windows.Forms.Label home_lblPassword_l;
        private System.Windows.Forms.Label home_lblName_l;
        private System.Windows.Forms.TextBox home_txtName_l;
        private System.Windows.Forms.Button home_btnLogin;
        private System.Windows.Forms.Panel home_panelLogin;
        private System.Windows.Forms.Panel home_panelRegister;
        private System.Windows.Forms.Label home_lblRole;
        private System.Windows.Forms.Label home_lblPassword_r;
        private System.Windows.Forms.Button home_btnRegister;
        private System.Windows.Forms.TextBox home_txtPassword_r;
        private System.Windows.Forms.Label home_lblName_r;
        private System.Windows.Forms.TextBox home_txtName_r;
        private System.Windows.Forms.ComboBox home_cboRole;
        private System.Windows.Forms.Button home_btnToRegister;
        private System.Windows.Forms.Button btnToLogin;
    }
}

