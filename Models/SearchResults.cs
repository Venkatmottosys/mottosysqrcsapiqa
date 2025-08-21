namespace ContentStorageService.Models
{
    public class SearchResults<T>
    {
        public List<T> SearchList { get; set; } = new List<T>();
        public int TotalNumberOfRows { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalNumberOfRows / PageSize);
    }
}
