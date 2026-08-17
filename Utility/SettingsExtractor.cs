using Hospital_Management_System.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Utility
{
    internal class SettingsExtractor
    {
        public static readonly SettingsExtractor instance = new SettingsExtractor();
        private IConfigurationRoot? configs;
        public Result<string> adminPath { get; private set; }
        public Result<string> patientPath { get; private set; }
        public Result<string> doctorPath { get; private set; }
        public Result<string> appointmentPath { get; private set; }
        private SettingsExtractor()
        {
            const string configPath = "appsettings.json";
            
            try
            {
                configs = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(configPath)
                .Build();

                string? path = configs["adminFilePath"];
                adminPath = (path != null) ? Result<string>.withSuccess(path) : throw new Exception("Could'nt find admin path in appsettings.json");

                path = configs["patientFilePath"];
                patientPath = (path != null) ? Result<string>.withSuccess(path) : throw new Exception("Could'nt find patient path in appsettings.json");
                
                path = configs["doctorFilePath"];
                doctorPath = (path != null) ? Result<string>.withSuccess(path) : throw new Exception("Could'nt find doctor path in appsettings.json");

                path = configs["appointmentFilePath"];
                appointmentPath = (path != null) ? Result<string>.withSuccess(path) : throw new Exception("Could'nt find appointment path in appsettings.json");
            }
            catch (Exception _)
            {
                adminPath = Result<string>.withError(_.Message);
                patientPath = Result<string>.withError(_.Message);
                doctorPath = Result<string>.withError(_.Message);
                appointmentPath = Result<string>.withError(_.Message);
            }


        }

    }
}
