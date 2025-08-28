using System.Data;

namespace ContentStorageService.CommonModels
{
    public static class ModuleCodesConstants
    {
        public const string LABEL_DESIGN = "LABEL_DESIGN";
        public const string LABEL_GENERATION = "LABEL_GEN";
    }

    public static class ApplicationCodeConstants
    {
        public const string QRCS = "QRCS";
        public const string MMIC = "MMIC";
    }

    public static class ReturnCodesConstants
    {
        public const string Success = "SUCCESS";
        public const string Error = "ERROR";
        public const string DuplicateBatchNumber = "DUPLICATE_BATCH";
        public const string InvalidLabelType = "INVALID_LABEL_TYPE";
        public const string PlantNotFound = "PLANT_NOT_FOUND";
    }

    public static class ActivityTypeConstants
    {
        public const string Print = "Print";

        public const string Scan = "Scan";
    }

    public static class ActionCodeConstants
    {
        public const string Approved = "APP";

        public const string Reject = "REJ";
    }

    public class LabelEventConstants
    {
        public const string PACK_SELECTION = "PACK_SELECTION";

        public const string RECEIVE_MATERIAL = "RECEIVE_MATERIAL";

        public const string WIP_CONSUMPTION = "WIP_CONSUMPTION";

        public const string INDENT_RETURN = "INDENT_RETURN";
    }

    public class StatusCodeConstants
    {
        public const string Active = "ACT";

        public const string Reject = "REJ";
    }

    public class StatusNamesConstants
    {
        public const string Active = "Active";
    }
}
