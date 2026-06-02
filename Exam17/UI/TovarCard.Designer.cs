namespace Exam17.UI
{
    partial class TovarCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TovarCard));
            pictureBox1 = new PictureBox();
            tovarBindingSource = new BindingSource(components);
            myLabel1 = new Exam17.UI.My.MyLabel();
            categoryLabel = new Exam17.UI.My.MyLabel();
            descLabel = new Exam17.UI.My.MyLabel();
            proizvodLabel = new Exam17.UI.My.MyLabel();
            postavshikLabel = new Exam17.UI.My.MyLabel();
            amountLabel = new Exam17.UI.My.MyLabel();
            priceLabel = new Exam17.UI.My.MyLabel();
            priceWithDiscountLabel = new Exam17.UI.My.MyLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Left;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.DataBindings.Add(new Binding("Image", tovarBindingSource, "NameOfPhoto", true));
            pictureBox1.Location = new Point(6, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(173, 173);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tovarBindingSource
            // 
            tovarBindingSource.DataSource = typeof(Models.Tovar);
            // 
            // myLabel1
            // 
            myLabel1.Anchor = AnchorStyles.Left;
            myLabel1.AutoSize = true;
            myLabel1.DataBindings.Add(new Binding("Text", tovarBindingSource, "Name", true));
            myLabel1.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            myLabel1.Location = new Point(185, 3);
            myLabel1.Name = "myLabel1";
            myLabel1.Size = new Size(137, 38);
            myLabel1.TabIndex = 1;
            myLabel1.Text = "myLabel1";
            myLabel1.Click += myLabel1_Click;
            // 
            // categoryLabel
            // 
            categoryLabel.Anchor = AnchorStyles.Left;
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            categoryLabel.Location = new Point(179, 41);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(0, 26);
            categoryLabel.TabIndex = 1;
            categoryLabel.Click += myLabel1_Click;
            // 
            // descLabel
            // 
            descLabel.Anchor = AnchorStyles.Left;
            descLabel.DataBindings.Add(new Binding("Text", tovarBindingSource, "Description", true));
            descLabel.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            descLabel.Location = new Point(185, 67);
            descLabel.Name = "descLabel";
            descLabel.Size = new Size(254, 55);
            descLabel.TabIndex = 1;
            descLabel.Text = "myLabel1";
            descLabel.Click += myLabel1_Click;
            // 
            // proizvodLabel
            // 
            proizvodLabel.Anchor = AnchorStyles.Left;
            proizvodLabel.AutoSize = true;
            proizvodLabel.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            proizvodLabel.Location = new Point(185, 122);
            proizvodLabel.Name = "proizvodLabel";
            proizvodLabel.Size = new Size(166, 26);
            proizvodLabel.TabIndex = 1;
            proizvodLabel.Text = "Производитель: ";
            proizvodLabel.Click += myLabel1_Click;
            // 
            // postavshikLabel
            // 
            postavshikLabel.Anchor = AnchorStyles.Left;
            postavshikLabel.AutoSize = true;
            postavshikLabel.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            postavshikLabel.Location = new Point(185, 148);
            postavshikLabel.Name = "postavshikLabel";
            postavshikLabel.Size = new Size(128, 26);
            postavshikLabel.TabIndex = 1;
            postavshikLabel.Text = "Постовщик: ";
            postavshikLabel.Click += myLabel1_Click;
            // 
            // amountLabel
            // 
            amountLabel.Anchor = AnchorStyles.Right;
            amountLabel.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            amountLabel.Location = new Point(531, 50);
            amountLabel.Name = "amountLabel";
            amountLabel.RightToLeft = RightToLeft.No;
            amountLabel.Size = new Size(189, 26);
            amountLabel.TabIndex = 1;
            amountLabel.Text = " Количество: ";
            amountLabel.TextAlign = ContentAlignment.MiddleLeft;
            amountLabel.Click += myLabel1_Click;
            // 
            // priceLabel
            // 
            priceLabel.Anchor = AnchorStyles.Right;
            priceLabel.DataBindings.Add(new Binding("Text", tovarBindingSource, "Price", true));
            priceLabel.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            priceLabel.ForeColor = SystemColors.ControlDarkDark;
            priceLabel.Location = new Point(611, 8);
            priceLabel.Name = "priceLabel";
            priceLabel.RightToLeft = RightToLeft.No;
            priceLabel.Size = new Size(104, 33);
            priceLabel.TabIndex = 2;
            priceLabel.Text = "350";
            // 
            // priceWithDiscountLabel
            // 
            priceWithDiscountLabel.Anchor = AnchorStyles.Right;
            priceWithDiscountLabel.Font = new Font("Comic Sans MS", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            priceWithDiscountLabel.ForeColor = Color.Red;
            priceWithDiscountLabel.Location = new Point(482, 3);
            priceWithDiscountLabel.Name = "priceWithDiscountLabel";
            priceWithDiscountLabel.RightToLeft = RightToLeft.Yes;
            priceWithDiscountLabel.Size = new Size(135, 38);
            priceWithDiscountLabel.TabIndex = 3;
            priceWithDiscountLabel.Text = "200";
            priceWithDiscountLabel.Click += priceWithDiscountLabel_Click;
            // 
            // TovarCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(priceWithDiscountLabel);
            Controls.Add(priceLabel);
            Controls.Add(descLabel);
            Controls.Add(postavshikLabel);
            Controls.Add(amountLabel);
            Controls.Add(proizvodLabel);
            Controls.Add(categoryLabel);
            Controls.Add(myLabel1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI Semilight", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "TovarCard";
            Size = new Size(726, 185);
            Load += TovarCard_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private My.MyLabel myLabel1;
        private My.MyLabel categoryLabel;
        private My.MyLabel descLabel;
        private My.MyLabel proizvodLabel;
        private My.MyLabel postavshikLabel;
        private My.MyLabel amountLabel;
        private My.MyLabel priceLabel;
        private My.MyLabel priceWithDiscountLabel;
        public BindingSource tovarBindingSource;
    }
}
