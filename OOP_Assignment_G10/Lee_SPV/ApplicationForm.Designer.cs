namespace OOP_Assignment_G10.Lee_SPV
{
    partial class ApplicationFormUI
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
            this.Test_dgv = new System.Windows.Forms.DataGridView();
            this.btn = new System.Windows.Forms.Button();
            this.test_search = new System.Windows.Forms.RichTextBox();
            this.SPV_eva_btn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Test_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // Test_dgv
            // 
            this.Test_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Test_dgv.Location = new System.Drawing.Point(120, 89);
            this.Test_dgv.Name = "Test_dgv";
            this.Test_dgv.RowHeadersWidth = 51;
            this.Test_dgv.RowTemplate.Height = 24;
            this.Test_dgv.Size = new System.Drawing.Size(616, 375);
            this.Test_dgv.TabIndex = 0;
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(546, 487);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(207, 42);
            this.btn.TabIndex = 1;
            this.btn.Text = "Search";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // test_search
            // 
            this.test_search.Location = new System.Drawing.Point(187, 42);
            this.test_search.Name = "test_search";
            this.test_search.Size = new System.Drawing.Size(355, 27);
            this.test_search.TabIndex = 3;
            this.test_search.Text = "";
            this.test_search.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // SPV_eva_btn
            // 
            this.SPV_eva_btn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SPV_eva_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SPV_eva_btn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.SPV_eva_btn.Location = new System.Drawing.Point(696, 42);
            this.SPV_eva_btn.Margin = new System.Windows.Forms.Padding(2);
            this.SPV_eva_btn.Name = "SPV_eva_btn";
            this.SPV_eva_btn.Size = new System.Drawing.Size(29, 27);
            this.SPV_eva_btn.TabIndex = 59;
            this.SPV_eva_btn.Text = "x";
            this.SPV_eva_btn.UseVisualStyleBackColor = true;
            this.SPV_eva_btn.Click += new System.EventHandler(this.SPV_eva_btn_Click);
            // 
            // ApplicationFormUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(891, 562);
            this.Controls.Add(this.SPV_eva_btn);
            this.Controls.Add(this.test_search);
            this.Controls.Add(this.btn);
            this.Controls.Add(this.Test_dgv);
            this.Name = "ApplicationFormUI";
            this.Text = "ApplicationForm";
            ((System.ComponentModel.ISupportInitialize)(this.Test_dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Test_dgv;
        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.RichTextBox test_search;
        private System.Windows.Forms.Button SPV_eva_btn;
    }
}