using ContentStorageService.CommonModels;

namespace ContentStorageService.Models
{
    public class PlantIDBO
    {
        public short PlantActualID { get; set; } 
        public string PlantReferenceID { get; set; } = string.Empty;
        public string PlantName { get; set; } = string.Empty;
    }

    public class FormsData
    {
        public string FormID { get; set; } = string.Empty;
        public string FormType { get; set; } = string.Empty;
        public string ApprovalType { get; set; } = string.Empty;
        public string FormName { get; set; } = string.Empty;
        public string ModuleCode { get; set; } = string.Empty;
    }

    public class RequestBasicInfoResponse
    {
        public string ResultType { get; set; } = string.Empty;
        public string RequestCode { get; set; } = string.Empty;
        public string ResponseCode { get; set; } = string.Empty;
        public string BasicInfoID { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class USMResponseBO
    {
        public string ResponseCode { get; set; }

        public string? ReferenceID { get; set; }

        public string? ResultType { get; set; }

        public string? ResponseStatus { get; set; }

        public List<string>? ReferenceIDLst { get; set; }

        public USMResponseBO()
        {
            ResponseCode = ReturnCodesConstants.Success;

            ResultType = ReturnCodesConstants.Success;
        }
    }

    public class StatusInfo
    {
        public string StatusID { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
    }

   

}
