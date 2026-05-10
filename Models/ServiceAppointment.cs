using System;
using System.ComponentModel.DataAnnotations;

namespace AutoSalon.WebApi.Models
{
    public class ServiceAppointment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(50)]
        public string Status { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; }
    }
}
