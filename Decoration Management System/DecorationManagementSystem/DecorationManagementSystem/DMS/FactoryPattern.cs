using DecorationManagementSystem.Factory;
using DecorationManagementSystem.IRepository;
using DecorationManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem.DMS
{
    public class FactoryMethod
    {
        IInfoFactory item;

        public FactoryMethod(IInfoFactory item)
        {
            this.item = item;
        }

        public void Run()
        {
            IRepository<Package> package = item.CreateRepo<Package>();

            package.Range(new Package[] {
                new Package{ Id=1, Name="Basic Wedding", Price=10000},
                new Package{ Id=2, Name="Premium Wedding", Price=25000},
                new Package{ Id=3, Name="Birthday Special", Price=8000}
            });

            Console.WriteLine("\t\tAll Packages:\n");
            package.GetAll().ToList()
                .ForEach(p => Console.WriteLine($"Id:{p.Id}, Name:{p.Name}, Price:{p.Price}"));
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tGet Package by Id (3):\n");
            var p1 = package.GetById(3);
            Console.WriteLine($"Id:{p1.Id}, Name:{p1.Name}, Price:{p1.Price}");
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tUpdate Package:\n");
            p1.Price = 9000;
            package.Update(p1);

            package.GetAll().ToList()
                .ForEach(p => Console.WriteLine($"Id:{p.Id}, Name:{p.Name}, Price:{p.Price}"));
            Console.WriteLine("====================================================================");

            package.Add(new Package { Id = 4, Name = "Corporate Event", Price = 15000 });

            Console.WriteLine("\t\tAfter Adding New Package:\n");
            package.GetAll().ToList()
                .ForEach(p => Console.WriteLine($"Id:{p.Id}, Name:{p.Name}, Price:{p.Price}"));
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tDelete Package Id (3):\n");
            package.Remove(3);

            package.GetAll().ToList()
                .ForEach(p => Console.WriteLine($"Id:{p.Id}, Name:{p.Name}"));
            Console.WriteLine("====================================================================");

            
          
            
            IRepository<Booking> booking = item.CreateRepo<Booking>();
            booking.Range(new Booking[]
            {
                new Booking{ Id=1, VenueId=101, PackageId=1},
                new Booking{ Id=2, VenueId=102, PackageId=2},
                new Booking{ Id=3, VenueId=103, PackageId=3}
            });

            Console.WriteLine("\t\tAll Bookings:\n");
            booking.GetAll().ToList()
                .ForEach(b => Console.WriteLine($"Id:{b.Id}, VenueId:{b.VenueId}, PackageId:{b.PackageId}"));
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tGet Booking Id (2):\n");
            var b1 = booking.GetById(2);
            Console.WriteLine($"Id:{b1.Id}, VenueId:{b1.VenueId}, PackageId:{b1.PackageId}");
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tUpdate Booking:\n");
            b1.PackageId = 1;
            booking.Update(b1);

            booking.GetAll().ToList()
                .ForEach(b => Console.WriteLine($"Id:{b.Id}, VenueId:{b.VenueId}, PackageId:{b.PackageId}"));
            Console.WriteLine("====================================================================");

            booking.Add(new Booking { Id = 4, VenueId = 103, PackageId = 4 });

            Console.WriteLine("\t\tAfter Adding Booking:\n");
            booking.GetAll().ToList()
                .ForEach(b => Console.WriteLine($"Id:{b.Id}, VenueId:{b.VenueId}, PackageId:{b.PackageId}"));
            Console.WriteLine("====================================================================");

            Console.WriteLine("\t\tDelete Booking Id (2):\n");
            booking.Remove(2);

            booking.GetAll().ToList()
                .ForEach(b => Console.WriteLine($"Id:{b.Id}, VenueId:{b.VenueId}, PackageId:{b.PackageId}"));
        }
    }
}
