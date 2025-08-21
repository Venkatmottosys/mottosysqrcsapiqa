namespace ContentStorageService.CommonModels
{
    public class DynamicQueryResponseBO
    {
        public List<Dictionary<string, object>> Data { get; set; } = new();
    }
}
