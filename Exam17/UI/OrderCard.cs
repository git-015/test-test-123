using Exam17.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exam17.UI
{
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
        }

        private void OrderCard_Load(object sender, EventArgs e)
        {
            Order order = (Order)orderBindingSource.Current;

            statusLabel.Text = order.Status.Name;
            addressLabel.Text = order.RecivePoint.Address;
            dateLabel.Text = order.DateOfOrder.ToString();
            dateDostavkiLabel.Text = order.DateOfDelivery.ToString();
        }
    }
}
