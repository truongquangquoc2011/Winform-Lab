using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab05_DAL.Entities;
namespace lab05_BUS
{
    public class MajorService
    {
        public List<Major> GetAllByFacuty(int facultyID)
        {
            SVDBContext context = new SVDBContext();
            return context.Major.Where(p => p.FacultyID == facultyID).ToList();
        }

    }
}
