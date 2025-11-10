using System.Collections;

namespace BerceroMarcJovan
{
    public partial class Form1 : Form
    {
        Products listForm;
        Orders orders;
        ProcessOrder processOrder;
        public ICollection foodCollection;
        public ICollection drinkCollection;
        public Hashtable foodHashTable;
        public Hashtable drinkHashTable;
        public Form1()
        {
            InitializeComponent();
            foodHashTable = new Hashtable();
            drinkHashTable = new Hashtable();
            listForm = new Products(this);
            orders = new Orders(this);
            processOrder = new ProcessOrder(this);
        }

        private void View_Product_Click(object sender, EventArgs e)
        {
            listForm.ShowDialog();
        }

        private void Order_Click(object sender, EventArgs e)
        {
            orders.Set_Food_Price();
            orders.Set_Drink_Price();
            orders.ShowDialog();
            
        }
    }
}
