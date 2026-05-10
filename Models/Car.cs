using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSalon.WebApi.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Brand { get; set; }

        [Required]
        [StringLength(50)]
        public string Model { get; set; }

        [Column("YearManufactured")]
        public int Year { get; set; }

        [Required]
        [StringLength(17)]
        public string VIN { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public ICollection<ServiceAppointment> ServiceAppointments { get; set; } = new List<ServiceAppointment>();
    }
}
