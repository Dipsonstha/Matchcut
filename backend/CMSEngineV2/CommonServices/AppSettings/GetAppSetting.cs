using CommonServices.DataHandling;
using Microsoft.Extensions.Configuration;
using ModelEntities.SystemManageModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices.AppSettings
{
  public  class GetAppSetting
    {
        public readonly string _connectionString = string.Empty;
        public readonly string appsettinguse = string.Empty;
        public IConfiguration Configuration { get; }
        private readonly IConfigurationRoot AllData;
        public GetAppSetting()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var mainpath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(mainpath, false);

            var root = configurationBuilder.Build();
            // getting the name for appsetting which is want to use.
            appsettinguse = root.GetSection("Appsetting").Value;


            var useconfigurationBuilder = new ConfigurationBuilder();
            var usepath = Path.Combine(Directory.GetCurrentDirectory(), $"appsettings.json");
            useconfigurationBuilder.AddJsonFile(usepath, false);
            AllData = useconfigurationBuilder.Build();
        }
        public string ConnectionString
        {
            get => AllData.GetSection("ConnectionStrings").GetSection("DatabaseConnection").Value;
        }
        public EncryptionConfig GetEncryption()
        {
            IConfiguration cIC = AllData.GetSection("EncryptionConfig");
            EncryptionConfig encryptionConfig = new EncryptionConfig()
            {
                PassPhrase = cIC.GetSection("PassPhrase").Value,
                SaltValue = cIC.GetSection("SaltValue").Value,
                HashAlgorithm = cIC.GetSection("HashAlgorithm").Value,
                PasswordIterations = cIC.GetSection("PasswordIterations").Value,
                InitVector = cIC.GetSection("InitVector").Value,
                KeySize = cIC.GetSection("KeySize").Value,
                SecretKey = cIC.GetSection("SecretKey").Value,
            };
            return encryptionConfig;
        }
        public Captach GetCaptach()
        {
            IConfiguration cIC = AllData.GetSection("captach");
            Captach encryptionConfig = new Captach()
            {
                SiteKey = cIC.GetSection("sitekey").Value,
                Secrect = cIC.GetSection("secert").Value,
            };
            return encryptionConfig;
        }
    }
}
