using System;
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
    public partial class QueuingForm : Form
    {

        public CashierClass cashierClass = new CashierClass();

        public QueuingForm()
        {
            InitializeComponent();
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            lblQueue.Text = cashierClass.CashierGeneratedNumber("P - ");
            CashierClass.getNumberInQueue = lblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
        }

        private void btnCashieQueue_Click(object sender, EventArgs e)
        {
            this.Hide();
            CashierWindowQueue cashierWindowQueue = new CashierWindowQueue();
            cashierWindowQueue.ShowDialog();
        }
    }
}
