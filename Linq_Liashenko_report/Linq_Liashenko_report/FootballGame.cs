using System;
using System.Collections.Generic;
using System.Text;

namespace Linq_Liashenko_report
{
    public class FootballGame
    {
        public DateTime Date { get; set; }
        public string Home_team { get; set; }
        public string Away_team { get; set; }
        public int Home_score { get; set; }
        public int Away_score { get; set; }
        public string Tournament { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public bool Neutral { get; set; }
    }
}
