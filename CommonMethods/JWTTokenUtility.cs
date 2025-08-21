using ContentStorageService.CommonModels;
using System.Security.Claims;

namespace ContentStorageService.CommonMethods
{
    public class JWTTokenUtility
    {
        public static TransResults GetUserDetails(IHttpContextAccessor httpContextAccessor)
        {
            TransResults trn = new TransResults();
            //UserDetailsBO userDetails = new();


            if (httpContextAccessor.HttpContext.User.Identity is ClaimsIdentity identity)
            {
                if (identity.IsAuthenticated)
                {
                    trn.UserID = identity.FindFirst("UserID").Value;
                    trn.DeptID = identity.FindFirst("DeptID").Value;
                    trn.UnitID = identity.FindFirst("UnitID").Value;
                    trn.DesignationID = identity.FindFirst("DesignationID").Value;
                    trn.DeptCode = identity.FindFirst("DeptCode").Value;
                    trn.UnitCode = identity.FindFirst("UnitCode").Value;
                    trn.LoginID = identity.FindFirst("LoginID").Value;
                    trn.UserLogID = identity.FindFirst("UserLogID").Value;
                    trn.UserActualID = identity.FindFirst("UserActualID").Value;
                    trn.UnitActualID = identity.FindFirst("UnitActualID").Value;
                    trn.DepartmentActualID = identity.FindFirst("DepartmentActualID").Value;
                    trn.UserName = identity.FindFirst("UserName").Value;
                    trn.DepartmentName = identity.FindFirst("DepartmentName").Value;
                    trn.Designation = identity.FindFirst("Designation").Value;
                    trn.UnitName = identity.FindFirst("UnitName").Value;
                    //userDetails.UserID = trn.UserID;
                    //userDetails.UserName = trn.UserName;
                    //userDetails.Unit = trn.UnitName;
                    //userDetails.Department = trn.DepartmentName;
                    //userDetails.Designation = trn.Designation;
                    //userDetails.UserActualID = trn.UserActualID;
                    //trn.UserDetails = userDetails;
                }

            }

            return trn;
        }
    }
}
