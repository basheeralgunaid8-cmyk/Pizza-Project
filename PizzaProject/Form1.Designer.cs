namespace PizzaProject
{
    partial class lblPizza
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lblPizza));
            this.label1 = new System.Windows.Forms.Label();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.rdLarge = new System.Windows.Forms.RadioButton();
            this.rdMedium = new System.Windows.Forms.RadioButton();
            this.rdSmall = new System.Windows.Forms.RadioButton();
            this.rdThick = new System.Windows.Forms.RadioButton();
            this.rdThin = new System.Windows.Forms.RadioButton();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.chkExtraCheese = new System.Windows.Forms.CheckBox();
            this.chkMashrooms = new System.Windows.Forms.CheckBox();
            this.chkTomatos = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkGreenPapers = new System.Windows.Forms.CheckBox();
            this.chkRedPaper = new System.Windows.Forms.CheckBox();
            this.grbToppings = new System.Windows.Forms.GroupBox();
            this.rdEatIn = new System.Windows.Forms.RadioButton();
            this.rdTakeOut = new System.Windows.Forms.RadioButton();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.lblOrderSammery = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblSummaryToppings = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblWheretoeat = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSumarySize = new System.Windows.Forms.Label();
            this.lblSummarySize = new System.Windows.Forms.Label();
            this.lblToppinsSam = new System.Windows.Forms.Label();
            this.lblSizeSam = new System.Windows.Forms.Label();
            this.lblSummaryCrust = new System.Windows.Forms.Label();
            this.lblSummaryWhereToEat = new System.Windows.Forms.Label();
            this.lblSummaryPrice = new System.Windows.Forms.Label();
            this.gbSize.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.grbToppings.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Black", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(483, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(663, 85);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAKE YOUR PIZZA";
            // 
            // gbSize
            // 
            this.gbSize.BackColor = System.Drawing.Color.SaddleBrown;
            this.gbSize.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gbSize.BackgroundImage")));
            this.gbSize.Controls.Add(this.rdLarge);
            this.gbSize.Controls.Add(this.rdMedium);
            this.gbSize.Controls.Add(this.rdSmall);
            this.gbSize.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSize.ForeColor = System.Drawing.Color.White;
            this.gbSize.Location = new System.Drawing.Point(34, 155);
            this.gbSize.Name = "gbSize";
            this.gbSize.Size = new System.Drawing.Size(240, 167);
            this.gbSize.TabIndex = 1;
            this.gbSize.TabStop = false;
            this.gbSize.Text = "Size";
            // 
            // rdLarge
            // 
            this.rdLarge.AutoSize = true;
            this.rdLarge.BackColor = System.Drawing.Color.Transparent;
            this.rdLarge.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdLarge.ForeColor = System.Drawing.Color.White;
            this.rdLarge.Location = new System.Drawing.Point(56, 107);
            this.rdLarge.Name = "rdLarge";
            this.rdLarge.Size = new System.Drawing.Size(82, 27);
            this.rdLarge.TabIndex = 2;
            this.rdLarge.TabStop = true;
            this.rdLarge.Tag = "50";
            this.rdLarge.Text = "Large";
            this.rdLarge.UseVisualStyleBackColor = false;
            this.rdLarge.CheckedChanged += new System.EventHandler(this.rdLarge_CheckedChanged);
            // 
            // rdMedium
            // 
            this.rdMedium.AutoSize = true;
            this.rdMedium.BackColor = System.Drawing.Color.Transparent;
            this.rdMedium.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMedium.ForeColor = System.Drawing.Color.White;
            this.rdMedium.Location = new System.Drawing.Point(56, 78);
            this.rdMedium.Name = "rdMedium";
            this.rdMedium.Size = new System.Drawing.Size(99, 27);
            this.rdMedium.TabIndex = 1;
            this.rdMedium.TabStop = true;
            this.rdMedium.Tag = "30";
            this.rdMedium.Text = "Medium";
            this.rdMedium.UseVisualStyleBackColor = false;
            this.rdMedium.CheckedChanged += new System.EventHandler(this.rdLarge_CheckedChanged);
            // 
            // rdSmall
            // 
            this.rdSmall.AutoSize = true;
            this.rdSmall.BackColor = System.Drawing.Color.Transparent;
            this.rdSmall.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdSmall.ForeColor = System.Drawing.Color.White;
            this.rdSmall.Location = new System.Drawing.Point(56, 46);
            this.rdSmall.Name = "rdSmall";
            this.rdSmall.Size = new System.Drawing.Size(77, 27);
            this.rdSmall.TabIndex = 0;
            this.rdSmall.TabStop = true;
            this.rdSmall.Tag = "20";
            this.rdSmall.Text = "Small";
            this.rdSmall.UseVisualStyleBackColor = false;
            this.rdSmall.CheckedChanged += new System.EventHandler(this.rdLarge_CheckedChanged);
            // 
            // rdThick
            // 
            this.rdThick.AutoSize = true;
            this.rdThick.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdThick.ForeColor = System.Drawing.Color.White;
            this.rdThick.Location = new System.Drawing.Point(56, 73);
            this.rdThick.Name = "rdThick";
            this.rdThick.Size = new System.Drawing.Size(79, 27);
            this.rdThick.TabIndex = 3;
            this.rdThick.TabStop = true;
            this.rdThick.Tag = "10";
            this.rdThick.Text = "Thick";
            this.rdThick.UseVisualStyleBackColor = true;
            this.rdThick.CheckedChanged += new System.EventHandler(this.rdThin_CheckedChanged);
            // 
            // rdThin
            // 
            this.rdThin.AutoSize = true;
            this.rdThin.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdThin.ForeColor = System.Drawing.Color.White;
            this.rdThin.Location = new System.Drawing.Point(56, 41);
            this.rdThin.Name = "rdThin";
            this.rdThin.Size = new System.Drawing.Size(69, 27);
            this.rdThin.TabIndex = 4;
            this.rdThin.TabStop = true;
            this.rdThin.Tag = "5";
            this.rdThin.Text = "Thin";
            this.rdThin.UseVisualStyleBackColor = true;
            this.rdThin.CheckedChanged += new System.EventHandler(this.rdThin_CheckedChanged);
            // 
            // gbCrust
            // 
            this.gbCrust.BackColor = System.Drawing.Color.Transparent;
            this.gbCrust.Controls.Add(this.rdThin);
            this.gbCrust.Controls.Add(this.rdThick);
            this.gbCrust.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.gbCrust.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrust.ForeColor = System.Drawing.Color.White;
            this.gbCrust.Location = new System.Drawing.Point(34, 396);
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.Size = new System.Drawing.Size(200, 137);
            this.gbCrust.TabIndex = 5;
            this.gbCrust.TabStop = false;
            this.gbCrust.Text = "Crust";
            // 
            // chkExtraCheese
            // 
            this.chkExtraCheese.AutoSize = true;
            this.chkExtraCheese.BackColor = System.Drawing.Color.Transparent;
            this.chkExtraCheese.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExtraCheese.ForeColor = System.Drawing.Color.White;
            this.chkExtraCheese.Location = new System.Drawing.Point(58, 41);
            this.chkExtraCheese.Name = "chkExtraCheese";
            this.chkExtraCheese.Size = new System.Drawing.Size(147, 27);
            this.chkExtraCheese.TabIndex = 6;
            this.chkExtraCheese.Tag = "5";
            this.chkExtraCheese.Text = "Extra Cheese";
            this.chkExtraCheese.UseVisualStyleBackColor = false;
            this.chkExtraCheese.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // chkMashrooms
            // 
            this.chkMashrooms.AutoSize = true;
            this.chkMashrooms.BackColor = System.Drawing.Color.Transparent;
            this.chkMashrooms.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMashrooms.ForeColor = System.Drawing.Color.White;
            this.chkMashrooms.Location = new System.Drawing.Point(58, 74);
            this.chkMashrooms.Name = "chkMashrooms";
            this.chkMashrooms.Size = new System.Drawing.Size(129, 27);
            this.chkMashrooms.TabIndex = 7;
            this.chkMashrooms.Tag = "4";
            this.chkMashrooms.Text = "Mashrooms";
            this.chkMashrooms.UseVisualStyleBackColor = false;
            this.chkMashrooms.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // chkTomatos
            // 
            this.chkTomatos.AutoSize = true;
            this.chkTomatos.BackColor = System.Drawing.Color.Transparent;
            this.chkTomatos.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTomatos.ForeColor = System.Drawing.Color.White;
            this.chkTomatos.Location = new System.Drawing.Point(58, 107);
            this.chkTomatos.Name = "chkTomatos";
            this.chkTomatos.Size = new System.Drawing.Size(103, 27);
            this.chkTomatos.TabIndex = 8;
            this.chkTomatos.Tag = "2";
            this.chkTomatos.Text = "Tomatos";
            this.chkTomatos.UseVisualStyleBackColor = false;
            this.chkTomatos.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // chkOlives
            // 
            this.chkOlives.AutoSize = true;
            this.chkOlives.BackColor = System.Drawing.Color.Transparent;
            this.chkOlives.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOlives.ForeColor = System.Drawing.Color.White;
            this.chkOlives.Location = new System.Drawing.Point(216, 42);
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Size = new System.Drawing.Size(86, 27);
            this.chkOlives.TabIndex = 10;
            this.chkOlives.Tag = "3";
            this.chkOlives.Text = "Olives";
            this.chkOlives.UseVisualStyleBackColor = false;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // chkGreenPapers
            // 
            this.chkGreenPapers.AutoSize = true;
            this.chkGreenPapers.BackColor = System.Drawing.Color.Transparent;
            this.chkGreenPapers.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreenPapers.ForeColor = System.Drawing.Color.White;
            this.chkGreenPapers.Location = new System.Drawing.Point(216, 74);
            this.chkGreenPapers.Name = "chkGreenPapers";
            this.chkGreenPapers.Size = new System.Drawing.Size(149, 27);
            this.chkGreenPapers.TabIndex = 11;
            this.chkGreenPapers.Tag = "2";
            this.chkGreenPapers.Text = "Green Papers";
            this.chkGreenPapers.UseVisualStyleBackColor = false;
            this.chkGreenPapers.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // chkRedPaper
            // 
            this.chkRedPaper.AutoSize = true;
            this.chkRedPaper.BackColor = System.Drawing.Color.Transparent;
            this.chkRedPaper.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRedPaper.ForeColor = System.Drawing.Color.White;
            this.chkRedPaper.Location = new System.Drawing.Point(216, 106);
            this.chkRedPaper.Name = "chkRedPaper";
            this.chkRedPaper.Size = new System.Drawing.Size(129, 27);
            this.chkRedPaper.TabIndex = 12;
            this.chkRedPaper.Tag = "2";
            this.chkRedPaper.Text = "Red Papers";
            this.chkRedPaper.UseVisualStyleBackColor = false;
            this.chkRedPaper.CheckedChanged += new System.EventHandler(this.chkExtraCheese_CheckedChanged);
            // 
            // grbToppings
            // 
            this.grbToppings.BackColor = System.Drawing.Color.SaddleBrown;
            this.grbToppings.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("grbToppings.BackgroundImage")));
            this.grbToppings.Controls.Add(this.chkExtraCheese);
            this.grbToppings.Controls.Add(this.chkMashrooms);
            this.grbToppings.Controls.Add(this.chkRedPaper);
            this.grbToppings.Controls.Add(this.chkTomatos);
            this.grbToppings.Controls.Add(this.chkGreenPapers);
            this.grbToppings.Controls.Add(this.chkOlives);
            this.grbToppings.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbToppings.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grbToppings.Location = new System.Drawing.Point(347, 155);
            this.grbToppings.Name = "grbToppings";
            this.grbToppings.Size = new System.Drawing.Size(359, 167);
            this.grbToppings.TabIndex = 14;
            this.grbToppings.TabStop = false;
            this.grbToppings.Text = "Toppings";
            this.grbToppings.Enter += new System.EventHandler(this.grbToppings_Enter);
            // 
            // rdEatIn
            // 
            this.rdEatIn.AutoSize = true;
            this.rdEatIn.BackColor = System.Drawing.Color.Transparent;
            this.rdEatIn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdEatIn.ForeColor = System.Drawing.Color.White;
            this.rdEatIn.Location = new System.Drawing.Point(27, 50);
            this.rdEatIn.Name = "rdEatIn";
            this.rdEatIn.Size = new System.Drawing.Size(83, 27);
            this.rdEatIn.TabIndex = 15;
            this.rdEatIn.TabStop = true;
            this.rdEatIn.Text = "Eat In";
            this.rdEatIn.UseVisualStyleBackColor = false;
            this.rdEatIn.CheckedChanged += new System.EventHandler(this.rdEatIn_CheckedChanged);
            // 
            // rdTakeOut
            // 
            this.rdTakeOut.AutoSize = true;
            this.rdTakeOut.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdTakeOut.ForeColor = System.Drawing.Color.White;
            this.rdTakeOut.Location = new System.Drawing.Point(166, 50);
            this.rdTakeOut.Name = "rdTakeOut";
            this.rdTakeOut.Size = new System.Drawing.Size(111, 27);
            this.rdTakeOut.TabIndex = 16;
            this.rdTakeOut.TabStop = true;
            this.rdTakeOut.Tag = "10";
            this.rdTakeOut.Text = "Take Out";
            this.rdTakeOut.UseVisualStyleBackColor = true;
            this.rdTakeOut.CheckedChanged += new System.EventHandler(this.rdEatIn_CheckedChanged);
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.BackColor = System.Drawing.Color.Transparent;
            this.gbWhereToEat.Controls.Add(this.rdEatIn);
            this.gbWhereToEat.Controls.Add(this.rdTakeOut);
            this.gbWhereToEat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.ForeColor = System.Drawing.Color.White;
            this.gbWhereToEat.Location = new System.Drawing.Point(471, 389);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(274, 124);
            this.gbWhereToEat.TabIndex = 17;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where to eat";
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrder.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.ForeColor = System.Drawing.Color.Black;
            this.btnOrder.Location = new System.Drawing.Point(405, 551);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(136, 53);
            this.btnOrder.TabIndex = 18;
            this.btnOrder.Text = "Order ";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblOrderSammery
            // 
            this.lblOrderSammery.AutoSize = true;
            this.lblOrderSammery.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderSammery.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderSammery.ForeColor = System.Drawing.Color.White;
            this.lblOrderSammery.Location = new System.Drawing.Point(879, 169);
            this.lblOrderSammery.Name = "lblOrderSammery";
            this.lblOrderSammery.Size = new System.Drawing.Size(189, 25);
            this.lblOrderSammery.TabIndex = 19;
            this.lblOrderSammery.Text = "Order Sammery :";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.BackColor = System.Drawing.Color.Transparent;
            this.lblSize.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.Color.White;
            this.lblSize.Location = new System.Drawing.Point(946, 211);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(70, 25);
            this.lblSize.TabIndex = 20;
            this.lblSize.Text = "Size  :";
            // 
            // lblSummaryToppings
            // 
            this.lblSummaryToppings.AutoSize = true;
            this.lblSummaryToppings.BackColor = System.Drawing.Color.Transparent;
            this.lblSummaryToppings.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryToppings.ForeColor = System.Drawing.Color.White;
            this.lblSummaryToppings.Location = new System.Drawing.Point(946, 247);
            this.lblSummaryToppings.Name = "lblSummaryToppings";
            this.lblSummaryToppings.Size = new System.Drawing.Size(116, 25);
            this.lblSummaryToppings.TabIndex = 21;
            this.lblSummaryToppings.Text = "Toppings :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(946, 321);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 25);
            this.label2.TabIndex = 22;
            this.label2.Text = "Crust Type :";
            // 
            // lblWheretoeat
            // 
            this.lblWheretoeat.AutoSize = true;
            this.lblWheretoeat.BackColor = System.Drawing.Color.Transparent;
            this.lblWheretoeat.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWheretoeat.ForeColor = System.Drawing.Color.White;
            this.lblWheretoeat.Location = new System.Drawing.Point(946, 372);
            this.lblWheretoeat.Name = "lblWheretoeat";
            this.lblWheretoeat.Size = new System.Drawing.Size(156, 25);
            this.lblWheretoeat.TabIndex = 23;
            this.lblWheretoeat.Text = "Where to eat :";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPrice.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.White;
            this.lblTotalPrice.Location = new System.Drawing.Point(893, 440);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(134, 25);
            this.lblTotalPrice.TabIndex = 24;
            this.lblTotalPrice.Text = "Total Price :";
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnResetForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnResetForm.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetForm.ForeColor = System.Drawing.Color.Black;
            this.btnResetForm.Location = new System.Drawing.Point(644, 551);
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.Size = new System.Drawing.Size(136, 53);
            this.btnResetForm.TabIndex = 25;
            this.btnResetForm.Text = "Reset ";
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Font = new System.Drawing.Font("Times New Roman", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.White;
            this.lblPrice.Location = new System.Drawing.Point(1003, 440);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(118, 90);
            this.lblPrice.TabIndex = 26;
            this.lblPrice.Text = "  0";
            // 
            // lblSumarySize
            // 
            this.lblSumarySize.AutoSize = true;
            this.lblSumarySize.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSumarySize.Location = new System.Drawing.Point(1015, 212);
            this.lblSumarySize.Name = "lblSumarySize";
            this.lblSumarySize.Size = new System.Drawing.Size(0, 22);
            this.lblSumarySize.TabIndex = 27;
            // 
            // lblSummarySize
            // 
            this.lblSummarySize.AutoSize = true;
            this.lblSummarySize.Location = new System.Drawing.Point(1009, 193);
            this.lblSummarySize.Name = "lblSummarySize";
            this.lblSummarySize.Size = new System.Drawing.Size(0, 54);
            this.lblSummarySize.TabIndex = 29;
            // 
            // lblToppinsSam
            // 
            this.lblToppinsSam.AutoSize = true;
            this.lblToppinsSam.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToppinsSam.Location = new System.Drawing.Point(1048, 248);
            this.lblToppinsSam.Name = "lblToppinsSam";
            this.lblToppinsSam.Size = new System.Drawing.Size(0, 22);
            this.lblToppinsSam.TabIndex = 30;
            // 
            // lblSizeSam
            // 
            this.lblSizeSam.AutoSize = true;
            this.lblSizeSam.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSizeSam.Location = new System.Drawing.Point(1019, 211);
            this.lblSizeSam.Name = "lblSizeSam";
            this.lblSizeSam.Size = new System.Drawing.Size(0, 23);
            this.lblSizeSam.TabIndex = 31;
            // 
            // lblSummaryCrust
            // 
            this.lblSummaryCrust.AutoSize = true;
            this.lblSummaryCrust.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryCrust.Location = new System.Drawing.Point(1078, 321);
            this.lblSummaryCrust.Name = "lblSummaryCrust";
            this.lblSummaryCrust.Size = new System.Drawing.Size(0, 23);
            this.lblSummaryCrust.TabIndex = 32;
            // 
            // lblSummaryWhereToEat
            // 
            this.lblSummaryWhereToEat.AutoSize = true;
            this.lblSummaryWhereToEat.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryWhereToEat.Location = new System.Drawing.Point(1078, 372);
            this.lblSummaryWhereToEat.Name = "lblSummaryWhereToEat";
            this.lblSummaryWhereToEat.Size = new System.Drawing.Size(0, 23);
            this.lblSummaryWhereToEat.TabIndex = 33;
            // 
            // lblSummaryPrice
            // 
            this.lblSummaryPrice.AutoSize = true;
            this.lblSummaryPrice.Location = new System.Drawing.Point(1010, 434);
            this.lblSummaryPrice.Name = "lblSummaryPrice";
            this.lblSummaryPrice.Size = new System.Drawing.Size(0, 54);
            this.lblSummaryPrice.TabIndex = 34;
            // 
            // lblPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(28F, 53F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SaddleBrown;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1540, 941);
            this.Controls.Add(this.lblSummaryPrice);
            this.Controls.Add(this.lblSummaryWhereToEat);
            this.Controls.Add(this.lblSummaryCrust);
            this.Controls.Add(this.lblSizeSam);
            this.Controls.Add(this.lblToppinsSam);
            this.Controls.Add(this.lblSummarySize);
            this.Controls.Add(this.lblSumarySize);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.lblWheretoeat);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblSummaryToppings);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblOrderSammery);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.grbToppings);
            this.Controls.Add(this.gbCrust);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.Margin = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.Name = "lblPizza";
            this.Text = "Pizza Order";
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.grbToppings.ResumeLayout(false);
            this.grbToppings.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.RadioButton rdSmall;
        private System.Windows.Forms.RadioButton rdLarge;
        private System.Windows.Forms.RadioButton rdMedium;
        private System.Windows.Forms.RadioButton rdThick;
        private System.Windows.Forms.RadioButton rdThin;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.CheckBox chkExtraCheese;
        private System.Windows.Forms.CheckBox chkMashrooms;
        private System.Windows.Forms.CheckBox chkTomatos;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkGreenPapers;
        private System.Windows.Forms.CheckBox chkRedPaper;
        private System.Windows.Forms.GroupBox grbToppings;
        private System.Windows.Forms.RadioButton rdEatIn;
        private System.Windows.Forms.RadioButton rdTakeOut;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Label lblOrderSammery;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblSummaryToppings;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblWheretoeat;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblSumarySize;
        private System.Windows.Forms.Label lblSummarySize;
        private System.Windows.Forms.Label lblToppinsSam;
        private System.Windows.Forms.Label lblSizeSam;
        private System.Windows.Forms.Label lblSummaryCrust;
        private System.Windows.Forms.Label lblSummaryWhereToEat;
        private System.Windows.Forms.Label lblSummaryPrice;
    }
}

