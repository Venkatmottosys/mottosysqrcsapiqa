namespace ContentStorageService.Models
{
    public class FileUploadResultBO
    {
        public string FileName { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FileUrl { get; set; }
    }

    public class FileUploadResponseBO
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FileUrl { get; set; }
    }
}
