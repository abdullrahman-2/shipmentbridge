using DataACessing.GenericRepo;
using DataACessing.GenericReposirtyClasses;
using Domains.Models;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataACessing.GenericReposirtyInterface
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShippingContext _shippingContext;
        private readonly ConcurrentDictionary<Type,object> _reposotories = new ();
         private IDbContextTransaction? _dbTransaction;
        private readonly ILoggerFactory _logger;
        public UnitOfWork(ShippingContext shippingContext,  ILoggerFactory logger) { 
        
            _shippingContext = shippingContext;
            _logger = logger;
        
        }

        //public ITableGeneric<T> Repository<T>() where T : BaseTable
        //{

        //    var value = (ITableGeneric<T>)_reposotories.GetOrAdd(typeof(T), () => new GenericRepositry<T>(
        //        _shippingContext,
        //        _logger.CreateLogger<GenericRepositry<T>>()

        //        ));

        //    return value;


        //}

        public ITableGeneric<T> Repository<T>() where T : BaseTable
        {
            // 1. فحص القاموس أولاً: هل الكائن موجود بالفعل؟
            // يُفترض أن نوع _reposotories هو ConcurrentDictionary<Type, object>
            if (_reposotories.TryGetValue(typeof(T), out object repository))
            {
                // 2. إذا كان موجودًا، قم بتحويله وإرجاعه
                return (ITableGeneric<T>)repository;
            }

            // 3. إذا لم يكن موجودًا: قم بإنشاء الكائن بشكل صريح (خارج الدالة)
            var newRepository = new GenericRepositry<T>(
                _shippingContext,
                _logger.CreateLogger<GenericRepositry<T>>()
            );

            // 4. قم بمحاولة إضافته للقاموس (تجنب الدالة Factory)
            _reposotories.TryAdd(typeof(T), newRepository);

            // 5. إرجاع الكائن الجديد
            return newRepository;
        }
        public async Task BeginTransactionAsync()

        { _dbTransaction = await _shippingContext.Database.BeginTransactionAsync(); }
        

        public async Task commitAsync()
        {
           await _shippingContext.SaveChangesAsync();
            if(_dbTransaction != null)
              await  _dbTransaction.CommitAsync();
        }

        public async ValueTask DisposeAsync()
        {
           if(_dbTransaction != null)
            await   _dbTransaction.DisposeAsync();
           await _shippingContext.DisposeAsync();
        }


        public async Task RollBackAsync()
        {
            await _dbTransaction.RollbackAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
          return await _shippingContext.SaveChangesAsync();
        }
    }
}
