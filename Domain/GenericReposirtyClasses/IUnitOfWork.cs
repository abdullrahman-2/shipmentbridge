using DataACessing.GenericRepo;
using Domains.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataACessing.GenericReposirtyClasses
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        ITableGeneric<T> Repository<T> () where T : BaseTable;

        Task commitAsync();/* endinglock tables */
        Task BeginTransactionAsync(); /* starting lock tables */
        Task RollBackAsync(); /* end all changes in db if i have problems */

        Task<int>SaveChangesAsync();
    }
}
