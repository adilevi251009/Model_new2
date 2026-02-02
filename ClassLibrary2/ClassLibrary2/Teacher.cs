using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class Teacher : Person
    {
        private bool isEducator;
        private DateTime startWorking;

        public bool IsEducator { get => isEducator; set => isEducator = value; }
        public DateTime StartWorking { get => startWorking; set => startWorking = value; }
    }
}
