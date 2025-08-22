using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Session2.Data.Models
{
    internal class Instructor
    {

        public int Id { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
        public string Name { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        [MinLength(0, ErrorMessage = "Duration Can not be less than 0 ")]
        public decimal Salary { get; set; }

        [StringLength(150, ErrorMessage = "Address cannot be longer than 150 characters.")]
        public string Address { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [MinLength(0, ErrorMessage = "Duration Can not be less than 0 ")]
        [DefaultValue(0)]
        public decimal HourRateBouns { get; set; }

    }
}
