namespace ContentStorageService.CommonModels
{
    public class RequestGenerationDTO
    {
        public string ModuleCode { get; set; } = string.Empty;

        public bool IsToDoList { get; set; } = true;

        public int? FormID { get; set; }
    }
}
