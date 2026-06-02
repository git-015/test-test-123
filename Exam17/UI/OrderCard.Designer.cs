namespace Exam17.UI
{
    partial class OrderCard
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
            myLabel1 = new Exam17.UI.My.MyLabel();
            statusLabel = new Exam17.UI.My.MyLabel();
            addressLabel = new Exam17.UI.My.MyLabel();
            orderBindingSource = new BindingSource(components);
            dateLabel = new Exam17.UI.My.MyLabel();
            dateDostavkiLabel = new Exam17.UI.My.MyLabel();
            myLabel2 = new Exam17.UI.My.MyLabel();
            ((System.ComponentModel.ISupportInitialize)orderBindingSource).BeginInit();
            SuspendLayout();
            // 
            // myLabel1
            // 
            myLabel1.AutoSize = true;
            myLabel1.DataBindings.Add(new Binding("Text", orderBindingSource, "Articul", true));
            myLabel1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            myLabel1.Location = new Point(16, 11);
            myLabel1.Name = "myLabel1";
            myLabel1.Size = new Size(98, 27);
            myLabel1.TabIndex = 0;
            myLabel1.Text = "myLabel1";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            statusLabel.Location = new Point(16, 38);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(77, 23);
            statusLabel.TabIndex = 0;
            statusLabel.Text = "myLabel1";
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            addressLabel.Location = new Point(16, 61);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(77, 23);
            addressLabel.TabIndex = 0;
            addressLabel.Text = "myLabel1";
            // 
            // orderBindingSource
            // 
            orderBindingSource.DataSource = typeof(Models.Order);
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateLabel.Location = new Point(16, 84);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(77, 23);
            dateLabel.TabIndex = 0;
            dateLabel.Text = "myLabel1";
            // 
            // dateDostavkiLabel
            // 
            dateDostavkiLabel.AutoSize = true;
            dateDostavkiLabel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dateDostavkiLabel.Location = new Point(543, 53);
            dateDostavkiLabel.Name = "dateDostavkiLabel";
            dateDostavkiLabel.Size = new Size(77, 23);
            dateDostavkiLabel.TabIndex = 0;
            dateDostavkiLabel.Text = "myLabel1";
            // 
            // myLabel2
            // 
            myLabel2.AutoSize = true;
            myLabel2.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            myLabel2.Location = new Point(543, 29);
            myLabel2.Name = "myLabel2";
            myLabel2.Size = new Size(119, 23);
            myLabel2.TabIndex = 0;
            myLabel2.Text = "Дата доставки";
            // 
            // OrderCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(myLabel2);
            Controls.Add(dateDostavkiLabel);
            Controls.Add(dateLabel);
            Controls.Add(addressLabel);
            Controls.Add(statusLabel);
            Controls.Add(myLabel1);
            Name = "OrderCard";
            Size = new Size(725, 160);
            Load += OrderCard_Load;
            ((System.ComponentModel.ISupportInitialize)orderBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private My.MyLabel myLabel1;
        private BindingSource orderBindingSource;
        private My.MyLabel statusLabel;
        private My.MyLabel addressLabel;
        private My.MyLabel dateLabel;
        private My.MyLabel dateDostavkiLabel;
        private My.MyLabel myLabel2;
    }
}
