namespace ProjectPasar
{
    partial class Records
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
            dataGridView1 = new DataGridView();
            Idpay = new DataGridViewTextBoxColumn();
            Fullnamepay = new DataGridViewTextBoxColumn();
            Admissionpay = new DataGridViewTextBoxColumn();
            Billingstatus = new DataGridViewTextBoxColumn();
            Totalbalancepay = new DataGridViewTextBoxColumn();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            PatientTotal = new Label();
            Zero = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Idpay, Fullnamepay, Admissionpay, Billingstatus, Totalbalancepay });
            dataGridView1.Location = new Point(52, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(694, 188);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Idpay
            // 
            Idpay.HeaderText = "ID";
            Idpay.MinimumWidth = 6;
            Idpay.Name = "Idpay";
            Idpay.Width = 70;
            // 
            // Fullnamepay
            // 
            Fullnamepay.HeaderText = "Full Name";
            Fullnamepay.MinimumWidth = 6;
            Fullnamepay.Name = "Fullnamepay";
            Fullnamepay.Width = 200;
            // 
            // Admissionpay
            // 
            Admissionpay.HeaderText = "Admission";
            Admissionpay.MinimumWidth = 6;
            Admissionpay.Name = "Admissionpay";
            Admissionpay.Width = 125;
            // 
            // Billingstatus
            // 
            Billingstatus.HeaderText = "Billing Status";
            Billingstatus.MinimumWidth = 6;
            Billingstatus.Name = "Billingstatus";
            Billingstatus.Width = 125;
            // 
            // Totalbalancepay
            // 
            Totalbalancepay.HeaderText = "Total Balance";
            Totalbalancepay.MinimumWidth = 6;
            Totalbalancepay.Name = "Totalbalancepay";
            Totalbalancepay.Width = 125;
            // 
            // button1
            // 
            button1.Location = new Point(52, 323);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(152, 323);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 2;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(262, 323);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // PatientTotal
            // 
            PatientTotal.AutoSize = true;
            PatientTotal.Font = new Font("Segoe UI", 15F);
            PatientTotal.Location = new Point(3, 30);
            PatientTotal.Name = "PatientTotal";
            PatientTotal.Size = new Size(162, 35);
            PatientTotal.TabIndex = 4;
            PatientTotal.Text = "Total Patient :";
            // 
            // Zero
            // 
            Zero.AutoSize = true;
            Zero.Font = new Font("Segoe UI", 11F);
            Zero.Location = new Point(171, 38);
            Zero.Name = "Zero";
            Zero.Size = new Size(22, 25);
            Zero.TabIndex = 5;
            Zero.Text = "0";
            Zero.Click += Zero_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(PatientTotal);
            panel1.Controls.Add(Zero);
            panel1.Location = new Point(766, 66);
            panel1.Name = "panel1";
            panel1.Size = new Size(256, 104);
            panel1.TabIndex = 6;
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1202, 760);
            Controls.Add(panel1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Records";
            Text = "Records";
            Load += Records_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Idpay;
        private DataGridViewTextBoxColumn Fullnamepay;
        private DataGridViewTextBoxColumn Admissionpay;
        private DataGridViewTextBoxColumn Billingstatus;
        private DataGridViewTextBoxColumn Totalbalancepay;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label PatientTotal;
        private Label Zero;
        private Panel panel1;
    }
}