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
            this.text_search = new System.Windows.Forms.RichTextBox();
            this.SPV_eva_btn = new System.Windows.Forms.Button();
            this.Test_dgv = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Test_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // text_search
            // 
            this.text_search.BackColor = System.Drawing.SystemColors.HighlightText;
            this.text_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.text_search.Location = new System.Drawing.Point(134, 73);
            this.text_search.Name = "text_search";
            this.text_search.Size = new System.Drawing.Size(479, 27);
            this.text_search.TabIndex = 3;
            this.text_search.Text = "";
            this.text_search.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // SPV_eva_btn
            // 
            this.SPV_eva_btn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SPV_eva_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SPV_eva_btn.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.SPV_eva_btn.Location = new System.Drawing.Point(618, 74);
            this.SPV_eva_btn.Margin = new System.Windows.Forms.Padding(2);
            this.SPV_eva_btn.Name = "SPV_eva_btn";
            this.SPV_eva_btn.Size = new System.Drawing.Size(29, 27);
            this.SPV_eva_btn.TabIndex = 59;
            this.SPV_eva_btn.Text = "x";
            this.SPV_eva_btn.UseVisualStyleBackColor = true;
            this.SPV_eva_btn.Click += new System.EventHandler(this.SPV_eva_btn_Click);
            // 
            // Test_dgv
            // 
            this.Test_dgv.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.Test_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Test_dgv.Location = new System.Drawing.Point(52, 106);
            this.Test_dgv.Name = "Test_dgv";
            this.Test_dgv.ReadOnly = true;
            this.Test_dgv.RowHeadersWidth = 51;
            this.Test_dgv.RowTemplate.Height = 24;
            this.Test_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Test_dgv.Size = new System.Drawing.Size(595, 259);
            this.Test_dgv.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(304, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 27);
            this.label1.TabIndex = 60;
            this.label1.Text = "LogBook";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(61, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 61;
            this.label2.Text = "Search:";
            // 
            // ApplicationFormUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1022, 539);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SPV_eva_btn);
            this.Controls.Add(this.text_search);
            this.Controls.Add(this.Test_dgv);
            this.Name = "ApplicationFormUI";
            this.Text = "ApplicationForm";
            ((System.ComponentModel.ISupportInitialize)(this.Test_dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox text_search;
        private System.Windows.Forms.Button SPV_eva_btn;
        private System.Windows.Forms.DataGridView Test_dgv;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}