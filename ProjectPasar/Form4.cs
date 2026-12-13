using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
namespace ProjectPasar
{
    public partial class Form4 : Form
    {
        public string FileName = "CareTrust2.json";
        List<PatientProperties> list = new List<PatientProperties>();



        public Form4()
        {
            InitializeComponent();
        }

        public List<PatientProperties> LOAD(List<PatientProperties> list)
        {
            if (File.Exists(FileName))
            {
                string read = File.ReadAllText(FileName);
                list = JsonSerializer.Deserialize<List<PatientProperties>>(read);
            }
            else
            {
                MessageBox.Show("NO file exist");
            }
            return list;
        }






        private void PatientRegistrationhistory_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void PatientRecordshistory_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Close();
        }

        private void MakeAccounthistory_Click(object sender, EventArgs e)
        {
            Form4 form3 = new Form4();
            form3.Show();
            this.Close();
        }






        private void Form4_Load(object sender, EventArgs e)
        {

        }




        public void Print()
        {
            string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read);

            for(int i = 0; i < list.Count; i++) 
           {
                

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

            //dataGridView1.DataSource = null;
            //dataGridView1.Rows.Clear();

            foreach (var p in list)
            {
                //  dataGridView1.Rows.Add(
                //    p.Id,
                //  p.FullName,
                //p.Age,
                //p.BirthDate,
                // p.Gender,
                //  p.CivilStatus,
                //  p.Address,
                //  p.ContactNumber,
                //  p.Reason,
                //  p.Oras
                //  );
            }




        }
    }
}
    
    
