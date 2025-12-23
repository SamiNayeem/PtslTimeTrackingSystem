using static PtslTimeTrackingSystem.Pages.Announcements;

namespace PtslTimeTrackingSystem.Models
{
    public class Notice
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageBase64 { get; set; }
        public DateTime CreatedAt { get; set; }
        public long NoticeType { get; set; }
        public bool IsRead { get; set; }
        public User User { get; set; }
    }

}
