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
    public partial class Orders : Form
    {
        public Form1 mainForm;
        public Orders (Form1 form1)
        {
            InitializeComponent();
            this.mainForm = form1;
        }
        public void Set_Food_Price()
        {
            mainForm.foodCollection = mainForm.foodHashTable.Keys;
            FoodPriceList.Items.Clear();
            foreach (string key in mainForm.foodCollection)
            {
                if (mainForm.foodHashTable[key] != null)
                {
                    double price = Convert.ToDouble(mainForm.foodHashTable[key]);
                    FoodPriceList.Items.Add($"{key} - {price:C}");
                }
                else { FoodPriceList.Items.Add("empty");
                    MessageBox.Show("none");
                }
            }
        }
        public void Set_Drink_Price()
        {
            mainForm.drinkCollection = mainForm.drinkHashTable.Keys;
            DrinkPriceList.Items.Clear();
            foreach (string key in mainForm.drinkCollection)
            {
                if (mainForm.drinkHashTable[key] != null)
                {
                    double price = Convert.ToDouble(mainForm.drinkHashTable[key]);
                    DrinkPriceList.Items.Add($"{key} - {price:C}");
                }
                else
                {
                    DrinkPriceList.Items.Add("empty");
                    MessageBox.Show("none");
                }
            }
        }
        private void Order_Product_Click(object sender, EventArgs e)
        {
            ProcessOrder processOrder = new ProcessOrder(mainForm);
            processOrder.ShowDialog();
        }
    }
}
