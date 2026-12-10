using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Enumeration;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectPasar
{
    public partial class PatientRecords : UserControl
    {
        public string FileName = "CareTrust1.json";
        List<PatientProperties> list = new List<PatientProperties>();
        public PatientRecords()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
      
        private void PatientRecords_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            LoadPatientRecords();
        }

        public void LoadPatientRecords()
        {
            if (!File.Exists(FileName))
                return;

            string read = File.ReadAllText(FileName);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read, options);

            int NumberofPeople = 0;
            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();

            if (list != null)
            {
                foreach (var p in list)
                {
                    NumberofPeople += 1;

                    dataGridView1.Rows.Add(
                        p.FullName,
                        p.Age,
                        p.BirthDate,
                        p.Gender,
                        p.CivilStatus,
                        p.Address,
                        p.ContactNumber,
                        p.Oras.ToString("g"),
                        p.Reason,
                        "0" // Total balance
                    );
                }
            }

            Totalpatient.Text = NumberofPeople.ToString();
        }

       
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}

