namespace BerceroMarcJovan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            View_Product = new Button();
            Order = new Button();
            SuspendLayout();
            // 
            // View_Product
            // 
            View_Product.Location = new Point(140, 64);
            View_Product.Name = "View_Product";
            View_Product.Size = new Size(136, 49);
            View_Product.TabIndex = 0;
            View_Product.Text = "VIEW PRODUCT";
            View_Product.UseVisualStyleBackColor = true;
            View_Product.Click += View_Product_Click;
            // 
            // Order
            // 
            Order.Location = new Point(140, 185);
            Order.Name = "Order";
            Order.Size = new Size(136, 49);
            Order.TabIndex = 1;
            Order.Text = "ORDER";
            Order.UseVisualStyleBackColor = true;
            Order.Click += Order_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 313);
            Controls.Add(Order);
            Controls.Add(View_Product);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button View_Product;
        private Button Order;
    }
}
