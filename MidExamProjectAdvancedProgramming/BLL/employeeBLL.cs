using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MidExamProjectAdvancedProgramming.BLL
{
    public class employeeBLL
    {
        public int id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string contact { get; set; }
        public int job_title_id { get; set; }
        public int department_id { get; set; }
        public DateTime hire_date { get; set; }
        public string photo_path { get; set; }
        public decimal salary { get; set; }
        public string gender { get; set; }
        public string address { get; set; }
        public DateTime birth_date { get; set; }

        
    }
}
