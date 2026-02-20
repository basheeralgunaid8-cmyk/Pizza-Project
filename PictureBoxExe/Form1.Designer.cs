namespace PictureBoxExe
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rdBoy = new System.Windows.Forms.RadioButton();
            this.rdPen = new System.Windows.Forms.RadioButton();
            this.rdBook = new System.Windows.Forms.RadioButton();
            this.rdGirl = new System.Windows.Forms.RadioButton();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PictureBoxExe.Properties.Resources.Boy;
            this.pictureBox1.Location = new System.Drawing.Point(173, 62);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(371, 312);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // rdBoy
            // 
            this.rdBoy.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdBoy.AutoSize = true;
            this.rdBoy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBoy.Location = new System.Drawing.Point(208, 394);
            this.rdBoy.Name = "rdBoy";
            this.rdBoy.Size = new System.Drawing.Size(44, 28);
            this.rdBoy.TabIndex = 1;
            this.rdBoy.TabStop = true;
            this.rdBoy.Tag = "Boy";
            this.rdBoy.Text = "Boy";
            this.rdBoy.UseVisualStyleBackColor = true;
            this.rdBoy.CheckedChanged += new System.EventHandler(this.rdBoy_CheckedChanged);
            // 
            // rdPen
            // 
            this.rdPen.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdPen.AutoSize = true;
            this.rdPen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.rdPen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdPen.Location = new System.Drawing.Point(451, 394);
            this.rdPen.Name = "rdPen";
            this.rdPen.Size = new System.Drawing.Size(44, 28);
            this.rdPen.TabIndex = 2;
            this.rdPen.TabStop = true;
            this.rdPen.Tag = "Pen";
            this.rdPen.Text = "Pen";
            this.rdPen.UseVisualStyleBackColor = true;
            this.rdPen.CheckedChanged += new System.EventHandler(this.rdPen_CheckedChanged);
            // 
            // rdBook
            // 
            this.rdBook.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdBook.AutoSize = true;
            this.rdBook.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdBook.Location = new System.Drawing.Point(364, 394);
            this.rdBook.Name = "rdBook";
            this.rdBook.Size = new System.Drawing.Size(54, 28);
            this.rdBook.TabIndex = 3;
            this.rdBook.TabStop = true;
            this.rdBook.Tag = "Book";
            this.rdBook.Text = "Book";
            this.rdBook.UseVisualStyleBackColor = true;
            this.rdBook.CheckedChanged += new System.EventHandler(this.rdBook_CheckedChanged);
            // 
            // rdGirl
            // 
            this.rdGirl.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdGirl.AutoSize = true;
            this.rdGirl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdGirl.Location = new System.Drawing.Point(284, 394);
            this.rdGirl.Name = "rdGirl";
            this.rdGirl.Size = new System.Drawing.Size(41, 28);
            this.rdGirl.TabIndex = 4;
            this.rdGirl.TabStop = true;
            this.rdGirl.Tag = "Girl";
            this.rdGirl.Text = "Girl";
            this.rdGirl.UseVisualStyleBackColor = true;
            this.rdGirl.CheckedChanged += new System.EventHandler(this.rdGirl_CheckedChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe Script", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(302, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(154, 80);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Title";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.rdGirl);
            this.Controls.Add(this.rdBook);
            this.Controls.Add(this.rdPen);
            this.Controls.Add(this.rdBoy);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rdBoy;
        private System.Windows.Forms.RadioButton rdPen;
        private System.Windows.Forms.RadioButton rdBook;
        private System.Windows.Forms.RadioButton rdGirl;
        private System.Windows.Forms.Label lblTitle;
    }
}

