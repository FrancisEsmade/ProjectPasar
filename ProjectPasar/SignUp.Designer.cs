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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUp));
            NameSignup = new TextBox();
            AgeSignup = new TextBox();
            UserNameSignup = new TextBox();
            PasswordSignup = new TextBox();
            MaleSignup = new RadioButton();
            FemaleSignup = new RadioButton();
            CreateAccountBtn = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // NameSignup
            // 
            NameSignup.Font = new Font("Segoe UI", 11F);
            NameSignup.Location = new Point(27, 282);
            NameSignup.Name = "NameSignup";
            NameSignup.PlaceholderText = "Full Name";
            NameSignup.Size = new Size(341, 32);
            NameSignup.TabIndex = 0;
            // 
            // AgeSignup
            // 
            AgeSignup.Font = new Font("Segoe UI", 11F);
            AgeSignup.Location = new Point(27, 344);
            AgeSignup.Name = "AgeSignup";
            AgeSignup.PlaceholderText = "Age";
            AgeSignup.Size = new Size(56, 32);
            AgeSignup.TabIndex = 1;
            // 
            // UserNameSignup
            // 
            UserNameSignup.Font = new Font("Segoe UI", 11F);
            UserNameSignup.Location = new Point(27, 392);
            UserNameSignup.Name = "UserNameSignup";
            UserNameSignup.PlaceholderText = "User Name";
            UserNameSignup.Size = new Size(337, 32);
            UserNameSignup.TabIndex = 2;
            // 
            // PasswordSignup
            // 
            PasswordSignup.Font = new Font("Segoe UI", 11F);
            PasswordSignup.Location = new Point(27, 451);
            PasswordSignup.Name = "PasswordSignup";
            PasswordSignup.PlaceholderText = "Password";
            PasswordSignup.Size = new Size(337, 32);
            PasswordSignup.TabIndex = 3;
            // 
            // MaleSignup
            // 
            MaleSignup.AutoSize = true;
            MaleSignup.Font = new Font("Segoe UI", 11F);
            MaleSignup.Location = new Point(123, 344);
            MaleSignup.Name = "MaleSignup";
            MaleSignup.Size = new Size(75, 29);
            MaleSignup.TabIndex = 4;
            MaleSignup.TabStop = true;
            MaleSignup.Text = "Male";
            MaleSignup.UseVisualStyleBackColor = true;
            // 
            // FemaleSignup
            // 
            FemaleSignup.AutoSize = true;
            FemaleSignup.Font = new Font("Segoe UI", 11F);
            FemaleSignup.Location = new Point(271, 344);
            FemaleSignup.Name = "FemaleSignup";
            FemaleSignup.Size = new Size(93, 29);
            FemaleSignup.TabIndex = 5;
            FemaleSignup.TabStop = true;
            FemaleSignup.Text = "Female";
            FemaleSignup.UseVisualStyleBackColor = true;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(114, 545);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(133, 46);
            CreateAccountBtn.TabIndex = 7;
            CreateAccountBtn.Text = "CreateAccount";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(399, 273);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // SignUp
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pictureBox1);
            Controls.Add(CreateAccountBtn);
            Controls.Add(FemaleSignup);
            Controls.Add(MaleSignup);
            Controls.Add(PasswordSignup);
            Controls.Add(UserNameSignup);
            Controls.Add(AgeSignup);
            Controls.Add(NameSignup);
            Name = "SignUp";
            Size = new Size(399, 665);
            Load += SignUp_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private Button CreateAccountBtn;
        private PictureBox pictureBox1;
    }
}
