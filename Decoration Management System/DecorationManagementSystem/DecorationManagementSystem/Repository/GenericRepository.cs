using DecorationManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecorationManagementSystem.IRepository
{
    public class GenericRes<T> : IRepository<T> where T : Base
    {
        private IList<T> data = new List<T>();

        public void Add(T item)
        {
            data.Add(item);
        }

        public void Range(IEnumerable<T> range)
        {
            foreach (var item in range)
            {
                data.Add(item);
            }
        }

        public void Remove(int id)
        {
            var entity = data.FirstOrDefault(x => x.Id == id);
            if (entity != null)
            {
                data.Remove(entity);
            }
        }

        public IEnumerable<T> GetAll()
        {
            return data;
        }

        public T GetById(int id)
        {
            return data.FirstOrDefault(x => x.Id == id);
        }

        public void Update(T item)
        {
            var old = data.FirstOrDefault(x => x.Id == item.Id);
            if (old != null)
            {
                old.Id = item.Id;
            }
        }
    }
}  
