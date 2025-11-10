using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BerceroMarcJovan
{
    public partial class ProcessOrder : Form
    {
        Form1 form1;
        string addOrder;
        string removeOrder;
        string fullName;
        string fullPath;
        string fileName;
        string desktopPath;
        double totalPrice = 0.0;
        double payment;
        double totalChange;
        ICollection Order;
        Hashtable inputOrder;

        public ProcessOrder(Form1 form1)
        {
            InitializeComponent();
            this.form1 = form1;
            inputOrder = new Hashtable();
        }

        public void Order_List_Set()
        {
            Processed_Order_List.Items.Clear();
            totalPrice = 0;

            foreach (string key in inputOrder.Keys)
            {
                var itemData = (Tuple<int, double>)inputOrder[key];
                int quantity = itemData.Item1;
                double price = itemData.Item2;
                double subtotal = quantity * price;

                Processed_Order_List.Items.Add($"{key} x{quantity} - {subtotal:C}");
                totalPrice += subtotal;
            }

            Total.Text = $"{totalPrice:C}";
        }

        private void Remove_Order_Click(object sender, EventArgs e)
        {
            string removeOrder = SelectOrder.Text;

            if (string.IsNullOrWhiteSpace(removeOrder))
            {
                MessageBox.Show("Please enter an item name to remove.");
                return;
            }

            if (inputOrder.ContainsKey(removeOrder))
            {
                var current = (Tuple<int, double>)inputOrder[removeOrder];
                int newQty = current.Item1 - 1;

                if (newQty > 0)
                {
                    inputOrder[removeOrder] = new Tuple<int, double>(newQty, current.Item2);
                }
                else
                {
                    inputOrder.Remove(removeOrder);
                }

                MessageBox.Show($"{removeOrder} has been removed from your order.");
                Order_List_Set();
            }
            else
            {
                MessageBox.Show("Item not found in the current order list.");
            }
            SelectOrder.Clear();
        }

        private void Add_Order_Click(object sender, EventArgs e)
        {
            string addOrder = SelectOrder.Text;
            double value;

            if (form1.foodHashTable.ContainsKey(addOrder))
            {
                value = Convert.ToDouble(form1.foodHashTable[addOrder]);
            }
            else if (form1.drinkHashTable.ContainsKey(addOrder))
            {
                value = Convert.ToDouble(form1.drinkHashTable[addOrder]);
            }
            else
            {
                MessageBox.Show("Item not found in food or drink list.");
                return;
            }

            if (inputOrder.ContainsKey(addOrder))
            {
                var current = (Tuple<int, double>)inputOrder[addOrder];
                int newQty = current.Item1 + 1;
                inputOrder[addOrder] = new Tuple<int, double>(newQty, current.Item2);
            }
            else
            {
                inputOrder[addOrder] = new Tuple<int, double>(1, value);
            }

            Order_List_Set();
            SelectOrder.Clear();
        }
        public string Order_List_To_Text()
        {
            if (Processed_Order_List.Items.Count == 0)
                return "No items in the order.";

            StringBuilder sb = new StringBuilder();

            foreach (ListViewItem item in Processed_Order_List.Items)
            {
                sb.AppendLine(item.Text);
            }

            return sb.ToString();
        }

        private void Pay_Click(object sender, EventArgs e)
        {
            payment = Convert.ToDouble(PaymentAmount.Text);
            totalChange = payment - totalPrice;
            PaymentChange.Text = $"₱{totalChange.ToString():N2}";
        }

        private void Print_Order_Click(object sender, EventArgs e)
        {
            desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            try
            {

                fullName = CustomerName.Text;
                fileName = fullName + ".txt";
                fullPath = Path.Combine(desktopPath, fullName);

                using (StreamWriter addInput = new StreamWriter(fullPath))
                {
                    addInput.WriteLine("Customer Name: " + fullName);
                    addInput.WriteLine("Orders: \n" + Order_List_To_Text() + "\n- - - - - - - - - - - - - - - - - - - - - -\n");
                    addInput.WriteLine("Total: " + totalPrice);
                    addInput.WriteLine("Payment: " + payment);
                    addInput.WriteLine("Change: " + totalChange);
                }
                MessageBox.Show("The Order of customer: " + fullName + "\nis sucessfully Registered!!");
            }

            catch (FormatException ax)
            {
                MessageBox.Show("Error Occur!!\n  Please Input numbers on Student no., Age, and Contact no.");
            }

            catch (Exception ix)
            {
                MessageBox.Show("Error Occur!!\n  " + ix.Message);
            }
        }

        
    }
}
