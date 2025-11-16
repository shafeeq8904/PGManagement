namespace PGManagement.API.Entities
{
    public class Issue
    {
        public int IssueId { get; set; }
        public int RoomId { get; set; }
        public Room Room { get; set; }

        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Status { get; set; } 

        public int ReportedBy { get; set; } 
        public DateTime CreatedAt { get; set; }
    }
}
