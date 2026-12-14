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
            Update = new Button();
            Delete = new Button();
            Searchbox = new TextBox();
            Search = new Button();
            panel1 = new Panel();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            PatientHistory2 = new Button();
            Makeaccount = new Button();
            PatientRecordsrecords = new Button();
            Patientregistrationrecords = new Button();
            label1 = new Label();
            label2 = new Label();
            Zero = new Label();
            ExitRecords = new Button();
            dataGridView2 = new DataGridView();
            Add2 = new Button();
            Update2 = new Button();
            IDroom = new DataGridViewTextBoxColumn();
            Fullnameroom = new DataGridViewTextBoxColumn();
            Statusroom = new DataGridViewTextBoxColumn();
            Admissionroom = new DataGridViewTextBoxColumn();
            Roomroom = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IDpatient, Fullnamepatient, Agepatient, Birthdatepatient, Genderpateint, Civilstatuspatient, Addresspatient, Contactnumberpatient, Reasonpatient, Timepatient });
            dataGridView1.Location = new Point(256, 115);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1528, 188);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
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
            Timepatient.HeaderText = "Time of registration";
            Timepatient.MinimumWidth = 6;
            Timepatient.Name = "Timepatient";
            Timepatient.Width = 200;
            // 
            // Update
            // 
            Update.Location = new Point(256, 350);
            Update.Name = "Update";
            Update.Size = new Size(94, 29);
            Update.TabIndex = 1;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.Location = new Point(372, 350);
            Delete.Name = "Delete";
            Delete.Size = new Size(94, 29);
            Delete.TabIndex = 2;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // Searchbox
            // 
            Searchbox.Location = new Point(256, 80);
            Searchbox.Name = "Searchbox";
            Searchbox.PlaceholderText = "Search";
            Searchbox.Size = new Size(322, 27);
            Searchbox.TabIndex = 3;
            // 
            // Search
            // 
            Search.Location = new Point(606, 80);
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
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(PatientHistory2);
            panel1.Controls.Add(Makeaccount);
            panel1.Controls.Add(PatientRecordsrecords);
            panel1.Controls.Add(Patientregistrationrecords);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 699);
            panel1.TabIndex = 5;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 501);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(73, 60);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 10;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BorderStyle = BorderStyle.FixedSingle;
            pictureBox4.ErrorImage = null;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 406);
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
            pictureBox2.Size = new Size(252, 164);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(3, 310);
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
            pictureBox1.Location = new Point(0, 229);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(76, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // PatientHistory2
            // 
            PatientHistory2.Location = new Point(75, 501);
            PatientHistory2.Name = "PatientHistory2";
            PatientHistory2.Size = new Size(175, 60);
            PatientHistory2.TabIndex = 3;
            PatientHistory2.Text = "Patient History";
            PatientHistory2.UseVisualStyleBackColor = true;
            PatientHistory2.Click += PatientHistory2_Click;
            // 
            // Makeaccount
            // 
            Makeaccount.Location = new Point(70, 406);
            Makeaccount.Name = "Makeaccount";
            Makeaccount.Size = new Size(177, 61);
            Makeaccount.TabIndex = 2;
            Makeaccount.Text = "Make Account";
            Makeaccount.UseVisualStyleBackColor = true;
            Makeaccount.Click += Makeaccount_Click;
            // 
            // PatientRecordsrecords
            // 
            PatientRecordsrecords.Location = new Point(70, 310);
            PatientRecordsrecords.Name = "PatientRecordsrecords";
            PatientRecordsrecords.Size = new Size(177, 65);
            PatientRecordsrecords.TabIndex = 1;
            PatientRecordsrecords.Text = "Patient Records";
            PatientRecordsrecords.UseVisualStyleBackColor = true;
            PatientRecordsrecords.Click += PatientRecordsrecords_Click;
            // 
            // Patientregistrationrecords
            // 
            Patientregistrationrecords.Location = new Point(75, 229);
            Patientregistrationrecords.Name = "Patientregistrationrecords";
            Patientregistrationrecords.Size = new Size(172, 60);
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
            label2.Location = new Point(532, 342);
            label2.Name = "label2";
            label2.Size = new Size(183, 37);
            label2.TabIndex = 7;
            label2.Text = "Total Patient  :";
            // 
            // Zero
            // 
            Zero.AutoSize = true;
            Zero.Font = new Font("Segoe UI", 12F);
            Zero.Location = new Point(734, 347);
            Zero.Name = "Zero";
            Zero.Size = new Size(52, 28);
            Zero.TabIndex = 8;
            Zero.Text = "Zero";
            // 
            // ExitRecords
            // 
            ExitRecords.Location = new Point(1676, 13);
            ExitRecords.Name = "ExitRecords";
            ExitRecords.Size = new Size(94, 31);
            ExitRecords.TabIndex = 9;
            ExitRecords.Text = "Exit";
            ExitRecords.UseVisualStyleBackColor = true;
            ExitRecords.Click += ExitRecords_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { IDroom, Fullnameroom, Statusroom, Admissionroom, Roomroom });
            dataGridView2.Location = new Point(256, 406);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(697, 188);
            dataGridView2.TabIndex = 10;
            // 
            // Add2
            // 
            Add2.Location = new Point(256, 634);
            Add2.Name = "Add2";
            Add2.Size = new Size(191, 29);
            Add2.TabIndex = 11;
            Add2.Text = "Add Status or Room";
            Add2.UseVisualStyleBackColor = true;
            Add2.Click += Add2_Click_1;
            // 
            // Update2
            // 
            Update2.Location = new Point(453, 634);
            Update2.Name = "Update2";
            Update2.Size = new Size(94, 29);
            Update2.TabIndex = 12;
            Update2.Text = "Update";
            Update2.UseVisualStyleBackColor = true;
            Update2.Click += Update2_Click;
            // 
            // IDroom
            // 
            IDroom.HeaderText = "ID";
            IDroom.MinimumWidth = 6;
            IDroom.Name = "IDroom";
            IDroom.Width = 70;
            // 
            // Fullnameroom
            // 
            Fullnameroom.HeaderText = "Full Name";
            Fullnameroom.MinimumWidth = 6;
            Fullnameroom.Name = "Fullnameroom";
            Fullnameroom.Width = 200;
            // 
            // Statusroom
            // 
            Statusroom.HeaderText = "Status";
            Statusroom.MinimumWidth = 6;
            Statusroom.Name = "Statusroom";
            Statusroom.Width = 125;
            // 
            // Admissionroom
            // 
            Admissionroom.HeaderText = "Addmission";
            Admissionroom.MinimumWidth = 6;
            Admissionroom.Name = "Admissionroom";
            Admissionroom.Width = 125;
            // 
            // Roomroom
            // 
            Roomroom.HeaderText = "Room";
            Roomroom.MinimumWidth = 6;
            Roomroom.Name = "Roomroom";
            Roomroom.Width = 125;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1793, 699);
            Controls.Add(Update2);
            Controls.Add(Add2);
            Controls.Add(dataGridView2);
            Controls.Add(ExitRecords);
            Controls.Add(Zero);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(Search);
            Controls.Add(Searchbox);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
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
        private Button PatientHistory2;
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
        private PictureBox pictureBox5;
        private Button ExitRecords;
        private DataGridView dataGridView2;
        private Button Add2;
        private Button Update2;
        private DataGridViewTextBoxColumn IDroom;
        private DataGridViewTextBoxColumn Fullnameroom;
        private DataGridViewTextBoxColumn Statusroom;
        private DataGridViewTextBoxColumn Admissionroom;
        private DataGridViewTextBoxColumn Roomroom;
    }
}