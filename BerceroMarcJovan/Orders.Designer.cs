namespace BerceroMarcJovan
{
    partial class Orders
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
            label2 = new Label();
            asdw = new Label();
            Order_Product = new Button();
            DrinkPriceList = new ListView();
            FoodPriceList = new ListView();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(330, 26);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 7;
            label2.Text = "Drink";
            // 
            // asdw
            // 
            asdw.AutoSize = true;
            asdw.Location = new Point(78, 26);
            asdw.Name = "asdw";
            asdw.Size = new Size(34, 15);
            asdw.TabIndex = 8;
            asdw.Text = "Food";
            // 
            // Order_Product
            // 
            Order_Product.Location = new Point(184, 278);
            Order_Product.Name = "Order_Product";
            Order_Product.Size = new Size(75, 23);
            Order_Product.TabIndex = 6;
            Order_Product.Text = "Order";
            Order_Product.UseVisualStyleBackColor = true;
            Order_Product.Click += Order_Product_Click;
            // 
            // DrinkPriceList
            // 
            DrinkPriceList.Location = new Point(275, 66);
            DrinkPriceList.Name = "DrinkPriceList";
            DrinkPriceList.Size = new Size(153, 186);
            DrinkPriceList.TabIndex = 5;
            DrinkPriceList.UseCompatibleStateImageBehavior = false;
            DrinkPriceList.View = View.List;
            // 
            // FoodPriceList
            // 
            FoodPriceList.Location = new Point(28, 66);
            FoodPriceList.Name = "FoodPriceList";
            FoodPriceList.Size = new Size(153, 186);
            FoodPriceList.TabIndex = 4;
            FoodPriceList.UseCompatibleStateImageBehavior = false;
            FoodPriceList.View = View.List;
            // 
            // Orders
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 328);
            Controls.Add(label2);
            Controls.Add(asdw);
            Controls.Add(Order_Product);
            Controls.Add(DrinkPriceList);
            Controls.Add(FoodPriceList);
            Name = "Orders";
            Text = "Orders";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label asdw;
        private Button Order_Product;
        private ListView DrinkPriceList;
        private ListView FoodPriceList;
    }
}