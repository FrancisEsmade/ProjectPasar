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
            panel2 = new Panel();
            panel3 = new Panel();
            login1 = new Login();
            signUp1 = new SignUp();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // LoginBTN
            // 
            LoginBTN.Location = new Point(0, 0);
            LoginBTN.Name = "LoginBTN";
            LoginBTN.Size = new Size(202, 58);
            LoginBTN.TabIndex = 0;
            LoginBTN.Text = "Log in staff";
            LoginBTN.UseVisualStyleBackColor = true;
            LoginBTN.Click += LoginBTN_Click;
            // 
            // SignupBTN
            // 
            SignupBTN.Location = new Point(208, 0);
            SignupBTN.Name = "SignupBTN";
            SignupBTN.Size = new Size(193, 58);
            SignupBTN.TabIndex = 1;
            SignupBTN.Text = "Sign up staff";
            SignupBTN.UseVisualStyleBackColor = true;
            SignupBTN.Click += SignupBTN_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(48, 51, 107);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(401, 62);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(LoginBTN);
            panel2.Controls.Add(SignupBTN);
            panel2.Location = new Point(0, 53);
            panel2.Name = "panel2";
            panel2.Size = new Size(401, 58);
            panel2.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Gray;
            panel3.Controls.Add(login1);
            panel3.Controls.Add(signUp1);
            panel3.Location = new Point(0, 117);
            panel3.Name = "panel3";
            panel3.Size = new Size(401, 627);
            panel3.TabIndex = 4;
            // 
            // login1
            // 
            login1.BackColor = Color.White;
            login1.Location = new Point(0, 0);
            login1.Name = "login1";
            login1.Size = new Size(398, 627);
            login1.TabIndex = 1;
            // 
            // signUp1
            // 
            signUp1.BackColor = Color.White;
            signUp1.Location = new Point(0, 0);
            signUp1.Name = "signUp1";
            signUp1.Size = new Size(401, 627);
            signUp1.TabIndex = 0;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(399, 746);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button LoginBTN;
        private Button SignupBTN;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private SignUp signUp1;
        private Login login1;
    }
}