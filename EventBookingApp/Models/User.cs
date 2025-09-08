 using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventBookingApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; } = "";

        [Required, MaxLength(100)]
        public string Password { get; set; } = "";

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}



