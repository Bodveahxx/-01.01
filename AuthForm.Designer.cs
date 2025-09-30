namespace NewTech
{
    partial class AuthForm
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
            this.LoginField = new System.Windows.Forms.TextBox();
            this.PasswordField = new System.Windows.Forms.TextBox();
            this.LoginButton = new System.Windows.Forms.Button();
            this.ErrorLable = new System.Windows.Forms.Label();
            this.hideOrShowPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.CaptchaPanel = new System.Windows.Forms.Panel();
            this.ReGenerateCaptchaButton = new System.Windows.Forms.Button();
            this.CaptchaTextBox = new System.Windows.Forms.TextBox();
            this.SendButton = new System.Windows.Forms.Button();
            this.captchaPictureBox = new System.Windows.Forms.PictureBox();
            this.TimeLeftLabel = new System.Windows.Forms.Label();
            this.LoginGuestButton = new System.Windows.Forms.Button();
            this.CaptchaPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.captchaPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // LoginField
            // 
            this.LoginField.Location = new System.Drawing.Point(103, 69);
            this.LoginField.Name = "LoginField";
            this.LoginField.PlaceholderText = "Логин";
            this.LoginField.Size = new System.Drawing.Size(173, 23);
            this.LoginField.TabIndex = 0;
            // 
            // PasswordField
            // 
            this.PasswordField.Location = new System.Drawing.Point(103, 98);
            this.PasswordField.Name = "PasswordField";
            this.PasswordField.PasswordChar = '*';
            this.PasswordField.PlaceholderText = "Пароль";
            this.PasswordField.Size = new System.Drawing.Size(173, 23);
            this.PasswordField.TabIndex = 1;
            // 
            // LoginButton
            // 
            this.LoginButton.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 14.25F);
            this.LoginButton.Location = new System.Drawing.Point(103, 156);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(173, 35);
            this.LoginButton.TabIndex = 2;
            this.LoginButton.Text = "Войти";
            this.LoginButton.UseVisualStyleBackColor = true;
            this.LoginButton.BackColor = System.Drawing.Color.FromArgb(12, 72, 130);
            this.LoginButton.ForeColor = System.Drawing.Color.White;
            // 
            // ErrorLable
            // 
            this.ErrorLable.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 11F);
            this.ErrorLable.Location = new System.Drawing.Point(103, 144);
            this.ErrorLable.Name = "ErrorLable";
            this.ErrorLable.Size = new System.Drawing.Size(173, 23);
            this.ErrorLable.TabIndex = 3;
            this.ErrorLable.BackColor = System.Drawing.Color.FromArgb(187, 220, 250);
            // 
            // hideOrShowPasswordCheckBox
            // 
            this.hideOrShowPasswordCheckBox.AutoSize = true;
            this.hideOrShowPasswordCheckBox.Checked = true;
            this.hideOrShowPasswordCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.hideOrShowPasswordCheckBox.Font = new System.Drawing.Font("Segoe UI", 14.25F);
            this.hideOrShowPasswordCheckBox.Location = new System.Drawing.Point(282, 98);
            this.hideOrShowPasswordCheckBox.Name = "hideOrShowPasswordCheckBox";
            this.hideOrShowPasswordCheckBox.Size = new System.Drawing.Size(52, 29);
            this.hideOrShowPasswordCheckBox.TabIndex = 4;
            this.hideOrShowPasswordCheckBox.Text = "👁";
            this.hideOrShowPasswordCheckBox.UseVisualStyleBackColor = true;
            this.hideOrShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.HideOrShowPassword);
            // 
            // CaptchaPanel
            // 
            this.CaptchaPanel.BackColor = System.Drawing.Color.FromArgb(187, 220, 250);
            this.CaptchaPanel.Controls.Add(this.ReGenerateCaptchaButton);
            this.CaptchaPanel.Controls.Add(this.CaptchaTextBox);
            this.CaptchaPanel.Controls.Add(this.SendButton);
            this.CaptchaPanel.Controls.Add(this.captchaPictureBox);
            this.CaptchaPanel.Location = new System.Drawing.Point(91, 21);
            this.CaptchaPanel.Name = "CaptchaPanel";
            this.CaptchaPanel.Size = new System.Drawing.Size(197, 200);
            this.CaptchaPanel.TabIndex = 5;
            this.CaptchaPanel.Visible = false;
            // 
            // ReGenerateCaptchaButton
            // 
            this.ReGenerateCaptchaButton.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 14.25F);
            this.ReGenerateCaptchaButton.ForeColor = System.Drawing.Color.FromArgb(12, 72, 130);
            this.ReGenerateCaptchaButton.Location = new System.Drawing.Point(91, 167);
            this.ReGenerateCaptchaButton.Name = "ReGenerateCaptchaButton";
            this.ReGenerateCaptchaButton.Size = new System.Drawing.Size(49, 33);
            this.ReGenerateCaptchaButton.TabIndex = 4;
            this.ReGenerateCaptchaButton.Text = "🔁";
            this.ReGenerateCaptchaButton.UseVisualStyleBackColor = true;
            this.ReGenerateCaptchaButton.Click += new System.EventHandler(this.ReGenerateCaptchaButton_Click);
            // 
            // CaptchaTextBox
            // 
            this.CaptchaTextBox.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9F);
            this.CaptchaTextBox.Location = new System.Drawing.Point(91, 115);
            this.CaptchaTextBox.Name = "CaptchaTextBox";
            this.CaptchaTextBox.Size = new System.Drawing.Size(197, 22);
            this.CaptchaTextBox.TabIndex = 2;
            // 
            // SendButton
            // 
            this.SendButton.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 14.25F);
            this.SendButton.ForeColor = System.Drawing.Color.FromArgb(12, 72, 130);
            this.SendButton.Location = new System.Drawing.Point(146, 167);
            this.SendButton.Name = "SendButton";
            this.SendButton.Size = new System.Drawing.Size(134, 33);
            this.SendButton.TabIndex = 1;
            this.SendButton.Text = "Отправить";
            this.SendButton.UseVisualStyleBackColor = true;
            this.SendButton.Click += new System.EventHandler(this.SendButtonClick);
            // 
            // captchaPictureBox
            // 
            this.captchaPictureBox.Location = new System.Drawing.Point(91, 20);
            this.captchaPictureBox.Name = "captchaPictureBox";
            this.captchaPictureBox.Size = new System.Drawing.Size(197, 89);
            this.captchaPictureBox.TabIndex = 0;
            this.captchaPictureBox.TabStop = false;
            // 
            // TimeLeftLabel
            // 
            this.TimeLeftLabel.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 11F);
            this.TimeLeftLabel.Location = new System.Drawing.Point(103, 130);
            this.TimeLeftLabel.Name = "TimeLeftLabel";
            this.TimeLeftLabel.Size = new System.Drawing.Size(173, 23);
            this.TimeLeftLabel.TabIndex = 6;
            this.TimeLeftLabel.BackColor = System.Drawing.Color.FromArgb(187, 220, 250);
            // 
            // LoginGuestButton
            // 
            this.LoginGuestButton.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9F);
            this.LoginGuestButton.Location = new System.Drawing.Point(103, 197);
            this.LoginGuestButton.Name = "LoginGuestButton";
            this.LoginGuestButton.Size = new System.Drawing.Size(173, 23);
            this.LoginGuestButton.TabIndex = 7;
            this.LoginGuestButton.Text = "Продолжить без входа";
            this.LoginGuestButton.UseVisualStyleBackColor = true;
            this.LoginGuestButton.BackColor = System.Drawing.Color.FromArgb(12, 72, 130);
            this.LoginGuestButton.ForeColor = System.Drawing.Color.White;
            this.LoginGuestButton.Click += new System.EventHandler(this.LoginGuestButtonClick);
            // 
            // AuthForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(408, 241);
            this.Controls.Add(this.LoginGuestButton);
            this.Controls.Add(this.TimeLeftLabel);
            this.Controls.Add(this.CaptchaPanel);
            this.Controls.Add(this.hideOrShowPasswordCheckBox);
            this.Controls.Add(this.ErrorLable);
            this.Controls.Add(this.LoginButton);
            this.Controls.Add(this.PasswordField);
            this.Controls.Add(this.LoginField);
            this.Font = new System.Drawing.Font("Bahnschrift Light SemiCondensed", 9F);
            this.Name = "AuthForm";
            this.Text = "Вход";
            this.CaptchaPanel.ResumeLayout(false);
            this.CaptchaPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.captchaPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        public System.Windows.Forms.TextBox LoginField;
        public System.Windows.Forms.TextBox PasswordField;
        public System.Windows.Forms.Button LoginButton;
        private System.Windows.Forms.Label ErrorLable;
        private System.Windows.Forms.CheckBox hideOrShowPasswordCheckBox;
        private System.Windows.Forms.Panel CaptchaPanel;
        private System.Windows.Forms.TextBox CaptchaTextBox;
        private System.Windows.Forms.Button SendButton;
        private System.Windows.Forms.PictureBox captchaPictureBox;
        private System.Windows.Forms.Button ReGenerateCaptchaButton;
        private System.Windows.Forms.Label TimeLeftLabel;
        private System.Windows.Forms.Button LoginGuestButton;
    }
}