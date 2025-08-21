namespace ContentStorageService.Models
{
    public class QRCSPacksInfo
    {
        public string PackNumber { get; set; }

        public decimal? GrossWeight { get; set; }

        public decimal? TareWeight { get; set; }

        public decimal NetWeight { get { return (GrossWeight ?? 0) + (TareWeight ?? 0); } }

        public string ContainerType { get; set; }

        public int Id { get; set; }
    }
}
