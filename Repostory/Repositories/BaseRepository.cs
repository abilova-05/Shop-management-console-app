
using Domain.Models;
using Repository.Data;
using  Repository.Repositories.IRepositories;   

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
        public void create(T entity)
        {
            if (entity is null) throw new NullReferenceException();
            entity.Id=count;
            _context._datas.Add(entity);
            count++;

        }

        public void delete(T entity)
        {
            var data = _context._datas.FirstOrDefault(m=>m.Id == id);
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

        public void update(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
