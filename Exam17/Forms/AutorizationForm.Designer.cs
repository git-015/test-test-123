namespace Exam17.Forms
{
    partial class AutorizationForm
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
            myLabel1 = new Exam17.UI.My.MyLabel();
            loginBox = new Exam17.UI.My.MyTextBox();
            myLabel2 = new Exam17.UI.My.MyLabel();
            passwordBox = new Exam17.UI.My.MyTextBox();
            loginButton = new Exam17.UI.My.MyButton();
            loginGuestButton = new Exam17.UI.My.MyButton();
            SuspendLayout();
            // 
            // myFormHeader1
            // 
            myFormHeader1.Title = "MyForm";
            // 
            // myLabel1
            // 
            myLabel1.AutoSize = true;
            myLabel1.Font = new Font("Comic Sans MS", 9F);
            myLabel1.Location = new Point(109, 135);
            myLabel1.Name = "myLabel1";
            myLabel1.Size = new Size(45, 17);
            myLabel1.TabIndex = 0;
            myLabel1.Text = "Логин";
            // 
            // loginBox
            // 
            loginBox.Font = new Font("Comic Sans MS", 9F);
            loginBox.Location = new Point(109, 153);
            loginBox.Name = "loginBox";
            loginBox.Size = new Size(228, 24);
            loginBox.TabIndex = 1;
            // 
            // myLabel2
            // 
            myLabel2.AutoSize = true;
            myLabel2.Font = new Font("Comic Sans MS", 9F);
            myLabel2.Location = new Point(109, 179);
            myLabel2.Name = "myLabel2";
            myLabel2.Size = new Size(52, 17);
            myLabel2.TabIndex = 0;
            myLabel2.Text = "Пароль";
            // 
            // passwordBox
            // 
            passwordBox.Font = new Font("Comic Sans MS", 9F);
            passwordBox.Location = new Point(109, 197);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(228, 24);
            passwordBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.Font = new Font("Comic Sans MS", 9F);
            loginButton.Location = new Point(180, 226);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(75, 23);
            loginButton.TabIndex = 2;
            loginButton.Text = "Войти";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // loginGuestButton
            // 
            loginGuestButton.Font = new Font("Comic Sans MS", 9F);
            loginGuestButton.Location = new Point(136, 255);
            loginGuestButton.Name = "loginGuestButton";
            loginGuestButton.Size = new Size(167, 23);
            loginGuestButton.TabIndex = 2;
            loginGuestButton.Text = "Войти как гость";
            loginGuestButton.UseVisualStyleBackColor = true;
            loginGuestButton.Click += loginGuestButton_Click;
            // 
            // AutorizationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 315);
            Controls.Add(loginGuestButton);
            Controls.Add(loginButton);
            Controls.Add(passwordBox);
            Controls.Add(loginBox);
            Controls.Add(myLabel2);
            Controls.Add(myLabel1);
            Name = "AutorizationForm";
            Text = "Форма входа";
            Load += AutorizationForm_Load;
            Controls.SetChildIndex(myLabel1, 0);
            Controls.SetChildIndex(myLabel2, 0);
            Controls.SetChildIndex(loginBox, 0);
            Controls.SetChildIndex(passwordBox, 0);
            Controls.SetChildIndex(loginButton, 0);
            Controls.SetChildIndex(loginGuestButton, 0);
            Controls.SetChildIndex(myFormHeader1, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private UI.My.MyLabel myLabel1;
        private UI.My.MyTextBox loginBox;
        private UI.My.MyLabel myLabel2;
        private UI.My.MyTextBox passwordBox;
        private UI.My.MyButton loginButton;
        private UI.My.MyButton loginGuestButton;
    }
}