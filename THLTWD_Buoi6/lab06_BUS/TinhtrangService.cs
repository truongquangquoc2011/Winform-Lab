using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab06_DAL;


namespace lab06_BUS
{
    public class TinhtrangService
    {
        public List<TinhTrang> GetAll()
        {
            using (QLCV context = new QLCV())
            {
                return context.TinhTrang.ToList();
            }
        }
    }

}
