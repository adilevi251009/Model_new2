using ClassLibrary2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class CityDB:BaseDB
    {
        public CityList SelectAll()
        {
            command.CommandText = $"SELECT * FROM CityTbl";
            CityList groupList = new CityList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            City ct = entity as City;
            ct.CityName = reader["areaName"].ToString();
            base.CreateModel(entity);
            return ct;
        }

        public override BaseEntity NewEntity()
        {
            return new City();
        }
        

        private static CityList list = new CityList();
        public static City SelectById(int id)
        {
            CityDB db = new CityDB();
            list = db.SelectAll();
            City g = list.Find(item => item.Id == id);
            return g;
        }

    }

}
