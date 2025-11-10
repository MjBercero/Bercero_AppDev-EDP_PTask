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
    public partial class RemoveDrink : Form
    {
        Products listForm;
        string drinkInput;
        public RemoveDrink(Products listForm)
        {
            InitializeComponent();
            this.listForm = listForm;
        }

        private void Remove_Drink_Confirm_Click(object sender, EventArgs e)
        {
            try
            {
                drinkInput = InputRemoveDrink.Text;

                if (!string.IsNullOrWhiteSpace(InputRemoveDrink.Text))
                {
                    if (listForm.drinksHashTable.ContainsKey(drinkInput))
                    {
                        listForm.drinksHashTable.Remove(drinkInput);
                        RemoveDrinkLabel.Text = "The Drink is successfully Removed";
                        listForm.Drink_List_Set();
                        InputRemoveDrink.Clear();
                    }
                    else
                    {
                        RemoveDrinkLabel.Text = "The Drink doesn't Exist, Please Try Something New";
                    }
                }
                else
                {
                    RemoveDrinkLabel.Text = "Please input a Drink";
                }
            }
            catch (Exception ex) {
                RemoveDrinkLabel.Text = ex.Message;            
            }
            
        }
    }
}
