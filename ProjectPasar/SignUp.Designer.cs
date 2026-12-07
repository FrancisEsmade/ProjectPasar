namespace ProjectPasar
{
    partial class SignUp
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
            NameSignup = new TextBox();
            AgeSignup = new TextBox();
            UserNameSignup = new TextBox();
            PasswordSignup = new TextBox();
            MaleSignup = new RadioButton();
            FemaleSignup = new RadioButton();
            label1 = new Label();
            CreateAccountBtn = new Button();
            gotologin = new Button();
            ExitSignup = new Button();
            SuspendLayout();
            // 
            // NameSignup
            // 
            NameSignup.Location = new Point(83, 193);
            NameSignup.Name = "NameSignup";
            NameSignup.PlaceholderText = "Full Name";
            NameSignup.Size = new Size(220, 27);
            NameSignup.TabIndex = 0;
            // 
            // AgeSignup
            // 
            AgeSignup.Location = new Point(83, 248);
            AgeSignup.Name = "AgeSignup";
            AgeSignup.PlaceholderText = "Age";
            AgeSignup.Size = new Size(56, 27);
            AgeSignup.TabIndex = 1;
            // 
            // UserNameSignup
            // 
            UserNameSignup.Location = new Point(83, 299);
            UserNameSignup.Name = "UserNameSignup";
            UserNameSignup.PlaceholderText = "User Name";
            UserNameSignup.Size = new Size(220, 27);
            UserNameSignup.TabIndex = 2;
            // 
            // PasswordSignup
            // 
            PasswordSignup.Location = new Point(83, 341);
            PasswordSignup.Name = "PasswordSignup";
            PasswordSignup.PlaceholderText = "Password";
            PasswordSignup.Size = new Size(220, 27);
            PasswordSignup.TabIndex = 3;
            // 
            // MaleSignup
            // 
            MaleSignup.AutoSize = true;
            MaleSignup.Location = new Point(156, 249);
            MaleSignup.Name = "MaleSignup";
            MaleSignup.Size = new Size(63, 24);
            MaleSignup.TabIndex = 4;
            MaleSignup.TabStop = true;
            MaleSignup.Text = "Male";
            MaleSignup.UseVisualStyleBackColor = true;
            // 
            // FemaleSignup
            // 
            FemaleSignup.AutoSize = true;
            FemaleSignup.Location = new Point(225, 251);
            FemaleSignup.Name = "FemaleSignup";
            FemaleSignup.Size = new Size(78, 24);
            FemaleSignup.TabIndex = 5;
            FemaleSignup.TabStop = true;
            FemaleSignup.Text = "Female";
            FemaleSignup.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(135, 80);
            label1.Name = "label1";
            label1.Size = new Size(98, 32);
            label1.TabIndex = 6;
            label1.Text = "Sign Up";
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(114, 422);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(133, 29);
            CreateAccountBtn.TabIndex = 7;
            CreateAccountBtn.Text = "CreateAccount";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // gotologin
            // 
            gotologin.Location = new Point(22, 522);
            gotologin.Name = "gotologin";
            gotologin.Size = new Size(94, 29);
            gotologin.TabIndex = 8;
            gotologin.Text = "go to login";
            gotologin.UseVisualStyleBackColor = true;
            gotologin.Click += gotologin_Click;
            // 
            // ExitSignup
            // 
            ExitSignup.Location = new Point(270, 32);
            ExitSignup.Name = "ExitSignup";
            ExitSignup.Size = new Size(94, 29);
            ExitSignup.TabIndex = 9;
            ExitSignup.Text = "Exit";
            ExitSignup.UseVisualStyleBackColor = true;
            ExitSignup.Click += ExitSignup_Click;
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(ExitSignup);
            Controls.Add(gotologin);
            Controls.Add(CreateAccountBtn);
            Controls.Add(label1);
            Controls.Add(FemaleSignup);
            Controls.Add(MaleSignup);
            Controls.Add(PasswordSignup);
            Controls.Add(UserNameSignup);
            Controls.Add(AgeSignup);
            Controls.Add(NameSignup);
            Name = "SignUp";
            Size = new Size(399, 665);
            Load += SignUp_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameSignup;
        private TextBox AgeSignup;
        private TextBox UserNameSignup;
        private TextBox PasswordSignup;
        private RadioButton MaleSignup;
        private RadioButton FemaleSignup;
        private Label label1;
        private Button CreateAccountBtn;
        private Button gotologin;
        private Button ExitSignup;
    }
}
