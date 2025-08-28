namespace ContentStorageService.Models
{
    public class SearchLabelDetailsFilter
    {
        public string? ReferenceNumber { get; set; }
        public int? LabelTypeId { get; set; }
        public int? SizeId { get; set; }
        public string? LabelName { get; set; }
        public string? LabelCode { get; set; }
        public string? Status { get; set; }
        public string? ApplicationId { get; set; }
        public string? ModuleId { get; set; }
        public string? UnitId { get; set; }
        public DateTime? CreatedOnFrom { get; set; }
        public DateTime? CreatedOnTo { get; set; }
        public string? CreatedBy { get; set; }
        public int PageIndex { get; set; } = 0;
        public int PageSize { get { return 10; } }
        public string? AdvanceSearch { get; set; }
    }

    public class SearchLabelDetailsResult
    {
        public int Id { get; set; } // Changed from string to int
        public int LabelTypeId { get; set; } // Changed from string to int
        public string LabelType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string LabelCode { get; set; } = string.Empty;
        public int Size { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? RequestCode { get; set; }
        public int? BasicInfoID { get; set; }
        public short? PlantID { get; set; }
        public int? StatusID { get; set; } // Changed from short to int
        public string? CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public string? SpecimenFilePath { get; set; }
        public int? SpecimenFileID { get; set; }
        public string? SpecimenFileRemarks { get; set; }

        public string Status { get; set; }

        public string StatusCode { get; set; }

        public DateTime EffectiveDate { get; set; }


    }

    //public class SearchResults<T>
    //{
    //    public List<T> SearchList { get; set; } = new List<T>();
    //    public int TotalNumberOfRows { get; set; }
    //    public int PageIndex { get; set; }
    //    public int PageSize { get; set; }
    //    public int TotalPages => (int)Math.Ceiling((double)TotalNumberOfRows / PageSize);
    //}
}
