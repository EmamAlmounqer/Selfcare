namespace PaymentSolvingTool
{
    partial class Form1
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
            this.BtnBrows = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.FileTest = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.FileBath = new System.Windows.Forms.Label();
            this.SheetName = new System.Windows.Forms.Label();
            this.Fixbut = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnBrows
            // 
            this.BtnBrows.Location = new System.Drawing.Point(755, 395);
            this.BtnBrows.Name = "BtnBrows";
            this.BtnBrows.Size = new System.Drawing.Size(75, 23);
            this.BtnBrows.TabIndex = 0;
            this.BtnBrows.Text = "...";
            this.BtnBrows.UseVisualStyleBackColor = true;
            this.BtnBrows.Click += new System.EventHandler(this.BtnBrows_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(99, 432);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 1;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // FileTest
            // 
            this.FileTest.Location = new System.Drawing.Point(99, 396);
            this.FileTest.Name = "FileTest";
            this.FileTest.Size = new System.Drawing.Size(650, 22);
            this.FileTest.TabIndex = 2;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(818, 354);
            this.dataGridView1.TabIndex = 3;
            // 
            // FileBath
            // 
            this.FileBath.AutoSize = true;
            this.FileBath.Location = new System.Drawing.Point(12, 395);
            this.FileBath.Name = "FileBath";
            this.FileBath.Size = new System.Drawing.Size(71, 17);
            this.FileBath.TabIndex = 4;
            this.FileBath.Text = "File Name";
            this.FileBath.Click += new System.EventHandler(this.label1_Click);
            // 
            // SheetName
            // 
            this.SheetName.AutoSize = true;
            this.SheetName.Location = new System.Drawing.Point(11, 435);
            this.SheetName.Name = "SheetName";
            this.SheetName.Size = new System.Drawing.Size(86, 17);
            this.SheetName.TabIndex = 5;
            this.SheetName.Text = "Sheet Name";
            this.SheetName.Click += new System.EventHandler(this.label2_Click);
            // 
            // Fixbut
            // 
            this.Fixbut.Location = new System.Drawing.Point(15, 515);
            this.Fixbut.Name = "Fixbut";
            this.Fixbut.Size = new System.Drawing.Size(129, 23);
            this.Fixbut.TabIndex = 6;
            this.Fixbut.Text = "Fix";
            this.Fixbut.UseVisualStyleBackColor = true;
            this.Fixbut.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 596);
            this.Controls.Add(this.Fixbut);
            this.Controls.Add(this.SheetName);
            this.Controls.Add(this.FileBath);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.FileTest);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.BtnBrows);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Exl File";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnBrows;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox FileTest;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label FileBath;
        private System.Windows.Forms.Label SheetName;
        private System.Windows.Forms.Button Fixbut;
    }
}

