namespace Domain.Entities
{
    public class Request
    {
        public int Id { get; set; }
        public int AccessoryId { get; set; }
        public Accessory Accessory { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public string AdminComment { get; set; }
    }
}
