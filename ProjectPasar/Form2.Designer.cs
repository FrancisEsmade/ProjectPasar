namespace ProjectPasar
{
    partial class Form2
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
            signUp1 = new SignUp();
            login1 = new Login();
            SuspendLayout();
            // 
            // signUp1
            // 
            signUp1.BackColor = Color.White;
            signUp1.Dock = DockStyle.Fill;
            signUp1.Location = new Point(0, 0);
            signUp1.Name = "signUp1";
            signUp1.Size = new Size(399, 665);
            signUp1.TabIndex = 0;
            // 
            // login1
            // 
            login1.BackColor = Color.White;
            login1.Dock = DockStyle.Fill;
            login1.Location = new Point(0, 0);
            login1.Name = "login1";
            login1.Size = new Size(399, 665);
            login1.TabIndex = 1;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(399, 665);
            Controls.Add(login1);
            Controls.Add(signUp1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
        }

        #endregion

        private SignUp signUp1;
        private Login login1;
    }
}