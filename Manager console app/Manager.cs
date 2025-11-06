using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manager_console_app
{
    internal class Manager<T> where T : BaseEntity
    {
        private List<T> _entities = new List<T>();

        public void Add(T entity)
        {
            foreach (var item in _entities)
            {
                if (item.Id == entity.Id)
                {
                    Console.WriteLine($"ID {entity.Id} olan obyekt artıq mövcuddur!");
                    return;
                }
            }

            _entities.Add(entity);
            Console.WriteLine($"Obyekt (ID: {entity.Id}) uğurla əlavə olundu!");
        }
        public void Remove(int id)
        {
            T found = null;
            foreach (var item in _entities)
            {
                if (item.Id == id)
                {
                    found = item;
                    break;
                }
            }

            if (found == null)
            {
                Console.WriteLine($"ID {id} olan obyekt tapılmadı!");
                return;
            }

            _entities.Remove(found);
            Console.WriteLine($"ID {id} olan obyekt uğurla silindi!");
        }
        public void Update(T entity)
        {
            bool updated = false;
            for (int i = 0; i < _entities.Count; i++)
            {
                if (_entities[i].Id == entity.Id)
                {
                    _entities[i] = entity;
                    Console.WriteLine($"ID {entity.Id} olan obyekt uğurla yeniləndi!");
                    updated = true;
                    break;
                }
            }

            if (!updated)
            {
                Console.WriteLine($"ID {entity.Id} olan obyekt tapılmadı!");
            }
        }
        public T GetById(int id)
        {
            foreach (var item in _entities)
            {
                if (item.Id == id)
                {
                    Console.WriteLine($"ID {id} olan obyekt tapıldı!");
                    return item;
                }
            }

            Console.WriteLine($"ID {id} olan obyekt tapılmadı!");
            return null; 
        }
        public List<T> GetAll()
        {
            if (_entities.Count == 0)
            {
                Console.WriteLine("Siyahı boşdur!");
            }

            return _entities;
        }
    }
}
    

