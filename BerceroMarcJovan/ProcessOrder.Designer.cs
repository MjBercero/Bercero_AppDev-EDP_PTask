namespace BerceroMarcJovan
{
    partial class ProcessOrder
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
            SelectOrder = new TextBox();
            Add_Order = new Button();
            Remove_Order = new Button();
            Processed_Order_List = new ListView();
            Total = new Label();
            label2 = new Label();
            PaymentChange = new Label();
            Print_Order = new Button();
            PaymentAmount = new TextBox();
            Pay = new Button();
            label1 = new Label();
            label4 = new Label();
            label3 = new Label();
            CustomerName = new TextBox();
            SuspendLayout();
            // 
            // SelectOrder
            // 
            SelectOrder.Location = new Point(47, 71);
            SelectOrder.Name = "SelectOrder";
            SelectOrder.Size = new Size(121, 23);
            SelectOrder.TabIndex = 0;
            // 
            // Add_Order
            // 
            Add_Order.Location = new Point(193, 71);
            Add_Order.Name = "Add_Order";
            Add_Order.Size = new Size(75, 23);
            Add_Order.TabIndex = 1;
            Add_Order.Text = "ADD";
            Add_Order.UseVisualStyleBackColor = true;
            Add_Order.Click += Add_Order_Click;
            // 
            // Remove_Order
            // 
            Remove_Order.Location = new Point(274, 70);
            Remove_Order.Name = "Remove_Order";
            Remove_Order.Size = new Size(75, 23);
            Remove_Order.TabIndex = 1;
            Remove_Order.Text = "REMOVE";
            Remove_Order.UseVisualStyleBackColor = true;
            Remove_Order.Click += Remove_Order_Click;
            // 
            // Processed_Order_List
            // 
            Processed_Order_List.Location = new Point(118, 112);
            Processed_Order_List.Name = "Processed_Order_List";
            Processed_Order_List.Size = new Size(176, 194);
            Processed_Order_List.TabIndex = 2;
            Processed_Order_List.UseCompatibleStateImageBehavior = false;
            Processed_Order_List.View = View.List;
            // 
            // Total
            // 
            Total.AutoSize = true;
            Total.Location = new Point(159, 317);
            Total.Name = "Total";
            Total.Size = new Size(0, 15);
            Total.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(96, 344);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 4;
            label2.Text = "Payment:";
            // 
            // PaymentChange
            // 
            PaymentChange.AutoSize = true;
            PaymentChange.Location = new Point(159, 377);
            PaymentChange.Name = "PaymentChange";
            PaymentChange.Size = new Size(0, 15);
            PaymentChange.TabIndex = 5;
            // 
            // Print_Order
            // 
            Print_Order.Location = new Point(164, 408);
            Print_Order.Name = "Print_Order";
            Print_Order.Size = new Size(75, 23);
            Print_Order.TabIndex = 6;
            Print_Order.Text = "PRINT";
            Print_Order.UseVisualStyleBackColor = true;
            Print_Order.Click += Print_Order_Click;
            // 
            // PaymentAmount
            // 
            PaymentAmount.Location = new Point(159, 341);
            PaymentAmount.Name = "PaymentAmount";
            PaymentAmount.Size = new Size(100, 23);
            PaymentAmount.TabIndex = 7;
            // 
            // Pay
            // 
            Pay.Location = new Point(274, 341);
            Pay.Name = "Pay";
            Pay.Size = new Size(75, 23);
            Pay.TabIndex = 8;
            Pay.Text = "Pay";
            Pay.UseVisualStyleBackColor = true;
            Pay.Click += Pay_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(96, 317);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 9;
            label1.Text = "Total:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(96, 377);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 10;
            label4.Text = "Change:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 25);
            label3.Name = "label3";
            label3.Size = new Size(97, 15);
            label3.TabIndex = 11;
            label3.Text = "Customer Name:";
            // 
            // CustomerName
            // 
            CustomerName.Location = new Point(143, 22);
            CustomerName.Name = "CustomerName";
            CustomerName.Size = new Size(193, 23);
            CustomerName.TabIndex = 12;
            // 
            // ProcessOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(396, 435);
            Controls.Add(CustomerName);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(Pay);
            Controls.Add(PaymentAmount);
            Controls.Add(Print_Order);
            Controls.Add(PaymentChange);
            Controls.Add(label2);
            Controls.Add(Total);
            Controls.Add(Processed_Order_List);
            Controls.Add(Remove_Order);
            Controls.Add(Add_Order);
            Controls.Add(SelectOrder);
            Name = "ProcessOrder";
            Text = "ProcessOrder";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SelectOrder;
        private Button Add_Order;
        private Button Remove_Order;
        private ListView Processed_Order_List;
        private Label Total;
        private Label label2;
        private Label PaymentChange;
        private Button Print_Order;
        private TextBox PaymentAmount;
        private Button Pay;
        private Label label1;
        private Label label4;
        private Label label3;
        private TextBox CustomerName;
    }
}