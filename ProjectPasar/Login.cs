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
            OnGoToSignUp?.Invoke(this, EventArgs.Empty);

           
           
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

        string FileName = "StaffAccount.json";
        List<Staff> list = new List<Staff>();
        private void loginbtn_Click(object sender, EventArgs e)
        {

            list = LoadStaff();
            if (string.IsNullOrEmpty(UserNameLogin.Text) || string.IsNullOrEmpty(PasswordLogin.Text))
            {

                MessageBox.Show("Must input ");
            }
           
                string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<Staff>>(read);
            bool Basa = true;






            //        foreach (var succes in  list )
            //        {

            //          if(UserNameLogin.Text == succes.UserNameSignUp && PasswordLogin.Text == succes.PasswordSignUp)
            //              {
            //                 MessageBox.Show("Success Log in Account");
            //                 OnLoginSuccess?.Invoke(this, EventArgs.Empty);

            //             }


            //         }

            Staff found = list.Find(s => s.UserNameSignUp == UserNameLogin.Text && s.PasswordSignUp == PasswordLogin.Text);



            if (found != null)
            {
                MessageBox.Show("Log in Sucess");
                OnLoginSuccess?.Invoke(this, EventArgs.Empty);

            }
            else
            {
                MessageBox.Show("No existing account");
            }
            UserNameLogin.Clear();
            PasswordLogin.Clear();
        }

        private void ExitLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



    }
}
