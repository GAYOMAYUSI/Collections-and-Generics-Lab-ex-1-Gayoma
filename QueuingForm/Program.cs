using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueuingForm
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            QueuingForm queuingForm = new QueuingForm();
            CashierWindowQueue cashierForm = new CashierWindowQueue();

            cashierForm.Show();

            // run the main form (student side)
            Application.Run(queuingForm);

            Application.Run(new QueuingForm());
        }
    }
}
