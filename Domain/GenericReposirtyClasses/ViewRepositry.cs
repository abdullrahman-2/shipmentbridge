using DataACessing.Exceptions;
using DataACessing.GenericRepo;
using Domains.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DataACessing.GenericReposirtyClasses
{
     public class ViewRepositry<T> : IviewRepositry<T> where T : class
    {
        protected readonly ShippingContext _ctx;
        protected readonly DbSet<T> _dbSet;
        protected readonly ILogger<ViewRepositry<T>> _logger;

        public ViewRepositry(ShippingContext context, ILogger<ViewRepositry<T>> logger)
        {
            _ctx = context;
            _logger = logger;
            _dbSet = _ctx.Set<T>();
        }

         public async Task<List<T>> GetAll()
        {
            try
            {
                 return await _dbSet.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all entities of type {EntityType}", typeof(T).Name);
                throw new CustomEx("", ex, _logger);
            }
        }

         public async Task<T> GetById(Guid id)
        {
            try
            {
           
                var entity = await _dbSet.AsNoTracking()
                    .Where(e => EF.Property<Guid>(e, "Id") == id)  
                    .FirstOrDefaultAsync();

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

         public async Task<T> getFirsOrDefault(Expression<Func<T, bool>> Filter)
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
    }
}