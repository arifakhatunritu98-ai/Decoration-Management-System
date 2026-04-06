using DecorationManagementSystem.IRepository;
using DecorationManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem.Factory
{
    public class DecorationFactory : IInfoFactory
    {
        public IRepository<T> CreateRepo<T>() where T : Base
        {
            return new GenericRes<T>();
        }
    }
}
