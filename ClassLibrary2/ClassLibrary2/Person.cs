using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class Person:BaseEntity
    {
        private string firstName;
        private string lastName;
        private City cityName;

        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public City CityName { get => cityName; set => cityName = value; }
    }
}
