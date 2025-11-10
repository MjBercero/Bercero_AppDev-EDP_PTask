using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BerceroMarcJovan
{
    public partial class RemoveFood : Form
    {
        Products listForm;
        string foodInput;
        public RemoveFood(Products listForm)
        {
            InitializeComponent();
            this.listForm = listForm;
        }

        private void Remove_Food_Confirm_Click(object sender, EventArgs e)
        {
            foodInput = InputRemoveFood.Text;

            try
            {
                if (!string.IsNullOrWhiteSpace(InputRemoveFood.Text))
                {
                    if (listForm.foodsHashTable.ContainsKey(foodInput))
                    {
                        listForm.foodsHashTable.Remove(foodInput);
                        RemoveFoodLabel.Text = "The Drink is successfully Removed";
                        listForm.Food_List_Set();
                        InputRemoveFood.Clear();
                    }
                    else
                    {
                        RemoveFoodLabel.Text = "The Drink doesn't Exist, Please Try Something New";
                    }
                }
                else
                {
                    RemoveFoodLabel.Text = "please input food";
                }
            }
            catch (Exception ex) { 
                RemoveFoodLabel.Text = ex.Message;
            }
        }
    }
}
