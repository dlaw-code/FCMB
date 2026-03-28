namespace FCMB.Api.Routes;

public class ApiRoutes
{
    public const string Root = "api";
    public const string Version = "v1";
    public const string Base = Root + "/" + Version;

    public static class EmployeeMgt
    {
        public const string EMP_PERSONAL_DETAIL_ADD = Base + "/employeemgt/employee/personal/detail/hr/add";
    }

    public static class Transactions
    {
        public const string TRANSFER  = Base + "/transactions/transfer";
        public const string AIRTIME   = Base + "/transactions/airtime";
        public const string GET_BY_ACCOUNT = Base + "/transactions/{accountNumber}";
    }
}
