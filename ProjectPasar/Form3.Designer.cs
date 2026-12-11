namespace ProjectPasar
{
    partial class Form3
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
            LoginBTN = new Button();
            SignupBTN = new Button();
            panel1 = new Panel();
            signUp1 = new SignUp();
            login1 = new Login();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // LoginBTN
            // 
            LoginBTN.Location = new Point(3, 2);
            LoginBTN.Name = "LoginBTN";
            LoginBTN.Size = new Size(191, 88);
            LoginBTN.TabIndex = 0;
            LoginBTN.Text = "Log in staff";
            LoginBTN.UseVisualStyleBackColor = true;
            LoginBTN.Click += LoginBTN_Click;
            // 
            // SignupBTN
            // 
            SignupBTN.Location = new Point(200, 2);
            SignupBTN.Name = "SignupBTN";
            SignupBTN.Size = new Size(191, 88);
            SignupBTN.TabIndex = 1;
            SignupBTN.Text = "Sign up staff";
            SignupBTN.UseVisualStyleBackColor = true;
            SignupBTN.Click += SignupBTN_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(signUp1);
            panel1.Controls.Add(login1);
            panel1.Location = new Point(3, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(388, 651);
            panel1.TabIndex = 2;
            // 
            // signUp1
            // 
            signUp1.BackColor = Color.White;
            signUp1.Location = new Point(0, 0);
            signUp1.Name = "signUp1";
            signUp1.Size = new Size(388, 648);
            signUp1.TabIndex = 1;
            // 
            // login1
            // 
            login1.BackColor = Color.White;
            login1.Location = new Point(0, 0);
            login1.Name = "login1";
            login1.Size = new Size(388, 651);
            login1.TabIndex = 0;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(390, 746);
            Controls.Add(panel1);
            Controls.Add(SignupBTN);
            Controls.Add(LoginBTN);
            Name = "Form3";
            Text = "Form3";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button LoginBTN;
        private Button SignupBTN;
        private Panel panel1;
        private SignUp signUp1;
        private Login login1;
    }
}