using System;
using System.ComponentModel.DataAnnotations;

namespace EventService0031.Models
{
    public class Event0031
    {
        [Key]
        public int EventId { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Venue { get; set; }
    }
}
