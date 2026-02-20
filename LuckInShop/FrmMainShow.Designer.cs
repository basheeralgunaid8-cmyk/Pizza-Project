namespace LuckInShop
{
    partial class FrmMainShow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMainShow));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnShowMainPart1 = new System.Windows.Forms.Button();
            this.lblCoffeeShop = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Orchid;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(798, 446);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnShowMainPart1
            // 
            this.btnShowMainPart1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnShowMainPart1.FlatAppearance.BorderSize = 0;
            this.btnShowMainPart1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Purple;
            this.btnShowMainPart1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnShowMainPart1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowMainPart1.ForeColor = System.Drawing.Color.Purple;
            this.btnShowMainPart1.Location = new System.Drawing.Point(349, 401);
            this.btnShowMainPart1.Name = "btnShowMainPart1";
            this.btnShowMainPart1.Size = new System.Drawing.Size(115, 37);
            this.btnShowMainPart1.TabIndex = 1;
            this.btnShowMainPart1.Text = "Enter";
            this.btnShowMainPart1.UseVisualStyleBackColor = true;
            this.btnShowMainPart1.Click += new System.EventHandler(this.btnShowMainPart1_Click);
            // 
            // lblCoffeeShop
            // 
            this.lblCoffeeShop.AutoSize = true;
            this.lblCoffeeShop.BackColor = System.Drawing.Color.White;
            this.lblCoffeeShop.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblCoffeeShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoffeeShop.Location = new System.Drawing.Point(354, 236);
            this.lblCoffeeShop.Name = "lblCoffeeShop";
            this.lblCoffeeShop.Size = new System.Drawing.Size(110, 20);
            this.lblCoffeeShop.TabIndex = 2;
            this.lblCoffeeShop.Text = "Coffee Shop";
            // 
            // FrmMainShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblCoffeeShop);
            this.Controls.Add(this.btnShowMainPart1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FrmMainShow";
            this.Text = "FrmMainShow";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnShowMainPart1;
        private System.Windows.Forms.Label lblCoffeeShop;
    }
}