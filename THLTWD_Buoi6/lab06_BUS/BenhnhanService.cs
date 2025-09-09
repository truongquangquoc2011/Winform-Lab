using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab06_DAL;

namespace lab06_BUS
{
    public class BenhnhanService
    {
        public List<BenhNhan> GetAll()
        {
            QLCV context = new QLCV();
            return context.BenhNhan.ToList();
        }
    }
}
