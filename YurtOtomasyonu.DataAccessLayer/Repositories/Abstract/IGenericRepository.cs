using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.EntityLayer.Base;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Abstract
{
    public interface IGenericRepository<T> where T : class, IEntity
    {
        T? GetById(int id);
        IEnumerable<T> GetAll();
        IEnumerable<T> GetWhere(Expression<Func<T, bool>> predicate);
        T? GetFirstOrDefault(Expression<Func<T, bool>> predicate);
        IQueryable<T> Query();
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void DeleteById(int id);
    }
}
