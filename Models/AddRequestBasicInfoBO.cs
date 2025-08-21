namespace ContentStorageService.Models
{
    public class AddRequestBasicInfoBO
    {
        public string? ModuleCode { get; set; }

        public string? RequestCode { get; set; }

        public int? SNo { get; set; }

        public string? StatusID { get; set; }

        public bool ToDoList { get; set; } = false;

        public bool IsDynamicModule { get; set; } = false;

        public string? SubmissionID { get; set; }

        public string? FormID { get; set; }

        public string? BasicInfoID { get; set; }

        public string? DepartmentID { get; set; }

        public string ApprovalType { get; set; }

        public string? AppCode {  get; set; }

    }

    public class InsertRequestBasicInfoRequest
    {
        public AddRequestBasicInfoBO Data { get; set; }

        public bool IsFromSync { get; set; } = false;

        public string AppCode { get; set; } = string.Empty;
    }
}
