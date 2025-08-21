namespace ContentStorageService.CommonModels
{
    public class TransResults
    {
        public string UserID { get; set; }

        public string DeptID { get; set; }

        public string DeptCode { get; set; }

        public string UnitCode { get; set; }

        public string UnitID { get; set; }

        public string DesignationID { get; set; }

        public string UserLogID { get; set; }

        public string LoginID { get; set; }

        public string UserActualID { get; set; }

        public string UnitActualID { get; set; }

        public string DepartmentActualID { get; set; }

        public string? UserName { get; set; }

        public string? Designation { get; set; }

        public string? DepartmentName { get; set; }

        public string? UnitName { get; set; }

        public DateTime UTCTime
        {
            get
            {
                return DateTime.UtcNow;
            }
        }
    }
}
