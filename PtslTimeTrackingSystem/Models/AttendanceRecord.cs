namespace PtslTimeTrackingSystem.Models
{
    namespace PtslTimeTrackingSystem.Models
    {
        public class AttendanceRecord
        {
            public string PtslId { get; set; }
            public string Name { get; set; }
            public Office Office { get; set; }  
            public Team Team { get; set; }      
            public DateTime Date { get; set; }
            public DateTime? CheckIn { get; set; }  
            public DateTime? CheckOut { get; set; } 
            public string Status { get; set; }      
            public double? AttendanceLatitude { get; set; }  
            public double? AttendanceLongitude { get; set; } 
            public bool IsOnLocation { get; set; }
            public double DailyWorkingHours { get; set; }
            public double CumulativeWorkingHoursMonth { get; set; } 
            public int TargetHourThisMonth { get; set; } 
            public string Remarks { get; set; } 
        }

        public class AttendanceResponse
        {
            public UserDetails UserDetails { get; set; }
            public int TotalPresent { get; set; }
            public int TotalAbsent { get; set; }
            public int TotalLate { get; set; }
            public List<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
        }

        public class UserDetails
        {
            public string PtslId { get; set; }
            public string Name { get; set; }

        }

        public class Office
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public class Team
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }
    }

}
