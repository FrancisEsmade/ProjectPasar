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
            LoadStatusGrid();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadStatusGrid()
        {
            if (!File.Exists(FileName)) return;

            string json = File.ReadAllText(FileName);
            List<PatientProperties> patientList = JsonSerializer.Deserialize<List<PatientProperties>>(json)
                                                  ?? new List<PatientProperties>();


            dataGridView2.Rows.Clear();


            foreach (var patient in patientList)
            {
                dataGridView2.Rows.Add(
                    patient.Id,
                    patient.FullName,
                    patient.Status,
                    patient.ADmission,
                    patient.Room
                );
            }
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

        private void add_Click(object sender, EventArgs e)
        {

        }

        private void Add2_Click_1(object sender, EventArgs e)
        {
            dataGridView2.EndEdit();

            if (!File.Exists(FileName))
            {
                MessageBox.Show("CareTrust.json file not found!");
                return;
            }

            string existingJson = File.ReadAllText(FileName);
            List<PatientProperties> patientList = JsonSerializer.Deserialize<List<PatientProperties>>(existingJson)
                                                  ?? new List<PatientProperties>();

            bool hasChanges = false;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue;

                string id = row.Cells[0].Value?.ToString(); 
                if (string.IsNullOrWhiteSpace(id)) continue;

              
                PatientProperties existingPatient = patientList.FirstOrDefault(p => p.Id == id);

                if (existingPatient != null)
                {
                    string newStatus = row.Cells[2].Value?.ToString(); 
                    string newRoom = row.Cells[4].Value?.ToString();   


                    if (!string.IsNullOrWhiteSpace(newStatus))
                    {
                        existingPatient.Status = newStatus;
                        hasChanges = true;
                    }

                    if (!string.IsNullOrWhiteSpace(newRoom))
                    {
                        existingPatient.Room = newRoom;
                        hasChanges = true;
                    }
                }
            }

            if (!hasChanges)
            {
                MessageBox.Show("Walay matching Patient ID o walay bag-ong Status/Room nga gi-input.");
                return;
            }


            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string updatedJson = JsonSerializer.Serialize(patientList, options);
            File.WriteAllText(FileName, updatedJson);

            list = patientList;
            LoadPatients();

            MessageBox.Show("Patient Status and Room successfully add");
        }

        private void ExitRecords_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Update2_Click(object sender, EventArgs e)
        {
            dataGridView2.EndEdit();

            if (!File.Exists(FileName))
            {
                MessageBox.Show("CareTrust.json file not found!");
                return;
            }

         
            string existingJson = File.ReadAllText(FileName);
            List<PatientProperties> patientList = JsonSerializer.Deserialize<List<PatientProperties>>(existingJson)
                                                  ?? new List<PatientProperties>();

            bool hasChanges = false;

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.IsNewRow) continue;

               
                string id = row.Cells[0].Value?.ToString(); 
                if (string.IsNullOrWhiteSpace(id)) continue;

                PatientProperties existingPatient = patientList.FirstOrDefault(p => p.Id == id);

                if (existingPatient != null)
                {
                    string gridStatus = row.Cells[2].Value?.ToString()?.Trim();    
                    string gridAdmission = row.Cells[3].Value?.ToString()?.Trim(); 
                    string gridRoom = row.Cells[4].Value?.ToString()?.Trim();     

                   
                    if (!string.IsNullOrWhiteSpace(gridStatus) && gridStatus != existingPatient.Status)
                    {
                        existingPatient.Status = gridStatus;
                        hasChanges = true;
                    }

                    if (!string.IsNullOrWhiteSpace(gridAdmission) && gridAdmission != existingPatient.ADmission)
                    {
                        existingPatient.ADmission = gridAdmission;
                        hasChanges = true;
                    }

                    if (!string.IsNullOrWhiteSpace(gridRoom) && gridRoom != existingPatient.Room)
                    {
                        existingPatient.Room = gridRoom;
                        hasChanges = true;
                    }
                }
            }

            if (!hasChanges)
            {
                MessageBox.Show("Walay nabag-o sa Status, Admission, o Room.");
                return;
            }

           
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string updatedJson = JsonSerializer.Serialize(patientList, options);
            File.WriteAllText(FileName, updatedJson);

            list = patientList;
            LoadPatients();
            LoadStatusGrid();

            MessageBox.Show("Patient record successfully updated!");
        }
    }

}


