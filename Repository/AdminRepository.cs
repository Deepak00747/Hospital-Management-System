using Hospital_Management_System.Model;
using Hospital_Management_System.Utility;


namespace Hospital_Management_System.Repository
{
    internal class AdminRepository : IAdminRepository
    {
        ICsvHandler csvHandler;
        public AdminRepository(ICsvHandler csvHandler)
        {
            this.csvHandler = csvHandler;
        }
      
        public Result<List<Admin>> getAll()
        {
            Result<string> adminPathResult = SettingsExtractor.instance.adminPath;

            if (!adminPathResult.isSuccess && adminPathResult.Value == null)
                return Result<List<Admin>>.withError("There was a problem fetching adminPath from appSettings");

            string adminPath = adminPathResult.Value!;

            return csvHandler.ReadCSV<Admin>(adminPath);
        }
    }
}
