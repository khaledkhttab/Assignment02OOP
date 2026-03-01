using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment02OOP
{
    class Employee
    {

       
            public string Name { get; set; }
            public int Id { get; set; }

            public SecurityLevel securitylevel { get; set; }

            public decimal Salary { get; set; }

            public Gender gender { get; set; }

            public HireDate HireDate { get; set; }

        public override string ToString()
        {
            return String.Format(
                "ID: {0}\nName: {1}\nGender: {2}\nSecurity Level: {3}\nHire Date: {4}\nSalary: {5:C}\n",
                Id, Name, gender, securitylevel, HireDate, Salary);
        }

        }

    }
