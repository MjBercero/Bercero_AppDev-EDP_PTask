namespace BerceroMarcJovan
{
    partial class Products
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
            label1 = new Label();
            label2 = new Label();
            Add_Food = new Button();
            Delete_Food = new Button();
            Add_Drink = new Button();
            Delete_Drink = new Button();
            FoodsList = new ListView();
            DrinkList = new ListView();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(279, 31);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 0;
            label1.Text = "Drink";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 31);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Foods";
            // 
            // Add_Food
            // 
            Add_Food.Location = new Point(25, 291);
            Add_Food.Name = "Add_Food";
            Add_Food.Size = new Size(75, 23);
            Add_Food.TabIndex = 3;
            Add_Food.Text = "Add";
            Add_Food.UseVisualStyleBackColor = true;
            Add_Food.Click += Add_Food_Click;
            // 
            // Delete_Food
            // 
            Delete_Food.Location = new Point(111, 291);
            Delete_Food.Name = "Delete_Food";
            Delete_Food.Size = new Size(75, 23);
            Delete_Food.TabIndex = 4;
            Delete_Food.Text = "Delete";
            Delete_Food.UseVisualStyleBackColor = true;
            Delete_Food.Click += Delete_Food_Click;
            // 
            // Add_Drink
            // 
            Add_Drink.Location = new Point(228, 291);
            Add_Drink.Name = "Add_Drink";
            Add_Drink.Size = new Size(75, 23);
            Add_Drink.TabIndex = 5;
            Add_Drink.Text = "Add";
            Add_Drink.UseVisualStyleBackColor = true;
            Add_Drink.Click += Add_Drink_Click;
            // 
            // Delete_Drink
            // 
            Delete_Drink.Location = new Point(314, 291);
            Delete_Drink.Name = "Delete_Drink";
            Delete_Drink.Size = new Size(75, 23);
            Delete_Drink.TabIndex = 6;
            Delete_Drink.Text = "Delete";
            Delete_Drink.UseVisualStyleBackColor = true;
            Delete_Drink.Click += Delete_Drink_Click;
            // 
            // FoodsList
            // 
            FoodsList.Location = new Point(39, 57);
            FoodsList.Name = "FoodsList";
            FoodsList.Size = new Size(147, 178);
            FoodsList.TabIndex = 7;
            FoodsList.UseCompatibleStateImageBehavior = false;
            FoodsList.View = View.List;
            // 
            // DrinkList
            // 
            DrinkList.Location = new Point(228, 57);
            DrinkList.Name = "DrinkList";
            DrinkList.Size = new Size(147, 178);
            DrinkList.TabIndex = 8;
            DrinkList.UseCompatibleStateImageBehavior = false;
            DrinkList.View = View.List;
            // 
            // Products
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 363);
            Controls.Add(DrinkList);
            Controls.Add(FoodsList);
            Controls.Add(Delete_Drink);
            Controls.Add(Add_Drink);
            Controls.Add(Delete_Food);
            Controls.Add(Add_Food);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Products";
            Text = "Products";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button Add_Food;
        private Button Delete_Food;
        private Button Add_Drink;
        private Button Delete_Drink;
        private ListView FoodsList;
        private ListView DrinkList;
    }
}