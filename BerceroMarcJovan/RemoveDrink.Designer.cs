namespace BerceroMarcJovan
{
    partial class RemoveDrink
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
            Remove_Drink_Confirm = new Button();
            RemoveDrinkLabel = new Label();
            InputRemoveDrink = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 51);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 12;
            label2.Text = "Drink:";
            // 
            // Remove_Drink_Confirm
            // 
            Remove_Drink_Confirm.Location = new Point(106, 174);
            Remove_Drink_Confirm.Name = "Remove_Drink_Confirm";
            Remove_Drink_Confirm.Size = new Size(75, 23);
            Remove_Drink_Confirm.TabIndex = 11;
            Remove_Drink_Confirm.Text = "REMOVE";
            Remove_Drink_Confirm.UseVisualStyleBackColor = true;
            Remove_Drink_Confirm.Click += Remove_Drink_Confirm_Click;
            // 
            // RemoveDrinkLabel
            // 
            RemoveDrinkLabel.Location = new Point(48, 110);
            RemoveDrinkLabel.Name = "RemoveDrinkLabel";
            RemoveDrinkLabel.Size = new Size(203, 39);
            RemoveDrinkLabel.TabIndex = 10;
            // 
            // InputRemoveDrink
            // 
            InputRemoveDrink.Location = new Point(78, 48);
            InputRemoveDrink.Name = "InputRemoveDrink";
            InputRemoveDrink.Size = new Size(137, 23);
            InputRemoveDrink.TabIndex = 9;
            // 
            // RemoveDrink
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(298, 248);
            Controls.Add(label2);
            Controls.Add(Remove_Drink_Confirm);
            Controls.Add(RemoveDrinkLabel);
            Controls.Add(InputRemoveDrink);
            Name = "RemoveDrink";
            Text = "RemoveDrink";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button Remove_Drink_Confirm;
        private Label RemoveDrinkLabel;
        private TextBox InputRemoveDrink;
    }
}