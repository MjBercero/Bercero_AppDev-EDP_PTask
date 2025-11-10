namespace BerceroMarcJovan
{
    partial class AddDrink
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
            label3 = new Label();
            label2 = new Label();
            Add_Drink_Confirm = new Button();
            AddDrinkLabel = new Label();
            InputDrinkPrice = new TextBox();
            InputAddDrink = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(238, 59);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 9;
            label3.Text = "Price:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 59);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 10;
            label2.Text = "Drink:";
            // 
            // Add_Drink_Confirm
            // 
            Add_Drink_Confirm.Location = new Point(152, 185);
            Add_Drink_Confirm.Name = "Add_Drink_Confirm";
            Add_Drink_Confirm.Size = new Size(75, 23);
            Add_Drink_Confirm.TabIndex = 8;
            Add_Drink_Confirm.Text = "ADD";
            Add_Drink_Confirm.UseVisualStyleBackColor = true;
            Add_Drink_Confirm.Click += Add_Drink_Confirm_Click;
            // 
            // AddDrinkLabel
            // 
            AddDrinkLabel.Location = new Point(77, 123);
            AddDrinkLabel.Name = "AddDrinkLabel";
            AddDrinkLabel.Size = new Size(246, 40);
            AddDrinkLabel.TabIndex = 7;
            // 
            // InputDrinkPrice
            // 
            InputDrinkPrice.Location = new Point(280, 56);
            InputDrinkPrice.Name = "InputDrinkPrice";
            InputDrinkPrice.Size = new Size(77, 23);
            InputDrinkPrice.TabIndex = 6;
            // 
            // InputAddDrink
            // 
            InputAddDrink.Location = new Point(58, 56);
            InputAddDrink.Name = "InputAddDrink";
            InputAddDrink.Size = new Size(137, 23);
            InputAddDrink.TabIndex = 5;
            // 
            // AddDrink
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 291);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Add_Drink_Confirm);
            Controls.Add(AddDrinkLabel);
            Controls.Add(InputDrinkPrice);
            Controls.Add(InputAddDrink);
            Name = "AddDrink";
            Text = "AddDrink";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private Button Add_Drink_Confirm;
        private Label AddDrinkLabel;
        private TextBox InputDrinkPrice;
        private TextBox InputAddDrink;
    }
}