using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class EmployeeDto
    {
        public int Id {  get; set; }    
        public string Name {  get; set; }   
        public string Email {  get; set; }  
        public string Department {  get; set; }  
        public string UserId {  get; set; }
        public string Role {  get; set; }
        public string Password {  get; set; }  
    }
}
