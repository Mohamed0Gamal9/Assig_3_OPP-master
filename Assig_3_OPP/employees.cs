using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assig_3_OPP.security_privileges
{
    internal class employees
    {
        private int id { get; set; }
        private string name { get; set; }
        private security_privileges security_level { get; set; }
        private double salary { get; set; }
        private DateTime hiredate { get; set; }
        public char gender;

        public char Gender
        {
            get { return gender; }
            set { if (value == 'm'||value == 'f')
                {
                    gender = value;
                }
                else {
                    Console.WriteLine("must male or female");
                }
            }
        }


        public employees(int id, string name, security_privileges security_level, double salary, char gender, DateTime hiredate)
        {
            this.id = id;
            this.name = name;
            this.security_level = security_level;
            this.salary = salary;
            this.gender = gender;
            this.hiredate = hiredate;
        }
        public employees( string name, DateTime hiredate)
        {
            
            this.name = name;
            this.hiredate = hiredate;
        }
        public override string ToString()
        {
            return $"Employee ID:{id},Name: {name},Gender: {(gender)}\n"+
                   $"Security Level: {security_level},Salary: {salary} \n"+
                   $"Hire Date: {hiredate}";
        }
    }
}
