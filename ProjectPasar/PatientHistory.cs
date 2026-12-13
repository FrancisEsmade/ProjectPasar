using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPasar
{
    internal class PatientHistory
    {

        public string? Idhistory { get; set; }
        public string? FullNamehistory { get; set; }
        public int Agehistory { get; set; }
        public string? BirthDatehistory { get; set; }
        public string? Genderhistory { get; set; }
        public string? CivilStatushistory { get; set; }

        public string? Addresshistory { get; set; }

        public string? Reasonhistory { get; set; }

        public string? ContactNumberhistory { get; set; }

        public DateTime Orashistory { get; set; } = DateAndTime.Now;

        public string? ADmissionhistory { get; set; }
        public string? Statushistory { get; set; } = " ";
        public DateTime HistoryTime { get; set; } = DateAndTime.Now;

    }
}
