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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Exit = new Button();
            fullname = new TextBox();
            age = new TextBox();
            contactnumber = new TextBox();
            dateofbirth = new TextBox();
            panel1 = new Panel();
            pictureBox5 = new PictureBox();
            PatientHistory1 = new Button();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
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
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.Location = new Point(1243, 12);
            Exit.Name = "Exit";
            Exit.Size = new Size(94, 29);
            Exit.TabIndex = 0;
            Exit.Text = "EXIT";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // fullname
            // 
            fullname.Location = new Point(297, 189);
            fullname.Name = "fullname";
            fullname.PlaceholderText = "Full Name";
            fullname.Size = new Size(454, 27);
            fullname.TabIndex = 1;
            // 
            // age
            // 
            age.Location = new Point(297, 245);
            age.Name = "age";
            age.PlaceholderText = "Age";
            age.Size = new Size(78, 27);
            age.TabIndex = 2;
            // 
            // contactnumber
            // 
            contactnumber.Location = new Point(488, 287);
            contactnumber.MaxLength = 11;
            contactnumber.Name = "contactnumber";
            contactnumber.PlaceholderText = "Contact Number";
            contactnumber.Size = new Size(263, 27);
            contactnumber.TabIndex = 3;
            // 
            // dateofbirth
            // 
            dateofbirth.Location = new Point(297, 342);
            dateofbirth.Name = "dateofbirth";
            dateofbirth.PlaceholderText = "Date of Birth";
            dateofbirth.Size = new Size(454, 27);
            dateofbirth.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(PatientHistory1);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(MakeAccount);
            panel1.Controls.Add(PatientRecords);
            panel1.Controls.Add(PatientRegistration);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 674);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 460);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(66, 67);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 19;
            pictureBox5.TabStop = false;
            // 
            // PatientHistory1
            // 
            PatientHistory1.Location = new Point(67, 460);
            PatientHistory1.Name = "PatientHistory1";
            PatientHistory1.Size = new Size(182, 67);
            PatientHistory1.TabIndex = 18;
            PatientHistory1.Text = "Patient History";
            PatientHistory1.UseVisualStyleBackColor = true;
            PatientHistory1.Click += PatientHistory1_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(3, 370);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(66, 67);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 17;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 286);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(66, 65);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 17;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(3, 210);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(66, 62);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(252, 164);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // MakeAccount
            // 
            MakeAccount.Location = new Point(67, 370);
            MakeAccount.Name = "MakeAccount";
            MakeAccount.Size = new Size(185, 67);
            MakeAccount.TabIndex = 10;
            MakeAccount.Text = "Make Account";
            MakeAccount.UseVisualStyleBackColor = true;
            MakeAccount.Click += MakeAccount_Click;
            // 
            // PatientRecords
            // 
            PatientRecords.Location = new Point(67, 286);
            PatientRecords.Name = "PatientRecords";
            PatientRecords.Size = new Size(185, 65);
            PatientRecords.TabIndex = 9;
            PatientRecords.Text = "Patient Records";
            PatientRecords.UseVisualStyleBackColor = true;
            PatientRecords.Click += PatientRecords_Click;
            // 
            // PatientRegistration
            // 
            PatientRegistration.BackgroundImageLayout = ImageLayout.Zoom;
            PatientRegistration.Image = (Image)resources.GetObject("PatientRegistration.Image");
            PatientRegistration.ImageAlign = ContentAlignment.MiddleLeft;
            PatientRegistration.Location = new Point(67, 210);
            PatientRegistration.MinimumSize = new Size(1, 1);
            PatientRegistration.Name = "PatientRegistration";
            PatientRegistration.Size = new Size(185, 62);
            PatientRegistration.TabIndex = 8;
            PatientRegistration.Text = "Patient Registration";
            PatientRegistration.UseVisualStyleBackColor = true;
            PatientRegistration.Click += PatientRegistration_Click;
            // 
            // female
            // 
            female.AutoSize = true;
            female.Location = new Point(411, 248);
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
            male.Location = new Point(556, 248);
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
            civilstatus.Location = new Point(297, 286);
            civilstatus.Name = "civilstatus";
            civilstatus.Size = new Size(151, 28);
            civilstatus.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(253, 12);
            label1.Name = "label1";
            label1.Size = new Size(220, 32);
            label1.TabIndex = 10;
            label1.Text = "Patient Registration";
            label1.Click += label1_Click;
            // 
            // reason
            // 
            reason.Location = new Point(297, 449);
            reason.Multiline = true;
            reason.Name = "reason";
            reason.PlaceholderText = "Reason";
            reason.Size = new Size(288, 119);
            reason.TabIndex = 11;
            // 
            // Register
            // 
            Register.Location = new Point(297, 590);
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
            PatientID.Size = new Size(454, 27);
            PatientID.TabIndex = 13;
            // 
            // address
            // 
            address.Location = new Point(297, 390);
            address.Name = "address";
            address.PlaceholderText = "Home Address";
            address.Size = new Size(454, 27);
            address.TabIndex = 15;
            address.TextChanged += address_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1349, 674);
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
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private RadioButton female;
        private RadioButton male;
        private ComboBox civilstatus;
        private Label label1;
        private TextBox reason;
        private Button Register;
        private TextBox PatientID;
        private TextBox address;
        private PictureBox pictureBox1;
        private Button PatientRegistration;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Button PatientHistory1;
        private PictureBox pictureBox5;
    }
}
