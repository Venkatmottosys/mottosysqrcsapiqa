namespace ContentStorageService.CommonModels
{
    public class ResponseBo
    {
        public int? ID {  get; set; }

        public string? ResultFlag {  get; set; }

        public string? ResultType {  get; set; }
        
        // Additional fields from MottosysInvAPI pattern
        public string? RequestCode { get; set; }
        
        public int? BasicInfoID { get; set; }
        
        public string? ReferenceID { get; set; }

        public ResponseBo()
        {
            ResultFlag = ReturnCodesConstants.Success;
            
        }
    }

    public class MMICResponseBo
    {
        public string? ResponseCode { get; set; }

        public string? ReferenceID { get; set; }

        public MMICResponseBo()
        {
            ResponseCode = ReturnCodeConstants.Success;
        }
        
    }
}
