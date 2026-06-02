namespace Exam17.Forms
{
    partial class EditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditForm));
            myLabel1 = new Exam17.UI.My.MyLabel();
            myTextBox1 = new Exam17.UI.My.MyTextBox();
            tovarBindingSource = new BindingSource(components);
            myLabel2 = new Exam17.UI.My.MyLabel();
            myTextBox2 = new Exam17.UI.My.MyTextBox();
            myComboBox1 = new Exam17.UI.My.MyComboBox();
            categoryBindingSource = new BindingSource(components);
            myLabel3 = new Exam17.UI.My.MyLabel();
            myLabel4 = new Exam17.UI.My.MyLabel();
            myComboBox2 = new Exam17.UI.My.MyComboBox();
            manufactuerBindingSource = new BindingSource(components);
            myLabel5 = new Exam17.UI.My.MyLabel();
            myComboBox3 = new Exam17.UI.My.MyComboBox();
            destrebioterBindingSource = new BindingSource(components);
            myLabel6 = new Exam17.UI.My.MyLabel();
            myComboBox4 = new Exam17.UI.My.MyComboBox();
            measurementUnitBindingSource = new BindingSource(components);
            richTextBox1 = new RichTextBox();
            myLabel7 = new Exam17.UI.My.MyLabel();
            myLabel8 = new Exam17.UI.My.MyLabel();
            myLabel9 = new Exam17.UI.My.MyLabel();
            myLabel10 = new Exam17.UI.My.MyLabel();
            pictureBox1 = new PictureBox();
            choosePhotoButton = new Exam17.UI.My.MyButton();
            saveButton = new Exam17.UI.My.MyButton();
            numericUpDown1 = new NumericUpDown();
            numericUpDown3 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)manufactuerBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)destrebioterBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)measurementUnitBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // myFormHeader1
            // 
            myFormHeader1.Size = new Size(720, 98);
            myFormHeader1.Title = "Форма редактироватся товара";
            myFormHeader1.Load += myFormHeader1_Load;
            // 
            // myLabel1
            // 
            myLabel1.AutoSize = true;
            myLabel1.Font = new Font("Comic Sans MS", 9F);
            myLabel1.Location = new Point(16, 131);
            myLabel1.Name = "myLabel1";
            myLabel1.Size = new Size(56, 17);
            myLabel1.TabIndex = 0;
            myLabel1.Text = "Артикул";
            // 
            // myTextBox1
            // 
            myTextBox1.DataBindings.Add(new Binding("Text", tovarBindingSource, "Articul", true));
            myTextBox1.Font = new Font("Comic Sans MS", 9F);
            myTextBox1.Location = new Point(16, 149);
            myTextBox1.Name = "myTextBox1";
            myTextBox1.Size = new Size(100, 24);
            myTextBox1.TabIndex = 1;
            // 
            // tovarBindingSource
            // 
            tovarBindingSource.DataSource = typeof(Models.Tovar);
            // 
            // myLabel2
            // 
            myLabel2.AutoSize = true;
            myLabel2.Font = new Font("Comic Sans MS", 9F);
            myLabel2.Location = new Point(16, 175);
            myLabel2.Name = "myLabel2";
            myLabel2.Size = new Size(61, 17);
            myLabel2.TabIndex = 0;
            myLabel2.Text = "Название";
            // 
            // myTextBox2
            // 
            myTextBox2.DataBindings.Add(new Binding("Text", tovarBindingSource, "Name", true));
            myTextBox2.Font = new Font("Comic Sans MS", 9F);
            myTextBox2.Location = new Point(16, 193);
            myTextBox2.Name = "myTextBox2";
            myTextBox2.Size = new Size(154, 24);
            myTextBox2.TabIndex = 1;
            // 
            // myComboBox1
            // 
            myComboBox1.DataBindings.Add(new Binding("SelectedValue", tovarBindingSource, "CategoryId", true));
            myComboBox1.DataSource = categoryBindingSource;
            myComboBox1.DisplayMember = "Name";
            myComboBox1.Font = new Font("Comic Sans MS", 9F);
            myComboBox1.FormattingEnabled = true;
            myComboBox1.Location = new Point(229, 149);
            myComboBox1.Name = "myComboBox1";
            myComboBox1.Size = new Size(121, 25);
            myComboBox1.TabIndex = 2;
            myComboBox1.ValueMember = "Id";
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Models.Category);
            // 
            // myLabel3
            // 
            myLabel3.AutoSize = true;
            myLabel3.Font = new Font("Comic Sans MS", 9F);
            myLabel3.Location = new Point(229, 131);
            myLabel3.Name = "myLabel3";
            myLabel3.Size = new Size(67, 17);
            myLabel3.TabIndex = 0;
            myLabel3.Text = "Категория";
            // 
            // myLabel4
            // 
            myLabel4.AutoSize = true;
            myLabel4.Font = new Font("Comic Sans MS", 9F);
            myLabel4.Location = new Point(356, 131);
            myLabel4.Name = "myLabel4";
            myLabel4.Size = new Size(91, 17);
            myLabel4.TabIndex = 0;
            myLabel4.Text = "Производтель";
            // 
            // myComboBox2
            // 
            myComboBox2.DataBindings.Add(new Binding("SelectedValue", tovarBindingSource, "ManufactuerId", true));
            myComboBox2.DataSource = manufactuerBindingSource;
            myComboBox2.DisplayMember = "Name";
            myComboBox2.Font = new Font("Comic Sans MS", 9F);
            myComboBox2.FormattingEnabled = true;
            myComboBox2.Location = new Point(356, 149);
            myComboBox2.Name = "myComboBox2";
            myComboBox2.Size = new Size(121, 25);
            myComboBox2.TabIndex = 2;
            myComboBox2.ValueMember = "Id";
            // 
            // manufactuerBindingSource
            // 
            manufactuerBindingSource.DataSource = typeof(Models.Manufactuer);
            // 
            // myLabel5
            // 
            myLabel5.AutoSize = true;
            myLabel5.Font = new Font("Comic Sans MS", 9F);
            myLabel5.Location = new Point(228, 175);
            myLabel5.Name = "myLabel5";
            myLabel5.Size = new Size(75, 17);
            myLabel5.TabIndex = 0;
            myLabel5.Text = "Постовщик";
            // 
            // myComboBox3
            // 
            myComboBox3.DataBindings.Add(new Binding("SelectedValue", tovarBindingSource, "DestrebioterId", true));
            myComboBox3.DataSource = destrebioterBindingSource;
            myComboBox3.DisplayMember = "Name";
            myComboBox3.Font = new Font("Comic Sans MS", 9F);
            myComboBox3.FormattingEnabled = true;
            myComboBox3.Location = new Point(228, 193);
            myComboBox3.Name = "myComboBox3";
            myComboBox3.Size = new Size(121, 25);
            myComboBox3.TabIndex = 2;
            myComboBox3.ValueMember = "Id";
            // 
            // destrebioterBindingSource
            // 
            destrebioterBindingSource.DataSource = typeof(Models.Destrebioter);
            // 
            // myLabel6
            // 
            myLabel6.AutoSize = true;
            myLabel6.Font = new Font("Comic Sans MS", 9F);
            myLabel6.Location = new Point(356, 175);
            myLabel6.Name = "myLabel6";
            myLabel6.Size = new Size(92, 17);
            myLabel6.TabIndex = 0;
            myLabel6.Text = "Ед. Измерения";
            // 
            // myComboBox4
            // 
            myComboBox4.DataBindings.Add(new Binding("SelectedValue", tovarBindingSource, "MeasurmentUnitId", true));
            myComboBox4.DataSource = measurementUnitBindingSource;
            myComboBox4.DisplayMember = "Name";
            myComboBox4.Font = new Font("Comic Sans MS", 9F);
            myComboBox4.FormattingEnabled = true;
            myComboBox4.Location = new Point(356, 193);
            myComboBox4.Name = "myComboBox4";
            myComboBox4.Size = new Size(121, 25);
            myComboBox4.TabIndex = 2;
            myComboBox4.ValueMember = "Id";
            // 
            // measurementUnitBindingSource
            // 
            measurementUnitBindingSource.DataSource = typeof(Models.MeasurementUnit);
            // 
            // richTextBox1
            // 
            richTextBox1.DataBindings.Add(new Binding("Text", tovarBindingSource, "Description", true));
            richTextBox1.Location = new Point(16, 239);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(154, 148);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // myLabel7
            // 
            myLabel7.AutoSize = true;
            myLabel7.Font = new Font("Comic Sans MS", 9F);
            myLabel7.Location = new Point(16, 221);
            myLabel7.Name = "myLabel7";
            myLabel7.Size = new Size(67, 17);
            myLabel7.TabIndex = 0;
            myLabel7.Text = "Описание";
            // 
            // myLabel8
            // 
            myLabel8.AutoSize = true;
            myLabel8.Font = new Font("Comic Sans MS", 9F);
            myLabel8.Location = new Point(228, 221);
            myLabel8.Name = "myLabel8";
            myLabel8.Size = new Size(36, 17);
            myLabel8.TabIndex = 0;
            myLabel8.Text = "Цена";
            // 
            // myLabel9
            // 
            myLabel9.AutoSize = true;
            myLabel9.Font = new Font("Comic Sans MS", 9F);
            myLabel9.Location = new Point(356, 221);
            myLabel9.Name = "myLabel9";
            myLabel9.Size = new Size(48, 17);
            myLabel9.TabIndex = 0;
            myLabel9.Text = "Скидка";
            // 
            // myLabel10
            // 
            myLabel10.AutoSize = true;
            myLabel10.Font = new Font("Comic Sans MS", 9F);
            myLabel10.Location = new Point(228, 265);
            myLabel10.Name = "myLabel10";
            myLabel10.Size = new Size(76, 17);
            myLabel10.TabIndex = 0;
            myLabel10.Text = "Количество";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.DataBindings.Add(new Binding("Image", tovarBindingSource, "NameOfPhoto", true));
            pictureBox1.Location = new Point(559, 131);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(173, 170);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // choosePhotoButton
            // 
            choosePhotoButton.Font = new Font("Comic Sans MS", 9F);
            choosePhotoButton.Location = new Point(578, 307);
            choosePhotoButton.Name = "choosePhotoButton";
            choosePhotoButton.Size = new Size(134, 23);
            choosePhotoButton.TabIndex = 5;
            choosePhotoButton.Text = "Выбрать фото...";
            choosePhotoButton.UseVisualStyleBackColor = true;
            choosePhotoButton.Click += choosePhotoButton_Click;
            // 
            // saveButton
            // 
            saveButton.Font = new Font("Comic Sans MS", 9F);
            saveButton.Location = new Point(297, 424);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(169, 39);
            saveButton.TabIndex = 6;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.DataBindings.Add(new Binding("Value", tovarBindingSource, "Discount", true));
            numericUpDown1.Location = new Point(356, 240);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(120, 23);
            numericUpDown1.TabIndex = 7;
            // 
            // numericUpDown3
            // 
            numericUpDown3.DataBindings.Add(new Binding("Value", tovarBindingSource, "Amount", true));
            numericUpDown3.DataBindings.Add(new Binding("DataContext", tovarBindingSource, "Amount", true));
            numericUpDown3.Location = new Point(230, 283);
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(118, 23);
            numericUpDown3.TabIndex = 7;
            // 
            // numericUpDown2
            // 
            numericUpDown2.DataBindings.Add(new Binding("Value", tovarBindingSource, "Price", true));
            numericUpDown2.Location = new Point(230, 240);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(118, 23);
            numericUpDown2.TabIndex = 8;
            // 
            // EditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(755, 475);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown3);
            Controls.Add(numericUpDown1);
            Controls.Add(saveButton);
            Controls.Add(choosePhotoButton);
            Controls.Add(pictureBox1);
            Controls.Add(richTextBox1);
            Controls.Add(myComboBox4);
            Controls.Add(myComboBox3);
            Controls.Add(myComboBox2);
            Controls.Add(myComboBox1);
            Controls.Add(myTextBox2);
            Controls.Add(myTextBox1);
            Controls.Add(myLabel7);
            Controls.Add(myLabel10);
            Controls.Add(myLabel9);
            Controls.Add(myLabel8);
            Controls.Add(myLabel2);
            Controls.Add(myLabel6);
            Controls.Add(myLabel5);
            Controls.Add(myLabel4);
            Controls.Add(myLabel3);
            Controls.Add(myLabel1);
            DataBindings.Add(new Binding("Text", tovarBindingSource, "Name", true));
            Name = "EditForm";
            Text = "EditForm";
            Load += EditForm_Load;
            Controls.SetChildIndex(myFormHeader1, 0);
            Controls.SetChildIndex(myLabel1, 0);
            Controls.SetChildIndex(myLabel3, 0);
            Controls.SetChildIndex(myLabel4, 0);
            Controls.SetChildIndex(myLabel5, 0);
            Controls.SetChildIndex(myLabel6, 0);
            Controls.SetChildIndex(myLabel2, 0);
            Controls.SetChildIndex(myLabel8, 0);
            Controls.SetChildIndex(myLabel9, 0);
            Controls.SetChildIndex(myLabel10, 0);
            Controls.SetChildIndex(myLabel7, 0);
            Controls.SetChildIndex(myTextBox1, 0);
            Controls.SetChildIndex(myTextBox2, 0);
            Controls.SetChildIndex(myComboBox1, 0);
            Controls.SetChildIndex(myComboBox2, 0);
            Controls.SetChildIndex(myComboBox3, 0);
            Controls.SetChildIndex(myComboBox4, 0);
            Controls.SetChildIndex(richTextBox1, 0);
            Controls.SetChildIndex(pictureBox1, 0);
            Controls.SetChildIndex(choosePhotoButton, 0);
            Controls.SetChildIndex(saveButton, 0);
            Controls.SetChildIndex(numericUpDown1, 0);
            Controls.SetChildIndex(numericUpDown3, 0);
            Controls.SetChildIndex(numericUpDown2, 0);
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)manufactuerBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)destrebioterBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)measurementUnitBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private UI.My.MyLabel myLabel1;
        private UI.My.MyTextBox myTextBox1;
        private UI.My.MyLabel myLabel2;
        private UI.My.MyTextBox myTextBox2;
        private UI.My.MyComboBox myComboBox1;
        private UI.My.MyLabel myLabel3;
        private UI.My.MyLabel myLabel4;
        private UI.My.MyComboBox myComboBox2;
        private UI.My.MyLabel myLabel5;
        private UI.My.MyComboBox myComboBox3;
        private UI.My.MyLabel myLabel6;
        private UI.My.MyComboBox myComboBox4;
        private RichTextBox richTextBox1;
        private UI.My.MyLabel myLabel7;
        private UI.My.MyLabel myLabel8;
        private UI.My.MyLabel myLabel9;
        private UI.My.MyLabel myLabel10;
        private PictureBox pictureBox1;
        private UI.My.MyButton choosePhotoButton;
        private UI.My.MyButton saveButton;
        public BindingSource tovarBindingSource;
        public BindingSource categoryBindingSource;
        public BindingSource manufactuerBindingSource;
        public BindingSource destrebioterBindingSource;
        public BindingSource measurementUnitBindingSource;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDown2;
    }
}