using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Accessory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string Vendor { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Condition { get; set; } // Enum: New, Used, Damaged
        public ICollection<Assignment> Assignments { get; set; }
        public ICollection<MaintenanceLog> MaintenanceLogs { get; set; }
    }
}
