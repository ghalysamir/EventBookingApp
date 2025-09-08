using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventBookingApp.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required] public string Title { get; set; } = "";

        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required] public string Description { get; set; } = "";

        [Required] public string OrganizerName { get; set; } = "";

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
