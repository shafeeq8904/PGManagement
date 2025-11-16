namespace PGManagement.API.Entities
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string SharingType { get; set; }
        public int Capacity { get; set; }

        public ICollection<Tenant> Tenants { get; set; }
    }
}
