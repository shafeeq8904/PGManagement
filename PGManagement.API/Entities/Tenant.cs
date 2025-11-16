namespace PGManagement.API.Entities
{
    public class Tenant
    {
        public int TenantId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string ProfileImagePath { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }
    }
}
