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

namespace ProjectPasar
{
    public partial class SignUp : UserControl
    {
        public event EventHandler OnSignUpSuccess;
        public event EventHandler OnGoToLogin;
        public SignUp()
        {
            InitializeComponent();

        
        }
      public  string FileName = "StaffAccount1.json";
        List<Staff> list = new List<Staff>();
        
        public List<Staff> LoadStaff()
        {
            if(File.Exists(FileName))
            {
                string read = File.ReadAllText(FileName);
                list = JsonSerializer.Deserialize<List<Staff>>(read);
            }
            return list;
        }
        private void SignUp_Load(object sender, EventArgs e)
        {

        }
        private void GoToLogin()
        {
            Control parentPanel = this.Parent;
            if (parentPanel != null)
            {
                parentPanel.Controls.Clear();
                Login loginControl = new Login();
                loginControl.Dock = DockStyle.Fill;
                parentPanel.Controls.Add(loginControl);
            }
        }

        private object Close()
        {
            throw new NotImplementedException();
        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();

            staff.FullNameSignUp = NameSignup.Text;
            list = LoadStaff();

            if (int.TryParse(AgeSignup.Text, out int age))
            {
                staff.AgeSignUp = age;
            }
            else
            {
                MessageBox.Show("Must input Age number");
            }


            if (MaleSignup.Checked)
            {
                staff.Gender = MaleSignup.Text;
            }
            else if (FemaleSignup.Checked)
            {
                staff.Gender = FemaleSignup.Text;
            }
            else
            {
                MessageBox.Show("Must choice Gender");
            }

            staff.UserNameSignUp = UserNameSignup.Text;

            staff.PasswordSignUp = PasswordSignup.Text;

           list.Add(staff);

            if (string.IsNullOrWhiteSpace(NameSignup.Text) || string.IsNullOrWhiteSpace(AgeSignup.Text) || string.IsNullOrWhiteSpace(UserNameSignup.Text) || string.IsNullOrWhiteSpace(PasswordSignup.Text))
            {
                MessageBox.Show("Must input them all");
            }
            else 
            {
                string Json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FileName,Json);

                MessageBox.Show("Account Created Successfully!");

                
                GoToLogin();

            }


                  
        }

        private void gotologin_Click(object sender, EventArgs e)
        {
            //OnGoToLogin?.Invoke(this, EventArgs.Empty);


        }

        private void ExitSignup_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }
    }
}
