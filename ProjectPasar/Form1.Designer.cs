namespace ProjectPasar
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
            Exit = new Button();
            fullname = new TextBox();
            age = new TextBox();
            contactnumber = new TextBox();
            dateofbirth = new TextBox();
            panel1 = new Panel();
            MakeAccount = new Button();
            PatientRecords = new Button();
            PatientRegistration = new Button();
            female = new RadioButton();
            male = new RadioButton();
            civilstatus = new ComboBox();
            label1 = new Label();
            reason = new TextBox();
            Register = new Button();
            PatientID = new TextBox();
            address = new TextBox();
            panelAuth = new Panel();
            signUp1 = new SignUp();
            login1 = new Login();
            panel1.SuspendLayout();
            panelAuth.SuspendLayout();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.Location = new Point(1132, 30);
            Exit.Name = "Exit";
            Exit.Size = new Size(94, 29);
            Exit.TabIndex = 0;
            Exit.Text = "EXIT";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // fullname
            // 
            fullname.Location = new Point(636, 137);
            fullname.Name = "fullname";
            fullname.PlaceholderText = "Full Name";
            fullname.Size = new Size(322, 27);
            fullname.TabIndex = 1;
            // 
            // age
            // 
            age.Location = new Point(297, 185);
            age.Name = "age";
            age.PlaceholderText = "Age";
            age.Size = new Size(78, 27);
            age.TabIndex = 2;
            // 
            // contactnumber
            // 
            contactnumber.Location = new Point(726, 189);
            contactnumber.MaxLength = 11;
            contactnumber.Name = "contactnumber";
            contactnumber.PlaceholderText = "Contact Number";
            contactnumber.Size = new Size(263, 27);
            contactnumber.TabIndex = 3;
            // 
            // dateofbirth
            // 
            dateofbirth.Location = new Point(980, 137);
            dateofbirth.Name = "dateofbirth";
            dateofbirth.PlaceholderText = "Date of Birth";
            dateofbirth.Size = new Size(330, 27);
            dateofbirth.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Controls.Add(MakeAccount);
            panel1.Controls.Add(PatientRecords);
            panel1.Controls.Add(PatientRegistration);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 674);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // MakeAccount
            // 
            MakeAccount.Location = new Point(39, 358);
            MakeAccount.Name = "MakeAccount";
            MakeAccount.Size = new Size(184, 29);
            MakeAccount.TabIndex = 10;
            MakeAccount.Text = "Make Account";
            MakeAccount.UseVisualStyleBackColor = true;
            MakeAccount.Click += MakeAccount_Click;
            // 
            // PatientRecords
            // 
            PatientRecords.Location = new Point(39, 285);
            PatientRecords.Name = "PatientRecords";
            PatientRecords.Size = new Size(184, 29);
            PatientRecords.TabIndex = 9;
            PatientRecords.Text = "Patient Records";
            PatientRecords.UseVisualStyleBackColor = true;
            PatientRecords.Click += PatientRecords_Click;
            // 
            // PatientRegistration
            // 
            PatientRegistration.Location = new Point(39, 223);
            PatientRegistration.Name = "PatientRegistration";
            PatientRegistration.Size = new Size(184, 29);
            PatientRegistration.TabIndex = 8;
            PatientRegistration.Text = "Patient Registration";
            PatientRegistration.UseVisualStyleBackColor = true;
            // 
            // female
            // 
            female.AutoSize = true;
            female.Location = new Point(395, 188);
            female.Name = "female";
            female.Size = new Size(78, 24);
            female.TabIndex = 7;
            female.TabStop = true;
            female.Text = "Female";
            female.UseVisualStyleBackColor = true;
            // 
            // male
            // 
            male.AutoSize = true;
            male.Location = new Point(491, 188);
            male.Name = "male";
            male.Size = new Size(63, 24);
            male.TabIndex = 8;
            male.TabStop = true;
            male.Text = "Male";
            male.UseVisualStyleBackColor = true;
            // 
            // civilstatus
            // 
            civilstatus.DropDownStyle = ComboBoxStyle.DropDownList;
            civilstatus.FormattingEnabled = true;
            civilstatus.Items.AddRange(new object[] { "Single", "Married", "Widowed", "Separated", "" });
            civilstatus.Location = new Point(560, 188);
            civilstatus.Name = "civilstatus";
            civilstatus.Size = new Size(151, 28);
            civilstatus.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(297, 30);
            label1.Name = "label1";
            label1.Size = new Size(220, 32);
            label1.TabIndex = 10;
            label1.Text = "Patient Registration";
            label1.Click += label1_Click;
            // 
            // reason
            // 
            reason.Location = new Point(297, 286);
            reason.Multiline = true;
            reason.Name = "reason";
            reason.PlaceholderText = "Reason";
            reason.Size = new Size(288, 119);
            reason.TabIndex = 11;
            // 
            // Register
            // 
            Register.Location = new Point(297, 422);
            Register.Name = "Register";
            Register.Size = new Size(94, 29);
            Register.TabIndex = 12;
            Register.Text = "Register";
            Register.UseVisualStyleBackColor = true;
            Register.Click += Register_Click;
            // 
            // PatientID
            // 
            PatientID.Location = new Point(297, 137);
            PatientID.Name = "PatientID";
            PatientID.PlaceholderText = "Patient ID";
            PatientID.Size = new Size(322, 27);
            PatientID.TabIndex = 13;
            // 
            // address
            // 
            address.Location = new Point(297, 245);
            address.Name = "address";
            address.PlaceholderText = "Home Address";
            address.Size = new Size(454, 27);
            address.TabIndex = 15;
            address.TextChanged += address_TextChanged;
            // 
            // panelAuth
            // 
            panelAuth.Controls.Add(signUp1);
            panelAuth.Controls.Add(login1);
            panelAuth.Dock = DockStyle.Fill;
            panelAuth.Location = new Point(0, 0);
            panelAuth.Name = "panelAuth";
            panelAuth.Size = new Size(1349, 674);
            panelAuth.TabIndex = 16;
            // 
            // signUp1
            // 
            signUp1.BackColor = Color.White;
            signUp1.Location = new Point(636, 30);
            signUp1.Name = "signUp1";
            signUp1.Size = new Size(388, 569);
            signUp1.TabIndex = 1;
            // 
            // login1
            // 
            login1.BackColor = Color.White;
            login1.Location = new Point(168, 30);
            login1.Name = "login1";
            login1.Size = new Size(417, 569);
            login1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 674);
            Controls.Add(panelAuth);
            Controls.Add(address);
            Controls.Add(PatientID);
            Controls.Add(Register);
            Controls.Add(reason);
            Controls.Add(label1);
            Controls.Add(civilstatus);
            Controls.Add(male);
            Controls.Add(female);
            Controls.Add(panel1);
            Controls.Add(dateofbirth);
            Controls.Add(contactnumber);
            Controls.Add(age);
            Controls.Add(fullname);
            Controls.Add(Exit);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panelAuth.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Exit;
        private TextBox fullname;
        private TextBox age;
        private TextBox contactnumber;
        private TextBox dateofbirth;
        private Panel panel1;
        private Button MakeAccount;
        private Button PatientRecords;
        private Button PatientRegistration;
        private RadioButton female;
        private RadioButton male;
        private ComboBox civilstatus;
        private Label label1;
        private TextBox reason;
        private Button Register;
        private TextBox PatientID;
        private TextBox address;
        private Panel panelAuth;
        private SignUp signUp1;
        private Login login1;
    }
}
