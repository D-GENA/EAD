namespace PracticeExersiseApp
{
    partial class Form1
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
            lblTitle = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            lblName = new Label();
            lblPassword = new Label();
            btnLogin = new Button();
            btnClear = new Button();
            btnExit = new Button();
            btnShowPassword = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = SystemColors.ActiveBorder;
            lblTitle.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(446, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sign In";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(446, 100);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(180, 23);
            txtUserName.TabIndex = 1;
            txtUserName.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(446, 133);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(180, 23);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(383, 100);
            lblName.Name = "lblName";
            lblName.Size = new Size(60, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Username";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(383, 136);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            lblPassword.Click += lblPassword_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ActiveCaption;
            btnLogin.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(446, 189);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.ActiveCaption;
            btnClear.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(551, 189);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.ActiveCaption;
            btnExit.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(840, 332);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackColor = SystemColors.ScrollBar;
            btnShowPassword.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowPassword.Location = new Point(632, 136);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(75, 23);
            btnShowPassword.TabIndex = 3;
            btnShowPassword.Text = "Show";
            btnShowPassword.UseVisualStyleBackColor = false;
            btnShowPassword.MouseLeave += btnShowPassword_MouseLeave;
            btnShowPassword.MouseHover += btnShowPassword_MouseHover;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(927, 363);
            Controls.Add(btnExit);
            Controls.Add(btnShowPassword);
            Controls.Add(btnClear);
            Controls.Add(btnLogin);
            Controls.Add(lblPassword);
            Controls.Add(lblName);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login Page";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Label lblName;
        private Label lblPassword;
        private Button btnLogin;
        private Button btnClear;
        private Button btnExit;
        private Button btnShowPassword;
    }
}
