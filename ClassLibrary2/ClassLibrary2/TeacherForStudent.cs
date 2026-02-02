using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class TeacherForStudent:BaseEntity
    {
        private int idTeacher;
        private int idStudent;

        public int IdTeacher { get => idTeacher; set => idTeacher = value; }
        public int IdStudent { get => idStudent; set => idStudent = value; }
    }
}
