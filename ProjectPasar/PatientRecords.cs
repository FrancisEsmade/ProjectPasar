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
        public PatientRecords()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public string FileName = "CareTrust1.json";

        List<PatientProperties> list = new List<PatientProperties>();

        private void PatientRecords_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read);

            int NumberofPeople = 0;
            foreach (var count in list)
            {
                NumberofPeople += 1;
            }
            TotalPatient.Text = NumberofPeople.ToString();
        }

        private void dataGridView1_CellContentClick_3(object sender, DataGridViewCellEventArgs e)
        {
            string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read);

            for (int i = 0; i < list.Count; i++)
            {

                dataGridView1.Columns["Fullnamepatient"].DataPropertyName = list[i].FullName;

                dataGridView1.Columns["Agepatient"].DataPropertyName = list[i].Age.ToString();

                dataGridView1.Columns["Birthdatepatient"].DataPropertyName = list[i].BirthDate;

                dataGridView1.Columns["Gendderpatient"].DataPropertyName = list[i].Gender;
                dataGridView1.Columns["Civilstatuspatient"].DataPropertyName = list[i].CivilStatus;
                dataGridView1.Columns["Addresspatient"].DataPropertyName = list[i].Address;
                dataGridView1.Columns["Contactpatient"].DataPropertyName = list[i].ContactNumber.ToString();
                dataGridView1.Columns["Dateandtimepatient"].DataPropertyName = list[i].Oras.ToString();
                dataGridView1.Columns["Reasonpatient"].DataPropertyName = list[i].ToString();
                //    dataGridView1.Columns["Totalbalancepatient"].DataPropertyName = "Total balance";

            }


        }
    }
}

