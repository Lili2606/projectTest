namespace WinFormsApp
{
    partial class LoginForm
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
            label = new Label();
            userNameTextBox = new TextBox();
            loginButton = new Button();
            passwordTextBox = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(28, 50);
            label.Name = "label";
            label.Size = new Size(70, 20);
            label.TabIndex = 0;
            label.Text = "نام کاربری";
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(109, 47);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(266, 27);
            userNameTextBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.BackColor = SystemColors.ActiveCaption;
            loginButton.Location = new Point(28, 164);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(347, 56);
            loginButton.TabIndex = 2;
            loginButton.Text = "ورود به پنل";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(109, 103);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(266, 27);
            passwordTextBox.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 106);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 3;
            label1.Text = "رمز عبور:";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 255);
            Controls.Add(passwordTextBox);
            Controls.Add(label1);
            Controls.Add(loginButton);
            Controls.Add(userNameTextBox);
            Controls.Add(label);
            Name = "LoginForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label;
        private TextBox userNameTextBox;
        private Button loginButton;
        private TextBox passwordTextBox;
        private Label label1;
    }
}
