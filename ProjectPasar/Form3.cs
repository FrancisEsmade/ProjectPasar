using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectPasar
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public void AddUserControl(UserControl userControl)
        {

            userControl.Dock = DockStyle.None;
            panel3.Controls.Clear();
            panel3.Controls.Add(userControl);
            userControl.BringToFront();

        }

        private void LoginBTN_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            AddUserControl(login);
            
            LoginBTN.Enabled = false;

            SignupBTN.Enabled = true;


        }

        private void SignupBTN_Click(object sender, EventArgs e)
        {
            SignUp sign = new SignUp();
            AddUserControl(sign);
            SignupBTN.Enabled = false;
            LoginBTN.Enabled = true;


        }
    }
}
