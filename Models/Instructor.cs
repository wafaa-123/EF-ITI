using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_ITI.Models
{
    public class Instructor
    {
        [Key]
        public int ID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Salary { get; set; }

        [MaxLength(150)]
        public string? Address { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal HourRateBouns { get; set; } = 0;

        public int Dept_ID { get; set; }
    }
}
