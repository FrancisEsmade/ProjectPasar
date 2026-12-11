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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            UserNameLogin = new TextBox();
            PasswordLogin = new TextBox();
            SignUpBtn = new LinkLabel();
            loginbtn = new Button();
            ExitLogin = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // UserNameLogin
            // 
            UserNameLogin.BorderStyle = BorderStyle.FixedSingle;
            UserNameLogin.Font = new Font("Segoe UI", 12F);
            UserNameLogin.Location = new Point(92, 224);
            UserNameLogin.Name = "UserNameLogin";
            UserNameLogin.PlaceholderText = "User Name";
            UserNameLogin.Size = new Size(215, 34);
            UserNameLogin.TabIndex = 2;
            // 
            // PasswordLogin
            // 
            PasswordLogin.BorderStyle = BorderStyle.FixedSingle;
            PasswordLogin.Font = new Font("Segoe UI", 12F);
            PasswordLogin.Location = new Point(92, 290);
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
            ExitLogin.Location = new Point(291, 3);
            ExitLogin.Name = "ExitLogin";
            ExitLogin.Size = new Size(105, 42);
            ExitLogin.TabIndex = 12;
            ExitLogin.Text = "Exit";
            ExitLogin.UseVisualStyleBackColor = true;
            ExitLogin.Click += ExitLogin_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(112, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(173, 215);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pictureBox1);
            Controls.Add(ExitLogin);
            Controls.Add(loginbtn);
            Controls.Add(SignUpBtn);
            Controls.Add(PasswordLogin);
            Controls.Add(UserNameLogin);
            Name = "Login";
            Size = new Size(399, 665);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox UserNameLogin;
        private TextBox PasswordLogin;
        private LinkLabel SignUpBtn;
        private Button loginbtn;
        private Button ExitLogin;
        private PictureBox pictureBox1;
    }
}
