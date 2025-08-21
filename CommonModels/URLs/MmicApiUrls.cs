namespace ContentStorageService.CommonModels.URLs
{
    public class MmicApiUrls
    {
        public const string ExecuteDynamicQueryServiceFromQRCS = "ExecuteDynamicQuery/ExecuteDynamicQueryServiceFromQRCS";

        public const string GetModuleRequestCodesByModuleCode = "ExecuteDynamicQuery/GetModuleRequestCodesByModuleCode?moduleCode={0}";

        public const string GetQRCSPackesByModuleCode = "QRCS/GetQRCSPackesByModuleCode?moduleCode={0}&ReferenceID={1}";

        public const string QRCodeScanHandler = "QRCS/QRCodeScanHandler";
    }
}
