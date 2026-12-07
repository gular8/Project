

using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext<T> _context;
        public int count=1;
        public BaseRepository()
        {
            _context = new AppDbContext<T>();
        }
        public void Create(T entity)
        {
            if (entity == null) throw new NullReferenceException();
            entity.Id = count;
            _context._datas.Add(entity);
            count++;
        }

        public void Delete(T entity)
        {
            var data = _context._datas.FirstOrDefault(m => m.Id == entity.Id);
            _context._datas.Remove(data);
        }

        public List<T> GetAll()
        {
          return _context._datas.ToList();  
        }

        public T GetById(int id)
        {
            var data = _context._datas.FirstOrDefault(m => m.Id == id);
            return data;
        }

        public void Update(T entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            var data = GetById(entity.Id);s

            if (data == null)
            {
                throw new InvalidOperationException("Entity was not found.");
            }

            if (!ReferenceEquals(data, entity))
            {
                throw new InvalidOperationException("Update the existing entity instance.");
            }
        }
    }
}
