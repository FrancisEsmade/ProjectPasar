
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using Microsoft.VisualBasic;
namespace ProjectPasar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
      

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        //   public string FileName = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\Caretrust.json"));
        public string FileName = "CareTrust1.json";
        public    List<PatientProperties> list = new List<PatientProperties>();

        public List<PatientProperties> LoadPatient()
        {
            if (File.Exists(FileName))
            {
                string read = File.ReadAllText(FileName);
                list = JsonSerializer.Deserialize<List<PatientProperties>>(read);
            }


            return list;
        }


        private void MakeAccount_Click(object sender, EventArgs e)
        {
            //panelAuth.Visible = true;
            /// panelAuth.BringToFront();
            // login1.Visible = false;
            //signUp1.Visible = true;
            //  CenterControl(signUp1);


            Form3 form3 = new Form3();
            form3.Show();
            this.Close();
        }
        private void CenterControl(Control ctrl)
        {
            //  ctrl.Left = (panelAuth.Width - ctrl.Width) / 2;
            //ctrl.Top = (panelAuth.Height - ctrl.Height) / 2;
        }

        private void panelAuth_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void PatientRecords_Click(object sender, EventArgs e)
        {
            PatientRecords.Show();

            Form2 form2 = new Form2();

            form2.ShowDialog();
            this.Close();



        }

        private void login1_Load(object sender, EventArgs e)
        {

        }

        private void patientRecords1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void signUp1_Load(object sender, EventArgs e)
        {

        }

        private void Register_Click(object sender, EventArgs e)
        {

            PatientProperties patient = new PatientProperties();


            list = LoadPatient();

            if (string.IsNullOrEmpty(PatientID.Text))
            {
                MessageBox.Show("Must input Patient Id");
            }
            else
            {
                patient.Id = PatientID.Text;
            }

            if (string.IsNullOrWhiteSpace(fullname.Text))
            {
                MessageBox.Show("Must input Full Name");
            }
            {

                patient.FullName = fullname.Text;
            }

            int edad = 0;

            if (int.TryParse(age.Text, out edad))
            {
                patient.Age = edad;
            }
            else
            {
                MessageBox.Show("Must Input Age number!!!");
            }


            patient.BirthDate = dateofbirth.Text;


            if (male.Checked)
            {
                patient.Gender = male.Text;
            }
            else if (female.Checked)
            {
                patient.Gender = female.Text;
            }
            else
            {
                MessageBox.Show("Must choose Gender");
            }

          

            patient.CivilStatus = civilstatus.Text;
           
            patient.Reason = reason.Text;

            if (string.IsNullOrWhiteSpace(contactnumber.Text))
            {
                MessageBox.Show("Must input number contact");
            }
            else
            {
                patient.ContactNumber = contactnumber.Text;


            }

            if(string.IsNullOrWhiteSpace(address.Text))
            {
                MessageBox.Show("Must Enter a Home address");
            }
            else
            {
                patient.Address = address.Text;

            }


            if(string.IsNullOrWhiteSpace(PatientID.Text) || string.IsNullOrWhiteSpace(fullname.Text)|| string.IsNullOrWhiteSpace(age.Text) || string.IsNullOrWhiteSpace(dateofbirth.Text) || string.IsNullOrWhiteSpace(address.Text)|| string.IsNullOrWhiteSpace(reason.Text))
            {
                MessageBox.Show("Must input them all");
            }
            {
                list.Add(patient);
            }
               


            string Json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, Json);

            fullname.Clear();
            age.Clear();
            dateofbirth.Clear();
            civilstatus.SelectedIndex = -1;
            contactnumber.Clear();
            reason.Clear();
            PatientID.Clear();
            address.Clear();
            male.Checked = false;
            female.Checked = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void address_TextChanged(object sender, EventArgs e)
        {

        }

        private void PatientBilling_Click(object sender, EventArgs e)
        {
            Records records = new Records();
            records.Show();
            this.Hide();
        }

        private void login1_Load_1(object sender, EventArgs e)
        {

        }

        private void signUp1_Load_1(object sender, EventArgs e)
        {

        }

        private void PatientRegistration_Click(object sender, EventArgs e)
        {

        }

        private void PatientHistory1_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Close();
        }
    }
}






