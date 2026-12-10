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
            patientRecords1 = new PatientRecords();
            SuspendLayout();
            // 
            // patientRecords1
            // 
            patientRecords1.BackColor = Color.White;
            patientRecords1.Dock = DockStyle.Fill;
            patientRecords1.Location = new Point(0, 0);
            patientRecords1.Name = "patientRecords1";
            patientRecords1.Size = new Size(1376, 589);
            patientRecords1.TabIndex = 0;
            patientRecords1.Load += patientRecords1_Load;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1376, 589);
            Controls.Add(patientRecords1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
        }

        #endregion

        private PatientRecords patientRecords1;
    }
}