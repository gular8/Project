using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private static readonly AppDbContext<T> _context = new AppDbContext<T>();
        private static int _nextId = 1;

        public void Create(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.Id = _nextId++;
            _context._datas.Add(entity);
        }

        public void Delete(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var data = GetById(entity.Id);

            if (data == null)
                throw new InvalidOperationException("Entity was not found.");

            _context._datas.Remove(data);
        }

        public List<T> GetAll()
        {
            return _context._datas.ToList();
        }

        public T? GetById(int id)
        {
            return _context._datas.FirstOrDefault(m => m.Id == id);
        }

        public void Update(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var data = GetById(entity.Id);

            if (data == null)
                throw new InvalidOperationException("Entity was not found.");

            if (!ReferenceEquals(data, entity))
                throw new InvalidOperationException("Update the existing entity instance.");
        }
    }
}