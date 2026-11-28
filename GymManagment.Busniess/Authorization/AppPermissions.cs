namespace GymManagment.Busniess.Authorization
{
    public static class AppPermissions
    {
        // Plans Permissions
        public const string PlansRead = "plans.read";
        public const string PlansCreate = "plans.create";
        public const string PlansUpdate = "plans.update";
        public const string PlansDelete = "plans.delete";

        //------------------------------MembersPermissions-----------------------
        //صلاحيه عرض الاعضاء
        public const string MembersRead = "members.read";

        // صلاحيه تسمح بإنشاء عضو جديد
        public const string MembersCreate = "members.create";

        //صلاحيه تسمح بتعديل بيانات عضو  
        public const string MembersUpdate = "members.update";

        public const string MembersDelete = "members.delete";

        // Attendance Permissions
        public const string AttendanceScan = "attendance.scan";
        //_________________________________________________________________________

       // Member Self-Service Permissions
        public const string ProfileRead = "profile.read";
        public const string SubscriptionsRead = "subscriptions.read";
        public const string QRRead = "qr.read";
        public const string AttendanceRead = "attendance.read";
        public const string MemberDashboardRead = "member.dashboard.read";
 
        // Payments
        //صلاحية عرض المدفوعات 
        public const string PaymentsRead = "payments.read";

        //صلاحيه تسجيل دفعة جديدة، زي الدفع النقدي عند موظف الاستقبال
        public const string PaymentsCreate = "payments.create";

        //صلاحيه عرض الفروع
        public const string BranchesRead ="branches.read";

        //صلاحيه إنشاء الفروع وتعديلها وحذفها
        public const string BranchesManage ="branches.manage";
        //--------------------------SessionsPesmission-------------------------------
         // صلاحية عرض الجلسات
        public const string SessionsRead = "sessions.read";

        // صلاحية إدارة الجلسات
        public const string SessionsManage = "sessions.manage";

        // صلاحية عرض الكورسات
        public const string CoursesRead = "courses.read";

        // صلاحية إدارة الكورسات
        public const string CoursesManage = "courses.manage";

        // صلاحية حجز الجلسات للأعضاء
        public const string SessionsBook = "sessions.book";
        //___________________________Role____________________________________________
        // صلاحية عرض الأدوار
        public const string RolesRead = "roles.read";

        // صلاحية إدارة الأدوار والصلاحيات المرتبطة بها
        public const string RolesManage = "roles.manage";
    }
}