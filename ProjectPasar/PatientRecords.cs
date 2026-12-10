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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
                        p.Id,
                        p.FullName,
                        p.Age,
                        p.BirthDate,
                        p.Gender,
                        p.CivilStatus,
                        p.Address,
                        p.ContactNumber,
                        p.Reason,


                        "0" // Total balance
                    );

                    dataGridView2.Rows.Add(
                    p.Id,
                    p.FullName,
                    p.Status,
                    p.TotalBalance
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {
            string keyword = SearchBar.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword) || keyword == "search")
            {
                LoadPatientRecords();
                return;
            }

            dataGridView1.Rows.Clear();
            int foundCount = 0;

            if (list != null)
            {
                foreach (var p in list)
                {
                    if ((p.Id != null && p.Id.ToLower().Contains(keyword)) ||
                        (p.FullName != null && p.FullName.ToLower().Contains(keyword)) ||
                        (p.Address != null && p.Address.ToLower().Contains(keyword)) ||
                        (p.Reason != null && p.Reason.ToLower().Contains(keyword)))
                    {
                        foundCount++;

                        dataGridView1.Rows.Add(
                            p.Id,
                            p.FullName,
                            p.Age,
                            p.BirthDate,
                            p.Gender,
                            p.CivilStatus,
                            p.Address,
                            p.ContactNumber,
                            p.Oras.ToString("g"),
                            p.Reason
                        );
                    }
                }
            }

            Totalpatient.Text = foundCount.ToString();

            if (foundCount == 0)
            {
                MessageBox.Show("Walay nakit-an nga patient.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Update_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Walay record nga ma-update.");
                return;
            }


            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                DataGridViewRow row = dataGridView1.Rows[i];


                if (row.IsNewRow) continue;

                string? rowId = row.Cells[0].Value?.ToString();


                var patient = list.FirstOrDefault(p => p.Id == rowId);

                if (patient != null)
                {
                    patient.FullName = row.Cells[1].Value?.ToString();

                    if (int.TryParse(row.Cells[2].Value?.ToString(), out int parsedAge))
                        patient.Age = parsedAge;

                    patient.BirthDate = row.Cells[3].Value?.ToString();
                    patient.Gender = row.Cells[4].Value?.ToString();
                    patient.CivilStatus = row.Cells[5].Value?.ToString();
                    patient.Address = row.Cells[6].Value?.ToString();
                    patient.ContactNumber = row.Cells[7].Value?.ToString();

                    patient.Reason = row.Cells[9].Value?.ToString();
                }
            }


            var options = new JsonSerializerOptions { WriteIndented = true };
            string updatedJson = JsonSerializer.Serialize(list, options);
            File.WriteAllText(FileName, updatedJson);

            MessageBox.Show("Na-update na ang patient records!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPatientRecords();


        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Palihug pag-select og patient row nga i-delete.");
                return;
            }

            string? selectedId = dataGridView1.CurrentRow.Cells[0].Value?.ToString();
            string? selectedName = dataGridView1.CurrentRow.Cells[1].Value?.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Sigurado ka nga i-delete nimo si {selectedName} ({selectedId})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes && list != null)
            {
                var patientToRemove = list.FirstOrDefault(p => p.Id == selectedId);

                if (patientToRemove != null)
                {
                    list.Remove(patientToRemove);


                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string updatedJson = JsonSerializer.Serialize(list, options);
                    File.WriteAllText(FileName, updatedJson);

                    MessageBox.Show("Na-delete na ang patient record.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatientRecords();
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Addpay_Click(object sender, EventArgs e)
        {
            dataGridView2.EndEdit();

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Walay patient record nga nakit-an.");
                return;
            }


            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                DataGridViewRow row2 = dataGridView2.Rows[i];
                if (row2.IsNewRow) continue;

                string? rowId = row2.Cells[0].Value?.ToString();
                var patient = list.FirstOrDefault(p => p.Id == rowId);

                if (patient != null)
                {

                    patient.Status = row2.Cells[2].Value?.ToString();

                    if (decimal.TryParse(row2.Cells[3].Value?.ToString(), out decimal parsedBalance))
                    {
                        patient.TotalBalance = parsedBalance;
                    }
                }
            }


            var options = new JsonSerializerOptions { WriteIndented = true };
            string updatedJson = JsonSerializer.Serialize(list, options);
            File.WriteAllText(FileName, updatedJson);

            MessageBox.Show("Na-save na ang Status ug Total Balance!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPatientRecords();
        }

        private void Updatepay_Click(object sender, EventArgs e)
        {
            dataGridView2.EndEdit();

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Walay record nga ma-update.");
                return;
            }


            for (int i = 0; i < dataGridView2.Rows.Count; i++)
            {
                DataGridViewRow row2 = dataGridView2.Rows[i];
                if (row2.IsNewRow) continue;

                string? rowId = row2.Cells[0].Value?.ToString();
                var patient = list.FirstOrDefault(p => p.Id == rowId);

                if (patient != null)
                {
                    patient.Status = row2.Cells[2].Value?.ToString();

                    if (decimal.TryParse(row2.Cells[3].Value?.ToString(), out decimal parsedBalance))
                    {
                        patient.TotalBalance = parsedBalance;
                    }
                }
            }


            var options = new JsonSerializerOptions { WriteIndented = true };
            string updatedJson = JsonSerializer.Serialize(list, options);
            File.WriteAllText(FileName, updatedJson);

            MessageBox.Show("Na-update na ang Status ug Total Balance!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPatientRecords();
        }

        private void Deletepay_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null || dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Palihug pag-select og row sa ubos nga table nga i-clear ang Status ug Total Balance.");
                return;
            }

            string? selectedId = dataGridView2.CurrentRow.Cells[0].Value?.ToString();
            string? selectedName = dataGridView2.CurrentRow.Cells[1].Value?.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Sigurado ka nga i-clear nimo ang Status ug Total Balance ni {selectedName} ({selectedId})?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm == DialogResult.Yes && list != null)
            {
                var patient = list.FirstOrDefault(p => p.Id == selectedId);

                if (patient != null)
                {
                
                    patient.Status = "";
                    patient.TotalBalance = 0;

                   
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string updatedJson = JsonSerializer.Serialize(list, options);
                    File.WriteAllText(FileName, updatedJson);

                    MessageBox.Show("Na-clear na ang Status ug Total Balance!", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPatientRecords();
                }
            }
        }
    }
}

