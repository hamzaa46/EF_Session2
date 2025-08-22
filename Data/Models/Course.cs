using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session2.Data.Models
{
    internal class Course
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MinLength(0,ErrorMessage ="Duration Can not be less than 0 ")]
        public int duration { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; }
        [StringLength(250, ErrorMessage = "Description cannot be longer than 250 characters.")]
        public string Description { get; set; }
    }
}
