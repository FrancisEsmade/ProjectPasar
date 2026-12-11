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
    public partial class Records : Form
    {
        string FileName = "CareTrust1.json";
        List<PatientProperties> list = new List<PatientProperties>();
        public Records()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Zero_Click(object sender, EventArgs e)
        {

        }

        private void Records_Load(object sender, EventArgs e)
        {
            string read = File.ReadAllText(FileName);
            list = JsonSerializer.Deserialize<List<PatientProperties>>(read);
            int count = 0;

            foreach(var patient in list)
            {
                count += 1;

            }
            Zero.Text = count.ToString();

        }
    }
}
