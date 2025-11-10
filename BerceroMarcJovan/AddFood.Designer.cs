namespace BerceroMarcJovan
{
    partial class AddFood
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
            InputAddFood = new TextBox();
            InputFoodPrice = new TextBox();
            AddFoodLabel = new Label();
            Add_Food_Confirm = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // InputAddFood
            // 
            InputAddFood.Location = new Point(57, 79);
            InputAddFood.Name = "InputAddFood";
            InputAddFood.Size = new Size(137, 23);
            InputAddFood.TabIndex = 0;
            // 
            // InputFoodPrice
            // 
            InputFoodPrice.Location = new Point(279, 79);
            InputFoodPrice.Name = "InputFoodPrice";
            InputFoodPrice.Size = new Size(77, 23);
            InputFoodPrice.TabIndex = 1;
            // 
            // AddFoodLabel
            // 
            AddFoodLabel.Location = new Point(81, 144);
            AddFoodLabel.Name = "AddFoodLabel";
            AddFoodLabel.Size = new Size(233, 43);
            AddFoodLabel.TabIndex = 2;
            // 
            // Add_Food_Confirm
            // 
            Add_Food_Confirm.Location = new Point(151, 208);
            Add_Food_Confirm.Name = "Add_Food_Confirm";
            Add_Food_Confirm.Size = new Size(75, 23);
            Add_Food_Confirm.TabIndex = 3;
            Add_Food_Confirm.Text = "ADD";
            Add_Food_Confirm.UseVisualStyleBackColor = true;
            Add_Food_Confirm.Click += Add_Food_Confirm_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 82);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 4;
            label2.Text = "Food:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(237, 82);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 4;
            label3.Text = "Price:";
            // 
            // AddFood
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 308);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Add_Food_Confirm);
            Controls.Add(AddFoodLabel);
            Controls.Add(InputFoodPrice);
            Controls.Add(InputAddFood);
            Name = "AddFood";
            Text = "AddFood";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox InputAddFood;
        private TextBox InputFoodPrice;
        private Label AddFoodLabel;
        private Button Add_Food_Confirm;
        private Label label2;
        private Label label3;
    }
}