namespace LP.WSC.Micro.FixRecharge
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
            this.FixRecharge = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FixRecharge
            // 
            this.FixRecharge.Location = new System.Drawing.Point(12, 96);
            this.FixRecharge.Name = "FixRecharge";
            this.FixRecharge.Size = new System.Drawing.Size(106, 36);
            this.FixRecharge.TabIndex = 0;
            this.FixRecharge.Text = "Fix Recharge";
            this.FixRecharge.UseVisualStyleBackColor = true;
            this.FixRecharge.Click += new System.EventHandler(this.FixRecharge_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(427, 237);
            this.Controls.Add(this.FixRecharge);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button FixRecharge;
    }
}

