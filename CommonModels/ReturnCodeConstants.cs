namespace ContentStorageService.CommonModels
{
    /// <summary>
    /// Constants for return codes and messages
    /// </summary>
    public static class ReturnCodeConstants
    {
        // Return codes
        public const string Success = "SUCCESS";
        public const string Failed = "FAILED";
        
        // Request related messages
        public const string RequestNotFound = "Request not found";
        public const string RequestConfirmedAndToDoRemoved = "Request confirmed successfully and to-do items removed";
        public const string RequestProcessedSuccessfully = "Request processed successfully";
        public const string RequestApprovalFailed = "Request approval failed";
        
        // Validation messages
        public const string InvalidBasicInfoId = "Valid BasicInfoId is required";
        public const string InvalidStatus = "Status is required";
        public const string InvalidApprovalData = "Approval data is required";
        
        // General messages
        public const string OperationSuccessful = "Operation completed successfully";
        public const string OperationFailed = "Operation failed";
        public const string InternalError = "An internal error occurred";
        public const string UnauthorizedAccess = "Unauthorized access";
        public const string InvalidRequest = "Invalid request";
        
        // Status values
        public const string StatusApproved = "APPROVED";
        public const string StatusRejected = "REJECTED";
        public const string StatusPendingApproval = "PENDING_APPROVAL";
        public const string StatusReturnedToDraft = "RETURNED_TO_DRAFT";
        public const string StatusClosed = "CLOSED";
        public const string StatusUnknown = "UNKNOWN";
    }
}
