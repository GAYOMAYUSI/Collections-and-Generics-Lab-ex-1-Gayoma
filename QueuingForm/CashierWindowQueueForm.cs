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

namespace QueuingForm
{
    public partial class CashierWindowQueue : Form
    {

        public CustomerView customerView = null;

        public CashierWindowQueue()
        {
            InitializeComponent();
            AutoRefresh();
        }

        private void AutoRefresh()
        {
            var timer = new Timer();
            timer.Interval = 1000; // 1 second
            timer.Tick += new EventHandler(timer1_Tick);
            timer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCahierQueue(CashierClass.CashierQueue);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCahierQueue(CashierClass.CashierQueue);
        }

        public void DisplayCahierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();
            foreach (Object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (CashierClass.CashierQueue.Count > 0)
            {
                string nextNumber = CashierClass.CashierQueue.Dequeue();
                DisplayCahierQueue(CashierClass.CashierQueue);

                if (customerView == null)
                {
                    customerView = new CustomerView();
                    customerView.Show();
                }

                customerView.SetCustomerViewText(CashierClass.CashierQueue.Count > 0 
                    ? CashierClass.CashierQueue.Peek() 
                    : "None");
            }
            else
            {
                MessageBox.Show("No customers in queue.", "Queue Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
