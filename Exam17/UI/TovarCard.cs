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
    public partial class TovarCard : UserControl
    {
        public TovarCard()
        {
            InitializeComponent();
        }

        private void myLabel1_Click(object sender, EventArgs e)
        {

        }

        private void TovarCard_Load(object sender, EventArgs e)
        {
            Tovar tovar = (Tovar)tovarBindingSource.Current;

            categoryLabel.Text += tovar.Category.Name;
            proizvodLabel.Text += tovar.Manufactuer.Name;
            postavshikLabel.Text += tovar.Destrebioter.Name;
            amountLabel.Text += tovar.Amount;

            priceWithDiscountLabel.Text = (tovar.Price * (1 - ((tovar.Discount ?? 0) / 100))).ToString();

            bool hasDiscount = (tovar.Discount ?? 0) != 0;

            if (hasDiscount) priceLabel.Font = new(priceLabel.Font.FontFamily, priceLabel.Font.Size, priceLabel.Font.Style | FontStyle.Strikeout);
            priceWithDiscountLabel.Visible = hasDiscount;

            if (tovar.Discount > 20) BackColor = ColorTranslator.FromHtml("#3CB371");
            if (tovar.Amount == 0) BackColor = ColorTranslator.FromHtml("#D3D3D3");
        }

        private void priceWithDiscountLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
