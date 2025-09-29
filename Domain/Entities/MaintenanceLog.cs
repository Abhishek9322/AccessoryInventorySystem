namespace Domain.Entities
{
    public class MaintenanceLog
    {
        public int Id { get; set; }
        public int AccessoryId { get; set; }
        public Accessory Accessory { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string Description { get; set; }
        public decimal Cost { get; set; }
        public string Status { get; set; } // Completed, Pending
    }
}
