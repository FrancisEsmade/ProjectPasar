namespace ProjectPasar
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            SearchHistory = new TextBox();
            SearhHistoryBTN = new Button();
            panel1 = new Panel();
            PatientHistory4 = new Button();
            MakeAccounthistory = new Button();
            PatientRecordshistory = new Button();
            PatientRegistrationhistory = new Button();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // SearchHistory
            // 
            SearchHistory.Location = new Point(254, 41);
            SearchHistory.Name = "SearchHistory";
            SearchHistory.PlaceholderText = "Search";
            SearchHistory.Size = new Size(294, 27);
            SearchHistory.TabIndex = 1;
            // 
            // SearhHistoryBTN
            // 
            SearhHistoryBTN.Location = new Point(602, 39);
            SearhHistoryBTN.Name = "SearhHistoryBTN";
            SearhHistoryBTN.Size = new Size(94, 29);
            SearhHistoryBTN.TabIndex = 2;
            SearhHistoryBTN.Text = "Search";
            SearhHistoryBTN.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(PatientHistory4);
            panel1.Controls.Add(MakeAccounthistory);
            panel1.Controls.Add(PatientRecordshistory);
            panel1.Controls.Add(PatientRegistrationhistory);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(248, 771);
            panel1.TabIndex = 3;
            // 
            // PatientHistory4
            // 
            PatientHistory4.Location = new Point(63, 533);
            PatientHistory4.Name = "PatientHistory4";
            PatientHistory4.Size = new Size(182, 65);
            PatientHistory4.TabIndex = 8;
            PatientHistory4.Text = "Patient History";
            PatientHistory4.UseVisualStyleBackColor = true;
            // 
            // MakeAccounthistory
            // 
            MakeAccounthistory.Location = new Point(63, 435);
            MakeAccounthistory.Name = "MakeAccounthistory";
            MakeAccounthistory.Size = new Size(185, 65);
            MakeAccounthistory.TabIndex = 7;
            MakeAccounthistory.Text = "Make Account";
            MakeAccounthistory.UseVisualStyleBackColor = true;
            MakeAccounthistory.Click += MakeAccounthistory_Click;
            // 
            // PatientRecordshistory
            // 
            PatientRecordshistory.Location = new Point(63, 339);
            PatientRecordshistory.Name = "PatientRecordshistory";
            PatientRecordshistory.Size = new Size(182, 65);
            PatientRecordshistory.TabIndex = 6;
            PatientRecordshistory.Text = "Patient Records";
            PatientRecordshistory.UseVisualStyleBackColor = true;
            PatientRecordshistory.Click += PatientRecordshistory_Click;
            // 
            // PatientRegistrationhistory
            // 
            PatientRegistrationhistory.Location = new Point(63, 244);
            PatientRegistrationhistory.Name = "PatientRegistrationhistory";
            PatientRegistrationhistory.Size = new Size(182, 65);
            PatientRegistrationhistory.TabIndex = 5;
            PatientRegistrationhistory.Text = "Patient Registration";
            PatientRegistrationhistory.UseVisualStyleBackColor = true;
            PatientRegistrationhistory.Click += PatientRegistrationhistory_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(12, 12);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(218, 171);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(0, 533);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(63, 65);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 435);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(63, 65);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 339);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(63, 65);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 244);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(63, 65);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(322, 264);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(300, 188);
            dataGridView1.TabIndex = 4;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1406, 771);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(SearhHistoryBTN);
            Controls.Add(SearchHistory);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox SearchHistory;
        private Button SearhHistoryBTN;
        private Panel panel1;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button PatientHistory4;
        private Button MakeAccounthistory;
        private Button PatientRecordshistory;
        private Button PatientRegistrationhistory;
        private DataGridView dataGridView1;
    }
}