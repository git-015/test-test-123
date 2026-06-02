using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exam17.UI.My
{
    public partial class MyComboBox : ComboBox
    {
        public MyComboBox()
        {
            InitializeComponent();
            Font = new Font("Comic Sans MS", Font.Size);
        }
    }
}
