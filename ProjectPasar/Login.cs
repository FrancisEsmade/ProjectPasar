using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.IO;
namespace ProjectPasar
{
    public partial class Login : UserControl
    {
        public event EventHandler OnLoginSuccess;
        public event EventHandler OnGoToSignUp;
        public Login()
        {
            InitializeComponent();
        }

        private void SignUpBtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //OnGoToSignUp?.Invoke(this, EventArgs.Empty);

           
           
        }

        public List<Staff> LoadStaff()
        {
            if (File.Exists(FileName))
            {
                string read = File.ReadAllText(FileName);
                list = JsonSerializer.Deserialize<List<Staff>>(read);
            }
            return list;
        }

        string FileName = "StaffAccount1.json";
        List<Staff> list = new List<Staff>();
        internal Func<object, object, object> FormClosed;

        private void loginbtn_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(UserNameLogin.Text) ||
    string.IsNullOrWhiteSpace(PasswordLogin.Text))
            {
                MessageBox.Show("Must input Username and Password!");
                return;
            }

            list = LoadStaff();

            if (list == null)
            {
                MessageBox.Show("No existing account!");
                return;
            }

            Staff found = list.Find(s =>
                s.UserNameSignUp == UserNameLogin.Text &&
                s.PasswordSignUp == PasswordLogin.Text);

            if (found != null)
            {
                MessageBox.Show("Login Successful!");

                // Open Form1
                Form1 form1 = new Form1();
                form1.Show();

                // Hide Form3 (the form containing Login)
                this.FindForm().Hide();
            }
            else
            {
                MessageBox.Show("No existing account!");
            }

            UserNameLogin.Clear();
            PasswordLogin.Clear();





            //        foreach (var succes in  list )
            //        {

            //          if(UserNameLogin.Text == succes.UserNameSignUp && PasswordLogin.Text == succes.PasswordSignUp)
            //              {
            //                 MessageBox.Show("Success Log in Account");
            //                 OnLoginSuccess?.Invoke(this, EventArgs.Empty);

            //             }


            //         }


        }

        private void ExitLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



    }
}
