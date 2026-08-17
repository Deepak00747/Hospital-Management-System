using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Repository
{
    internal interface IAdminRepository
    {
        Result<List<Admin>> getAll();
    }
}
