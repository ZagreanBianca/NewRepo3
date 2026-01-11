using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Mobile.Models
{
    public class Reservation
    {
        public int ID { get; set; }
        public DateTime ReservationDate { get; set; }
        public int NumberOfPeople { get; set; }
    }
}
