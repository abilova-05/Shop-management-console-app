using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext<T> _context;
        public int count = 1;

        public BaseRepository()
        {
            _context = new AppDbContext<T>();
        }

        public void Create(T entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            entity.Id = count;
            _context._datas.Add(entity);
            count++;
        }

        public void Delete(T entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            var data = _context._datas.FirstOrDefault(m => m.Id == entity.Id);
            if (data is null) throw new InvalidOperationException("Silinəcək obyekt tapılmadı.");
            _context._datas.Remove(data);
        }

        public List<T> GetAll()
        {
            return _context._datas.ToList();
        }

        public T GetById(int id)
        {
            return _context._datas.FirstOrDefault(m => m.Id == id);
        }

        public void Update(T entity)
        {
            if (entity is null) throw new ArgumentNullException(nameof(entity));
            int index = _context._datas.FindIndex(m => m.Id == entity.Id);
            if (index < 0) throw new InvalidOperationException("Yenilənəcək obyekt tapılmadı.");
            _context._datas[index] = entity;
        }
    }
}