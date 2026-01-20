using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebAPI.Services;

namespace DataACessing.GenericRepo
{
    public interface ITableGeneric<T> where T : class
    {
        Task<T?> GetById(Guid id);
        Task<List<T>> GetAll();
        Task<bool> UpdateWithFields(Action<T> action, Guid id);
        Task<bool> Add(T entity);

         Task< bool> Add(T entity,out Guid id);

         Task<Guid> AddAndGetId(T entity);

        Task<bool> Update(T entity);
        Task<bool> Delete(Guid id);

        Task<bool> ChangeStatus(Guid id, Guid userId, int status = 1);

        public Task<T?> getFirsOrDefault(Expression<Func<T, bool>> Filter);

        public Task<List<TResult>> GetList<TResult>(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, TResult>>? selector = null,
            Expression<Func<T, object>>? orderBy = null,
            bool isDescending = false,
            params Expression<Func<T, object>>[] includers);

        public Task<List<T>> GetList(Expression<Func<T, bool>> Filter);

        public Task<PagedResult<TResult>> GetPagedListAsync<TResult>(
            int currentPage,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, TResult>>? selector = null,
            Expression<Func<T, object>>? orderBy = null,
            bool isDescending = false,
            params Expression<Func<T, object>>[] includers);
    }
}