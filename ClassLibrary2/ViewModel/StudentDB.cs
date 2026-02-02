using ClassLibrary2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class StudentDB : PersonDB
    {
        public StudentList SelectAll()
        {
            command.CommandText = $"SELECT StudentTBL.phoneNumber, PersonTBL.id, PersonTBL.firstName, " +
                                  $"PersonTBL.lastName, PersonTBL.cityCode" +
                                  $"FROM (PersonTBL INNER JOIN StudentTBL ON PersonTBL.id = StudentTBL.id)";
            StudentList sList = new StudentList(base.Select());
            return sList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Student s = entity as Student;
            s.PhoneNumber =int.Parse(reader["phoneNumber"].ToString());
            base.CreateModel(entity);
            return s;
        }

        public override BaseEntity NewEntity()
        {
            return new Student();
        }

        private static StudentList list = new StudentList();

        public static Student SelectById(int id)
        {
            StudentDB db = new StudentDB();
            list = db.SelectAll();

            Student g = list.Find(item => item.Id == id);
            return g;
        }
    }
}