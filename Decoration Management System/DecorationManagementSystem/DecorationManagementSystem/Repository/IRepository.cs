using DecorationManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem.IRepository
{
    public interface IRepository<T> where T : Base
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Range(IEnumerable<T> range);
        void Add(T item);
        void Remove(int id);
        void Update(T item);
    }
}
