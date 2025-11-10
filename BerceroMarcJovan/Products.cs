using System;
using System.Collections;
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

    public partial class Products : Form
    {
        Form1 form1;
        public Hashtable foodsHashTable;
        public Hashtable drinksHashTable;
        public Products(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
            foodsHashTable = form1.foodHashTable;
            drinksHashTable = form1.drinkHashTable;

        }
        public void Food_List_Set()
        {
            FoodsList.Items.Clear();
            form1.foodCollection = form1.foodHashTable.Keys;
            foreach (string key in form1.foodCollection)
            {
                FoodsList.Items.Add(key);
            }
        }
        public void Drink_List_Set()
        {
            DrinkList.Items.Clear();
            form1.drinkCollection = form1.drinkHashTable.Keys;
            foreach (string key in form1.drinkCollection)
            {
                DrinkList.Items.Add(key);
            }
        }

        private void Add_Food_Click(object sender, EventArgs e)
        {
            AddFood addFood = new AddFood(this);
            addFood.ShowDialog();
        }

        private void Add_Drink_Click(object sender, EventArgs e)
        {
            AddDrink addDrink = new AddDrink(this);
            addDrink.ShowDialog();
        }

        private void Delete_Drink_Click(object sender, EventArgs e)
        {
            RemoveDrink removeDrink = new RemoveDrink(this);
            removeDrink.ShowDialog();
        }

        private void Delete_Food_Click(object sender, EventArgs e)
        {
            RemoveFood removeFood = new RemoveFood(this);
            removeFood.ShowDialog();
        }
    }
}
