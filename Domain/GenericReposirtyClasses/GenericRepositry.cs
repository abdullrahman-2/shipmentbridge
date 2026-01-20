using DataACessing.Exceptions;
using DataACessing.GenericRepo;
using Domains;
using Domains.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using WebAPI.Services;

namespace DataACessing.GenericReposirtyClasses
{
    public class GenericRepositry<T> : ITableGeneric<T> where T : BaseTable
    {
        protected readonly ShippingContext _ctx;
        protected readonly DbSet<T> _dbSet;
        protected readonly ILogger<GenericRepositry<T>> _logger;

        public GenericRepositry(ShippingContext context, ILogger<GenericRepositry<T>> logger)
        {
            _ctx = context;
            _logger = logger;
            _dbSet = _ctx.Set<T>();
        }

         public async Task<bool> Add(T entity)
        {
            try
            {
                DateTime now = DateTime.Now;
                entity.CreatedDate = now;

                if (entity is TbShippment shipment)
                {
                    if (shipment.Sender != null && shipment.Sender.CreatedDate == default(DateTime))
                    {
                        shipment.Sender.CreatedDate = now;
                    }
                    if (shipment.Receiver != null && shipment.Receiver.CreatedDate == default(DateTime))
                    {
                        shipment.Receiver.CreatedDate = now;
                    }
                }

                _dbSet.Add(entity);
                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding entity {EntityType}", typeof(T).Name);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<Guid> AddAndGetId(T entity)
        {
            try
            {
                DateTime now = DateTime.Now;
                entity.CreatedDate = now;

                if (entity is TbShippment shipment)
                {
                    if (shipment.Sender != null && shipment.Sender.CreatedDate == default(DateTime))
                    {
                        shipment.Sender.CreatedDate = now;
                    }
                    if (shipment.Receiver != null && shipment.Receiver.CreatedDate == default(DateTime))
                    {
                        shipment.Receiver.CreatedDate = now;
                    }
                }

                _dbSet.Add(entity);
                await _ctx.SaveChangesAsync();
                return entity.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding entity {EntityType}", typeof(T).Name);
                throw new CustomEx("", ex, _logger);
            }
        }

         public bool Add(T entity, out Guid id)
        {
            try
            {
                DateTime now = DateTime.Now;
                entity.CreatedDate = now;

                if (entity is TbShippment shipment)
                {
                    if (shipment.Sender != null && shipment.Sender.CreatedDate == default(DateTime))
                    {
                        shipment.Sender.CreatedDate = now;
                    }
                    if (shipment.Receiver != null && shipment.Receiver.CreatedDate == default(DateTime))
                    {
                        shipment.Receiver.CreatedDate = now;
                    }
                }

                _dbSet.Add(entity);
                _ctx.SaveChanges();  
                id = entity.Id;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding entity {EntityType}", typeof(T).Name);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<bool> ChangeStatus(Guid id, Guid userId, int status = 1)
        {
            try
            {
                var entity = await _dbSet.FirstOrDefaultAsync(a => a.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("Attempted to change status for non-existent entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                    return false;
                }

                var conflictingEntry = _ctx.ChangeTracker.Entries<T>()
             .FirstOrDefault(e => e.Property("Id").CurrentValue != null && (Guid)e.Property("Id").CurrentValue == id);
                if (conflictingEntry != null)
                {
                    conflictingEntry.State = EntityState.Detached;
                }

                entity.CurrentState = status;
                entity.UpdatedDate = DateTime.Now;
                entity.UpdatedBy = userId;

                _ctx.Entry(entity).State = EntityState.Modified;

                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing status for entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                throw new CustomEx("", ex, _logger);
            }
        }
         public async Task<bool> Delete(Guid id)
        {
            try
            {
                var entityToDelete = await GetById(id);

                if (entityToDelete == null)
                {
                    _logger.LogWarning("Attempted to delete non-existent entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                    return false;
                }

                _dbSet.Remove(entityToDelete);
                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                throw new CustomEx("", ex, _logger);
            }
        }

        // 5. دالة GetAll
        public async Task<List<T>> GetAll()
        {
            try
            {
                return (await _dbSet.ToListAsync()).Where(a => a.CurrentState != 1).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all entities of type {EntityType}", typeof(T).Name);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<T?> GetById(Guid id)
        {
            try
            {
                var entity = await _dbSet.Where(a => a.Id == id).AsNoTracking().FirstOrDefaultAsync();

                if (entity == null)
                {
                    _logger.LogInformation("Entity {EntityType} with ID {EntityId} not found.", typeof(T).Name, id);
                }
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<bool> Update(T entity)
        {
            try
            {
                var dbEntity = await GetById(entity.Id);

                if (dbEntity == null)
                {
                    _logger.LogWarning("Attempted to update non-existent entity {EntityType} with ID {EntityId}", typeof(T).Name, entity.Id);
                    return false;
                }

                entity.UpdatedDate = DateTime.Now;
                entity.CreatedDate = dbEntity.CreatedDate;
                entity.CreatedBy = dbEntity.CreatedBy;

                _ctx.Entry(entity).State = EntityState.Modified;

                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating entity {EntityType} with ID {EntityId}", typeof(T).Name, entity.Id);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<bool> UpdateWithFields(Action<T> action, Guid id)
        {
            try
            {
                var entity = await GetById(id);

                if (entity == null)
                {
                    _logger.LogWarning("Attempted to update non-existent entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                    return false;
                }

                action(entity);
                entity.UpdatedDate = DateTime.Now;
                _ctx.Entry(entity).State = EntityState.Modified;

                await _ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating entity {EntityType} with ID {EntityId}", typeof(T).Name, id);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<T?> getFirsOrDefault(Expression<Func<T, bool>> Filter)
        {
            try
            {
                return await _dbSet.Where(Filter).AsNoTracking().FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

         public async Task<List<TResult>> GetList<TResult>(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, TResult>>? selector = null,
            Expression<Func<T, object>>? orderBy = null,
            bool isDescending = false,
            params Expression<Func<T, object>>[] includers)
        {
            try
            {
                IQueryable<T> query = _dbSet.AsQueryable();
                foreach (var c in includers)
                {
                    query = query.Include(c);
                }

                if (filter != null)
                    query = query.Where(filter);

                if (orderBy != null)
                    query = query.OrderBy(orderBy);


                if (orderBy != null)
                    query = isDescending
                         ? query.OrderByDescending(orderBy)
                         : query.OrderBy(orderBy);

                query = query.AsNoTracking();

                if (selector != null)
                    return await query.Select(selector).ToListAsync();

                return await query.Cast<TResult>().ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // 11. دالة GetList
        public async Task<List<T>> GetList(Expression<Func<T, bool>> Filter)
        {
            try
            {
                return await _dbSet.Where(Filter).AsNoTracking().ToListAsync();
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        public async Task<PagedResult<TResult>> GetPagedListAsync<TResult>(
            int currentPage,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, TResult>>? selector = null,
            Expression<Func<T, object>>? orderBy = null,
            bool isDescending = false,
            params Expression<Func<T, object>>[] includers)
        {
            IQueryable<T> query = _dbSet.AsQueryable();

            foreach (var c in includers)
            {
                query = query.Include(c);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (orderBy != null)
            {
                query = isDescending
                    ? query.OrderByDescending(orderBy)
                    : query.OrderBy(orderBy);
            }

            int totalCount = await query.CountAsync();

            int skipAmount = (currentPage - 1) * pageSize;

            query = query
                .Skip(skipAmount)
                .Take(pageSize);

            IQueryable<TResult> pagedQuery;
            if (selector != null)
            {
                pagedQuery = query.Select(selector);
            }
            else
            {
                pagedQuery = query.Cast<TResult>();
            }

            List<TResult> items = await pagedQuery.ToListAsync();

            return new PagedResult<TResult>
            {
                Items = items,
                CurrentPage = currentPage,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
            };
        }

        Task<bool> ITableGeneric<T>.Add(T entity, out Guid id)
        {
            throw new NotImplementedException();
        }
    }
}