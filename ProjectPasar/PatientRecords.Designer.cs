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
            dataGridView1 = new DataGridView();
            Fullnamepatient = new DataGridViewTextBoxColumn();
            Agepatient = new DataGridViewTextBoxColumn();
            Birthdatepatient = new DataGridViewTextBoxColumn();
            Genderpatient = new DataGridViewTextBoxColumn();
            Civilstatuspatient = new DataGridViewTextBoxColumn();
            Addresspatient = new DataGridViewTextBoxColumn();
            Contactpatient = new DataGridViewTextBoxColumn();
            Dateandtimepatient = new DataGridViewTextBoxColumn();
            Reasonpatient = new DataGridViewTextBoxColumn();
            Totalbalancepatient = new DataGridViewTextBoxColumn();
            Delete = new Button();
            Add = new Button();
            SearchBar = new TextBox();
            Update = new Button();
            Search = new Button();
            TotalPatient = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Fullnamepatient, Agepatient, Birthdatepatient, Genderpatient, Civilstatuspatient, Addresspatient, Contactpatient, Dateandtimepatient, Reasonpatient, Totalbalancepatient });
            dataGridView1.Location = new Point(20, 142);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1302, 165);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_3;
            // 
            // Fullnamepatient
            // 
            Fullnamepatient.HeaderText = "Full name";
            Fullnamepatient.MinimumWidth = 6;
            Fullnamepatient.Name = "Fullnamepatient";
            Fullnamepatient.ReadOnly = true;
            Fullnamepatient.Width = 125;
            // 
            // Agepatient
            // 
            Agepatient.HeaderText = "Age";
            Agepatient.MinimumWidth = 6;
            Agepatient.Name = "Agepatient";
            Agepatient.ReadOnly = true;
            Agepatient.Width = 125;
            // 
            // Birthdatepatient
            // 
            Birthdatepatient.HeaderText = "Birthdate";
            Birthdatepatient.MinimumWidth = 6;
            Birthdatepatient.Name = "Birthdatepatient";
            Birthdatepatient.ReadOnly = true;
            Birthdatepatient.Width = 125;
            // 
            // Genderpatient
            // 
            Genderpatient.HeaderText = "Gender";
            Genderpatient.MinimumWidth = 6;
            Genderpatient.Name = "Genderpatient";
            Genderpatient.ReadOnly = true;
            Genderpatient.Width = 125;
            // 
            // Civilstatuspatient
            // 
            Civilstatuspatient.HeaderText = "Civil Status";
            Civilstatuspatient.MinimumWidth = 6;
            Civilstatuspatient.Name = "Civilstatuspatient";
            Civilstatuspatient.ReadOnly = true;
            Civilstatuspatient.Width = 125;
            // 
            // Addresspatient
            // 
            Addresspatient.HeaderText = "Address";
            Addresspatient.MinimumWidth = 6;
            Addresspatient.Name = "Addresspatient";
            Addresspatient.ReadOnly = true;
            Addresspatient.Width = 125;
            // 
            // Contactpatient
            // 
            Contactpatient.HeaderText = "Contact";
            Contactpatient.MinimumWidth = 6;
            Contactpatient.Name = "Contactpatient";
            Contactpatient.ReadOnly = true;
            Contactpatient.Width = 125;
            // 
            // Dateandtimepatient
            // 
            Dateandtimepatient.HeaderText = "Date and Time";
            Dateandtimepatient.MinimumWidth = 6;
            Dateandtimepatient.Name = "Dateandtimepatient";
            Dateandtimepatient.ReadOnly = true;
            Dateandtimepatient.Width = 125;
            // 
            // Reasonpatient
            // 
            Reasonpatient.HeaderText = "Reason";
            Reasonpatient.MinimumWidth = 6;
            Reasonpatient.Name = "Reasonpatient";
            Reasonpatient.ReadOnly = true;
            Reasonpatient.Width = 125;
            // 
            // Totalbalancepatient
            // 
            Totalbalancepatient.HeaderText = "Total balance";
            Totalbalancepatient.MinimumWidth = 6;
            Totalbalancepatient.Name = "Totalbalancepatient";
            Totalbalancepatient.Width = 125;
            // 
            // Delete
            // 
            Delete.Location = new Point(1162, 385);
            Delete.Name = "Delete";
            Delete.Size = new Size(94, 29);
            Delete.TabIndex = 1;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            // 
            // Add
            // 
            Add.Location = new Point(962, 385);
            Add.Name = "Add";
            Add.Size = new Size(94, 29);
            Add.TabIndex = 2;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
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
            Update.Location = new Point(1062, 385);
            Update.Name = "Update";
            Update.Size = new Size(94, 29);
            Update.TabIndex = 4;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            // 
            // Search
            // 
            Search.Location = new Point(429, 56);
            Search.Name = "Search";
            Search.Size = new Size(94, 34);
            Search.TabIndex = 5;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = true;
            // 
            // TotalPatient
            // 
            TotalPatient.Enabled = false;
            TotalPatient.Location = new Point(182, 389);
            TotalPatient.Multiline = true;
            TotalPatient.Name = "TotalPatient";
            TotalPatient.PlaceholderText = "Total Patient";
            TotalPatient.Size = new Size(221, 34);
            TotalPatient.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(57, 385);
            label1.Name = "label1";
            label1.Size = new Size(119, 28);
            label1.TabIndex = 7;
            label1.Text = "Total Patient";
            // 
            // PatientRecords
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(TotalPatient);
            Controls.Add(Search);
            Controls.Add(Update);
            Controls.Add(SearchBar);
            Controls.Add(Add);
            Controls.Add(Delete);
            Controls.Add(dataGridView1);
            Name = "PatientRecords";
            Size = new Size(1342, 674);
            Load += PatientRecords_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Delete;
        private Button Add;
        private TextBox SearchBar;
        private Button Update;
        private Button Search;
        private DataGridViewTextBoxColumn Fullnamepatient;
        private DataGridViewTextBoxColumn Agepatient;
        private DataGridViewTextBoxColumn Birthdatepatient;
        private DataGridViewTextBoxColumn Genderpatient;
        private DataGridViewTextBoxColumn Civilstatuspatient;
        private DataGridViewTextBoxColumn Addresspatient;
        private DataGridViewTextBoxColumn Contactpatient;
        private DataGridViewTextBoxColumn Dateandtimepatient;
        private DataGridViewTextBoxColumn Reasonpatient;
        private DataGridViewTextBoxColumn Totalbalancepatient;
        private TextBox TotalPatient;
        private Label label1;
    }
}
