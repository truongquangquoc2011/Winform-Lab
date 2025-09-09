using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab05_DAL.Entities;

namespace lab05_BUS
{
    public class FacultyService
    {
        public List<Faculty> GetAll()
        {
            SVDBContext context = new SVDBContext();
            return context.Faculty.ToList();
        }
    }
}
