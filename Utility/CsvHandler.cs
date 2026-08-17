using CsvHelper;
using Hospital_Management_System.Model;
using System.Globalization;

namespace Hospital_Management_System.Utility
{
    internal class CsvHandler : ICsvHandler
    {
        public Result<List<T>> ReadCSV<T>(string filePath)
        {
            List<T> result = new List<T>();

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                using (CsvReader cr = new CsvReader(sr, CultureInfo.InvariantCulture))
                {
                    result.AddRange(cr.GetRecords<T>());
                    sr.Close();
                }
                return Result<List<T>>.withSuccess(result);
            }
            catch (Exception _)
            {
                return Result<List<T>>.withError(_.Message);
                //return new Result<List<T>>().withError("Records could not be fetched. Check the file and it's format");
            }
        }
        public Result<bool> WriteCSV<T>(string filePath, List<T> data)
        {
            try
            {
                using (var sw = new StreamWriter(filePath))
                using (var csv = new CsvWriter(sw, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(data);
                }

                return Result<bool>.withSuccess(true);
            }
            catch (Exception _)
            {
                return Result<bool>.withError(_.Message);
            }
            
        }

    }
}
