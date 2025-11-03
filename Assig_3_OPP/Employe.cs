using Assig_3_OPP.security_privileges;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Assig_3_OPP.security_privileges
{
    internal class Employe: employees
    {   
      
        private string role;
        private bool full_Permissions;


        public Employe(int id, string name, security_privileges securityLevel, string role, bool fullPermissions, double salary, char gender, DateTime hiredate)
         : base(id, name, securityLevel, salary, gender, hiredate)
        {
            this.role = role;
            this.full_Permissions = fullPermissions;
        }

        public string Role
        {
            get { return role; }
            set {
                if (!string.IsNullOrEmpty(value))
                {
                    role = value;
                }
                else
                {
                    Console.WriteLine("employ maust have role");
                }
            }
        }
        public bool Full_Permissions
        {
            get { return full_Permissions; }
            set { full_Permissions = value; }
        }
        public override string ToString()
        {
            return $"{base.ToString()}\n"+
                   $"role:{role},\nfull_Permissions:{full_Permissions}";
        }
    }
}
