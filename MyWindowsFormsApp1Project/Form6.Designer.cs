namespace MyWindowsFormsApp1Project
{
    partial class Form6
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnColorDialog = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.btnChangeFontColor = new System.Windows.Forms.Button();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(60, 68);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(211, 43);
            this.textBox1.TabIndex = 0;
            // 
            // btnColorDialog
            // 
            this.btnColorDialog.Location = new System.Drawing.Point(60, 159);
            this.btnColorDialog.Name = "btnColorDialog";
            this.btnColorDialog.Size = new System.Drawing.Size(112, 69);
            this.btnColorDialog.TabIndex = 1;
            this.btnColorDialog.Text = "Change back Color ";
            this.btnColorDialog.UseVisualStyleBackColor = true;
            this.btnColorDialog.Click += new System.EventHandler(this.btnColorDialog_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(197, 159);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(112, 69);
            this.button2.TabIndex = 2;
            this.button2.Text = "Change  fore Color ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnChangeFontColor
            // 
            this.btnChangeFontColor.Location = new System.Drawing.Point(60, 249);
            this.btnChangeFontColor.Name = "btnChangeFontColor";
            this.btnChangeFontColor.Size = new System.Drawing.Size(112, 69);
            this.btnChangeFontColor.TabIndex = 3;
            this.btnChangeFontColor.Text = "Change Font Color ";
            this.btnChangeFontColor.UseVisualStyleBackColor = true;
            this.btnChangeFontColor.Click += new System.EventHandler(this.btnChangeFontColor_Click);
            // 
            // fontDialog1
            // 
            this.fontDialog1.Apply += new System.EventHandler(this.fontDialog1_Apply);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnChangeFontColor);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnColorDialog);
            this.Controls.Add(this.textBox1);
            this.Name = "Form6";
            this.Text = "Form6";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnColorDialog;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button btnChangeFontColor;
        private System.Windows.Forms.FontDialog fontDialog1;
    }
}