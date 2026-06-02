namespace Exam17.Forms
{
    partial class MyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyForm));
            myFormHeader1 = new Exam17.UI.MyFormHeader();
            SuspendLayout();
            // 
            // myFormHeader1
            // 
            myFormHeader1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            myFormHeader1.Location = new Point(12, 12);
            myFormHeader1.Name = "myFormHeader1";
            myFormHeader1.Size = new Size(665, 98);
            myFormHeader1.TabIndex = 0;
            myFormHeader1.Title = "myLabel1";
            // 
            // MyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 389);
            Controls.Add(myFormHeader1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MyForm";
            Text = "MyForm";
            Load += MyForm_Load;
            ResumeLayout(false);
        }

        #endregion

        protected UI.MyFormHeader myFormHeader1;
    }
}