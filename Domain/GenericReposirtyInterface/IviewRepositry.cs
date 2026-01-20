using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataACessing.GenericRepo
{
    public interface IviewRepositry<T> where T : class
    {
        Task<T> GetById (Guid id);
        Task< List<T>> GetAll();

        public Task<T> getFirsOrDefault(Expression<Func<T, bool>> Filter);


        public Task<List<T>> GetList(Expression<Func<T, bool>> Filter);

    }
}
