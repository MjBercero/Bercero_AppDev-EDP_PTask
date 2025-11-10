namespace BerceroMarcJovan
{
    partial class RemoveFood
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
            Remove_Food_Confirm = new Button();
            RemoveFoodLabel = new Label();
            InputRemoveFood = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 53);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 8;
            label2.Text = "Food:";
            // 
            // Remove_Food_Confirm
            // 
            Remove_Food_Confirm.Location = new Point(125, 176);
            Remove_Food_Confirm.Name = "Remove_Food_Confirm";
            Remove_Food_Confirm.Size = new Size(75, 23);
            Remove_Food_Confirm.TabIndex = 7;
            Remove_Food_Confirm.Text = "REMOVE";
            Remove_Food_Confirm.UseVisualStyleBackColor = true;
            Remove_Food_Confirm.Click += Remove_Food_Confirm_Click;
            // 
            // RemoveFoodLabel
            // 
            RemoveFoodLabel.Location = new Point(54, 112);
            RemoveFoodLabel.Name = "RemoveFoodLabel";
            RemoveFoodLabel.Size = new Size(239, 46);
            RemoveFoodLabel.TabIndex = 6;
            // 
            // InputRemoveFood
            // 
            InputRemoveFood.Location = new Point(97, 50);
            InputRemoveFood.Name = "InputRemoveFood";
            InputRemoveFood.Size = new Size(137, 23);
            InputRemoveFood.TabIndex = 5;
            // 
            // RemoveFood
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 260);
            Controls.Add(label2);
            Controls.Add(Remove_Food_Confirm);
            Controls.Add(RemoveFoodLabel);
            Controls.Add(InputRemoveFood);
            Name = "RemoveFood";
            Text = "RemoveFood";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button Remove_Food_Confirm;
        private Label RemoveFoodLabel;
        private TextBox InputRemoveFood;
    }
}