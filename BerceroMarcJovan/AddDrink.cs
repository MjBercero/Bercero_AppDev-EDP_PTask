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
    public partial class AddDrink : Form
    {
        Products listForm;
        string drinkInput;
        double priceInput;
        public AddDrink(Products listForm)
        {
            InitializeComponent();
            this.listForm = listForm;
        }

        private void Add_Drink_Confirm_Click(object sender, EventArgs e)
        {
            try
            {
                drinkInput = InputAddDrink.Text;
                priceInput = double.Parse(InputDrinkPrice.Text);

                if (!string.IsNullOrWhiteSpace(drinkInput))
                {
                    if (!string.IsNullOrWhiteSpace(InputDrinkPrice.Text))
                    {
                        if (!listForm.drinksHashTable.ContainsKey(drinkInput))
                        {
                            listForm.drinksHashTable.Add(drinkInput, priceInput);
                            AddDrinkLabel.Text = "The Drink is successfully Added";
                            listForm.Drink_List_Set();
                            InputAddDrink.Clear();
                            InputDrinkPrice.Clear();
                        }
                        else
                        {
                            AddDrinkLabel.Text = "The Drink Already Exist, Please Try Something New";
                        }
                    }
                    else
                    {
                        AddDrinkLabel.Text = "Please input price";
                    }
                }
                else
                {
                    AddDrinkLabel.Text = "Please input drink";
                }
            }
            catch (Exception ex)
            {
                AddDrinkLabel.Text = ex.Message;
            }
        }
    }
}
