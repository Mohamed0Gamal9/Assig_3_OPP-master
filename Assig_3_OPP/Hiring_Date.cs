using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Assig_3_OPP
{
    internal class Hiring_Date
    {
        private int day;
        private int month;
        private int year {  get; set; }


        public int Day
        {
            get { return day; }
            set
            {
                if (value >= 1 && value <= 31)
                {
                    day = value;
                }
                else
                { Console.WriteLine("must number betw 1 and 31");
                }
            }
        }
        public int Month
        {
            get { return month; }
            set {
                if (value >= 1 && value <= 12)
                {
                    month = value;
                }
                else
                { Console.WriteLine("must number betw 1 and 12");
                }
            }
        }
        public Hiring_Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public override string ToString() {
            return $"day:{day},month:{month},year:{year}";
        }

    }
}
