using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem.Models
{
    public class Booking : Base
    {
        public int VenueId { get; set; }
        public int PackageId { get; set; }
    }
}
