using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models; // تم افتراض وجودها في النطاق

namespace BussinesLayer.Contrect
{
    public interface IGenericBl<T, Dto>
    {
        Task<bool> UpdateWithFileds(Action<Dto> entity, Guid id);
        Task<Dto> GetById(Guid id);
        Task<List<Dto>> GetAll();

        Task<bool> Add(Dto entity);

         Task<Guid> AddAndGetId(Dto entity);

        Task<bool> Update(Dto entity);

        Task<bool> ChangeStatus(Guid id, int status = 1);
    }
}