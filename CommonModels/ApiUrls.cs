namespace ContentStorageService.CommonModels
{
    public static class FormEngineApiUrls
    {
        public const string FormDataByModuleCode = "Form/FormDataByModuleCode?moduleCode={0}&appCode={1}";
        public const string GetFormInfoByFormCode = "Form/GetFormInfoByFormCode?formCode={0}";
    }

    public static class USMAPIUrls
    {
        public const string UpdateInvRequestList = "Common/UpdateInvRequestList?basicInfoID={0}&requestID={1}";
        public const string GetUserDetails = "/api/USM/GetUserDetails/{0}";
        public const string UpdateUserSession = "/api/USM/UpdateUserSession";
        public const string InsertRequestBasicInfo = "RequestBase/InsertRequestBasicInfo";
    }

    //public static class AppSettingKeys
    //{
    //    public const string FormEngineApiUrl = "FormEngineApiUrl";
    //    public const string USMApiUrl = "USMApiUrl";
    //    public const string DatabaseConnection = "DefaultConnection";
    //}
}
