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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            dataGridView1 = new DataGridView();
            Update = new Button();
            Delete = new Button();
            Searchbox = new TextBox();
            Search = new Button();
            panel1 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            button4 = new Button();
            Makeaccount = new Button();
            PatientRecordsrecords = new Button();
            Patientregistrationrecords = new Button();
            label1 = new Label();
            label2 = new Label();
            Zero = new Label();
            IDpatient = new DataGridViewTextBoxColumn();
            Fullnamepatient = new DataGridViewTextBoxColumn();
            Agepatient = new DataGridViewTextBoxColumn();
            Birthdatepatient = new DataGridViewTextBoxColumn();
            Genderpateint = new DataGridViewTextBoxColumn();
            Civilstatuspatient = new DataGridViewTextBoxColumn();
            Addresspatient = new DataGridViewTextBoxColumn();
            Contactnumberpatient = new DataGridViewTextBoxColumn();
            Reasonpatient = new DataGridViewTextBoxColumn();
            Timepatient = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IDpatient, Fullnamepatient, Agepatient, Birthdatepatient, Genderpateint, Civilstatuspatient, Addresspatient, Contactnumberpatient, Reasonpatient, Timepatient });
            dataGridView1.Location = new Point(253, 209);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1497, 188);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Update
            // 
            Update.Location = new Point(256, 480);
            Update.Name = "Update";
            Update.Size = new Size(94, 29);
            Update.TabIndex = 1;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.Location = new Point(367, 480);
            Delete.Name = "Delete";
            Delete.Size = new Size(94, 29);
            Delete.TabIndex = 2;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // Searchbox
            // 
            Searchbox.Location = new Point(256, 174);
            Searchbox.Name = "Searchbox";
            Searchbox.PlaceholderText = "Search";
            Searchbox.Size = new Size(322, 27);
            Searchbox.TabIndex = 3;
            // 
            // Search
            // 
            Search.Location = new Point(594, 174);
            Search.Name = "Search";
            Search.Size = new Size(94, 29);
            Search.TabIndex = 4;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = true;
            Search.Click += Search_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(Makeaccount);
            panel1.Controls.Add(PatientRecordsrecords);
            panel1.Controls.Add(Patientregistrationrecords);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 699);
            panel1.TabIndex = 5;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 350);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(76, 60);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 9;
            pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(247, 166);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 257);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(75, 65);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 172);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(76, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // button4
            // 
            button4.Location = new Point(32, 512);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // Makeaccount
            // 
            Makeaccount.Location = new Point(70, 350);
            Makeaccount.Name = "Makeaccount";
            Makeaccount.Size = new Size(177, 61);
            Makeaccount.TabIndex = 2;
            Makeaccount.Text = "Make Account";
            Makeaccount.UseVisualStyleBackColor = true;
            // 
            // PatientRecordsrecords
            // 
            PatientRecordsrecords.Location = new Point(70, 257);
            PatientRecordsrecords.Name = "PatientRecordsrecords";
            PatientRecordsrecords.Size = new Size(177, 65);
            PatientRecordsrecords.TabIndex = 1;
            PatientRecordsrecords.Text = "Patient Records";
            PatientRecordsrecords.UseVisualStyleBackColor = true;
            PatientRecordsrecords.Click += PatientRecordsrecords_Click;
            // 
            // Patientregistrationrecords
            // 
            Patientregistrationrecords.Location = new Point(70, 172);
            Patientregistrationrecords.Name = "Patientregistrationrecords";
            Patientregistrationrecords.Size = new Size(177, 60);
            Patientregistrationrecords.TabIndex = 0;
            Patientregistrationrecords.Text = "Patient Registration";
            Patientregistrationrecords.UseVisualStyleBackColor = true;
            Patientregistrationrecords.Click += Patientregistrationrecords_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(256, 9);
            label1.Name = "label1";
            label1.Size = new Size(186, 35);
            label1.TabIndex = 6;
            label1.Text = "Patient Records";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F);
            label2.Location = new Point(517, 480);
            label2.Name = "label2";
            label2.Size = new Size(183, 37);
            label2.TabIndex = 7;
            label2.Text = "Total Patient  :";
            // 
            // Zero
            // 
            Zero.AutoSize = true;
            Zero.Font = new Font("Segoe UI", 12F);
            Zero.Location = new Point(706, 487);
            Zero.Name = "Zero";
            Zero.Size = new Size(52, 28);
            Zero.TabIndex = 8;
            Zero.Text = "Zero";
            // 
            // IDpatient
            // 
            IDpatient.HeaderText = "ID";
            IDpatient.MinimumWidth = 6;
            IDpatient.Name = "IDpatient";
            IDpatient.Width = 65;
            // 
            // Fullnamepatient
            // 
            Fullnamepatient.HeaderText = "Full Name ";
            Fullnamepatient.MinimumWidth = 6;
            Fullnamepatient.Name = "Fullnamepatient";
            Fullnamepatient.Width = 200;
            // 
            // Agepatient
            // 
            Agepatient.HeaderText = "Age";
            Agepatient.MinimumWidth = 6;
            Agepatient.Name = "Agepatient";
            Agepatient.Width = 65;
            // 
            // Birthdatepatient
            // 
            Birthdatepatient.HeaderText = "Birth Date";
            Birthdatepatient.MinimumWidth = 6;
            Birthdatepatient.Name = "Birthdatepatient";
            Birthdatepatient.Width = 150;
            // 
            // Genderpateint
            // 
            Genderpateint.HeaderText = "Gender";
            Genderpateint.MinimumWidth = 6;
            Genderpateint.Name = "Genderpateint";
            Genderpateint.Width = 125;
            // 
            // Civilstatuspatient
            // 
            Civilstatuspatient.HeaderText = "Civil Status";
            Civilstatuspatient.MinimumWidth = 6;
            Civilstatuspatient.Name = "Civilstatuspatient";
            Civilstatuspatient.Width = 125;
            // 
            // Addresspatient
            // 
            Addresspatient.HeaderText = "Home Address";
            Addresspatient.MinimumWidth = 6;
            Addresspatient.Name = "Addresspatient";
            Addresspatient.Width = 200;
            // 
            // Contactnumberpatient
            // 
            Contactnumberpatient.HeaderText = "Contact Number";
            Contactnumberpatient.MinimumWidth = 6;
            Contactnumberpatient.Name = "Contactnumberpatient";
            Contactnumberpatient.Width = 150;
            // 
            // Reasonpatient
            // 
            Reasonpatient.HeaderText = "Reason";
            Reasonpatient.MinimumWidth = 6;
            Reasonpatient.Name = "Reasonpatient";
            Reasonpatient.Width = 200;
            // 
            // Timepatient
            // 
            Timepatient.HeaderText = "Time";
            Timepatient.MinimumWidth = 6;
            Timepatient.Name = "Timepatient";
            Timepatient.Width = 165;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1793, 699);
            Controls.Add(Zero);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(Search);
            Controls.Add(Searchbox);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Update;
        private Button Delete;
        private TextBox Searchbox;
        private Button Search;
        private Panel panel1;
        private Label label1;
        private Button button4;
        private Button Makeaccount;
        private Button PatientRecordsrecords;
        private Button Patientregistrationrecords;
        private Label label2;
        private Label Zero;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private DataGridViewTextBoxColumn IDpatient;
        private DataGridViewTextBoxColumn Fullnamepatient;
        private DataGridViewTextBoxColumn Agepatient;
        private DataGridViewTextBoxColumn Birthdatepatient;
        private DataGridViewTextBoxColumn Genderpateint;
        private DataGridViewTextBoxColumn Civilstatuspatient;
        private DataGridViewTextBoxColumn Addresspatient;
        private DataGridViewTextBoxColumn Contactnumberpatient;
        private DataGridViewTextBoxColumn Reasonpatient;
        private DataGridViewTextBoxColumn Timepatient;
    }
}