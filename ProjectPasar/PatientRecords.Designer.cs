namespace ProjectPasar
{
    partial class PatientRecords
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
            Delete = new Button();
            SearchBar = new TextBox();
            Update = new Button();
            Search = new Button();
            label1 = new Label();
            Totalpatient = new Label();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            IDpatient = new DataGridViewTextBoxColumn();
            Fullnamepatient = new DataGridViewTextBoxColumn();
            Agepatient = new DataGridViewTextBoxColumn();
            Bithdatepatient = new DataGridViewTextBoxColumn();
            Genderpatient = new DataGridViewTextBoxColumn();
            Civilstatuspatient = new DataGridViewTextBoxColumn();
            Addresspatient = new DataGridViewTextBoxColumn();
            Contactnumberpatient = new DataGridViewTextBoxColumn();
            Reasonpatient = new DataGridViewTextBoxColumn();
            dataGridView2 = new DataGridView();
            IDpay = new DataGridViewTextBoxColumn();
            Fullnamepay = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Totalbalance = new DataGridViewTextBoxColumn();
            Updatepay = new Button();
            Addpay = new Button();
            Deletepay = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // Delete
            // 
            Delete.Location = new Point(1306, 56);
            Delete.Name = "Delete";
            Delete.Size = new Size(94, 29);
            Delete.TabIndex = 1;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // SearchBar
            // 
            SearchBar.Font = new Font("Segoe UI", 12F);
            SearchBar.Location = new Point(20, 56);
            SearchBar.Name = "SearchBar";
            SearchBar.PlaceholderText = "Search";
            SearchBar.Size = new Size(391, 34);
            SearchBar.TabIndex = 3;
            // 
            // Update
            // 
            Update.Location = new Point(1194, 59);
            Update.Name = "Update";
            Update.Size = new Size(94, 29);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // Search
            // 
            Search.Location = new Point(429, 56);
            Search.Name = "Search";
            Search.Size = new Size(94, 34);
            Search.TabIndex = 5;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = true;
            Search.Click += Search_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(28, 32);
            label1.Name = "label1";
            label1.Size = new Size(128, 28);
            label1.TabIndex = 7;
            label1.Text = "Total Patient :";
            label1.Click += label1_Click_1;
            // 
            // Totalpatient
            // 
            Totalpatient.AutoSize = true;
            Totalpatient.Location = new Point(176, 40);
            Totalpatient.Name = "Totalpatient";
            Totalpatient.Size = new Size(45, 20);
            Totalpatient.TabIndex = 8;
            Totalpatient.Text = "None";
            Totalpatient.Click += label2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(Totalpatient);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(677, 398);
            panel1.Name = "panel1";
            panel1.Size = new Size(310, 106);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { IDpatient, Fullnamepatient, Agepatient, Bithdatepatient, Genderpatient, Civilstatuspatient, Addresspatient, Contactnumberpatient, Reasonpatient });
            dataGridView1.Location = new Point(20, 179);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1552, 188);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // IDpatient
            // 
            IDpatient.HeaderText = "ID";
            IDpatient.MinimumWidth = 6;
            IDpatient.Name = "IDpatient";
            IDpatient.Width = 70;
            // 
            // Fullnamepatient
            // 
            Fullnamepatient.HeaderText = "Full Name";
            Fullnamepatient.MinimumWidth = 6;
            Fullnamepatient.Name = "Fullnamepatient";
            Fullnamepatient.Width = 200;
            // 
            // Agepatient
            // 
            Agepatient.HeaderText = "Age";
            Agepatient.MinimumWidth = 6;
            Agepatient.Name = "Agepatient";
            Agepatient.Width = 60;
            // 
            // Bithdatepatient
            // 
            Bithdatepatient.HeaderText = "Birth Date";
            Bithdatepatient.MinimumWidth = 6;
            Bithdatepatient.Name = "Bithdatepatient";
            Bithdatepatient.Width = 170;
            // 
            // Genderpatient
            // 
            Genderpatient.HeaderText = "Gender";
            Genderpatient.MinimumWidth = 6;
            Genderpatient.Name = "Genderpatient";
            Genderpatient.Width = 125;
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
            Addresspatient.Width = 300;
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
            Reasonpatient.Width = 300;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { IDpay, Fullnamepay, Status, Totalbalance });
            dataGridView2.Location = new Point(20, 398);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(651, 188);
            dataGridView2.TabIndex = 11;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // IDpay
            // 
            IDpay.HeaderText = "ID";
            IDpay.MinimumWidth = 6;
            IDpay.Name = "IDpay";
            IDpay.Width = 125;
            // 
            // Fullnamepay
            // 
            Fullnamepay.HeaderText = "Full Name";
            Fullnamepay.MinimumWidth = 6;
            Fullnamepay.Name = "Fullnamepay";
            Fullnamepay.Width = 200;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // Totalbalance
            // 
            Totalbalance.HeaderText = "Total Balance";
            Totalbalance.MinimumWidth = 6;
            Totalbalance.Name = "Totalbalance";
            Totalbalance.Width = 150;
            // 
            // Updatepay
            // 
            Updatepay.Location = new Point(177, 628);
            Updatepay.Name = "Updatepay";
            Updatepay.Size = new Size(94, 29);
            Updatepay.TabIndex = 12;
            Updatepay.Text = "Update";
            Updatepay.UseVisualStyleBackColor = true;
            Updatepay.Click += Updatepay_Click;
            // 
            // Addpay
            // 
            Addpay.Location = new Point(66, 628);
            Addpay.Name = "Addpay";
            Addpay.Size = new Size(94, 29);
            Addpay.TabIndex = 13;
            Addpay.Text = "Add";
            Addpay.UseVisualStyleBackColor = true;
            Addpay.Click += Addpay_Click;
            // 
            // Deletepay
            // 
            Deletepay.Location = new Point(293, 628);
            Deletepay.Name = "Deletepay";
            Deletepay.Size = new Size(94, 29);
            Deletepay.TabIndex = 14;
            Deletepay.Text = "Delete";
            Deletepay.UseVisualStyleBackColor = true;
            Deletepay.Click += Deletepay_Click;
            // 
            // PatientRecords
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(Deletepay);
            Controls.Add(Addpay);
            Controls.Add(Updatepay);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(Search);
            Controls.Add(Update);
            Controls.Add(SearchBar);
            Controls.Add(Delete);
            Name = "PatientRecords";
            Size = new Size(1593, 767);
            Load += PatientRecords_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button Delete;
        private TextBox SearchBar;
        private Button Update;
        private Button Search;
        private Label label1;
        private Label Totalpatient;
        private Panel panel1;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private Button Updatepay;
        private Button Addpay;
        private Button Deletepay;
        private DataGridViewTextBoxColumn IDpay;
        private DataGridViewTextBoxColumn Fullnamepay;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Totalbalance;
        private DataGridViewTextBoxColumn IDpatient;
        private DataGridViewTextBoxColumn Fullnamepatient;
        private DataGridViewTextBoxColumn Agepatient;
        private DataGridViewTextBoxColumn Bithdatepatient;
        private DataGridViewTextBoxColumn Genderpatient;
        private DataGridViewTextBoxColumn Civilstatuspatient;
        private DataGridViewTextBoxColumn Addresspatient;
        private DataGridViewTextBoxColumn Contactnumberpatient;
        private DataGridViewTextBoxColumn Reasonpatient;
    }
}
