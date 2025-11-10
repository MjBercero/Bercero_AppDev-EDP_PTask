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
    public partial class AddFood : Form
    {
        Products listForm;
        string foodInput;
        double priceInput;
        public AddFood(Products listForm)
        {
            InitializeComponent();
            this.listForm = listForm;
        }

        private void Add_Food_Confirm_Click(object sender, EventArgs e)
        {
            try
            {
                foodInput = InputAddFood.Text;
                priceInput = double.Parse(InputFoodPrice.Text);

                if (!string.IsNullOrWhiteSpace(foodInput))
                {
                    if (!string.IsNullOrWhiteSpace(InputFoodPrice.Text))
                    {
                        if (!listForm.foodsHashTable.ContainsKey(foodInput))
                        {
                            listForm.foodsHashTable.Add(foodInput, priceInput);
                            AddFoodLabel.Text = "The food is successfully Added";
                            listForm.Food_List_Set();
                            InputAddFood.Clear();
                            InputFoodPrice.Clear();
                        }
                        else
                        {
                            AddFoodLabel.Text = "The Food Already Exist, Please Try Something New";
                        }
                    }
                    else
                    {
                        AddFoodLabel.Text = "Please Input Price";
                    }
                }
                else
                {
                    AddFoodLabel.Text = "Please Input Food";
                }
            }
            catch (Exception ex)
            {
                AddFoodLabel.Text = ex.Message;
            }
        }
    }
}
