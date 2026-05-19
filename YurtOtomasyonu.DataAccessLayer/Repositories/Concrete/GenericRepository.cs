using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using YurtOtomasyonu.DataAccessLayer.Context;
using YurtOtomasyonu.DataAccessLayer.Repositories.Abstract;
using YurtOtomasyonu.EntityLayer.Base;

namespace YurtOtomasyonu.DataAccessLayer.Repositories.Concrete
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class, IEntity
    {
        protected readonly YurtDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(YurtDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public T? GetById(int id) => _dbSet.Find(id);

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public IEnumerable<T> GetWhere(Expression<Func<T, bool>> predicate)
            => _dbSet.Where(predicate).ToList();

        public T? GetFirstOrDefault(Expression<Func<T, bool>> predicate)
            => _dbSet.FirstOrDefault(predicate);

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public void Add(T entity) => _dbSet.Add(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(T entity) => _dbSet.Remove(entity);

        public void DeleteById(int id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                Delete(entity); 
            }
        }
    }
}
