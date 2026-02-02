using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary2
{
    public class TeacherList:List<Teacher>
    {
        public TeacherList() { }
        public TeacherList(IEnumerable<Teacher> list) : base(list) { }
        public TeacherList(IEnumerable<BaseEntity> list) : base(list.Cast<Teacher>().ToList()) { }
    }
}
