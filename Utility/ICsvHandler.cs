using Hospital_Management_System.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Utility
{
    internal interface ICsvHandler 
    {
        public Result<List<T>> ReadCSV<T>(string filePath);
        public Result<bool> WriteCSV<T>(string filePath, List<T> data);
    }
}
