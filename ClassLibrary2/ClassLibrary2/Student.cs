using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class Student:Person
    {
        private int phoneNumber;

        public int PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
    }
}
