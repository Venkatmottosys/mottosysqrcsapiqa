using ContentStorageService.CommonModels.URLs;

namespace ContentStorageService.CommonModels
{
    public class AppSettingKeys
    {
        public static string formEngineApiUrl;
        public static string USMApiUrl;
        public static string WorflowServiceUrl;
        public static string InvApiUrl;
        public static string UtilApiUrl;
        public static string MMICApiUrl;
        public static string ImageVideoPath;
        public static string BaseUrl;
        public static void AppSettingKey(IConfiguration configuration)
        {
            formEngineApiUrl = configuration.GetSection("FormEngineApiUrl").Value;
            USMApiUrl = configuration.GetSection("USMApiUrl").Value;
            WorflowServiceUrl = configuration.GetSection("WorflowServiceUrl").Value;
            InvApiUrl = configuration.GetSection("InvApiUrl").Value;
            UtilApiUrl = configuration.GetSection("UtilApiUrl").Value;
            MMICApiUrl = configuration.GetSection("MMICApiUrl").Value;
            ImageVideoPath = configuration.GetSection("ImageVideoPath").Value;
            BaseUrl = configuration.GetSection("BaseUrl").Value;


        }


        public static string GetAppSettingValue(string key, IConfiguration configuration)
        {
            return configuration.GetSection(key).Value;

        }
    }
}
