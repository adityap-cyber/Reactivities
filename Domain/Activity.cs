using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Activity
    {
        public String Id { get; set; } = Guid.NewGuid().ToString();
        public required String Title { get; set; }
        public required String Description { get; set; }
        public required String Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsCancelled { get; set; }

        //Location Properties
        public required String City { get; set; }
        public required String Venue { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
