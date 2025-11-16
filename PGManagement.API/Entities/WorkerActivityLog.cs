namespace PGManagement.API.Entities
{
    public class WorkerActivityLog
    {
        public int WorkerActivityLogId { get; set; }
        public int WorkerId { get; set; }
        public string ActionType { get; set; } 
        public int? RoomId { get; set; }
        public int? TenantId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
