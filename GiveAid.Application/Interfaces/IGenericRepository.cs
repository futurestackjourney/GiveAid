using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

    namespace GiveAid.Application.Interfaces
    {
        public interface IGenericRepository<T> where T : class
        {
            Task<IEnumerable<T>> GetAllAsync();
            Task<T?> GetByIdAsync(int id);
            Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
            Task AddAsync(T entity);
            Task UpdateAsync(T entity);
            Task SoftDeleteAsync(T entity);
        }
    }


    //public interface IGenericRepository<T> where T : BaseEntity
    //{
    //    Task<T?> GetByIdAsync(int id);
    //    Task<IEnumerable<T>> GetAllAsync();
    //    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    //    Task AddAsync(T entity);
    //    Task UpdateAsync(T entity);

    //    // Soft Delete
    //    Task SoftDeleteAsync(int id);
    //    Task RestoreAsync(int id);

    //    Task<bool> SaveChangesAsync();
    //}
