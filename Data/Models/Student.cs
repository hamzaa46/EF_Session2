using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session2.Data.Models
{
    internal class Student
    {
        public int Id { get; set; }
        [Required]
        [StringLength(150, ErrorMessage = "Address cannot be longer than 150 characters.")]

        public string FName { get; set; }
        [Required]
        [StringLength(150, ErrorMessage = "Address cannot be longer than 150 characters.")]

        public string LName { get; set; }
        
        [StringLength(150, ErrorMessage = "Address cannot be longer than 150 characters.")]
        public string Address { get; set; }

        [Required]
        [Range(18, 60, ErrorMessage = "Age must be between 1 and 60.")]
        public int Age { get; set; }
    }
}
