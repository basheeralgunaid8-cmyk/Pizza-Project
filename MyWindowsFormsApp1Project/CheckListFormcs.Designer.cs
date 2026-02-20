namespace MyWindowsFormsApp1Project
{
    partial class CheckListFormcs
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
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSelectItems = new System.Windows.Forms.Button();
            this.btnSelectAllItems = new System.Windows.Forms.Button();
            this.btnUncheckAllItems = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(121, 49);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(246, 191);
            this.checkedListBox1.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 264);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(97, 51);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSelectItems
            // 
            this.btnSelectItems.Location = new System.Drawing.Point(144, 264);
            this.btnSelectItems.Name = "btnSelectItems";
            this.btnSelectItems.Size = new System.Drawing.Size(97, 51);
            this.btnSelectItems.TabIndex = 2;
            this.btnSelectItems.Text = "Show Select items";
            this.btnSelectItems.UseVisualStyleBackColor = true;
            this.btnSelectItems.Click += new System.EventHandler(this.btnSelectItems_Click);
            // 
            // btnSelectAllItems
            // 
            this.btnSelectAllItems.Location = new System.Drawing.Point(247, 264);
            this.btnSelectAllItems.Name = "btnSelectAllItems";
            this.btnSelectAllItems.Size = new System.Drawing.Size(97, 51);
            this.btnSelectAllItems.TabIndex = 3;
            this.btnSelectAllItems.Text = "Select all items";
            this.btnSelectAllItems.UseVisualStyleBackColor = true;
            this.btnSelectAllItems.Click += new System.EventHandler(this.btnSelectAllItems_Click);
            // 
            // btnUncheckAllItems
            // 
            this.btnUncheckAllItems.Location = new System.Drawing.Point(350, 264);
            this.btnUncheckAllItems.Name = "btnUncheckAllItems";
            this.btnUncheckAllItems.Size = new System.Drawing.Size(97, 51);
            this.btnUncheckAllItems.TabIndex = 4;
            this.btnUncheckAllItems.Text = "uncheck all items";
            this.btnUncheckAllItems.UseVisualStyleBackColor = true;
            this.btnUncheckAllItems.Click += new System.EventHandler(this.btnUncheckAllItems_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(30, 321);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(97, 51);
            this.btnRemove.TabIndex = 5;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // CheckListFormcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(593, 450);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnUncheckAllItems);
            this.Controls.Add(this.btnSelectAllItems);
            this.Controls.Add(this.btnSelectItems);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.checkedListBox1);
            this.Name = "CheckListFormcs";
            this.Text = "CheckListFormcs";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSelectItems;
        private System.Windows.Forms.Button btnSelectAllItems;
        private System.Windows.Forms.Button btnUncheckAllItems;
        private System.Windows.Forms.Button btnRemove;
    }
}