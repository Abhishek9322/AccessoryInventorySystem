namespace Domain.Entities
{
    public class Assignment
    {
        public int Id { get; set; }
        public int AccessoryId { get; set; }
        public Accessory Accessory { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? ExpectedReturnDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } // Assigned, Returned
    }
}
