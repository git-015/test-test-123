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
    public partial class MyFormHeader : UserControl
    {
        public string Title { get => myLabel1.Text; set => myLabel1.Text = value; }

        public MyFormHeader()
        {
            InitializeComponent();
        }

        private void MyFormHeader_Load(object sender, EventArgs e)
        {
            
        }
    }
}
