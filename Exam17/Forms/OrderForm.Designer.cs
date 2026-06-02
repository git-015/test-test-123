namespace Exam17.Forms
{
    partial class OrderForm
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
            flowLayoutPanel2 = new FlowLayoutPanel();
            addButton = new Exam17.UI.My.MyButton();
            removeButton = new Exam17.UI.My.MyButton();
            SuspendLayout();
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Location = new Point(12, 12);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(776, 397);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // addButton
            // 
            addButton.Font = new Font("Comic Sans MS", 9F);
            addButton.Location = new Point(12, 415);
            addButton.Name = "addButton";
            addButton.Size = new Size(127, 23);
            addButton.TabIndex = 1;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            // 
            // removeButton
            // 
            removeButton.Font = new Font("Comic Sans MS", 9F);
            removeButton.Location = new Point(145, 415);
            removeButton.Name = "removeButton";
            removeButton.Size = new Size(127, 23);
            removeButton.TabIndex = 1;
            removeButton.Text = "Удалить";
            removeButton.UseVisualStyleBackColor = true;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(removeButton);
            Controls.Add(addButton);
            Controls.Add(flowLayoutPanel2);
            Name = "OrderForm";
            Text = "OrderForm";
            Load += OrderForm_Load;
            ResumeLayout(false);
        }

        #endregion
        private FlowLayoutPanel flowLayoutPanel2;
        private UI.My.MyButton addButton;
        private UI.My.MyButton removeButton;
    }
}