namespace ProjectPasar
{
    partial class Login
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UserNameLogin = new TextBox();
            PasswordLogin = new TextBox();
            SignUpBtn = new LinkLabel();
            label1 = new Label();
            loginbtn = new Button();
            ExitLogin = new Button();
            SuspendLayout();
            // 
            // UserNameLogin
            // 
            UserNameLogin.BorderStyle = BorderStyle.FixedSingle;
            UserNameLogin.Font = new Font("Segoe UI", 12F);
            UserNameLogin.Location = new Point(92, 215);
            UserNameLogin.Name = "UserNameLogin";
            UserNameLogin.PlaceholderText = "User Name";
            UserNameLogin.Size = new Size(215, 34);
            UserNameLogin.TabIndex = 2;
            // 
            // PasswordLogin
            // 
            PasswordLogin.BorderStyle = BorderStyle.FixedSingle;
            PasswordLogin.Font = new Font("Segoe UI", 12F);
            PasswordLogin.Location = new Point(92, 264);
            PasswordLogin.Name = "PasswordLogin";
            PasswordLogin.PlaceholderText = "Password";
            PasswordLogin.Size = new Size(215, 34);
            PasswordLogin.TabIndex = 3;
            // 
            // SignUpBtn
            // 
            SignUpBtn.AutoSize = true;
            SignUpBtn.Location = new Point(68, 460);
            SignUpBtn.Name = "SignUpBtn";
            SignUpBtn.Size = new Size(61, 20);
            SignUpBtn.TabIndex = 9;
            SignUpBtn.TabStop = true;
            SignUpBtn.Text = "Sign Up";
            SignUpBtn.LinkClicked += SignUpBtn_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(163, 125);
            label1.Name = "label1";
            label1.Size = new Size(80, 32);
            label1.TabIndex = 10;
            label1.Text = "Log In";
            // 
            // loginbtn
            // 
            loginbtn.Location = new Point(149, 356);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(94, 29);
            loginbtn.TabIndex = 11;
            loginbtn.Text = "Log in";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // ExitLogin
            // 
            ExitLogin.Location = new Point(281, 14);
            ExitLogin.Name = "ExitLogin";
            ExitLogin.Size = new Size(105, 37);
            ExitLogin.TabIndex = 12;
            ExitLogin.Text = "Exit";
            ExitLogin.UseVisualStyleBackColor = true;
            ExitLogin.Click += ExitLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(ExitLogin);
            Controls.Add(loginbtn);
            Controls.Add(label1);
            Controls.Add(SignUpBtn);
            Controls.Add(PasswordLogin);
            Controls.Add(UserNameLogin);
            Name = "Login";
            Size = new Size(399, 665);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox UserNameLogin;
        private TextBox PasswordLogin;
        private LinkLabel SignUpBtn;
        private Label label1;
        private Button loginbtn;
        private Button ExitLogin;
    }
}
