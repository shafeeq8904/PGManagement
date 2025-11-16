namespace PGManagement.API.Entities
{
    public class CleaningLog
    {
        public int CleaningLogId { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public int WorkerId { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
    }
}
