using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.Design.AxImporter;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjectPasar
{
    public partial class Form2 : Form
    {

        //  public string FileName = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Caretrust.json"));
        public string FileName = "CareTrust.json";
        public List<PatientProperties>? list = new List<PatientProperties>();
        public Form2()
        {
            InitializeComponent();
            LoadPatients();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void LoadPatients()
        {
            if (!File.Exists(FileName))
            {
                MessageBox.Show("Wala nakit-an ang CareTrust1.json!");
                return;
            }

            string json = File.ReadAllText(FileName);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            list = JsonSerializer.Deserialize<List<PatientProperties>>(json, options)
                   ?? new List<PatientProperties>();

            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();


            foreach (var p in list)
            {
                dataGridView1.Rows.Add(
                    p.Id,
                    p.FullName,
                    p.Age,
                    p.BirthDate,
                    p.Gender,
                    p.CivilStatus,
                    p.Address,
                    p.ContactNumber,
                    p.Reason,
                    p.Oras
                );



            }


            int count = list.Count;

            Zero.Text = count.ToString();

        }

        private void Update_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("No patient records found!");
                return;
            }

            List<PatientProperties> updatedList = new List<PatientProperties>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }


                if (!int.TryParse(row.Cells[2].Value?.ToString(), out int age))
                {
                    MessageBox.Show("Invalid Age!");
                    return;
                }


                if (!DateTime.TryParse(row.Cells[3].Value?.ToString(), out DateTime birthDate))
                {
                    MessageBox.Show("Invalid Birth Date!");
                    return;
                }


                if (!DateTime.TryParse(row.Cells[9].Value?.ToString(), out DateTime oras))
                {
                    MessageBox.Show("Invalid Oras!");
                    return;
                }


                PatientProperties patient = new PatientProperties
                {
                    Id = row.Cells[0].Value?.ToString(),
                    FullName = row.Cells[1].Value?.ToString(),
                    Age = age,
                    BirthDate = birthDate.ToShortTimeString(),
                    Gender = row.Cells[4].Value?.ToString(),
                    CivilStatus = row.Cells[5].Value?.ToString(),
                    Address = row.Cells[6].Value?.ToString(),
                    ContactNumber = row.Cells[7].Value?.ToString(),
                    Reason = row.Cells[8].Value?.ToString(),
                    Oras = oras
                };

                updatedList.Add(patient);
            }


            list = updatedList;


            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string updatedJson = JsonSerializer.Serialize(list, options);

            File.WriteAllText(FileName, updatedJson);


            LoadPatients();

            MessageBox.Show(" patient records successfully updated!");
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
         dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please click a patient to delete!");
                return;
            }

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("No patient records found!");
                return;
            }


            DataGridViewRow row = dataGridView1.CurrentRow;


            string? id = row.Cells[0].Value?.ToString()?.Trim();


            var patient = list.FirstOrDefault(p => p.Id?.Trim() == id);

            if (patient == null)
            {
                MessageBox.Show("Patient not found!");
                return;
            }


            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;


            list.Remove(patient);


            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string updatedJson = JsonSerializer.Serialize(list, options);

            File.WriteAllText(FileName, updatedJson);


            LoadPatients();

            MessageBox.Show("Selected patient successfully deleted!");
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }




        private void Search_Click(object sender, EventArgs e)
        {
            if (list == null || list.Count == 0)
            {
                MessageBox.Show("No patient records found!");
                return;
            }


            string searchText = Searchbox.Text.Trim();


            dataGridView1.Rows.Clear();


            var results = list.Where(p =>
                (p.Id ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                (p.FullName ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();


            foreach (var patient in results)
            {
                dataGridView1.Rows.Add(
                    patient.Id,
                    patient.FullName,
                    patient.Age,
                    patient.BirthDate,
                    patient.Gender,
                    patient.CivilStatus,
                    patient.Address,
                    patient.ContactNumber,
                    patient.Reason
                );
            }


            if (results.Count == 0)
            {
                MessageBox.Show("Patient not found!");
            }


        }

        private void Patientregistrationrecords_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();


        }

        private void Makeaccount_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Close();

        }

        private void PatientRecordsrecords_Click(object sender, EventArgs e)
        {


        }

        private void PatientHistory2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Close();
        }

        private void AddStatus_Click(object sender, EventArgs e)
        {



        }
        public void Print()
        {
            string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read);

            foreach (var patient in list)
            {

            }
        }
        private void add_Click(object sender, EventArgs e)
        {
            
        }
    }

}


