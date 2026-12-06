using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T :BaseEntity
    {
        void create(T entity);
        void delete(T entity);
        void update(T entity);
        T getByid(int id);
        List<T> getAll();
    }
}
