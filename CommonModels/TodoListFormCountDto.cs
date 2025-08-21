namespace ContentStorageService.CommonModels
{
    public class TodoListFormCountDto
    {
        public int FormId { get; set; }
        public string FormTitle { get; set; } = string.Empty;
        public int FormCount { get; set; }
        public string ModuleCode { get; set; } = string.Empty;
    }
}
