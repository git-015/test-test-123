using Exam17.Forms;
using Exam17.Models;
using Exam17.UI;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace Exam17
{
    public partial class MainForm : MyForm
    {

        public MainForm(Client client)
        {
            InitializeComponent();
            this.client = client;
        }

        private readonly Client client;
        private AMakarovExam3Context context;

        private void Form1_Load(object sender, EventArgs e)
        {
            context = new();
            context.Database.EnsureCreated();

            context.Manufactuers.Load();
            context.MeasurementUnits.Load();
            context.Categories.Load();
            context.Destrebioters.Load();

            context.Tovars.Load();

            manufactuerBindingSource.DataSource = context.Manufactuers.Local.ToBindingList();
            measurementUnitBindingSource.DataSource = context.MeasurementUnits.Local.ToBindingList();
            categoryBindingSource.DataSource = context.Categories.Local.ToBindingList();
            destrebioterBindingSource.DataSource = context.Destrebioters.Local.ToBindingList();

            tovarBindingSource.DataSource = context.Tovars.Local.ToBindingList();

            Lock();
            FillFilterBoxes();

            fioClientLabel.Text = client == null ? "Гость" : client.Fio;
        }

        public enum ClientRole { guest, user, manager, administrator }

        private void Lock()
        {
            ClientRole clientRole = ClientRole.guest;
            if (client != null) clientRole = (ClientRole)client.RoleId;

            addButton.Enabled = clientRole >= ClientRole.manager;
            removeButtom.Enabled = clientRole >= ClientRole.manager;
            saveButton.Enabled = clientRole >= ClientRole.manager;

            searchBox.Enabled = clientRole > ClientRole.user;

            dataGridView1.ReadOnly = clientRole < ClientRole.administrator;
            sortBox.Enabled = clientRole >= ClientRole.manager;

            catergoryFilterBox.Enabled = clientRole >= ClientRole.manager;
            manufactorFilterBox.Enabled = clientRole >= ClientRole.manager;
            destribiouterFilterBox.Enabled = clientRole >= ClientRole.manager;
            meusementUnitFilterBox.Enabled = clientRole >= ClientRole.manager;
        }

        private void Populate()
        {
            foreach (Tovar tovar in tovarBindingSource.List)
            {
                TovarCard tovarCard = new TovarCard();
                tovarCard.tovarBindingSource.DataSource = tovar;
                flowLayoutPanel1.Controls.Add(tovarCard);

            }

            flowLayoutPanel1.Refresh();
        }

        private void FillFilterBoxes()
        {
            var categories = categoryBindingSource.List;
            categories.Insert(0, new Category { Name = "Все категории", Id = 0 });
            catergoryFilterBox.DataSource = categories;

            var manufactores = manufactuerBindingSource.List;
            manufactores.Insert(0, new Manufactuer { Name = "Все производители", Id = 0 });
            manufactorFilterBox.DataSource = manufactores;

            var destrebioters = destrebioterBindingSource.List;
            destrebioters.Insert(0, new Destrebioter { Name = "Все поставщики", Id = 0 });
            destribiouterFilterBox.DataSource = destrebioters;

            var measurementUnits = measurementUnitBindingSource.List;
            measurementUnits.Insert(0, new MeasurementUnit { Name = "Все еденицы измерения", Id = 0 });
            meusementUnitFilterBox.DataSource = measurementUnits;

        }

        private void ApplyFilter()
        {
            string searchQuery = searchBox.Text.ToLower();
            IQueryable<Tovar> query = context.Tovars;

            if (!string.IsNullOrEmpty(searchBox.Text))
            {
                query = query.Where(x => x.Name.ToLower().Contains(searchQuery) ||
                (x.Category != null && x.Category.Name.ToLower().Contains(searchQuery)) ||
                (x.Manufactuer != null && x.Manufactuer.Name.ToLower().Contains(searchQuery)) ||
                (x.Destrebioter != null && x.Destrebioter.Name.ToLower().Contains(searchQuery)) ||
                (x.MeasurmentUnit != null && x.MeasurmentUnit.Name.ToLower().Contains(searchQuery))
                );

            }

            if (catergoryFilterBox.SelectedIndex > 0)
            {
                Category category = catergoryFilterBox.SelectedItem as Category;
                query = query.Where(x => x.CategoryId == category.Id);
            }

            if (manufactorFilterBox.SelectedIndex > 0)
            {
                Manufactuer manufactuer = manufactorFilterBox.SelectedItem as Manufactuer;
                query = query.Where(x => x.ManufactuerId == manufactuer.Id);
            }

            if (destribiouterFilterBox.SelectedIndex > 0)
            {
                Destrebioter destrebioter = destribiouterFilterBox.SelectedItem as Destrebioter;
                query = query.Where(x => x.DestrebioterId == destrebioter.Id);
            }

            if (meusementUnitFilterBox.SelectedIndex > 0)
            {
                MeasurementUnit measurementUnit = meusementUnitFilterBox.SelectedItem as MeasurementUnit;
                query = query.Where(x => x.MeasurmentUnitId == measurementUnit.Id);
            }

            if (sortBox.SelectedIndex == 1) query = query.OrderBy(x => x.Price * (1 - (x.Discount ?? 0) / 100m));
            else if (sortBox.SelectedIndex == 2) query = query.OrderByDescending(x => x.Price * (1 - (x.Discount ?? 0) / 100m));

            tovarBindingSource.DataSource = query.ToList();

            if (tabControl1.SelectedIndex == 1) Populate();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            EditForm editForm = new EditForm();
            editForm.manufactuerBindingSource.DataSource = manufactuerBindingSource.DataSource;
            editForm.categoryBindingSource.DataSource = categoryBindingSource.DataSource;
            editForm.destrebioterBindingSource.DataSource = destrebioterBindingSource.DataSource;
            editForm.measurementUnitBindingSource.DataSource = measurementUnitBindingSource.DataSource;

            editForm.tovarBindingSource.DataSource = tovarBindingSource.AddNew();
            editForm.onSave += Save;

            editForm.ShowDialog();
        }


        private void editButton_Click(object sender, EventArgs e)
        {

        }

        private void Save()
        {
            context.SaveChanges();

        }

        private void removeButtom_Click(object sender, EventArgs e)
        {

        }

        private void saveButton_Click(object sender, EventArgs e)
        {

        }

        private void backButton_Click(object sender, EventArgs e)
        {
            new AutorizationForm().Show();
            Hide();
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void catergoryFilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void catergoryFilterBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void destribiouterFilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void meusementUnitFilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void manufactorFilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void myComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            EditForm editForm = new EditForm();
            editForm.manufactuerBindingSource.DataSource = manufactuerBindingSource.DataSource;
            editForm.categoryBindingSource.DataSource = categoryBindingSource.DataSource;
            editForm.destrebioterBindingSource.DataSource = destrebioterBindingSource.DataSource;
            editForm.measurementUnitBindingSource.DataSource = measurementUnitBindingSource.DataSource;

            editForm.tovarBindingSource.DataSource = tovarBindingSource.Current;
            editForm.onSave += Save;

            editForm.ShowDialog();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                ApplyFilter();
                Populate();
            }
        }
    }
}
