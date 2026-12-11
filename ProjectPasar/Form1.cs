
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
            //this.WindowState = FormWindowState.Maximized;





         //   panelAuth.Visible = true;
         //   panelAuth.BringToFront();
       //     login1.Visible = true;
        //    signUp1.Visible = false;

     //       CenterControl(login1);
      //      CenterControl(signUp1);

    //        panelAuth.Resize += (s, e) =>
       //      {
    //             CenterControl(login1);
       //          CenterControl(signUp1);
    //         };

  //          login1.OnGoToSignUp += (s, e) =>
   //     {
     //       login1.Visible = false;
    //        signUp1.Visible = true;
    //        CenterControl(signUp1);
     //   };

     //       login1.OnLoginSuccess += (s, e) =>
     //        {
   //              panelAuth.Visible = false;
        //     };

          //  signUp1.OnGoToLogin += (s, e) =>
           //     {
            //        signUp1.Visible = false;
             //       login1.Visible = true;
            //        CenterControl(login1);
            //    };

         //   signUp1.OnSignUpSuccess += (s, e) =>
                   //{
         //              panelAuth.Visible = false;
             //     };

        
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private string FileName = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CareTrust1.json"));
        List<PatientProperties> list = new List<PatientProperties>();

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
            patient.Address = address.Text;
            patient.Reason = reason.Text;

            if (string.IsNullOrEmpty(contactnumber.Text))
            {
                MessageBox.Show("Must input number contact");
            }
            else
            {
                patient.ContactNumber = contactnumber.Text;


            }

            list.Add(patient);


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
    }
}






