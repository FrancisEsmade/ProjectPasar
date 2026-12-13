using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectPasar
{
    public class PatientProperties
    {
        public string? Id { get; set; }
        public string? FullName { get; set; }
        public int Age { get; set; }
        public string? BirthDate { get; set; }
        public string? Gender { get; set; }
        public string? CivilStatus { get; set; }

        public string? Address { get; set; }

        public string? Reason { get; set; }

        public string? ContactNumber { get; set; }

        public DateTime Oras { get; set; } = DateAndTime.Now;

        public string? ADmission { get; set; } = "Admitted";

        public string? Status { get; set; }
        public string? Room {  get; set; }
      

        public DateTime  HistoryTime{get;set;} = DateAndTime.Now;




    }
}
