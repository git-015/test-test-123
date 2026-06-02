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

namespace Exam17.Forms
{
    public partial class EditForm : MyForm
    {
        public event System.Action onSave;

        public EditForm()
        {
            InitializeComponent();
        }

        private void saveButton_Click(object sender, EventArgs e) => Save();

        private void EditForm_Load(object sender, EventArgs e)
        {




        }

        private void Save()
        {
            onSave?.Invoke();
            Hide();
        }

        private void myFormHeader1_Load(object sender, EventArgs e)
        {

        }

        private void choosePhotoButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Images| .png;.jpeg";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Image image = Image.FromFile(dialog.FileName);
                    if (image.Width > 350 || image.Height > 350)
                    {
                        MessageBox.Show("Максимальный размер фотографии 350х350");
                    }

                    byte[] imageBytes = File.ReadAllBytes(dialog.FileName);

                    ((Tovar)tovarBindingSource.Current).NameOfPhoto = imageBytes;
                }
            } 
        }
    }
}
