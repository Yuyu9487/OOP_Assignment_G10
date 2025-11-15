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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.home_txtPassword_l = new System.Windows.Forms.TextBox();
            this.home_lblPassword_l = new System.Windows.Forms.Label();
            this.home_lblName_l = new System.Windows.Forms.Label();
            this.home_txtEmail_l = new System.Windows.Forms.TextBox();
            this.home_btnLogin = new System.Windows.Forms.Button();
            this.home_panelLogin = new System.Windows.Forms.Panel();
            this.home_txtPassword_Forget = new System.Windows.Forms.Label();
            this.home_txtPassword_Hide = new System.Windows.Forms.PictureBox();
            this.home_txtPassword_Show = new System.Windows.Forms.PictureBox();
            this.home_btnToRegister = new System.Windows.Forms.Button();
            this.home_panelRegister = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.home_txtContact_r = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.home_txtEmail_r = new System.Windows.Forms.TextBox();
            this.btnToLogin = new System.Windows.Forms.Button();
            this.home_cboRole = new System.Windows.Forms.ComboBox();
            this.home_lblRole = new System.Windows.Forms.Label();
            this.home_lblPassword_r = new System.Windows.Forms.Label();
            this.home_btnRegister = new System.Windows.Forms.Button();
            this.home_txtPassword_r = new System.Windows.Forms.TextBox();
            this.home_lblName_r = new System.Windows.Forms.Label();
            this.home_txtName_r = new System.Windows.Forms.TextBox();
            this.home_panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.home_txtPassword_Hide)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.home_txtPassword_Show)).BeginInit();
            this.home_panelRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // home_txtPassword_l
            // 
            this.home_txtPassword_l.Location = new System.Drawing.Point(143, 61);
            this.home_txtPassword_l.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.home_txtPassword_l.Name = "home_txtPassword_l";
            this.home_txtPassword_l.Size = new System.Drawing.Size(160, 31);
            this.home_txtPassword_l.TabIndex = 0;
            this.home_txtPassword_l.UseSystemPasswordChar = true;
            this.home_txtPassword_l.KeyDown += new System.Windows.Forms.KeyEventHandler(this.home_txtPassword_l_KeyDown);
            // 
            // home_lblPassword_l
            // 
            this.home_lblPassword_l.AutoSize = true;
            this.home_lblPassword_l.Location = new System.Drawing.Point(23, 64);
            this.home_lblPassword_l.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.home_lblPassword_l.Name = "home_lblPassword_l";
            this.home_lblPassword_l.Size = new System.Drawing.Size(118, 25);
            this.home_lblPassword_l.TabIndex = 1;
            this.home_lblPassword_l.Text = "Password :";
            // 
            // home_lblName_l
            // 
            this.home_lblName_l.AutoSize = true;
            this.home_lblName_l.Location = new System.Drawing.Point(23, 24);
            this.home_lblName_l.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.home_lblName_l.Name = "home_lblName_l";
            this.home_lblName_l.Size = new System.Drawing.Size(77, 25);
            this.home_lblName_l.TabIndex = 3;
            this.home_lblName_l.Text = "Email :";
            // 
            // home_txtEmail_l
            // 
            this.home_txtEmail_l.Location = new System.Drawing.Point(143, 19);
            this.home_txtEmail_l.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_txtEmail_l.Name = "home_txtEmail_l";
            this.home_txtEmail_l.Size = new System.Drawing.Size(209, 31);
            this.home_txtEmail_l.TabIndex = 2;
            this.home_txtEmail_l.KeyDown += new System.Windows.Forms.KeyEventHandler(this.home_txtEmail_l_KeyDown);
            // 
            // home_btnLogin
            // 
            this.home_btnLogin.Location = new System.Drawing.Point(28, 194);
            this.home_btnLogin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_btnLogin.Name = "home_btnLogin";
            this.home_btnLogin.Size = new System.Drawing.Size(157, 39);
            this.home_btnLogin.TabIndex = 4;
            this.home_btnLogin.Text = "Login";
            this.home_btnLogin.UseVisualStyleBackColor = true;
            this.home_btnLogin.Click += new System.EventHandler(this.home_btnLogin_Click);
            // 
            // home_panelLogin
            // 
            this.home_panelLogin.BackColor = System.Drawing.Color.White;
            this.home_panelLogin.Controls.Add(this.home_txtPassword_Forget);
            this.home_panelLogin.Controls.Add(this.home_txtPassword_Hide);
            this.home_panelLogin.Controls.Add(this.home_txtPassword_Show);
            this.home_panelLogin.Controls.Add(this.home_btnToRegister);
            this.home_panelLogin.Controls.Add(this.home_lblPassword_l);
            this.home_panelLogin.Controls.Add(this.home_btnLogin);
            this.home_panelLogin.Controls.Add(this.home_txtPassword_l);
            this.home_panelLogin.Controls.Add(this.home_lblName_l);
            this.home_panelLogin.Controls.Add(this.home_txtEmail_l);
            this.home_panelLogin.Location = new System.Drawing.Point(12, 12);
            this.home_panelLogin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_panelLogin.Name = "home_panelLogin";
            this.home_panelLogin.Size = new System.Drawing.Size(371, 420);
            this.home_panelLogin.TabIndex = 5;
            // 
            // home_txtPassword_Forget
            // 
            this.home_txtPassword_Forget.AutoSize = true;
            this.home_txtPassword_Forget.Cursor = System.Windows.Forms.Cursors.Hand;
            this.home_txtPassword_Forget.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.home_txtPassword_Forget.ForeColor = System.Drawing.Color.DodgerBlue;
            this.home_txtPassword_Forget.Location = new System.Drawing.Point(64, 154);
            this.home_txtPassword_Forget.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.home_txtPassword_Forget.Name = "home_txtPassword_Forget";
            this.home_txtPassword_Forget.Size = new System.Drawing.Size(174, 25);
            this.home_txtPassword_Forget.TabIndex = 8;
            this.home_txtPassword_Forget.Text = "Forget Password";
            this.home_txtPassword_Forget.Click += new System.EventHandler(this.home_txtPassword_Forget_Click);
            // 
            // home_txtPassword_Hide
            // 
            this.home_txtPassword_Hide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.home_txtPassword_Hide.Image = ((System.Drawing.Image)(resources.GetObject("home_txtPassword_Hide.Image")));
            this.home_txtPassword_Hide.InitialImage = ((System.Drawing.Image)(resources.GetObject("home_txtPassword_Hide.InitialImage")));
            this.home_txtPassword_Hide.Location = new System.Drawing.Point(285, 126);
            this.home_txtPassword_Hide.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.home_txtPassword_Hide.Name = "home_txtPassword_Hide";
            this.home_txtPassword_Hide.Size = new System.Drawing.Size(67, 62);
            this.home_txtPassword_Hide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.home_txtPassword_Hide.TabIndex = 7;
            this.home_txtPassword_Hide.TabStop = false;
            this.home_txtPassword_Hide.Visible = false;
            this.home_txtPassword_Hide.Click += new System.EventHandler(this.home_txtPassword_Hide_Click);
            // 
            // home_txtPassword_Show
            // 
            this.home_txtPassword_Show.Cursor = System.Windows.Forms.Cursors.Hand;
            this.home_txtPassword_Show.Image = ((System.Drawing.Image)(resources.GetObject("home_txtPassword_Show.Image")));
            this.home_txtPassword_Show.InitialImage = ((System.Drawing.Image)(resources.GetObject("home_txtPassword_Show.InitialImage")));
            this.home_txtPassword_Show.Location = new System.Drawing.Point(209, 127);
            this.home_txtPassword_Show.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.home_txtPassword_Show.Name = "home_txtPassword_Show";
            this.home_txtPassword_Show.Size = new System.Drawing.Size(68, 61);
            this.home_txtPassword_Show.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.home_txtPassword_Show.TabIndex = 6;
            this.home_txtPassword_Show.TabStop = false;
            this.home_txtPassword_Show.Click += new System.EventHandler(this.home_txtPassword_Show_Click);
            // 
            // home_btnToRegister
            // 
            this.home_btnToRegister.Location = new System.Drawing.Point(195, 194);
            this.home_btnToRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_btnToRegister.Name = "home_btnToRegister";
            this.home_btnToRegister.Size = new System.Drawing.Size(157, 39);
            this.home_btnToRegister.TabIndex = 5;
            this.home_btnToRegister.Text = "Register";
            this.home_btnToRegister.UseVisualStyleBackColor = true;
            this.home_btnToRegister.Click += new System.EventHandler(this.btnToRegister_Click);
            // 
            // home_panelRegister
            // 
            this.home_panelRegister.BackColor = System.Drawing.Color.White;
            this.home_panelRegister.Controls.Add(this.label2);
            this.home_panelRegister.Controls.Add(this.home_txtContact_r);
            this.home_panelRegister.Controls.Add(this.label1);
            this.home_panelRegister.Controls.Add(this.home_txtEmail_r);
            this.home_panelRegister.Controls.Add(this.btnToLogin);
            this.home_panelRegister.Controls.Add(this.home_cboRole);
            this.home_panelRegister.Controls.Add(this.home_lblRole);
            this.home_panelRegister.Controls.Add(this.home_lblPassword_r);
            this.home_panelRegister.Controls.Add(this.home_btnRegister);
            this.home_panelRegister.Controls.Add(this.home_txtPassword_r);
            this.home_panelRegister.Controls.Add(this.home_lblName_r);
            this.home_panelRegister.Controls.Add(this.home_txtName_r);
            this.home_panelRegister.Location = new System.Drawing.Point(388, 12);
            this.home_panelRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_panelRegister.Name = "home_panelRegister";
            this.home_panelRegister.Size = new System.Drawing.Size(395, 420);
            this.home_panelRegister.TabIndex = 6;
            this.home_panelRegister.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Contact :";
            // 
            // home_txtContact_r
            // 
            this.home_txtContact_r.Location = new System.Drawing.Point(155, 136);
            this.home_txtContact_r.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_txtContact_r.Name = "home_txtContact_r";
            this.home_txtContact_r.Size = new System.Drawing.Size(217, 31);
            this.home_txtContact_r.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "Email* :";
            // 
            // home_txtEmail_r
            // 
            this.home_txtEmail_r.Location = new System.Drawing.Point(155, 55);
            this.home_txtEmail_r.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_txtEmail_r.Name = "home_txtEmail_r";
            this.home_txtEmail_r.Size = new System.Drawing.Size(217, 31);
            this.home_txtEmail_r.TabIndex = 7;
            // 
            // btnToLogin
            // 
            this.btnToLogin.Location = new System.Drawing.Point(155, 274);
            this.btnToLogin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnToLogin.Name = "btnToLogin";
            this.btnToLogin.Size = new System.Drawing.Size(219, 39);
            this.btnToLogin.TabIndex = 6;
            this.btnToLogin.Text = "Login";
            this.btnToLogin.UseVisualStyleBackColor = true;
            this.btnToLogin.Click += new System.EventHandler(this.btnToLogin_Click);
            // 
            // home_cboRole
            // 
            this.home_cboRole.FormattingEnabled = true;
            this.home_cboRole.Location = new System.Drawing.Point(156, 178);
            this.home_cboRole.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_cboRole.Name = "home_cboRole";
            this.home_cboRole.Size = new System.Drawing.Size(216, 33);
            this.home_cboRole.TabIndex = 6;
            // 
            // home_lblRole
            // 
            this.home_lblRole.AutoSize = true;
            this.home_lblRole.Location = new System.Drawing.Point(20, 182);
            this.home_lblRole.Name = "home_lblRole";
            this.home_lblRole.Size = new System.Drawing.Size(76, 25);
            this.home_lblRole.TabIndex = 5;
            this.home_lblRole.Text = "Role* :";
            // 
            // home_lblPassword_r
            // 
            this.home_lblPassword_r.AutoSize = true;
            this.home_lblPassword_r.Location = new System.Drawing.Point(19, 100);
            this.home_lblPassword_r.Name = "home_lblPassword_r";
            this.home_lblPassword_r.Size = new System.Drawing.Size(126, 25);
            this.home_lblPassword_r.TabIndex = 1;
            this.home_lblPassword_r.Text = "Password* :";
            // 
            // home_btnRegister
            // 
            this.home_btnRegister.Location = new System.Drawing.Point(156, 222);
            this.home_btnRegister.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_btnRegister.Name = "home_btnRegister";
            this.home_btnRegister.Size = new System.Drawing.Size(217, 45);
            this.home_btnRegister.TabIndex = 4;
            this.home_btnRegister.Text = "Register";
            this.home_btnRegister.UseVisualStyleBackColor = true;
            this.home_btnRegister.Click += new System.EventHandler(this.home_btnRegister_Click);
            // 
            // home_txtPassword_r
            // 
            this.home_txtPassword_r.Location = new System.Drawing.Point(155, 95);
            this.home_txtPassword_r.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_txtPassword_r.Name = "home_txtPassword_r";
            this.home_txtPassword_r.Size = new System.Drawing.Size(217, 31);
            this.home_txtPassword_r.TabIndex = 0;
            // 
            // home_lblName_r
            // 
            this.home_lblName_r.AutoSize = true;
            this.home_lblName_r.Location = new System.Drawing.Point(19, 14);
            this.home_lblName_r.Name = "home_lblName_r";
            this.home_lblName_r.Size = new System.Drawing.Size(88, 25);
            this.home_lblName_r.TabIndex = 3;
            this.home_lblName_r.Text = "Name* :";
            // 
            // home_txtName_r
            // 
            this.home_txtName_r.Location = new System.Drawing.Point(155, 14);
            this.home_txtName_r.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.home_txtName_r.Name = "home_txtName_r";
            this.home_txtName_r.Size = new System.Drawing.Size(217, 31);
            this.home_txtName_r.TabIndex = 2;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(711, 360);
            this.Controls.Add(this.home_panelRegister);
            this.Controls.Add(this.home_panelLogin);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "HomeForm";
            this.Text = " Login Form";
            this.home_panelLogin.ResumeLayout(false);
            this.home_panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.home_txtPassword_Hide)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.home_txtPassword_Show)).EndInit();
            this.home_panelRegister.ResumeLayout(false);
            this.home_panelRegister.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox home_txtPassword_l;
        private System.Windows.Forms.Label home_lblPassword_l;
        private System.Windows.Forms.Label home_lblName_l;
        private System.Windows.Forms.TextBox home_txtEmail_l;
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
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox home_txtContact_r;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox home_txtEmail_r;
        private System.Windows.Forms.Label home_txtPassword_Forget;
        private System.Windows.Forms.PictureBox home_txtPassword_Hide;
        private System.Windows.Forms.PictureBox home_txtPassword_Show;
    }
}

