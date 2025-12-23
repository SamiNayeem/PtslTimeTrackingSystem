namespace PtslTimeTrackingSystem.Client.Models
{
    public class DashboardStatus
    {
        public int CheckinCount { get; set; }
        public int LateCount { get; set; }
        public int AbsentCount { get; set; }
        public int PendingLeaveCount { get; set; }
    }

}
