using Exam17.Models;
using Microsoft.EntityFrameworkCore;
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
    public partial class AutorizationForm : MyForm
    {
        public AutorizationForm()
        {
            InitializeComponent();
        }

        private AMakarovExam3Context context;

        private void AutorizationForm_Load(object sender, EventArgs e)
        {
            context = new();
            context.Database.EnsureCreated();

            context.Clients.Load();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void Login()
        {
            var client = context.Clients.Where(x => x.Login == loginBox.Text && x.Password == passwordBox.Text).FirstOrDefault();

            if (client == null)
            {
                MessageBox.Show("Логин или пароль неверны");
                return;
            }

            new MainForm(client).Show();
            Hide();
        }

        private void loginGuestButton_Click(object sender, EventArgs e)
        {
            new MainForm(null).Show();
            Hide();
        }
    }
}
