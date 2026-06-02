namespace Exam17
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            articulDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            categoryBindingSource = new BindingSource(components);
            descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            manufactuerIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            manufactuerBindingSource = new BindingSource(components);
            destrebioterIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            destrebioterBindingSource = new BindingSource(components);
            priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            discountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            measurmentUnitIdDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            measurementUnitBindingSource = new BindingSource(components);
            nameOfPhotoDataGridViewImageColumn = new DataGridViewImageColumn();
            tovarcolDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            destrebioterDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            manufactuerDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            measurmentUnitDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ordersDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tovarBindingSource = new BindingSource(components);
            addButton = new Exam17.UI.My.MyButton();
            removeButtom = new Exam17.UI.My.MyButton();
            saveButton = new Exam17.UI.My.MyButton();
            backButton = new Exam17.UI.My.MyButton();
            searchBox = new TextBox();
            myLabel1 = new Exam17.UI.My.MyLabel();
            myLabel2 = new Exam17.UI.My.MyLabel();
            catergoryFilterBox = new ComboBox();
            myLabel3 = new Exam17.UI.My.MyLabel();
            manufactorFilterBox = new ComboBox();
            myLabel4 = new Exam17.UI.My.MyLabel();
            destribiouterFilterBox = new ComboBox();
            myLabel5 = new Exam17.UI.My.MyLabel();
            meusementUnitFilterBox = new ComboBox();
            sortBox = new Exam17.UI.My.MyComboBox();
            myLabel6 = new Exam17.UI.My.MyLabel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            flowLayoutPanel1 = new FlowLayoutPanel();
            fioClientLabel = new Exam17.UI.My.MyLabel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)manufactuerBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)destrebioterBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)measurementUnitBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // myFormHeader1
            // 
            myFormHeader1.Size = new Size(377, 98);
            myFormHeader1.Title = "MyForm";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, articulDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, categoryIdDataGridViewTextBoxColumn, descriptionDataGridViewTextBoxColumn, manufactuerIdDataGridViewTextBoxColumn, destrebioterIdDataGridViewTextBoxColumn, priceDataGridViewTextBoxColumn, discountDataGridViewTextBoxColumn, amountDataGridViewTextBoxColumn, measurmentUnitIdDataGridViewTextBoxColumn, nameOfPhotoDataGridViewImageColumn, tovarcolDataGridViewTextBoxColumn, categoryDataGridViewTextBoxColumn, destrebioterDataGridViewTextBoxColumn, manufactuerDataGridViewTextBoxColumn, measurmentUnitDataGridViewTextBoxColumn, ordersDataGridViewTextBoxColumn });
            dataGridView1.DataSource = tovarBindingSource;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(763, 229);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.Visible = false;
            // 
            // articulDataGridViewTextBoxColumn
            // 
            articulDataGridViewTextBoxColumn.DataPropertyName = "Articul";
            articulDataGridViewTextBoxColumn.HeaderText = "Articul";
            articulDataGridViewTextBoxColumn.Name = "articulDataGridViewTextBoxColumn";
            // 
            // nameDataGridViewTextBoxColumn
            // 
            nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            nameDataGridViewTextBoxColumn.HeaderText = "Name";
            nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // categoryIdDataGridViewTextBoxColumn
            // 
            categoryIdDataGridViewTextBoxColumn.DataPropertyName = "CategoryId";
            categoryIdDataGridViewTextBoxColumn.DataSource = categoryBindingSource;
            categoryIdDataGridViewTextBoxColumn.DisplayMember = "Name";
            categoryIdDataGridViewTextBoxColumn.HeaderText = "CategoryId";
            categoryIdDataGridViewTextBoxColumn.Name = "categoryIdDataGridViewTextBoxColumn";
            categoryIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            categoryIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            categoryIdDataGridViewTextBoxColumn.ValueMember = "Id";
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Models.Category);
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            // 
            // manufactuerIdDataGridViewTextBoxColumn
            // 
            manufactuerIdDataGridViewTextBoxColumn.DataPropertyName = "ManufactuerId";
            manufactuerIdDataGridViewTextBoxColumn.DataSource = manufactuerBindingSource;
            manufactuerIdDataGridViewTextBoxColumn.DisplayMember = "Name";
            manufactuerIdDataGridViewTextBoxColumn.HeaderText = "ManufactuerId";
            manufactuerIdDataGridViewTextBoxColumn.Name = "manufactuerIdDataGridViewTextBoxColumn";
            manufactuerIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            manufactuerIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            manufactuerIdDataGridViewTextBoxColumn.ValueMember = "Id";
            // 
            // manufactuerBindingSource
            // 
            manufactuerBindingSource.DataSource = typeof(Models.Manufactuer);
            // 
            // destrebioterIdDataGridViewTextBoxColumn
            // 
            destrebioterIdDataGridViewTextBoxColumn.DataPropertyName = "DestrebioterId";
            destrebioterIdDataGridViewTextBoxColumn.DataSource = destrebioterBindingSource;
            destrebioterIdDataGridViewTextBoxColumn.DisplayMember = "Name";
            destrebioterIdDataGridViewTextBoxColumn.HeaderText = "DestrebioterId";
            destrebioterIdDataGridViewTextBoxColumn.Name = "destrebioterIdDataGridViewTextBoxColumn";
            destrebioterIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            destrebioterIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            destrebioterIdDataGridViewTextBoxColumn.ValueMember = "Id";
            // 
            // destrebioterBindingSource
            // 
            destrebioterBindingSource.DataSource = typeof(Models.Destrebioter);
            // 
            // priceDataGridViewTextBoxColumn
            // 
            priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            priceDataGridViewTextBoxColumn.HeaderText = "Price";
            priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            // 
            // discountDataGridViewTextBoxColumn
            // 
            discountDataGridViewTextBoxColumn.DataPropertyName = "Discount";
            discountDataGridViewTextBoxColumn.HeaderText = "Discount";
            discountDataGridViewTextBoxColumn.Name = "discountDataGridViewTextBoxColumn";
            // 
            // amountDataGridViewTextBoxColumn
            // 
            amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            amountDataGridViewTextBoxColumn.HeaderText = "Amount";
            amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            // 
            // measurmentUnitIdDataGridViewTextBoxColumn
            // 
            measurmentUnitIdDataGridViewTextBoxColumn.DataPropertyName = "MeasurmentUnitId";
            measurmentUnitIdDataGridViewTextBoxColumn.DataSource = measurementUnitBindingSource;
            measurmentUnitIdDataGridViewTextBoxColumn.DisplayMember = "Name";
            measurmentUnitIdDataGridViewTextBoxColumn.HeaderText = "MeasurmentUnitId";
            measurmentUnitIdDataGridViewTextBoxColumn.Name = "measurmentUnitIdDataGridViewTextBoxColumn";
            measurmentUnitIdDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            measurmentUnitIdDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            measurmentUnitIdDataGridViewTextBoxColumn.ValueMember = "Id";
            // 
            // measurementUnitBindingSource
            // 
            measurementUnitBindingSource.DataSource = typeof(Models.MeasurementUnit);
            // 
            // nameOfPhotoDataGridViewImageColumn
            // 
            nameOfPhotoDataGridViewImageColumn.DataPropertyName = "NameOfPhoto";
            nameOfPhotoDataGridViewImageColumn.HeaderText = "NameOfPhoto";
            nameOfPhotoDataGridViewImageColumn.Name = "nameOfPhotoDataGridViewImageColumn";
            nameOfPhotoDataGridViewImageColumn.Visible = false;
            // 
            // tovarcolDataGridViewTextBoxColumn
            // 
            tovarcolDataGridViewTextBoxColumn.DataPropertyName = "Tovarcol";
            tovarcolDataGridViewTextBoxColumn.HeaderText = "Tovarcol";
            tovarcolDataGridViewTextBoxColumn.Name = "tovarcolDataGridViewTextBoxColumn";
            // 
            // categoryDataGridViewTextBoxColumn
            // 
            categoryDataGridViewTextBoxColumn.DataPropertyName = "Category";
            categoryDataGridViewTextBoxColumn.HeaderText = "Category";
            categoryDataGridViewTextBoxColumn.Name = "categoryDataGridViewTextBoxColumn";
            categoryDataGridViewTextBoxColumn.Visible = false;
            // 
            // destrebioterDataGridViewTextBoxColumn
            // 
            destrebioterDataGridViewTextBoxColumn.DataPropertyName = "Destrebioter";
            destrebioterDataGridViewTextBoxColumn.HeaderText = "Destrebioter";
            destrebioterDataGridViewTextBoxColumn.Name = "destrebioterDataGridViewTextBoxColumn";
            destrebioterDataGridViewTextBoxColumn.Visible = false;
            // 
            // manufactuerDataGridViewTextBoxColumn
            // 
            manufactuerDataGridViewTextBoxColumn.DataPropertyName = "Manufactuer";
            manufactuerDataGridViewTextBoxColumn.HeaderText = "Manufactuer";
            manufactuerDataGridViewTextBoxColumn.Name = "manufactuerDataGridViewTextBoxColumn";
            manufactuerDataGridViewTextBoxColumn.Visible = false;
            // 
            // measurmentUnitDataGridViewTextBoxColumn
            // 
            measurmentUnitDataGridViewTextBoxColumn.DataPropertyName = "MeasurmentUnit";
            measurmentUnitDataGridViewTextBoxColumn.HeaderText = "MeasurmentUnit";
            measurmentUnitDataGridViewTextBoxColumn.Name = "measurmentUnitDataGridViewTextBoxColumn";
            measurmentUnitDataGridViewTextBoxColumn.Visible = false;
            // 
            // ordersDataGridViewTextBoxColumn
            // 
            ordersDataGridViewTextBoxColumn.DataPropertyName = "Orders";
            ordersDataGridViewTextBoxColumn.HeaderText = "Orders";
            ordersDataGridViewTextBoxColumn.Name = "ordersDataGridViewTextBoxColumn";
            // 
            // tovarBindingSource
            // 
            tovarBindingSource.DataSource = typeof(Models.Tovar);
            // 
            // addButton
            // 
            addButton.Font = new Font("Comic Sans MS", 9F);
            addButton.Location = new Point(12, 478);
            addButton.Name = "addButton";
            addButton.Size = new Size(140, 23);
            addButton.TabIndex = 1;
            addButton.Text = "Добавить товар";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // removeButtom
            // 
            removeButtom.Font = new Font("Comic Sans MS", 9F);
            removeButtom.Location = new Point(158, 478);
            removeButtom.Name = "removeButtom";
            removeButtom.Size = new Size(75, 23);
            removeButtom.TabIndex = 1;
            removeButtom.Text = "Удалить";
            removeButtom.UseVisualStyleBackColor = true;
            removeButtom.Click += removeButtom_Click;
            // 
            // saveButton
            // 
            saveButton.Font = new Font("Comic Sans MS", 9F);
            saveButton.Location = new Point(239, 478);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(101, 23);
            saveButton.TabIndex = 1;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // backButton
            // 
            backButton.Font = new Font("Comic Sans MS", 9F);
            backButton.Location = new Point(713, 478);
            backButton.Name = "backButton";
            backButton.Size = new Size(75, 23);
            backButton.TabIndex = 1;
            backButton.Text = "Назад";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // searchBox
            // 
            searchBox.Location = new Point(12, 136);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(776, 23);
            searchBox.TabIndex = 2;
            searchBox.TextChanged += searchBox_TextChanged;
            // 
            // myLabel1
            // 
            myLabel1.AutoSize = true;
            myLabel1.Font = new Font("Comic Sans MS", 9F);
            myLabel1.Location = new Point(12, 118);
            myLabel1.Name = "myLabel1";
            myLabel1.Size = new Size(46, 17);
            myLabel1.TabIndex = 3;
            myLabel1.Text = "Поиск";
            // 
            // myLabel2
            // 
            myLabel2.AutoSize = true;
            myLabel2.Font = new Font("Comic Sans MS", 9F);
            myLabel2.Location = new Point(12, 162);
            myLabel2.Name = "myLabel2";
            myLabel2.Size = new Size(67, 17);
            myLabel2.TabIndex = 4;
            myLabel2.Text = "Категория";
            // 
            // catergoryFilterBox
            // 
            catergoryFilterBox.DataSource = categoryBindingSource;
            catergoryFilterBox.DisplayMember = "Name";
            catergoryFilterBox.FormattingEnabled = true;
            catergoryFilterBox.Location = new Point(12, 180);
            catergoryFilterBox.Name = "catergoryFilterBox";
            catergoryFilterBox.Size = new Size(121, 23);
            catergoryFilterBox.TabIndex = 5;
            catergoryFilterBox.ValueMember = "Id";
            catergoryFilterBox.SelectedIndexChanged += catergoryFilterBox_SelectedIndexChanged_1;
            // 
            // myLabel3
            // 
            myLabel3.AutoSize = true;
            myLabel3.Font = new Font("Comic Sans MS", 9F);
            myLabel3.Location = new Point(139, 162);
            myLabel3.Name = "myLabel3";
            myLabel3.Size = new Size(99, 17);
            myLabel3.TabIndex = 4;
            myLabel3.Text = "Производитель";
            // 
            // manufactorFilterBox
            // 
            manufactorFilterBox.DataSource = manufactuerBindingSource;
            manufactorFilterBox.DisplayMember = "Name";
            manufactorFilterBox.FormattingEnabled = true;
            manufactorFilterBox.Location = new Point(139, 180);
            manufactorFilterBox.Name = "manufactorFilterBox";
            manufactorFilterBox.Size = new Size(121, 23);
            manufactorFilterBox.TabIndex = 5;
            manufactorFilterBox.ValueMember = "Id";
            manufactorFilterBox.SelectedIndexChanged += manufactorFilterBox_SelectedIndexChanged;
            // 
            // myLabel4
            // 
            myLabel4.AutoSize = true;
            myLabel4.Font = new Font("Comic Sans MS", 9F);
            myLabel4.Location = new Point(268, 162);
            myLabel4.Name = "myLabel4";
            myLabel4.Size = new Size(75, 17);
            myLabel4.TabIndex = 4;
            myLabel4.Text = "Постовщик";
            // 
            // destribiouterFilterBox
            // 
            destribiouterFilterBox.DataSource = destrebioterBindingSource;
            destribiouterFilterBox.DisplayMember = "Name";
            destribiouterFilterBox.FormattingEnabled = true;
            destribiouterFilterBox.Location = new Point(268, 180);
            destribiouterFilterBox.Name = "destribiouterFilterBox";
            destribiouterFilterBox.Size = new Size(121, 23);
            destribiouterFilterBox.TabIndex = 5;
            destribiouterFilterBox.ValueMember = "Id";
            destribiouterFilterBox.SelectedIndexChanged += destribiouterFilterBox_SelectedIndexChanged;
            // 
            // myLabel5
            // 
            myLabel5.AutoSize = true;
            myLabel5.Font = new Font("Comic Sans MS", 9F);
            myLabel5.Location = new Point(395, 162);
            myLabel5.Name = "myLabel5";
            myLabel5.Size = new Size(92, 17);
            myLabel5.TabIndex = 4;
            myLabel5.Text = "Ед. Измерения";
            // 
            // meusementUnitFilterBox
            // 
            meusementUnitFilterBox.DataSource = measurementUnitBindingSource;
            meusementUnitFilterBox.DisplayMember = "Name";
            meusementUnitFilterBox.FormattingEnabled = true;
            meusementUnitFilterBox.Location = new Point(395, 180);
            meusementUnitFilterBox.Name = "meusementUnitFilterBox";
            meusementUnitFilterBox.Size = new Size(121, 23);
            meusementUnitFilterBox.TabIndex = 5;
            meusementUnitFilterBox.ValueMember = "Id";
            meusementUnitFilterBox.SelectedIndexChanged += meusementUnitFilterBox_SelectedIndexChanged;
            // 
            // sortBox
            // 
            sortBox.Font = new Font("Comic Sans MS", 9F);
            sortBox.FormattingEnabled = true;
            sortBox.Items.AddRange(new object[] { "Без сортировки", "По возростанию", "По убыванию" });
            sortBox.Location = new Point(610, 180);
            sortBox.Name = "sortBox";
            sortBox.Size = new Size(178, 25);
            sortBox.TabIndex = 6;
            sortBox.SelectedIndexChanged += myComboBox1_SelectedIndexChanged;
            // 
            // myLabel6
            // 
            myLabel6.AutoSize = true;
            myLabel6.Font = new Font("Comic Sans MS", 9F);
            myLabel6.Location = new Point(610, 162);
            myLabel6.Name = "myLabel6";
            myLabel6.Size = new Size(181, 17);
            myLabel6.TabIndex = 7;
            myLabel6.Text = "Сортировка по итоговой цене";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 209);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(777, 263);
            tabControl1.TabIndex = 8;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(769, 235);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Таблица";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(flowLayoutPanel1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(769, 235);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Карточки";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(763, 229);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // fioClientLabel
            // 
            fioClientLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fioClientLabel.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            fioClientLabel.Location = new Point(395, 9);
            fioClientLabel.Name = "fioClientLabel";
            fioClientLabel.RightToLeft = RightToLeft.Yes;
            fioClientLabel.Size = new Size(395, 30);
            fioClientLabel.TabIndex = 9;
            fioClientLabel.Text = "myLabel7";
            fioClientLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 515);
            Controls.Add(fioClientLabel);
            Controls.Add(tabControl1);
            Controls.Add(myLabel6);
            Controls.Add(sortBox);
            Controls.Add(meusementUnitFilterBox);
            Controls.Add(destribiouterFilterBox);
            Controls.Add(manufactorFilterBox);
            Controls.Add(catergoryFilterBox);
            Controls.Add(myLabel5);
            Controls.Add(myLabel4);
            Controls.Add(myLabel3);
            Controls.Add(myLabel2);
            Controls.Add(myLabel1);
            Controls.Add(searchBox);
            Controls.Add(backButton);
            Controls.Add(saveButton);
            Controls.Add(removeButtom);
            Controls.Add(addButton);
            Name = "MainForm";
            Text = "Панель управления";
            Load += Form1_Load;
            Controls.SetChildIndex(addButton, 0);
            Controls.SetChildIndex(removeButtom, 0);
            Controls.SetChildIndex(saveButton, 0);
            Controls.SetChildIndex(backButton, 0);
            Controls.SetChildIndex(searchBox, 0);
            Controls.SetChildIndex(myLabel1, 0);
            Controls.SetChildIndex(myLabel2, 0);
            Controls.SetChildIndex(myLabel3, 0);
            Controls.SetChildIndex(myLabel4, 0);
            Controls.SetChildIndex(myLabel5, 0);
            Controls.SetChildIndex(catergoryFilterBox, 0);
            Controls.SetChildIndex(manufactorFilterBox, 0);
            Controls.SetChildIndex(destribiouterFilterBox, 0);
            Controls.SetChildIndex(meusementUnitFilterBox, 0);
            Controls.SetChildIndex(sortBox, 0);
            Controls.SetChildIndex(myLabel6, 0);
            Controls.SetChildIndex(myFormHeader1, 0);
            Controls.SetChildIndex(tabControl1, 0);
            Controls.SetChildIndex(fioClientLabel, 0);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)manufactuerBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)destrebioterBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)measurementUnitBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource tovarBindingSource;
        private UI.My.MyButton addButton;
        private UI.My.MyButton removeButtom;
        private UI.My.MyButton saveButton;
        private UI.My.MyButton backButton;
        private BindingSource categoryBindingSource;
        private BindingSource manufactuerBindingSource;
        private BindingSource destrebioterBindingSource;
        private BindingSource measurementUnitBindingSource;
        private TextBox searchBox;
        private UI.My.MyLabel myLabel1;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn articulDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn categoryIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn manufactuerIdDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn destrebioterIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn discountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn measurmentUnitIdDataGridViewTextBoxColumn;
        private DataGridViewImageColumn nameOfPhotoDataGridViewImageColumn;
        private DataGridViewTextBoxColumn tovarcolDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn categoryDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn destrebioterDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn manufactuerDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn measurmentUnitDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ordersDataGridViewTextBoxColumn;
        private UI.My.MyLabel myLabel2;
        private ComboBox catergoryFilterBox;
        private UI.My.MyLabel myLabel3;
        private ComboBox manufactorFilterBox;
        private UI.My.MyLabel myLabel4;
        private ComboBox destribiouterFilterBox;
        private UI.My.MyLabel myLabel5;
        private ComboBox meusementUnitFilterBox;
        private UI.My.MyComboBox sortBox;
        private UI.My.MyLabel myLabel6;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private UI.My.MyLabel fioClientLabel;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
