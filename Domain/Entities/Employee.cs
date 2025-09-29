namespace Domain.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public string PasswordHash {  get; set; }
       public string UserId { get; set; } // Links to ASP.NET Identity user
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<Request> Requests { get; set; }
    }
}
